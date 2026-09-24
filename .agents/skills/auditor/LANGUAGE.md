# Language

Shared vocabulary for every finding and recommendation the auditor makes. Use these terms exactly — don't substitute "component," "service," "API," or "boundary."

## Terms

**Module**
Anything with an interface and an implementation. Scale-agnostic — applies equally to a function, class, package, or tier-spanning slice.
_Avoid_: unit, component, service.

**Interface**
Everything a caller must know to use the module correctly. Includes the type signature, but also invariants, ordering constraints, error modes, required configuration, and performance characteristics.
_Avoid_: API, signature (too narrow — those refer only to the type-level surface).

**Implementation**
What's inside a module — its body of code. Distinct from **Adapter**: reach for "adapter" when the seam is the topic; "implementation" otherwise.

**Depth**
Leverage at the interface — the amount of behaviour a caller (or test) can exercise per unit of interface they have to learn. A module is **deep** when a large amount of behaviour sits behind a small interface. A module is **shallow** when the interface is nearly as complex as the implementation.

**Seam** _(from Michael Feathers)_
A place where you can alter behaviour without editing in that place. The *location* at which a module's interface lives.
_Avoid_: boundary (overloaded with DDD's bounded context).

**Adapter**
A concrete thing that satisfies an interface at a seam. Describes *role* (what slot it fills), not substance (what's inside).

**Leverage**
What callers get from depth. More capability per unit of interface they have to learn.

**Locality**
What maintainers get from depth. Change, bugs, knowledge, and verification concentrate at one place rather than spreading across callers.

**AI Misuse Trap**
An exported function, hook, or raw implementation detail that is unsafe or incomplete on its own (e.g. requires a context provider or specific initialization) coexisting with a safe wrapper. AI tools and humans will mistakenly import the raw version.

**Single-Caller Sprawl**
Placing a small helper, utility, or hook into a dedicated file when it is consumed in exactly one place, creating unnecessary file noise.

**Canonical Naming**
Naming files and symbols using simple, predictable domain terminology (`Manager`, `Service`, `Context`, `Store`) instead of overly specific or idiosyncratic names (e.g. `useBibleDownloadManager` instead of `useAutoBibleDownloader`).

**Blind Naming Evaluation (Clean-Room Test)**
Testing a symbol name or functional requirement by passing strictly minimal information to an isolated subagent without source code, parent chat transcripts, or implementation details. Prevents confirmation bias and data leakage when auditing for clear names and misuse traps.

## Principles

- **Depth is a property of the interface, not the implementation.** A deep module can be internally composed of small parts — they just aren't part of the interface.
- **The deletion test.** Imagine deleting the module. If complexity vanishes, the module wasn't hiding anything (pass-through). If complexity reappears across N callers, the module was earning its keep.
- **The interface is the test surface.** Callers and tests cross the same seam. If you want to test *past* the interface, the module is probably the wrong shape.
- **One adapter means a hypothetical seam. Two adapters means a real one.** Don't introduce a seam unless something actually varies across it.
- **If an AI can import it wrong, hide it.** Do not export raw internal hooks or functions if callers must use a wrapped context version. The exported interface must be foolproof.
- **Inlining improves locality.** Small single-caller helpers belong inside or at the bottom of the file that consumes them.
- **Clean-room subagents eliminate confirmation bias.** If an isolated subagent given only a symbol name guesses its behavior incorrectly, the symbol is misleading and requires renaming or un-exporting.

## Relationships

- A **Module** has exactly one **Interface**.
- **Depth** is a property of a **Module**, measured against its **Interface**.
- A **Seam** is where a **Module**'s **Interface** lives.
- An **Adapter** sits at a **Seam** and satisfies the **Interface**.
- **Depth** produces **Leverage** for callers and **Locality** for maintainers.

## Rejected framings

- **Depth as ratio of implementation-lines to interface-lines**: rewards padding the implementation. We use depth-as-leverage instead.
- **"Interface" as the TypeScript `interface` keyword**: too narrow — interface here includes every fact a caller must know.
- **"Boundary"**: overloaded with DDD's bounded context. Say **seam** or **interface**.
