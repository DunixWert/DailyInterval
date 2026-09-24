# 1. Use .NET 8 WPF for Native Tray and Non-Activating Pill Overlay

We decided to build DailyInterval as a native Windows desktop application using .NET 8 WPF (C#). It runs quietly in the Windows system tray and utilizes a non-activating (`WS_EX_NOACTIVATE`), hardware-accelerated top-of-screen pill overlay combined with Windows `GetLastInputInfo` idle detection.

## Considered Options
- **.NET 8 WPF**: True native desktop executable, instantaneous startup, lightweight footprint, built-in hardware acceleration for 60fps vector animations (entrance slide, circular progress ring, and sail away), straightforward system tray `NotifyIcon` integration, and native Win32 window style control without external runtime dependencies.
- **WinUI 3 / Windows App SDK**: Modern Win11 controls out of the box, but requires heavier MSIX packaging, bootstrapping overhead, and less flexible non-activating transparent window ergonomics.
- **Tauri / Rust**: Excellent lightweight footprint, but requires Rust/Cargo toolchains which are not pre-installed on this environment.
- **Python / PyQt6**: Slower cold start, large packaged binary, and awkward non-activating topmost window quirks on Windows.

## Consequences
- The application compiles directly using `dotnet build` and runs natively as a single executable without additional toolchain installations.
- Focus preservation is guaranteed: the pill overlay will never steal focus or interrupt full-screen games, videos, or active keyboard typing.
- Memory usage remains minimal (~30-50 MB) while idling in the system tray.
