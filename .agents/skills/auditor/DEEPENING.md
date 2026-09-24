# Deepening

How to implement a structural improvement safely, given its dependencies. Assumes the vocabulary in [LANGUAGE.md](LANGUAGE.md).

## Dependency categories

When planning a structural change, classify the dependencies involved. The category determines how the improved module is tested across its seam.

### 1. In-process

Pure computation, in-memory state, no I/O. Always deepenable — merge the modules and test through the new interface directly. No adapter needed.

### 2. Local-substitutable

Dependencies that have local test stand-ins (PGLite for Postgres, in-memory filesystem). Deepenable if the stand-in exists. The module is tested with the stand-in in the test suite. The seam is internal; no port at the module's external interface.

### 3. Remote but owned (Ports & Adapters)

Your own services across a network boundary. Define a **port** (interface) at the seam. The deep module owns the logic; the transport is injected as an **adapter**. Tests use an in-memory adapter. Production uses an HTTP/gRPC/queue adapter.

### 4. True external (Mock)

Third-party services you don't control. The module takes the external dependency as an injected port; tests provide a mock adapter.

## Seam discipline

- **One adapter means a hypothetical seam. Two adapters means a real one.** Don't introduce a port unless at least two adapters are justified (typically production + test).
- **Internal seams vs external seams.** A deep module can have internal seams (private, used by its own tests) as well as the external seam at its interface. Don't expose internal seams through the interface just because tests use them.

## Testing strategy: replace, don't layer

- Old unit tests on shallow modules become waste once tests at the deepened module's interface exist — delete them.
- Write new tests at the module's interface. The **interface is the test surface**.
- Tests assert on observable outcomes through the interface, not internal state.
- Tests should survive internal refactors — they describe behaviour, not implementation.

## Interface scoping & consolidation rules

### 1. Prune AI misuse traps
When a module or hook requires a context provider or setup (e.g. `useOfflineNotes` requiring `OfflineNotesProvider`), do NOT export the raw unwrapped hook alongside a wrapped context hook.
- Un-export the raw hook so it remains private to the provider/context file.
- Or make the canonical hook (e.g. `useOfflineNotes`) consume the context internally, hiding internal details and preventing mis-imports by AI coders or developers.

### 2. Inline single-caller files
When a small hook, utility, or helper lives in its own file but is imported by only ONE file in the codebase:
- Move the helper logic to the bottom of the consuming file.
- Delete the single-caller file to reduce project file sprawl and keep context localized.

### 3. Apply canonical domain naming
Audit filenames and symbol names for domain clarity:
- Use simple, standard codebase jargon (`Manager`, `Service`, `Context`, `Store`).
- Replace overly custom or wordy names (e.g. rename `useAutoBibleDownloader` to `useBibleDownloadManager`).

### 4. Blind Test Protocol (Preventing Data Leakage)
When evaluating symbol names or exposed interfaces via subagents:
- **Do not pass source code or full transcripts** to the subagent. Provide only the symbol name (to test if purpose/preconditions are obvious) or only the functional requirement (to ask for the canonical name).
- If an isolated subagent cannot deduce that context is required or misinterprets the symbol's role, the name/export MUST be refactored.


