#include "forwarder.h"

#include "dsu.h"
#include "protocol.h"

#include <algorithm>
#include <cmath>
#include <cstring>

static uint8_t DsuBattery(int percent)
{
    if (percent >= 90) return 0x05;
    if (percent >= 60) return 0x04;
    if (percent >= 30) return 0x03;
    if (percent >= 10) return 0x02;
    return 0x01;
}

// Buttons, sticks and battery describe the virtual controller (`ui`); the
// motion fields come from `motion`, which may be another frame (`ui` itself
// for a single stream).
static MotionState MakeMotionState(const PadInput& ui, const PadInput& motion)
{
    MotionState ms;
    ms.connected = true;
    ms.bluetooth = !ui.wired;
    ms.buttons = ui.buttons;
    ms.lx = ui.lx; ms.ly = ui.ly; ms.rx = ui.rx; ms.ry = ui.ry;
    ms.timestampUs = motion.motionTimestampUs;
    memcpy(ms.accel, motion.accel, sizeof(ms.accel));
    memcpy(ms.gyro, motion.gyro, sizeof(ms.gyro));
    ms.battery = DsuBattery(ui.batteryPercent);
    return ms;
}

void InputForwarder::GyroBias::Add(const float g[3])
{
    for (int i = 0; i < 3; i++) {
        m_sum[i] += g[i];
        m_sq[i] += (double)g[i] * g[i];
    }
    if (++m_n < m_window) return;
    bool still = true;
    double mean[3];
    for (int i = 0; i < 3; i++) {
        mean[i] = m_sum[i] / m_n;
        double var = m_sq[i] / m_n - mean[i] * mean[i];
        still = still && var < 0.08 && fabs(mean[i]) < 9.0;  // ~0.3 dps noise, < 9 dps offset
    }
    if (still) {
        for (int i = 0; i < 3; i++) bias[i] = (float)mean[i];
    }
    m_n = 0;
    memset(m_sum, 0, sizeof(m_sum));
    memset(m_sq, 0, sizeof(m_sq));
}

void InputForwarder::Start(int reportsPerSecond, RumbleSink* rumble, int rumblePeriodMs, USHORT dinputPid)
{
    m_dinputPid = dinputPid;
    m_bias = GyroBias(reportsPerSecond);  // about one second of samples
    m_motionBias = GyroBias(reportsPerSecond);
    m_secondBias = GyroBias(reportsPerSecond);
    if (rumble) m_rumble.Start(rumble, rumblePeriodMs);
    m_started = true;
}

bool InputForwarder::Configure(int slot, OutputMode mode)
{
    std::lock_guard<std::mutex> lock(m_lock);
    Dsu::ReleaseExtra(m_secondSlot);
    m_secondSlot = -1;
    if (m_out) m_out->Destroy();
    m_out.reset();
    m_rumble.Set({});
    if (m_slot && m_slot != slot) Dsu::Disconnect(m_slot - 1);
    m_slot = slot;
    if (!slot) return false;
    m_out = CreateOutput(mode, m_dinputPid);
    m_out->OnRumble([this](const RumbleCommand& c) { m_rumble.Set(c); });
    m_rumble.SetSafetyTimeout(m_out->RumbleStopsWithApp() ? 0 : m_safetySeconds);
    if (!m_out->Create(slot - 1)) {
        m_out.reset();
        return false;
    }
    return true;
}

void InputForwarder::SetRumbleSafety(int seconds)
{
    std::lock_guard<std::mutex> lock(m_lock);
    m_safetySeconds = seconds;
    m_rumble.SetSafetyTimeout(m_out && m_out->RumbleStopsWithApp() ? 0 : seconds);
}

void InputForwarder::Stop()
{
    if (!m_started) return;
    {
        std::lock_guard<std::mutex> lock(m_lock);
        if (m_out) m_out->Destroy();  // no more rumble callbacks after this
        m_out.reset();
        if (m_slot) Dsu::Disconnect(m_slot - 1);
        Dsu::ReleaseExtra(m_secondSlot);
        m_secondSlot = -1;
        m_slot = 0;
    }
    m_rumble.Stop();
    m_started = false;
}

void InputForwarder::Process(PadInput in, const PadInput* motion)
{
    if (in.hasMotion) {
        m_bias.Add(in.gyro);
        for (int i = 0; i < 3; i++) in.gyro[i] -= m_bias.bias[i];
    }
    m_battery = in.batteryPercent;
    m_charging = in.charging;

    // Stick recentering: shift each axis by its captured rest position and stretch
    // the shorter side so full deflection still reaches 1.
    float* axes[4] = {&in.lx, &in.ly, &in.rx, &in.ry};
    if (m_recenter.exchange(false)) {
        for (int i = 0; i < 4; i++) {
            float v = *axes[i] + m_stickOffset[i];  // undo the previous offset
            m_stickOffset[i] = std::fabs(v) < 0.5f ? v : 0.f;  // a stick held far over is being used, not resting
        }
        Log("Sticks recentered (offsets %.2f %.2f / %.2f %.2f)", m_stickOffset[0], m_stickOffset[1], m_stickOffset[2],
            m_stickOffset[3]);
    }
    for (int i = 0; i < 4; i++) {
        float off = m_stickOffset[i];
        if (off == 0.f) continue;
        float d = *axes[i] - off;
        *axes[i] = std::clamp(d >= 0 ? d / (1.f - off) : d / (1.f + off), -1.f, 1.f);
    }
    if (s_swapFaceButtons) {
        uint32_t b = in.buttons & ~(kBtnA | kBtnB | kBtnX | kBtnY);
        if (in.buttons & kBtnA) b |= kBtnB;
        if (in.buttons & kBtnB) b |= kBtnA;
        if (in.buttons & kBtnX) b |= kBtnY;
        if (in.buttons & kBtnY) b |= kBtnX;
        in.buttons = b;
    }

    std::lock_guard<std::mutex> lock(m_lock);
    if (m_out) m_out->Submit(in);
    if (!m_slot) return;

    // Buttons and sticks describe the virtual controller; motion comes from
    // `motion` when it was given in another frame (split Joy-Cons). That copy
    // is raw, so it gets its own bias learner; `in` was corrected above.
    PadInput m = motion ? *motion : in;
    if (motion && m.hasMotion) {
        m_motionBias.Add(m.gyro);
        for (int i = 0; i < 3; i++) m.gyro[i] -= m_motionBias.bias[i];
    }

    MotionState ms = MakeMotionState(in, m);
    Dsu::Update(m_slot - 1, ms);  // DSU has slots 0..3; Update ignores the rest
}

void InputForwarder::SecondMotion(const PadInput& in)
{
    PadInput m = in;  // raw, so it gets its own bias learner
    if (m.hasMotion) {
        m_secondBias.Add(m.gyro);
        for (int i = 0; i < 3; i++) m.gyro[i] -= m_secondBias.bias[i];
    }
    MotionState ms = MakeMotionState(m, m);
    std::lock_guard<std::mutex> lock(m_lock);
    if (m_slot < 1 || m_slot > kMaxControllers) return;  // this pad has no DSU slot either
    m_secondSlot = Dsu::PublishExtra(m_secondSlot, ms);
}
