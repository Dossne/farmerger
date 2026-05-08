# Merge Game Input Patterns

## Core Gesture Model

Merge games usually put several intents on the same touch surface: tap to select or activate, drag to move, drag onto same item to merge, drag onto other item to swap, and drag into a special zone to feed or cash out. These gestures overlap, so input handling should classify intent from both motion and object role.

Recommended model:

- On pointer down, capture the item, cell, screen position, and object role.
- While held, start drag only after the role-specific drag threshold is crossed.
- If drag never started, treat pointer up as a tap on the pointer-down item.
- If drag started, resolve the drop from the dragged object's current world position.
- Use the same merge-eligibility function for preview hints and final merge resolution.

## Recommended Thresholds

Use DPI-aware pixels with clamps. Values are game-specific, but a good starting point is:

- Tap-oriented generators: `Screen.dpi * 0.08`, clamped to about `28-56 px`.
- Normal merge items: `Screen.dpi * 0.04`, clamped to about `16-32 px`.
- Unknown DPI fallback: use conservative defaults near the lower clamp values.

Do not tune only in the editor. Editor mouse input hides many real touch problems.

## Failure Modes

Common mobile merge failures:

- High-DPI tap becomes drag, so tap activation never runs.
- A global high threshold protects taps but makes merge items feel stuck.
- Pointer-up coordinate lands outside the intended cell even though the dragged object visually overlaps it.
- Merge preview says yes but drop code uses different targeting or eligibility logic.
- Special feed/drop zones compete with board cells because they use a different coordinate source.

When fixing one failure, check that the opposite gesture did not regress.

## Testing Matrix

Minimum test scenarios:

- Short tap on a generator.
- Tap with slight finger movement on a generator.
- Small drag start on a normal item.
- Merge same-level items.
- Move to empty cell.
- Drop onto incompatible item.
- Drop into a special feed/cash-out zone.

Minimum devices:

- Unity Editor for fast iteration.
- One known-good phone.
- One high-DPI Android device, preferably Samsung-class hardware.

## Debug Instrumentation

Useful temporary logs:

- Device model, resolution, and `Screen.dpi`.
- Gesture id and phase: down, drag-start, drag-update, up.
- Pointer-down item id, role, and cell.
- Movement distance and selected threshold at drag start.
- Dragged world position and resolved target cell.
- Target item id and merge result id.
- Final action: tap activate, move, merge, swap, feed, reject.

Remove noisy logs before shipping, or put them behind a local debug flag.
