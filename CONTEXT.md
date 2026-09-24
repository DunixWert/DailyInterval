# DailyInterval

DailyInterval is a lightweight, minimal native Windows background application that reduces digital eye strain by prompting the user to take a 20-second rest break every 20 minutes (the 20-20-20 rule) via a sleek floating top-of-screen pill overlay.

## Language

**Interval**:
The recurring countdown period of active work (defaulting to 20 minutes) between eye breaks.
_Avoid_: Work session, timer span, cycle

**Break**:
The brief countdown rest period (defaulting to 20 seconds) prompting the user to relax their eyes and gaze 20 feet into the distance.
_Avoid_: Pause, rest period, timeout

**Pill Overlay**:
The minimal, floating, rounded top-of-screen banner that slides down smoothly to display the break countdown, animated circular progress ring, and a discreet skip button.
_Avoid_: Toast, popup, alert, dialog

**Sail Away**:
The fluid exit transition where the pill overlay animates smoothly back up off the screen upon break completion or skip.
_Avoid_: Close, hide, dismiss animation

**Chime**:
The gentle, satisfying sound cue played when a break initiates and finishes.
_Avoid_: Ringtone, alert sound, beep, notification audio

**Skip**:
A compact, discreet action on the pill overlay to prematurely conclude the current break and resume the active work interval.
_Avoid_: Dismiss, cancel, snooze, postpone

**Idle Detection**:
Monitoring mouse and keyboard inactivity so intervals do not tick down when the user is already away from the desk.
_Avoid_: Sleep mode, afk check
