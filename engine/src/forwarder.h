#pragma once

#include "common.h"
#include "output.h"
#include "rumble.h"

#include <atomic>
#include <memory>
#include <mutex>

// Feeds a controller's decoded input to its virtual controller and the DSU
// motion server, and sends the game's rumble back. Family-neutral: Switch 1
// and Switch 2 decoders both produce PadInput.
class InputForwarder {
public:
    ~InputForwarder() { Stop(); }

    void Start(int reportsPerSecond, RumbleSink* rumble, int rumblePeriodMs, USHORT dinputPid);
    // Creates (or recreates) the virtual controller for player `slot` (0 = none).
    // Safe to call while input flows.
    bool Configure(int slot, OutputMode mode);
    void Stop();

    // `motion` overrides what the DSU server gets, in case the virtual
    // controller's mapping differs from the frame the motion should be in
    // (a split Joy-Con maps buttons for sideways holding but is held
    // upright, so its DSU motion keeps the upright frame).
    void Process(PadInput in, const PadInput* motion = nullptr);
    // A Joy-Con pair publishes its left Joy-Con's motion on a second DSU slot
    // (the pad's own slot carries the right one's), for emulators that bind
    // each hand's motion separately. Call on every report of that Joy-Con.
    void SecondMotion(const PadInput& in);
    // The next report's stick positions become the new centers.
    void Recenter() { m_recenter = true; }

    // Applies to every controller: swap A<->B and X<->Y so outputs follow the
    // Nintendo labels (Xbox A = Nintendo A) instead of positions.
    static void SetSwapFaceButtons(bool on) { s_swapFaceButtons = on; }

    void SetRumbleStrength(float s) { m_rumble.SetStrength(s); }
    void SetRumbleSafety(int seconds);
    void Pulse(float level, int ms) { m_rumble.Pulse(level, ms); }
    int Battery() const { return m_battery; }
    bool Charging() const { return m_charging; }

private:
    static inline std::atomic<bool> s_swapFaceButtons{false};

    // Learns the gyro's zero-rate offset whenever the controller sits still.
    class GyroBias {
    public:
        explicit GyroBias(int window = 250) : m_window(window) {}
        void Add(const float g[3]);
        float bias[3] = {};

    private:
        int m_window;
        int m_n = 0;
        double m_sum[3] = {}, m_sq[3] = {};
    };

    std::mutex m_lock;  // guards m_out / m_slot against Configure() from other threads
    bool m_started = false;
    int m_slot = 0;
    std::unique_ptr<OutputBackend> m_out;
    RumbleScheduler m_rumble;
    GyroBias m_bias;
    GyroBias m_motionBias;  // learns in the DSU motion frame, which may be rotated
    GyroBias m_secondBias;  // learns the second DSU motion stream's gyro offset
    int m_secondSlot = -1;  // DSU slot of the second motion stream (-1 = none)
    std::atomic<bool> m_recenter{false};
    float m_stickOffset[4] = {};  // lx, ly, rx, ry
    std::atomic<int> m_battery{-1};
    std::atomic<bool> m_charging{false};
    int m_safetySeconds = 20;
    USHORT m_dinputPid = kVirtualPidSwitch2Pro;
};

// One physical controller on any transport, owned by the main loop.
class PadSource {
public:
    virtual ~PadSource() = default;
    virtual void Start() = 0;
    virtual void Stop() = 0;
    virtual bool Finished() const = 0;
    virtual const std::wstring& Key() const = 0;  // identifies the physical connection
    // True if this connection carries the controller with that serial number.
    virtual bool OwnsSerial(const std::string& serial) const { return false; }
    // The user asked to drop the connection (tray app's Disconnect button).
    virtual void UserDisconnect() {}
};
