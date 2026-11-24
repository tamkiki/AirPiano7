# Arduino connection checklist

The active Unity input component is `Assets/Scripts/Arduino/ArduinoInput.cs`, attached to `Managers/ArduinoManager` and bound by `BloomApp`. Both scenes retain the same serial session. Do not run another game instance or a serial monitor on the same port.

| Setting | Value |
| --- | --- |
| Board | Mega 2560 / ATmega2560 |
| Port | COM3 on this workstation; select the actual enumerated port elsewhere |
| Communication | 9600 baud, 8N1, no flow control, DTR enabled |
| Auto-connect | Off; click Connect Arduino after upload |
| Sensor | HC-SR04: Trig D4, Echo D3, VCC 5V, GND GND |
| Scoring offset | Default 250 ms; calibrate against actual sensor latency |

1. Connect the Mega with a USB data cable and confirm its port in Device Manager.
2. Disconnect in Unity and close serial monitors.
3. Upload `AirPiano7Notes/AirPiano7Notes.ino` using Arduino IDE, or run `./Mega2560.ps1 -Action Upload`.
4. Optionally inspect INFO, STATE, and NOTE output with `./Mega2560.ps1 -Action Monitor`. Exit with Ctrl+C.
5. Return to Unity, select the port, and click Connect Arduino. Allow about two seconds for the DTR-triggered reset.
6. Start in Free Mode with Guide off. Test all seven zones, holding, leaving, and re-entering. Then test Guide and Level 1. Calibrate distance thresholds and timing offset before evaluating faster speeds.

Zones are 0-10 A, 10-20 S, 20-30 D, 30-40 F, 40-50 G, 50-60 H, and 60-70 J cm. Effective minimum distance is about 2 cm; boundaries have 0.7 cm hysteresis. Invalid echoes and distances at or above 70 cm release the key.

## Connection status

- **Connecting:** a connection was requested; sensor input is not ready yet.
- **Connected / Waiting for sensor:** the port is open; waiting for firmware data.
- **Key N / distance:** the current valid zone. STATE does not retrigger notes.
- **No sensor data:** heartbeat-equipped firmware has provided no valid data for four seconds; the old zone is released.
- **Retrying:** the port is absent, busy, or disconnected. Retry interval is 1.5 seconds; Disconnect cancels retries.

NOTE events older than 0.5 seconds are discarded. Queues are bounded and stale state is released to prevent bursts of old notes after a stall. Serial reading, closing, and retry work run in the background; reconnect waits for the previous worker to release the port.

Song/sound dialogs, port lists, and serial-port text editing suppress sensor-triggered playing. Close the dialog, leave the zone, and re-enter to resume. Software simulations do not establish physical ranging accuracy or end-to-end latency; those require hardware calibration.
