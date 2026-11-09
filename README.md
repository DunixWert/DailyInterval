# DailyInterval 👁️

A sleek, lightweight ecosystem designed to eliminate digital eye strain and physical fatigue through dual-cadence rest intervals:

- **Micro Eye Break (20-20-20 rule)**: Every 20 minutes, take a 20-second break and look 20 feet away.
- **Long Movement Break**: Every hour, step away from the screen for 5 minutes with a compact, satisfying stretch checklist.

---

## 💻 Native Windows App (`src/DailyInterval`)

### Features
- **Floating Obsidian Pill**: Drops down smoothly at the top of your screen with an obsidian glass look, animated countdown ring, and clean modern typography.
- **Non-Activating Window**: Uses Win32 `WS_EX_NOACTIVATE` so the pill overlay **never steals keyboard focus** or interrupts typing, gaming, or coding.
- **Fluid "Sail Away" Transition**: Smoothly glides off-screen when the break completes or when the small **Skip** button (`✕`) is clicked.
- **Zero-Dependency Harmonic Chime**: Directly synthesizes gentle, harmonic bell chords in memory for start and resolution.
- **Smart Idle Detection**: Checks Windows user activity (`GetLastInputInfo`). Pauses countdowns if you step away for 5+ minutes so breaks aren't triggered right when you sit down.
- **System Tray Integration**: Live tooltip countdown, quick action triggers, flexible pause options, and settings.
- **Blinky the Break Owl**: An animated mascot with 22 expressive moods (happy, love, starstruck, deal-with-it sunglasses, party hat, shocked, nervous, pleading, crying, judging, angry, sleepy with a snot bubble, dizzy, bloodshot late-night eyes, overworked turbo mode, caffeinated jitter, gamer RGB visor, detective fedora & monocle, zen aura & halo, gigachad smug, and melting brain). Blinky senses the real world: bloodshot eyes late at night, turbo work mode when system workload/RAM is high, panic while holding skip, and smug cheers when checklists are completed. Explore every mood in the Settings Mood Studio.

### Run Desktop App
```bash
dotnet run --project src/DailyInterval
```

### Build Desktop Standalone Release (Single-File EXE)
```bash
dotnet publish src/DailyInterval -c Release -o publish
```
Or execute the automated build script:
```powershell
powershell -ExecutionPolicy Bypass -File scripts/build-standalone.ps1
```
The output `publish/DailyInterval.exe` is completely self-contained with the .NET runtime bundled, requiring no external runtime dependencies on any Windows x64 machine.

### Desktop Tests
```bash
dotnet test
```

---

## 📱 Mobile Companion App (`mobile/`)

Built with **React Native** and **Expo** for iOS, Android, and Web.

### Features
- **Dynamic Top Capsule**: Mobile pill displaying active countdowns and break status.
- **Interactive Stretch Checklist**: Clean stretch and quick-note prompts with **tactile haptic feedback** (`expo-haptics`) and satisfying strike-through animations on check.
- **Dual Break Cadence**: Tracks both 20-min eye breaks and 1-hour mobility breaks on your phone.
- **Daily Rest Stats & Streaks**: Keeps track of daily completed breaks and accumulated rest time.
- **Quick Action Triggers**: Instant buttons to trigger an eye break or stretch break.

### Run Mobile App
```bash
cd mobile
npx expo start
```
Scan the QR code with **Expo Go** on your physical phone (iOS / Android), or press:
- `a` to run on Android emulator
- `i` to run on iOS simulator (macOS)
- `w` to run directly in your web browser

---

## 🏛️ Architecture & Domain Language

- [CONTEXT-MAP.md](./CONTEXT-MAP.md) — System-wide context map connecting Desktop and Mobile.
- [CONTEXT.md](./CONTEXT.md) — Desktop ubiquitous language dictionary.
- [mobile/CONTEXT.md](./mobile/CONTEXT.md) — Mobile ubiquitous language dictionary.
- [docs/adr/0001-dotnet8-wpf-architecture.md](./docs/adr/0001-dotnet8-wpf-architecture.md) — Technical rationale for .NET 8 WPF desktop architecture.
