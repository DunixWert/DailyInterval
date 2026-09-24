import fs from "fs";
import path from "path";
import os from "os";
import { exec } from "child_process";

const reportHtml = `<!doctype html>
<html lang="en">
  <head>
    <meta charset="utf-8" />
    <title>Notes & Bible Architecture Review — ImagiNote</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <script type="module">
      import mermaid from "https://cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.esm.min.mjs";
      mermaid.initialize({ startOnLoad: true, theme: "neutral", securityLevel: "loose" });
    </script>
    <style>
      .seam { stroke-dasharray: 4 4; }
      .leak { stroke: #dc2626; }
      .deep { background: linear-gradient(135deg, #0f172a, #1e293b); }
    </style>
  </head>
  <body class="bg-stone-50 text-slate-900 font-sans antialiased">
    <main class="max-w-5xl mx-auto px-6 py-12 space-y-12">
      <header class="border-b border-stone-200 pb-6">
        <h1 class="text-4xl font-serif font-black tracking-tight text-slate-800">Notes & Bible Architecture Review — ImagiNote</h1>
        <p class="text-stone-500 mt-2">Focus Area: <strong class="text-slate-700">Notes & Bible Hooks and Components</strong></p>
        
        <div class="mt-6 flex flex-wrap items-center gap-6 text-sm text-stone-600 bg-white p-4 rounded-lg border border-stone-200 shadow-sm">
          <span class="font-semibold text-xs uppercase tracking-wider text-stone-400">Legend:</span>
          <div class="flex items-center gap-2">
            <span class="inline-block w-4 h-4 bg-slate-200 border border-slate-400 rounded"></span>
            <span>Module</span>
          </div>
          <div class="flex items-center gap-2">
            <span class="inline-block w-6 h-0 border-t-2 border-dashed border-slate-500"></span>
            <span>Seam</span>
          </div>
          <div class="flex items-center gap-2">
            <span class="inline-block w-4 h-4 bg-slate-900 rounded"></span>
            <span>Deep Module</span>
          </div>
          <div class="flex items-center gap-2">
            <span class="inline-block w-4 h-0 border-t-2 border-red-500"></span>
            <span class="text-red-600 font-medium">Leakage</span>
          </div>
        </div>
      </header>

      <section id="candidates" class="space-y-12">
        <h2 class="text-2xl font-serif font-bold text-slate-800">Architectural Candidates</h2>

        <!-- Candidate A -->
        <article class="bg-white rounded-xl border border-stone-200 p-8 shadow-sm space-y-6">
          <div class="flex justify-between items-start flex-wrap gap-4">
            <div>
              <h3 class="text-xl font-serif font-bold text-slate-800">A. Extract Editor Autocomplete & Command Detector</h3>
              <p class="font-mono text-xs text-stone-400 mt-1">
                app/features/note/useNoteEditorLogic.ts [MODIFY] &middot; app/features/note/CommandDetector.ts [NEW]
              </p>
            </div>
            <div class="flex gap-2">
              <span class="bg-emerald-100 text-emerald-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">Strong</span>
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">in-process</span>
            </div>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="rounded-lg border border-slate-100 bg-slate-50 p-4">
              <h4 class="text-xs uppercase tracking-wider text-stone-400 mb-2 font-bold text-center">BEFORE: Coupled UI & String Parsing</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  A[TipTap Editor onUpdate] --> B[useNoteEditorLogic Hook]
                  subgraph Hook ["useNoteEditorLogic (13.4KB)"]
                    B --> C[Regex Matches: #, %, Gen 1:1]
                    B --> D[Range Parser: 1-3, 1-end]
                  end
                  style A fill:#fff,stroke:#64748b,stroke-width:1px
                  style B fill:#fff,stroke:#dc2626,stroke-width:2px
                  style C fill:#fff,stroke:#dc2626,stroke-width:1px
                  style D fill:#fff,stroke:#dc2626,stroke-width:1px
              </pre>
            </div>

            <div class="rounded-lg border border-slate-200 bg-slate-900 p-4 text-white">
              <h4 class="text-xs uppercase tracking-wider text-slate-400 mb-2 font-bold text-center">AFTER: Deep Command Detector Module</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  A[TipTap Editor onUpdate] --> B[useNoteEditorLogic Hook]
                  B -.-> Seam{{"Seam"}}
                  Seam --> CD[CommandDetector Module]
                  subgraph CD_Internals ["CommandDetector (Deep)"]
                    CD --> C[Regex Matches]
                    CD --> D[Range Parser]
                  end
                  classDef deep fill:#1e293b,stroke:#3b82f6,stroke-width:2px,color:#fff;
                  class CD deep;
                  style A fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style B fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style C fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style D fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Seam fill:none,stroke:#3b82f6,stroke-width:1px,stroke-dasharray: 5 5,color:#3b82f6
              </pre>
            </div>
          </div>

          <div class="space-y-4">
            <div>
              <h4 class="font-bold text-sm text-slate-700">Problem:</h4>
              <p class="text-sm text-stone-600">The autocomplete detection logic and coordinate calculations are tightly coupled to the TipTap state, making it impossible to test string/trigger parsing in isolation.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Solution:</h4>
              <p class="text-sm text-stone-600">Extract regex triggers and range validation to a pure, in-process module, exposing a clean detection interface.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Wins:</h4>
              <ul class="list-disc pl-5 text-sm text-stone-600 space-y-1">
                <li>locality: string detection logic concentrates in one module</li>
                <li>leverage: multiple hooks can reuse same parser</li>
                <li>interface: caller only feeds a cursor string</li>
              </ul>
            </div>
          </div>
        </article>

        <!-- Candidate B -->
        <article class="bg-white rounded-xl border border-stone-200 p-8 shadow-sm space-y-6">
          <div class="flex justify-between items-start flex-wrap gap-4">
            <div>
              <h3 class="text-xl font-serif font-bold text-slate-800">B. Decouple Background Sync from React Lifecycles</h3>
              <p class="font-mono text-xs text-stone-400 mt-1">
                app/features/note/useOfflineNotes.ts [MODIFY] &middot; app/lib/NoteSyncCoordinator.ts [NEW]
              </p>
            </div>
            <div class="flex gap-2">
              <span class="bg-emerald-100 text-emerald-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">Strong</span>
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">local-substitutable</span>
            </div>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="rounded-lg border border-slate-100 bg-slate-50 p-4">
              <h4 class="text-xs uppercase tracking-wider text-stone-400 mb-2 font-bold text-center">BEFORE: React Effect-Based Sync</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  subgraph Hook ["useOfflineNotes Hook"]
                    E1[useEffect: Convex -> Dexie Sync]
                    E2[useEffect: Shared Notes Sync]
                  end
                  E1 -.leak.-> DB[(Dexie DB)]
                  E2 -.leak.-> Net["Convex Mutations & Queries"]
                  style Hook fill:#fff,stroke:#dc2626,stroke-width:2px
                  style E1 fill:#fff,stroke:#dc2626,stroke-width:1px
                  style E2 fill:#fff,stroke:#dc2626,stroke-width:1px
                  style DB fill:#fff,stroke:#dc2626,stroke-width:1px
                  style Net fill:#fff,stroke:#dc2626,stroke-width:1px
              </pre>
            </div>

            <div class="rounded-lg border border-slate-200 bg-slate-900 p-4 text-white">
              <h4 class="text-xs uppercase tracking-wider text-slate-400 mb-2 font-bold text-center">AFTER: Independent Sync Coordinator</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  A[useOfflineNotes Hook] -.-> Seam{{"Seam"}}
                  Seam --> SC[NoteSyncCoordinator Module]
                  subgraph SC_Internals ["Sync Coordinator"]
                    SC --> DB[(Dexie DB)]
                    SC --> Net[Convex Adapter]
                  end
                  classDef deep fill:#1e293b,stroke:#3b82f6,stroke-width:2px,color:#fff;
                  class SC deep;
                  style A fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style DB fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Net fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Seam fill:none,stroke:#3b82f6,stroke-width:1px,stroke-dasharray: 5 5,color:#3b82f6
              </pre>
            </div>
          </div>

          <div class="space-y-4">
            <div>
              <h4 class="font-bold text-sm text-slate-700">Problem:</h4>
              <p class="text-sm text-stone-600">The sync effects are bound directly to the React rendering cycle in useOfflineNotes.ts (14KB), leading to complex logic and unnecessary replication checks.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Solution:</h4>
              <p class="text-sm text-stone-600">Isolate background sync checks and conflict resolutions inside a coordinator, leaving the hook to query Dexie reactively.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Wins:</h4>
              <ul class="list-disc pl-5 text-sm text-stone-600 space-y-1">
                <li>locality: replication states decouple from components</li>
                <li>leverage: sync coordinator runs without mounts</li>
                <li>locality: network failures isolate from rendering</li>
              </ul>
            </div>
          </div>
        </article>
      </section>

      <section id="top-recommendation" class="bg-slate-900 text-white rounded-xl p-8 space-y-4">
        <div class="inline-block bg-amber-500 text-slate-900 text-xs font-extrabold px-3 py-1 rounded uppercase tracking-wider">
          Top Recommendation
        </div>
        <h3 class="text-2xl font-serif font-bold">A. Extract Editor Autocomplete & Command Detector</h3>
        <p class="text-slate-300 text-sm">
          While background sync decoupling is a solid refactor, the immediate day-to-day complexity and bugs occur within autocomplete parsing inside the editor hook. Extracting the detection mechanisms into a pure <code class="bg-slate-800 text-slate-200 px-1.5 py-0.5 rounded">CommandDetector</code> provides a highly testable and robust seam with immediate leverage.
        </p>
        <div class="pt-2">
          <a href="#candidates" class="text-amber-400 hover:text-amber-300 font-semibold text-sm flex items-center gap-1">
            Jump to Candidate Details &rarr;
          </a>
        </div>
      </section>
    </main>
  </body>
</html>`;

const tempDir = os.tmpdir();
const timestamp = Date.now();
const reportPath = path.join(tempDir, `architecture-review-notes-${timestamp}.html`);

fs.writeFileSync(reportPath, reportHtml, "utf8");
console.log(`Report successfully written to: ${reportPath}`);

const openCommand = process.platform === "win32" ? `start "" "${reportPath}"` :
                    process.platform === "darwin" ? `open "${reportPath}"` :
                    `xdg-open "${reportPath}"`;

exec(openCommand, (err) => {
  if (err) {
    console.error("Failed to open report automatically:", err);
  } else {
    console.log("Report opened automatically in default browser.");
  }
});
