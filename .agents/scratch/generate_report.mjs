import fs from "fs";
import path from "path";
import os from "os";
import { exec } from "child_process";

const reportHtml = `<!doctype html>
<html lang="en">
  <head>
    <meta charset="utf-8" />
    <title>Architecture review — ImagiNote</title>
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
        <h1 class="text-4xl font-serif font-black tracking-tight text-slate-800">Architecture Review — ImagiNote</h1>
        <p class="text-stone-500 mt-2">Active Branch: <code class="bg-stone-100 text-xs px-2 py-1 rounded">feature/arch-check-discussion</code></p>
        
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

        <!-- Candidate 1 -->
        <article class="bg-white rounded-xl border border-stone-200 p-8 shadow-sm space-y-6">
          <div class="flex justify-between items-start flex-wrap gap-4">
            <div>
              <h3 class="text-xl font-serif font-bold text-slate-800">1. Centralize the Character Reference Parser</h3>
              <p class="font-mono text-xs text-stone-400 mt-1">
                app/features/bible/useCharacterParser.tsx [NEW] &middot; app/features/bible/renderInteractiveText.tsx [MODIFY] &middot; app/components/bible/BibleChapterView.tsx [MODIFY]
              </p>
            </div>
            <div class="flex gap-2">
              <span class="bg-emerald-100 text-emerald-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">Strong</span>
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">in-process</span>
            </div>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="rounded-lg border border-slate-100 bg-slate-50 p-4">
              <h4 class="text-xs uppercase tracking-wider text-stone-400 mb-2 font-bold text-center">BEFORE: Scattered / Shallow Parsing</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  subgraph Client ["Client Presentation"]
                    A[BibleChapterView] --> B[renderInteractiveText]
                    B --> C["AMP Bracket Regex"]
                  end
                  style A fill:#fff,stroke:#64748b,stroke-width:1px
                  style B fill:#fff,stroke:#64748b,stroke-width:1px
                  style C fill:#fff,stroke:#64748b,stroke-width:1px
              </pre>
            </div>

            <div class="rounded-lg border border-slate-200 bg-slate-900 p-4 text-white">
              <h4 class="text-xs uppercase tracking-wider text-slate-400 mb-2 font-bold text-center">AFTER: Deep Character Parser Module</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  subgraph Client ["Client Presentation"]
                    A[BibleChapterView] --> B[renderInteractiveText]
                    B -.-> S{{"Seam"}}
                    S --> CP[useCharacterParser]
                    CP --> Cache[Global Promise Cache]
                    CP --> Regex["Character Regex *&amp;Id1,Id2&amp;*"]
                  end
                  classDef deep fill:#1e293b,stroke:#3b82f6,stroke-width:2px,color:#fff;
                  class CP deep;
                  style A fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style B fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Cache fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Regex fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style S fill:none,stroke:#3b82f6,stroke-width:1px,stroke-dasharray: 5 5,color:#3b82f6
              </pre>
            </div>
          </div>

          <div class="space-y-4">
            <div>
              <h4 class="font-bold text-sm text-slate-700">Problem:</h4>
              <p class="text-sm text-stone-600">Verse texts containing embedded character ID codes are currently unparsed, exposing raw markup in views.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Solution:</h4>
              <p class="text-sm text-stone-600">Encapsulate all regex token parsing, global index preloading, and character badge lookups inside a single deep module.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Wins:</h4>
              <ul class="list-disc pl-5 text-sm text-stone-600 space-y-1">
                <li>locality: details parsing stays in one module</li>
                <li>leverage: one interface parses for multiple components</li>
                <li>interface: hides 3,000+ index items internally</li>
              </ul>
            </div>
          </div>
        </article>

        <!-- Candidate 2 -->
        <article class="bg-white rounded-xl border border-stone-200 p-8 shadow-sm space-y-6">
          <div class="flex justify-between items-start flex-wrap gap-4">
            <div>
              <h3 class="text-xl font-serif font-bold text-slate-800">2. In-Memory Character API Caching Service</h3>
              <p class="font-mono text-xs text-stone-400 mt-1">
                app/api/characters/route.ts [MODIFY] &middot; app/features/bible/CharacterCache.ts [NEW]
              </p>
            </div>
            <div class="flex gap-2">
              <span class="bg-amber-100 text-amber-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">Worth exploring</span>
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">local-substitutable</span>
            </div>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="rounded-lg border border-slate-100 bg-slate-50 p-4">
              <h4 class="text-xs uppercase tracking-wider text-stone-400 mb-2 font-bold text-center">BEFORE: Raw I/O in API Route</h4>
              <pre class="mermaid h-[280px]">
                flowchart LR
                  Req[GET Request] --> Route[route.ts Handler]
                  Route -.leak.-> FS[("Disk I/O: fs.readFileSync")]
                  style Req fill:#fff,stroke:#64748b,stroke-width:1px
                  style Route fill:#fff,stroke:#dc2626,stroke-width:2px
                  style FS fill:#fff,stroke:#dc2626,stroke-width:2px
              </pre>
            </div>

            <div class="rounded-lg border border-slate-200 bg-slate-900 p-4 text-white">
              <h4 class="text-xs uppercase tracking-wider text-slate-400 mb-2 font-bold text-center">AFTER: Cache-Backed Memory Layer</h4>
              <pre class="mermaid h-[280px]">
                flowchart LR
                  Req[GET Request] --> Route[route.ts Adapter]
                  Route -.-> Seam{{"Seam"}}
                  Seam --> Cache[CharacterCache Module]
                  Cache --> Mem[In-Memory Map]
                  Cache -.-> FS[("Disk I/O (cold path)")]
                  classDef deep fill:#1e293b,stroke:#3b82f6,stroke-width:2px,color:#fff;
                  class Cache deep;
                  style Req fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Route fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Mem fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style FS fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Seam fill:none,stroke:#3b82f6,stroke-width:1px,stroke-dasharray: 5 5,color:#3b82f6
              </pre>
            </div>
          </div>

          <div class="space-y-4">
            <div>
              <h4 class="font-bold text-sm text-slate-700">Problem:</h4>
              <p class="text-sm text-stone-600">The character API handler performs synchronous disk checks and reads on every route call, causing severe event-loop blocking.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Solution:</h4>
              <p class="text-sm text-stone-600">Extract filesystem reading to an asynchronous, memory-cached query service, turning the route handler into a clean adapter.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Wins:</h4>
              <ul class="list-disc pl-5 text-sm text-stone-600 space-y-1">
                <li>locality: database reading separated from handler</li>
                <li>leverage: memory cached reads serve instant hits</li>
                <li>locality: disk errors handled in cache layer</li>
              </ul>
            </div>
          </div>
        </article>

        <!-- Candidate 3 -->
        <article class="bg-white rounded-xl border border-stone-200 p-8 shadow-sm space-y-6">
          <div class="flex justify-between items-start flex-wrap gap-4">
            <div>
              <h3 class="text-xl font-serif font-bold text-slate-800">3. Unified Scripture & Character Search Index</h3>
              <p class="font-mono text-xs text-stone-400 mt-1">
                app/features/search/useAdvancedBibleSearch.ts [MODIFY] &middot; app/features/search/searchIndexCache.ts [MODIFY]
              </p>
            </div>
            <div class="flex gap-2">
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">Speculative</span>
              <span class="bg-slate-100 text-slate-800 text-xs font-semibold px-2.5 py-0.5 rounded-full">in-process</span>
            </div>
          </div>

          <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="rounded-lg border border-slate-100 bg-slate-50 p-4">
              <h4 class="text-xs uppercase tracking-wider text-stone-400 mb-2 font-bold text-center">BEFORE: Unconnected Search Pipelines</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  A[Search Input] --> B[FlexSearch Worker]
                  A --> C[Manual Character Filtering]
                  style A fill:#fff,stroke:#64748b,stroke-width:1px
                  style B fill:#fff,stroke:#64748b,stroke-width:1px
                  style C fill:#fff,stroke:#64748b,stroke-width:1px
              </pre>
            </div>

            <div class="rounded-lg border border-slate-200 bg-slate-900 p-4 text-white">
              <h4 class="text-xs uppercase tracking-wider text-slate-400 mb-2 font-bold text-center">AFTER: Joint Search Pipeline</h4>
              <pre class="mermaid h-[280px]">
                flowchart TD
                  A[Search Input] --> B[UnifiedSearchManager]
                  B -.-> Seam{{"Seam"}}
                  Seam --> C[FlexSearch Adapter]
                  Seam --> D[CharacterIndex Adapter]
                  classDef deep fill:#1e293b,stroke:#3b82f6,stroke-width:2px,color:#fff;
                  class B deep;
                  style A fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style C fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style D fill:#334155,stroke:#475569,stroke-width:1px,color:#fff
                  style Seam fill:none,stroke:#3b82f6,stroke-width:1px,stroke-dasharray: 5 5,color:#3b82f6
              </pre>
            </div>
          </div>

          <div class="space-y-4">
            <div>
              <h4 class="font-bold text-sm text-slate-700">Problem:</h4>
              <p class="text-sm text-stone-600">The search query pipeline handles scripture search and character search in separate views, causing double parsing overhead and disjointed results.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Solution:</h4>
              <p class="text-sm text-stone-600">Expose a unified search interface that executes joint matching, returning ranked bios alongside scripture hits in a single dataset.</p>
            </div>
            <div>
              <h4 class="font-bold text-sm text-slate-700">Wins:</h4>
              <ul class="list-disc pl-5 text-sm text-stone-600 space-y-1">
                <li>leverage: one search endpoint serves all results</li>
                <li>locality: results merging logic concentrates in search</li>
                <li>interface: caller only feeds a single query string</li>
              </ul>
            </div>
          </div>
        </article>
      </section>

      <section id="top-recommendation" class="bg-slate-900 text-white rounded-xl p-8 space-y-4">
        <div class="inline-block bg-amber-500 text-slate-900 text-xs font-extrabold px-3 py-1 rounded uppercase tracking-wider">
          Top Recommendation
        </div>
        <h3 class="text-2xl font-serif font-bold">1. Centralize the Character Reference Parser</h3>
        <p class="text-slate-300 text-sm">
          Since the character data is already generated and placed inside <code class="bg-slate-800 text-slate-200 px-1 py-0.5 rounded">public/characters/individual</code>, the immediate friction point in the app is displaying and highlighting character names inline within the scripture text. Integrating this logic inside a dedicated, deep <code class="bg-slate-800 text-slate-200 px-1.5 py-0.5 rounded">useCharacterParser</code> hook provides the highest leverage for all presentation panels.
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
const reportPath = path.join(tempDir, `architecture-review-${timestamp}.html`);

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
