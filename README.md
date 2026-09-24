# DailyInterval 👁️

A sleek, lightweight, native Windows tray application designed to eliminate digital eye strain and physical fatigue through dual-cadence rest intervals:

- **Micro Eye Break (20-20-20 rule)**: Every 20 minutes, take a 20-second break and look 20 feet away.
- **Long Movement Break**: Every hour, step away from the computer for 5 minutes with a compact, satisfying stretch checklist.

---

## ✨ Features

- **Dual-Tier Rest Intervals**:
  - **20s Eye Break**: Ultra-minimal 270x54px obsidian capsule (`Rest eyes • 20ft away`).
  - **5m Stretch Break**: Refined card with a live countdown and 2–4 customizable stretch items/notes.
- **Satisfying Checkmark Audio Feedback**: Checking off a stretch item triggers a crisp, high-frequency tactile pop with smooth strikethrough animation.
- **Soothing Organic Chimes**: Pure harmonic sine bell tones synthesized programmatically in memory with smooth attack envelopes. Zero external audio file dependencies.
- **Non-Activating Window**: Uses Win32 `WS_EX_NOACTIVATE` so the pill overlay **never steals keyboard focus** or interrupts typing, gaming, or coding.
- **Fluid "Sail Away" Transition**: Smoothly glides off-screen when the break completes or when the small **Skip** button (`✕`) is clicked.
- **Smart Idle Detection**: Checks Windows user activity (`GetLastInputInfo`). Pauses countdowns if you step away for 5+ minutes so breaks aren't triggered right when you sit down.
- **System Tray Integration**:
  - Live tooltip showing time remaining until your next eye or stretch break.
  - Quick actions: *"👁 Take Eye Break (20s)"* and *"🧘 Take Stretch Break (5m)"*.
  - Flexible pause durations (30 min, 1 hr, 2 hrs, until restart).
  - Clean Settings dialog and optional auto-start on Windows boot.

---

## 🚀 Running the App

### Requirements
- Windows 10 / 11
- .NET 8.0 Runtime or SDK

### Run from Source
```bash
dotnet run --project src/DailyInterval
```

### Build Release Executable
```bash
dotnet publish src/DailyInterval -c Release -r win-x64 --self-contained false -o publish
```

---

## 🧪 Testing

Automated test suite covering state transitions and dual break tiers:
```bash
dotnet test
```

---

## 🏛️ Architecture & Domain Language

- [CONTEXT.md](./CONTEXT.md) — Ubiquitous language dictionary (Interval, Micro Break, Long Break, Break Checklist, Sail Away, Skip, Idle Detection).
- [docs/adr/0001-dotnet8-wpf-architecture.md](./docs/adr/0001-dotnet8-wpf-architecture.md) — Technical rationale for .NET 8 WPF architecture.
