# DailyInterval

DailyInterval is a lightweight, minimal native Windows background application that reduces digital eye strain and physical fatigue through dual-cadence rest intervals: 20-second eye breaks every 20 minutes (the 20-20-20 rule) and 5-minute movement/stretch breaks every hour.

## Language

**Interval**:
The recurring countdown period of active work between rest breaks.
_Avoid_: Work session, timer span, cycle

**Micro Break**:
The brief 20-second countdown rest period occurring every 20 minutes, prompting the user to relax eye muscles and look 20 feet away.
_Avoid_: Eye pause, quick break, mini timeout

**Long Break**:
The 5-minute physical rest period occurring every 60 minutes, prompting the user to stand up, stretch, and step away from the computer.
_Avoid_: Big break, hour break, lunch

**Pill Overlay**:
The minimal, floating, rounded top-of-screen banner that slides down smoothly to display countdown progress and actions.
_Avoid_: Toast, popup, alert, dialog

**Break Checklist**:
A compact, unobtrusive list of 2–4 physical stretch prompts or quick notes displayed during a Long Break with satisfying check completion.
_Avoid_: Todo list, task manager, agenda

**Sail Away**:
The fluid exit transition where the pill overlay animates smoothly back up off the screen upon break completion or skip.
_Avoid_: Close, hide, dismiss animation

**Chime**:
The gentle, satisfying sound cue played on break start, completion, and checklist item check.
_Avoid_: Ringtone, alert sound, beep, notification audio

**Skip**:
A compact, discreet action on the pill overlay to prematurely conclude the current break and resume active work.
_Avoid_: Dismiss, cancel, snooze, postpone

**Idle Detection**:
Monitoring mouse and keyboard inactivity so intervals do not tick down when the user is already away from the desk.
_Avoid_: Sleep mode, afk check
