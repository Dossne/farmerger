# Energy Restore Barrels

## Summary

Energy Restore Barrels are mergeable consumables that refill the three spawn resources: Seeds, Water, and Fertilizer. They are awarded like regular quest items and can later come from other reward systems.

Player-facing text for this feature must be in English.

## Item IDs

Rows are resource lines and levels are merge tiers:

- `seed_barrel_1`, `seed_barrel_2`, `seed_barrel_3`
- `water_barrel_1`, `water_barrel_2`, `water_barrel_3`
- `fertilizer_barrel_1`, `fertilizer_barrel_2`, `fertilizer_barrel_3`

Display names are `Seed Barrel`, `Water Barrel`, and `Fertilizer Barrel`; the UI shows the level separately.

## Balance

Resource caps used by restore math:

- Seeds: `20000`
- Water: `15000`
- Fertilizer: `10000`

Restore amounts are based on current max cap and rounded down:

- Level 1: `15%`
- Level 2: `40%`
- Level 3: `100%`

Examples with the current caps:

- Seed Barrel Lv 1 restores `3000` Seeds.
- Water Barrel Lv 2 restores `6000` Water.
- Fertilizer Barrel Lv 3 restores `10000` Fertilizer.

## Merge Rules

Only identical barrels merge:

- same resource line
- same level
- not already level 3

Valid merges are `1 + 1 -> 2` and `2 + 2 -> 3`. Incompatible barrel drops keep the normal swap behavior.

## Feeding

Barrels are used by feeding them to the dragon. Feeding removes the barrel, plays the dragon happy reaction and feed sound, clamps the restored resource to cap, and animates the matching HUD bar with fill, flash, and bounce.

Barrels do not grant dragon XP unless a future design explicitly adds that.

## Overflow Confirm

If feeding would waste `1500+` resource, show a confirmation modal before consuming.

Modal copy:

- Header: `Are you sure?`
- Body: `Feeding this barrel would waste some resources. Spend resources first or continue anyway.`
- Main button: `Feed Anyway`

Closing the modal preserves the barrel in its original cell. Confirming consumes it and clamps the resource to cap.

## Tooltips

Short selected tooltip:

- Header: `{Barrel Name} Lv {level}`
- Levels 1-2: `Merge to improve efficiency or feed to the dragon.`
- Level 3: `Feed to the dragon to restore resources.`
- Show the info button.
- Show one `Feed` badge with resource icon and actual restore amount.
- The restore amount has no plus sign.

Detailed tooltip:

- Header: `{Barrel Name}`
- Body: `Gain resources instantly. Higher resource caps grant more resources.`
- Evolution table top-to-bottom for all 3 levels.
- Each row shows icon, `Lvl N`, and a tall rectangular `Feed` badge with resource icon and actual restore amount.
- Animated side arrows mark the current level.

## Art

Sliced sprites live in `Assets/Resources/Farmerger/Items/` with exact item IDs as filenames. Raw source sheets and intermediate previews stay under `tmp/source-art/energy_barrels/` so they do not enter Unity builds or git.

## Extensibility

The implementation should stay generic around `restoreResource` and `restorePercentBps` fields on `ItemDefinition`. Future reward containers, Help Pickups, or a Prosperity Barrel should use the same restore helpers instead of duplicating feed math.
