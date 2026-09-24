# Re-audit a section

Read the stored baseline from the tracker and inspect:

```text
git diff <stored-hash>..HEAD -- <section paths>
```

Update the module map for added, moved, or deleted source files. Fully inspect new modules, inspect changed interfaces and callers, and skip unchanged modules unless a changed dependency invalidates the earlier conclusion.

Revisit earlier findings against current evidence. Append a dated re-audit section to the existing report instead of overwriting its history.

**Complete when:** every relevant change since the baseline is classified, the map matches the current tree, and the report distinguishes resolved, worsened, unchanged, and new findings.

After accepted changes are committed, update the tracker with the new commit and date.
