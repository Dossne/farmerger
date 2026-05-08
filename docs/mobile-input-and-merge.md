# Mobile Input And Merge

## Incident

In May 2026 we hit a device-specific Farmerger input bug on a Samsung Galaxy S20:

- Seed Table taps selected the table but did not spawn seeds.
- The same build worked in the Unity Editor and on a Google Pixel 3.
- Raising the drag threshold globally fixed Seed Table taps, but made seed merge dragging too hard on the S20.
- The final fix used different drag-start thresholds for generators and normal merge items, and resolved drop targets from the dragged item's world position.

This is a high-signal lesson for this project: mobile merge input must be tuned by object role and checked on real high-DPI Android devices.

## Root Cause

Two assumptions were wrong:

- A fixed pixel drag threshold works across Android devices.
- The `Ended` touch coordinate is always the best source for a drop target.

The original small threshold made tiny finger movement on a high-DPI screen look like drag, so generator tap activation was skipped. The first fix raised the threshold for every object, which protected generator taps but made small merge items feel sticky. Some Android release coordinates can also be noisy enough that a visually correct drop does not map to the intended cell.

## Rules

- Do not use one fixed global drag threshold for tap, drag, merge, and feed/drop gestures.
- Use a higher threshold for tap-oriented generators than for normal merge items.
- Use DPI-aware thresholds with sane minimum and maximum clamps.
- Treat the pointer-down item as the tap target when the gesture never became drag.
- For drag drop and merge resolution, prefer the dragged object's current world position over the final `Ended` touch coordinate.
- Keep visual merge hints aligned with the same merge eligibility rules used by the actual drop.

## Current Implementation

In `Assets/Scripts/Farmerger/FarmergerGame.cs`:

- `GetDragStartThresholdPixels(ItemInstance item)` selects threshold by object role.
- Generators use a larger DPI-aware threshold so small finger motion still counts as tap.
- Normal merge items use a smaller DPI-aware threshold so drag starts quickly.
- `GetPointerUpTapTarget(...)` keeps `_pointerDownItem` as the tap target when no drag started.
- `ResolveDrop(...)` resolves the target cell from `dragged.transform.position`.
- Dragon feed/drop checks also use the dragged world position.

If these names change, keep the same behavioral split.

## Debug Checklist

When a mobile input bug appears, log or inspect:

- Device model, OS version, refresh rate, resolution, and reported `Screen.dpi`.
- Pointer-down item id and cell.
- Movement distance at drag start and the threshold selected for that item.
- Whether the gesture ended as tap, drag, feed, move, swap, or merge.
- Dragged world position at release.
- Target cell resolved from dragged world position.
- Target item id and merge candidate result.
- Feedback path for failures such as board full, not enough currency, invalid drop, or no merge result.

## Device QA

For any change touching input, run the minimum scenario set:

- Tap a generator with a short tap and with a slight finger wobble.
- Drag a normal item after a small movement.
- Merge two identical items.
- Drop into an empty cell.
- Drop onto an incompatible item and confirm swap behavior.
- Drop onto the dragon/feed zone.
- Repeat on Unity Editor, the known-good Pixel device, and at least one high-DPI Samsung or similar Android device.
