# DailyInterval: Mascot Creative Direction & System Context Specification
**Starring Blinky the Break Owl**  
*Document Version: 2.0 • Mascot Creative Director Design Blueprint*

---

## 1. Executive Summary & Creative Identity

### 1.1 Character Overview: Blinky the Break Owl
**Blinky** is not a static corporate notification icon. Blinky is the user's tiny, chubby, desk-dwelling feathered companion. He lives in the bottom corner of their monitors, sharing their triumphs, wincing at their bad posture, weeping when they work 14 hours straight, and hyping them up like a championship coach when they drink water and take a stretch.

### 1.2 Core Design Pillars
1. **Relatable & Meme-Literate**: Blinky embodies modern computer worker culture—late-night coding fatigue, high RAM panics, coffee dependency, and the euphoria of a fresh stretch.
2. **Context-Aware Living Entity**: Blinky doesn't just react when clicked; he *knows* what time it is, *senses* when your computer is boiling, and *remembers* how many times you shamelessly hit snooze.
3. **Clean Vector Scalability**: Blinky is rendered purely in WPF XAML vector geometry within a normalized **100x100 canvas**, ensuring razor-sharp fidelity on 1080p, 1440p, 4K, and 8K high-DPI displays with zero bitmap blur.
4. **Snappy Micro-Animations**: Expressions feel alive with spring physics, squashes and stretches (`ScaleTransform`), eye glances (`TranslateTransform`), ear drooping (`RotateTransform`), and floating particle layers.

---

## 2. Review of Existing Mascot Moods & Visual Polish Upgrades

Currently, `MascotMood` supports 14 enum values:
`Neutral`, `Happy`, `Love`, `Starstruck`, `Cool`, `Party`, `Shocked`, `Nervous`, `Pleading`, `Crying`, `Judging`, `Angry`, `Sleepy`, `Dizzy`.

### Existing Mood Assessment & Polish Roadmap:

| Existing Mood | Current State | Creative Upgrade / Visual Polish |
|---|---|---|
| **Neutral** | Gentle idle breathing bob + random blinks + mouse cursor gaze tracking. | **Upgrade**: Subtle occasional ear-tip twitch and gentle feather fluff every 15–20s. |
| **Happy** | `^ ^` eyes, open beak, rosy blush. | **Upgrade**: Add slight wing flutter and gentle upward hop with squash-on-landing. |
| **Love** | Floating pink hearts, pulsing heart eyes, intense blush. | **Upgrade**: Soft warm radial halo glow `#FDA4AF` behind Blinky's body; hearts float with gentle sine-wave drift. |
| **Starstruck** | Golden 5-point star pupils, open shouting beak. | **Upgrade**: Add 4-point twinkling diamond sparkles orbiting his head; slight body vibrate. |
| **Cool** | 8-bit deal-with-it pixel sunglasses dropping with bounce. | **Upgrade**: Add a golden gleam flare on the left lens upon landing (`✨`) + cool head nod. |
| **Party** | Pink/purple striped party hat with pom-pom, double hop. | **Upgrade**: Confetti burst (micro colorful circles/squares erupting upward and floating down). |
| **Shocked** | Pinprick tiny pupils, wide beak, dropped ears, yellow "!" emote. | **Upgrade**: Full-body sudden vertical jump + freeze, ears pinned flat backward (`-20°`). |
| **Nervous** | Squeezed pupils, sliding sweat drop, anxious twitch. | **Upgrade**: Animated dripping sweat drop that fades and resets, rapid pupil jitter. |
| **Pleading** | Enormous glassy puppy eyes with shine highlights, drooped ears. | **Upgrade**: Shimmering watery reflections, soft swaying ears, tiny trembling beak. |
| **Crying** | `> <` eyes, dual waterfall tear streams, body slump. | **Upgrade**: Splashing tear puddles at his feet (`Ellipse` ripple scale animations), quivering chin. |
| **Judging** | Unimpressed half-lids, side-eye pupil glance, raised brow. | **Upgrade**: Tapping foot animation (`Ellipse` toe tap) and subtle head tilt. |
| **Angry** | Furrowed brows, pulsing red comic vein/anger mark. | **Upgrade**: Steam puffs puffing from ears, reddish body hue tint, sharp quick tremors. |
| **Sleepy** | Closed eyes, floating staggered `Z z z`, swaying snot bubble. | **Upgrade**: Deep rhythmic breathing scale (belly swells and deflates), snot bubble pops randomly. |
| **Dizzy** | `X X` knocked-out eyes, spinning orbital yellow stars. | **Upgrade**: Tilted spiraling body sway, tongue sticking out slightly (`#FB7185`). |

---

## 3. The 10 Brand New Contextual & Meme-Ready Moods

These 10 new moods turn Blinky into an iconic desktop character with distinct visual silhouettes, vector props, and hilarious reactive dialogue.

```
+--------------------------------------------------------------------------------------------------+
|                                    BLINKY'S NEW MOOD ROSTER                                      |
+--------------------------------------------------------------------------------------------------+
| 1. Bloodshot (Night Owl / Zombie)     6. Hacker (Cyberpunk Matrix / Visor)                       |
| 2. Turbo (High System Load / Salary)   7. Detective (Fedora & Monocle / Skeptical)                |
| 3. Caffeinated (Espresso Twitch)       8. Zen (Lotus Ascended / Master)                          |
| 4. Gigachad (Sigma Smug Jawline)       9. Meltdown (Flaming Chaos / 404)                         |
| 5. GamerFocus (RGB Headset Locked-In) 10. Hydrated (Hydro Homie Cup & Straw)                     |
+--------------------------------------------------------------------------------------------------+
```

### Mood 1: `Bloodshot` (The Night Owl / Zombie Grind)
* **Concept**: It’s 02:30 AM. You swore you’d close the laptop at 23:00. Blinky is paying the price with you.
* **Visual Expression**:
  * **Eyes**: Drooping heavy eyelids (`HalfLids` positioned low). Sclera has tiny red vascular branches (`Path` lines with `#EF4444`). Left pupil has an involuntary micro-twitch.
  * **Under-Eye Bags**: Dark purple/blue semicircles (`#312E81` with opacity 0.55) under both eyes.
  * **Pose**: Slumped forward by 4px, ear tufts completely limp (`droop = 22°`).
  * **Props**: Tiny flickering blue screen glow reflected on his belly.
* **Movement / FX**: Extremely slow, sluggish blink rate (every 7 seconds instead of 3). Occurs when time is between 22:00 and 05:00.
* **Voice Lines / Captions**:
  * *"Go to sleep bro, I'm begging you."*
  * *"It's 2 AM... the bugs will still be there tomorrow."*
  * *"My eye sockets are on fire."*
  * *"Blue light is not a substitute for REM sleep."*

---

### Mood 2: `Turbo` (Overworked / Sweating Salaryman)
* **Concept**: The machine is wheezing under 38 browser tabs, 3 Docker containers, and a compile job. Blinky enters emergency overclocking mode.
* **Visual Expression**:
  * **Headband (Hachimaki)**: White bandana tied around his forehead with red sun emblem or Japanese battle tie, trailing ribbons fluttering behind his ears (`#DC2626` / `#FFFFFF`).
  * **Face**: Determined grit; brows angled fiercely down (`20°`); teeth clenched / beak shut tight.
  * **Sweat / Exhaustion**: Multiple sweat drops flying off his brow simultaneously; steam plumes puffing vertically from ear tips.
* **Movement / FX**: Mascot body shakes at 120ms intervals (`Shake`); background speed lines (`Canvas` radial streaks `#38BDF8` with opacity pulse).
* **Voice Lines / Captions**:
  * *"CPU IS AT 95%! HOLD ON TO YOUR FEATHERS!"*
  * *"I'm fighting for my life in your RAM right now!"*
  * *"CLOSE SOME TABS! I CAN HEAR THE FANS FROM HERE!"*
  * *"OVERCLOCKING ACTIVATED: 110% EFFORT!"*

---

### Mood 3: `Caffeinated` (The Espresso Fiend)
* **Concept**: Break skipped again, or early morning start fueled by pure roasted bean fuel. Blinky is vibrating on a higher astral plane.
* **Visual Expression**:
  * **Eyes**: Huge hyper-dilated pupils, surrounded by electrical spark highlights (`#FDE047`). Rapid twitching between left and right.
  * **Prop**: Holding a miniature steaming ceramic coffee mug (`#E0F2FE` with brown coffee `#78350F`) in his right wing. Curly vector steam paths floating upward.
  * **Posture**: Perks straight up (+3px stretch), ear tufts stick straight up at 90 degrees with electric static zigzags.
* **Movement / FX**: Mascot translates left-to-right rapidly with a 35ms micro-vibration. Steam particles drift upward and fade.
* **Voice Lines / Captions**:
  * *"I CAN HEAR THE WI-FI SIGNALS!"*
  * *"Blink? WHO NEEDS TO BLINK?! SPEED IS LIFE!"*
  * *"Coffee cup #4 is kicking in... HOOO-RAAAAY!"*
  * *"I am moving so fast time is standing still!"*

---

### Mood 4: `Gigachad` (The Sigma Posture God)
* **Concept**: Triggered when the user hits a perfect streak of completed breaks without skipping, or checks every item on the posture checklist.
* **Visual Expression**:
  * **Jawline**: Chiseled, masculine comic jawline line overlay (`Path` beneath the beak in crisp `#0369A1` / `#0C4A6E`) giving Blinky an unmistakable chad chin.
  * **Eyes**: Smug bedroom half-closed gaze, raised single eyebrow (`Judging` brow flipped), calm confident smile beak.
  * **FX**: Golden sunburst rays (`#FBBF24` / `#F59E0B`) slowly rotating behind him; sparkle ping `✨` on the tip of his beak.
* **Movement / FX**: Slow majestic idle breathing bob; perfectly erect spine posture; occasional confident chin tilt.
* **Voice Lines / Captions**:
  * *"Yes, I take my scheduled 20-second eye breaks. How could you tell?"*
  * *"Hydrated. Posture aligned. Unbothered."*
  * *"Spine of titanium. Vision of an eagle."*
  * *"Average break enjoyer grindset."*

---

### Mood 5: `GamerFocus` (Locked-In / Pro Esports Owl)
* **Concept**: User is in deep work or intense gaming session with heavy keyboard/mouse cadence and no breaks taken for 45 minutes.
* **Visual Expression**:
  * **Prop**: RGB Over-ear gaming headset resting over Blinky's ear tufts with earcups glowing with a cycling rainbow gradient (`LinearGradientBrush` with animated offset).
  * **Eyes**: Laser-focused narrowed eyes with glowing blue neon HUD reflection rings.
  * **Brow**: Concentrated, forward-tilted brow line.
  * **Posture**: Leaning forward toward the screen at a 5-degree pitch.
* **Movement / FX**: Headset RGB rim pulses softly; periodic sharp micro-nods as if listening to aggressive phonk/synthwave.
* **Voice Lines / Captions**:
  * *"Locked in. Don't talk to me, I'm clutching."*
  * *"144 FPS owl vision activated."*
  * *"Can't pause, it's an online match! ...Wait, it's an eye break."*
  * *"Zero ping, 100% focus."*

---

### Mood 6: `Hacker` (Cyberpunk Matrix Owl / "I'm In")
* **Concept**: Developer IDE / Terminal active, high compilation or script run activity, late-night code push.
* **Visual Expression**:
  * **Prop**: High-tech cybernetic HUD visor / monocle over right eye with green target reticle (`#22C55E` / `#4ADE80`).
  * **Eyes**: Eyes reflecting streaming green binary/hex code matrix characters (`0 1 0 1`).
  * **FX**: Green digital matrix stream rain falling subtly in the background; occasional holographic glitch shift (`TranslateTransform.X` step-jump for 60ms).
* **Movement / FX**: Visor scan line sweeps down every 1.5 seconds.
* **Voice Lines / Captions**:
  * *"I'm in."*
  * *"sudo take-a-break --force"*
  * *"There is no spoon. Only ergonomic lumbar support."*
  * *"404 Error: Rest not found. Patching now..."*

---

### Mood 7: `Detective` (The Skeptical Gumshoe)
* **Concept**: The user clicks "Snooze" for the 3rd time in a row, or slowly drags the skip bar. Blinky investigates the scene of the crime.
* **Visual Expression**:
  * **Prop**: Classic fedora hat tilted forward over one ear (`#78350F` / `#451A03` with yellow hatband), plus a gold-rimmed magnifying glass held in his wing, or a brass monocle over his left eye.
  * **Eyes**: One eye squinted narrow, other eye magnified huge through the lens (`ScaleTransform` 1.6x).
  * **Beak**: Pursed skeptically to the side; a curl of comic mystery smoke floating up.
* **Movement / FX**: Slow investigative head turn side-to-side; magnifying glass sways slightly.
* **Voice Lines / Captions**:
  * *"A likely story... 'Just one more minute', they said."*
  * *"Third snooze in 15 minutes, detective? The evidence is damning."*
  * *"The case of the phantom productivity..."*
  * *"Elementary, my dear user: you need a stretch."*

---

### Mood 8: `Zen` (Ascended Lotus Master)
* **Concept**: User finishes a full stretch break and checks off all checklist items. Total tranquility and spine salvation.
* **Visual Expression**:
  * **Pose**: Floating cross-legged / feet tucked peacefully; wings resting on knees in mudra gesture.
  * **Eyes**: Serenely curved smiling closed arches `◠ ◠` with soft peaceful glow.
  * **Prop**: Levitating above a glowing pastel pink lotus blossom (`#F472B6` / `#FDF2F8`); faint golden halo / aura disc glowing behind his head.
* **Movement / FX**: Gentle harmonic sine-wave floating levitation (bobs smoothly up and down by 6px with long 2200ms ease).
* **Voice Lines / Captions**:
  * *"Inhale peace... Exhale cervical spine compression."*
  * *"My vertebrae are aligned with the universe."*
  * *"You have attained posture enlightenment."*
  * *"Inner peace. Outer ergonomic perfection."*

---

### Mood 9: `Meltdown` (Flaming 404 Chaos)
* **Concept**: User has held the Skip button to 90%+, or has dismissed 4 consecutive breaks without standing up. Blinky has an existential breakdown.
* **Visual Expression**:
  * **Head**: Comic flames erupting from the crown of his head / ear tufts (`#EF4444` and `#F59E0B` flicking polygon paths).
  * **Eyes**: Wild spiraling hypnotic swirl lines or red exclamation points flashing.
  * **Beak**: Shouting open at maximum stretch (`BeakOpen` scaled 1.4x), comic jagged teeth outline.
  * **Hands/Wings**: Wings clutching his cheeks / head in classic Edvard Munch *The Scream* style.
* **Movement / FX**: Rapid violent shudder jitter (Keyframe displacement ±3px at 40ms interval); smoke puffs popping.
* **Voice Lines / Captions**:
  * *"YOUR RETINAS ARE FRYING AND YOU WANT TO SKIP?!"*
  * *"SYSTEM CRITICAL FAILURE! SPINE NOT FOUND!"*
  * *"WHAT ARE YOU DOING?! STOP THE HOLD!"*
  * *"I CANNOT WATCH THIS TRAGEDY UNFOLD!"*

---

### Mood 10: `Hydrated` (The Hydro Homie)
* **Concept**: Triggered when the user checks "Drink water" or "Grab hydration" on the stretch break checklist.
* **Visual Expression**:
  * **Prop**: Translucent iced cup with a striped bendy straw in his wing (`#38BDF8` with floating white ice cubes).
  * **Eyes**: Ecstatic closed happy curves with starry sparkle lashes.
  * **FX**: Refreshing blue bubbles and water droplets floating upward; cute little water droplet crown atop his head.
  * **Cheeks**: Lush aqua-tinted fresh blush (`#38BDF8` with opacity 0.5).
* **Movement / FX**: Satisfied drinking sipping bob; cute gulp motion on the throat.
* **Voice Lines / Captions**:
  * *"Crisp. Clean. Hydrated. 10/10 water intake!"*
  * *"Stay hydrated homie! Your brain cells thank you."*
  * *"*sip sip sip* Ahhh, peak refreshment!"*
  * *"8 glasses a day keeps Blinky happy!"*

---

## 4. Context-Aware Trigger Architecture

To make Blinky feel genuinely alive, moods are driven by an intelligent **System Context Engine** running alongside `IntervalManager`.

```mermaid
flowchart TD
    Clock[System Clock / Time of Day] --> ContextAggregator[SystemContextService]
    Hardware[CPU & Memory Load Monitor] --> ContextAggregator
    AppMonitor[Active Window / Process Tracker] --> ContextAggregator
    IntervalEvents[IntervalManager & Break Lifecycle] --> ContextAggregator
    UserInput[Pill Overlay & User Actions: Snooze, Skip, Check] --> ContextAggregator

    ContextAggregator --> PriorityResolver{State Priority Resolver}
    PriorityResolver -->|Level 1: Explicit Interaction| OverlayMood[Action Mood: Meltdown, Hydrated, Relieved]
    PriorityResolver -->|Level 2: Break Milestones| MilestoneMood[Milestone Mood: Gigachad, Zen, Cool]
    PriorityResolver -->|Level 3: Hardware State| SystemMood[Hardware Mood: Turbo, GamerFocus, Hacker]
    PriorityResolver -->|Level 4: Temporal / Circadian| TimeMood[Circadian Mood: Bloodshot, Caffeinated]
    PriorityResolver -->|Level 5: Default Idle| IdleMood[Default: Neutral with Contextual Idle Flavors]

    OverlayMood --> MascotRenderer[MascotControl Presentation Layer]
    MilestoneMood --> MascotRenderer
    SystemMood --> MascotRenderer
    TimeMood --> MascotRenderer
    IdleMood --> MascotRenderer
```

### 4.1 System Context Sensor Signals

| Context Sensor | Trigger Conditions | Associated Mood | Dialogue Theme |
|---|---|---|---|
| **Circadian Night Sensor** | Time of Day $\ge$ 22:00 OR $<$ 05:00 | `Bloodshot` / `Exhausted` | Late-night fatigue, begging user to sleep, dry eyes. |
| **Morning Dawn Sensor** | Time of Day between 06:00 and 08:30 | `Caffeinated` | Morning coffee surge, high energy, ready to conquer day. |
| **Heavy Hardware Load Sensor** | CPU $\ge$ 80% OR Memory $\ge$ 85% for $> 30\text{s}$ | `Turbo` | Fans blasting, tab hoarding, overclocked panic. |
| **Development Activity Sensor** | Active process is `devenv`, `code`, `idea`, or terminal | `Hacker` | Matrix coding jokes, compiling banter, sudo commands. |
| **Full-Screen / Gaming Sensor** | Fullscreen 3D app / Game process active | `GamerFocus` | Esports focus, clutch plays, "can't pause online game". |
| **Skip Button Hold Escalation** | Hold Fraction: $0.1 \to 0.49$<br>Hold Fraction: $0.5 \to 0.74$<br>Hold Fraction: $0.75 \to 0.99$<br>Hold Complete: $1.0$ | `Nervous`<br>`Pleading`<br>`Meltdown`<br>`Crying` | Escalating panic ending in utter heartbreak if skipped. |
| **Snooze Abuse Detector** | Snoozed $\ge 2$ times consecutively | `Detective` | Skeptical cross-examination, catching user in the act. |
| **Checklist Completion (All Done)**| Checklist 100% completed | `Zen` | Ascension, inner peace, cosmic spine harmony. |
| **Water Checklist Item Checked**| Item matching `*water*` or `*drink*` checked | `Hydrated` | Hydro homie celebrations, refreshing sips. |
| **Break Streak Milestone** | 3+ consecutive breaks completed on time | `Gigachad` | Sigma posture chad, pride in user's discipline. |

### 4.2 Priority Hierarchy (Conflict Resolution)
When multiple context signals fire simultaneously (e.g. 2:00 AM *and* high CPU load *and* user holding Skip):
1. **Priority 1 (Interactive Immediate)**: Direct user actions in the Pill Overlay (Holding Skip, Releasing Skip, Clicking Mascot, Ticking Checklist item). *Overrides all other moods.*
2. **Priority 2 (Break Outcome)**: Break completion or abandonment (`Gigachad`, `Zen`, `Crying`, `Relieved`). Lasts 2–3 seconds before returning to context idle.
3. **Priority 3 (Hardware Distress)**: `Turbo` (high CPU/RAM load) during working state.
4. **Priority 4 (Circadian State)**: `Bloodshot` (late night) or `Caffeinated` (early morning) when working normally.
5. **Priority 5 (Default Idle)**: `Neutral` with context-aware micro-idle variations (e.g., occasional yawn if late night).

---

## 5. Visual Effects & XAML Asset Architecture (Handoff for VFX Artist)

All art is constructed using vector elements in the `100x100` canvas grid. Below are the precise coordinate targets and rendering approaches for the new props.

### 5.1 Vector Geometry Specs for New Props

#### 1. Hachimaki Headband (`Turbo`)
* **Band**: An arched polygon wrap across forehead from $(20, 26)$ to $(80, 26)$ with 6px thickness, filled with `#FFFFFF` and stroked with `#E2E8F0`.
* **Emblem**: Red circle at $(50, 26)$, radius 3.5px (`#EF4444`).
* **Knot Tails**: Two flowing ribbon paths extending from right ear $(78, 28)$ fluttering behind Blinky to $(94, 38)$ and $(92, 45)$ with animated `RotateTransform` or `SkewTransform`.

#### 2. Coffee Mug (`Caffeinated`)
* **Mug Body**: Rounded rectangle at Canvas Left 74, Top 58, Width 14, Height 14, CornerRadius 2. Fill `#E0F2FE`, Stroke `#0284C7`.
* **Handle**: Curved stroke `Path` from $(88, 62)$ looping out to $(93, 65)$ back to $(88, 69)$.
* **Steam**: Two wavy vertical paths from $(77, 54)$ and $(83, 54)$ curling upward to Y=42 with looping `TranslateTransform.Y` and `Opacity` fade (0.8 $\to$ 0.0).

#### 3. Chiseled Chad Jawline (`Gigachad`)
* **Jawline Path**: Sharp masculine outline beneath beak:
  `M 36,66 L 44,78 L 50,81 L 56,78 L 64,66` with `Stroke="#0369A1" StrokeThickness="2.4" StrokeLineJoin="Miter"`.
* **Cheekbone Contours**: Subtle angular shading curves at $(28, 54)$ and $(72, 54)$.
* **Sunburst Rays**: Canvas positioned behind Blinky (`ZIndex = -1`) centered at $(50, 50)$ with 8 radiating golden triangular beams rotating at 10s per revolution.

#### 4. RGB Gaming Headset (`GamerFocus`)
* **Headband Arc**: Thick arched band looping over the head from $(18, 38)$ through $(50, 6)$ to $(82, 38)$ (`Stroke="#1E293B" StrokeThickness="4"`).
* **Earcups**: Pill capsules at Left $(14, 34)$ and Right $(80, 34)$, Width 8, Height 16, CornerRadius 4.
* **RGB Accent Trim**: Stroke using a `LinearGradientBrush` animated by a storyboard color shifter (Cyan $\to$ Magenta $\to$ Yellow $\to$ Lime $\to$ Cyan).

#### 5. Cybernetic HUD Visor (`Hacker`)
* **Visor Frame**: Angled polygon lens covering the right eye disc:
  `M 48,32 H 78 L 76,56 H 50 Z` with Fill `#15803D` at Opacity 0.4 and Stroke `#22C55E` (Thickness 1.2).
* **Reticle**: Circle centered at $(64, 44)$ radius 6 with crosshair tick marks at 12, 3, 6, and 9 o'clock.
* **Binary Rain Layer**: Semi-transparent green monospace column characters drifting down in background.

#### 6. Fedora Hat & Monocle (`Detective`)
* **Fedora Brim**: Ellipse tilted across the brow from Left 16, Top 18, Width 68, Height 12. Fill `#451A03`.
* **Hat Crown**: Pinched felt crown `M 30,22 C 32,8 68,8 70,22 Z` with black ribbon band `#1C1917`.
* **Monocle**: Golden ring at Left 22, Top 30, Width 26, Height 26 with transparent glassy cyan fill and a thin hanging gold chain dangling to $(30, 70)$.

#### 7. Floating Lotus & Halo (`Zen`)
* **Lotus Petals**: Canvas placed at Blinky's base $(Y=86)$ with 5 overlapping pointed petals in `#F472B6` and `#FBCFE8`.
* **Halo**: Large soft golden ring at Canvas Left 15, Top -5, Width 70, Height 70, Stroke `#FBBF24` with Opacity 0.5 and subtle BlurEffect.

#### 8. Flaming Head (`Meltdown`)
* **Flames**: Jagged animated fire polygon perched on head:
  `M 28,18 Q 36,-6 44,14 Q 52,-12 60,12 Q 68,-4 72,18 Z` with fiery gradient (Orange $\to$ Yellow $\to$ Red) and scale flutter loop.

#### 9. Hydro Cup (`Hydrated`)
* **Cup**: Translucent cup at Left 72, Top 55, Width 16, Height 22, Fill `#BAE6FD` (Opacity 0.6).
* **Straw**: Striped straw sticking out from $(80, 52)$ angled up to $(86, 36)$ with red/white diagonal dashes.
* **Floating Droplets**: 3 miniature blue water droplet paths bubbling upward.

---

## 6. Implementation Architecture (Handoff for System Context Engineer)

### 6.1 `MascotMood` Enum Definition Update
```csharp
namespace DailyInterval;

/// <summary>Every face and contextual personality Blinky can pull.</summary>
public enum MascotMood
{
    // Classic Expressive Moods
    Neutral,
    Happy,
    Love,
    Starstruck,
    Cool,
    Party,
    Shocked,
    Nervous,
    Pleading,
    Crying,
    Judging,
    Angry,
    Sleepy,
    Dizzy,

    // Context-Aware & Meme-Ready Moods (v2.0)
    Bloodshot,    // Late-night grind (past 22:00 or 02:00)
    Turbo,        // Heavy PC load / CPU / RAM spike / Salaryman headband
    Caffeinated,  // Coffee fiend / vibrating on caffeine
    Gigachad,     // Posture streak / Sigma male jawline
    GamerFocus,   // RGB headset / locked-in focus
    Hacker,       // Cyberpunk HUD visor / terminal matrix
    Detective,    // Fedora & monocle / investigating snoozes
    Zen,          // Lotus flower / ascended tranquility
    Meltdown,     // Flaming panic / skip hold emergency
    Hydrated      // Hydro homie / iced water cup & straw
}
```

### 6.2 `SystemContextService.cs` Specification
A lightweight, non-blocking background service that samples system telemetry every 5 seconds on a low-priority thread:

```csharp
public class SystemContextService
{
    public record SystemContextSnapshot(
        DateTime Timestamp,
        bool IsLateNight,         // Hour >= 22 || Hour < 5
        bool IsEarlyMorning,      // Hour >= 6 && Hour <= 8
        double CpuUsagePercent,   // via Process/PerformanceCounter or GetSystemTimes
        double MemoryUsagePercent,// via GlobalMemoryStatusEx
        int ConsecutiveSnoozes,
        int CompletedStreakCount,
        bool IsActiveDevOrGaming
    );

    public event Action<MascotMood, string>? ContextMoodSuggested;
    
    // Evaluates the best contextual idle mood for Blinky
    public MascotMood ResolveContextualWorkingMood();
}
```

### 6.3 Settings Window Mood Board Expansion
Update the Settings hero card to showcase all 24 moods in organized thematic clusters:
1. **Classic Expressions**: Happy, Love, Starstruck, Cool, Party, Sleepy, Dizzy.
2. **Guilt & Reactions**: Nervous, Pleading, Crying, Judging, Angry, Meltdown, Shocked.
3. **Power & Context**: Bloodshot, Turbo, Caffeinated, Gigachad, GamerFocus, Hacker, Detective, Zen, Hydrated.

---

## 7. Quality Assurance & Regression Checklist
- **STA Thread Unit Tests**: Ensure `MascotControl_HoldMood_AppliesEveryMood` passes across all 24 enum members.
- **Resource Cleanup**: All new storyboards, particle timers, and visual loops must properly detach in `ResetFace()` to prevent memory leaks.
- **DPI Scaling**: Vector coordinates use normalized units inside `<Viewbox Stretch="Uniform">` so graphics render crisp at 100%, 125%, 150%, and 200% Windows scaling.
- **Performance Budget**: Telemetry polling in `SystemContextService` must consume $< 0.1\%$ CPU and 0 MB GC allocations per minute.

---

*Specification authored by Mascot Creative Director for DailyInterval.*  
*Ready for implementation by VFX Artist and System Context Engineer.*
