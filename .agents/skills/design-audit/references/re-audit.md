# Re-audit a section

Read the stored baseline from the tracker and inspect:

```text
git diff <stored-hash>..HEAD -- <section paths>
```

Update the screen map for added, moved, or deleted views. Fully inspect new screens and states; inspect changed components and styles plus affected consumers; skip unchanged areas unless shared-token or shared-component changes reach them.

Recheck earlier findings in the rendered product when possible. Append a dated re-audit section to the existing report instead of replacing its history.

**Complete when:** every relevant change is classified and the report distinguishes resolved, worsened, unchanged, and new drift.

After accepted changes are committed, update the tracker with the new commit, date, and verdict.
