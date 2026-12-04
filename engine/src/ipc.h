#pragma once

#include "common.h"

// Control interface for the tray app: \\.\pipe\SSIM, one JSON object per line.
//
// Requests (an optional "id" is echoed back in the reply):
//   {"cmd":"status"}
//   {"cmd":"subscribe"}                      then {"type":"status",...} on every change and every 5 s
//   {"cmd":"setController","serial":"...","outputMode":"dinput|xinput|dualsense","slot":1-8,
//    "rumble":0-1,"name":"...","managed":bool}   any subset; "managed" enables a Switch 1 controller
//   {"cmd":"identify","serial":"..."}
//   {"cmd":"disconnect","serial":"..."}   drop the Bluetooth connection (a Joy-Con pair drops both)
//   {"cmd":"setGlobal","defaultOutputMode":...,"bluetooth":bool,"pairBluetooth":bool,"dsu":bool,
//    "dsuPort":int,"rumbleSafetySeconds":int}
//   {"cmd":"switch1Mode","id":"SW1-...","mode":"simple|full"}   one-shot, unmanaged Switch 1 only
// Replies: {"ok":true,...} or {"ok":false,"error":"..."}.
namespace Ipc {

bool Start();
void Stop();

}  // namespace Ipc
