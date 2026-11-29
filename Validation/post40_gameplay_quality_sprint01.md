# SHIFT — Post-40 Gameplay Quality Sprint 01

**Branch:** `feature/post40-gameplay-quality-sprint01`  
**Base:** `feature/chapter5-level81-100-design-v01` (draft PR #3)  
**Status:** **IN PROGRESS / DRAFT. Not Unity-certified, not player-tested, do not merge to main.**

## Purpose

Turn Levels 41–100 from *60 independently solvable puzzles* into a campaign with 60 intentional player decisions, distinct chapter identities, varied rhythm and memorable chapter finales. Mechanics, reactions, efficiency, accessibility and player enjoyment are separate review dimensions.

This sprint **does not touch** released Levels 1–40, the live scene, MORA, Android/iOS publishing, ad/consent code, PlayerPrefs/save schema, the production Perfect Shift registry, or the experimental RÖLE branch/Levels 101–103.

## What has been implemented in this sprint

1. **Level 90 editorial repair** (no board/solution changes):
   - The saved board has exactly **one Switch / one Gate**, channel 1, but its TR/EN text described two gates.
   - Changed the visible English title to `90 - The Junction`, Turkish title to `90 - Kavşak`; repaired both hints and the Chapter Journey 90th-level milestone copy.
   - Kept `Level90_TwoKeys.asset` path and GUID intentionally stable; filename is an internal identifier and not player-facing copy.
2. **Cross-chapter read-only novelty analyzer** `Assets/_Game/Editor/Post40NoveltyAudit.cs`:
   - Runs over every unordered pair in 41–100: **60 choose 2 = 1,770** comparisons.
   - Compares exact board placements (piece type, color, facing, position, channel, initial gate state), shortest-tap LCS and common opening; also compares BoardManager action motifs per tap (color, solo/chain, signal, gate, delivery).
   - Distinguishes **HIGH** layout-copy concerns from **REVIEW** coordinate/decision similarities. Different paths are not proof of original decisions; similar-looking paths are not automatically bad.
   - Runs a read-only BoardManager rhythm replay for **every level**: longest consecutive solo-tap run, multi-piece reactions in the final third, distinct Resonance steps, and the last tap's action/delivery counts.
   - Flags **four or more** consecutive solo taps for editorial review, a finale with no final-third multi-piece reaction, and nine-plus-tap quiet endings. These are **risk signals**, not boredom measurements.
   - Reports missing assets/replay failures instead of falsely claiming certification.
   - `SHIFT → Quality → Export Post40 Novelty Audit 41-100` writes a local `Validation/post40_novelty_audit.json` report.
   - `SHIFT → Quality → Check Post40 Novelty Gate` emits an error if there are unresolved HIGH pairs or missing/replay errors. **Does not modify any LevelData**.
3. Editor tests `Post40NoveltyAuditTests` cover comparison semantics, full chapter coverage/report shape and Level 90's bilingual one-gate consistency.

## Verified structural risk queue from source-controlled assets (before gameplay redesign)

| Priority | Levels | Source observation | Required design action |
|---|---|---|---|
| P0 | **47 / 52** | 21 identical placements; 6 shared ordered tap positions | Keep 47; rebuild 52 around a different *temporal* dependency, not a longer copy |
| P0 | **48 / 56** | 27 identical placements; 7 shared ordered tap positions | Keep 48; rebuild 56 as a purposeful multi-color handoff, not identical early chain |
| P0 | **45 / 57** | 13 identical placements; 7 shared ordered tap positions | Make 57's apparent shortcut actually tempting but inefficient; certify normal and optimal route |
| P0 | **91 / 95** | 15 of 16 placements identical; 7 of 8 route taps shared | Give 95 its own distinct 3-color causal dependency and first decision |
| P0 | **80 / 100** | 14 placements identical; 8 ordered taps shared | Keep 80's dual-echo identity; redesign 100's board and first-order insight |
| P1 | **87 / 99** | 9 identical placements; 7 common ordered taps | Keep 87 about borrowed pushes; 99 about independently necessary gate ordering |
| P1 | **81 / 89** | 6 identical placements; 6 common ordered taps | 89 must be a true return/feedback path, not the chapter-intro bridge again |
| P1 | **44 / 54** | Same first three optimal tap coordinates | 54 should require a different opening decision rather than another fork |

These pairs are **review candidates**, not automatic deletion commands. Relative to their prior source state, Levels 59, 60, 70, 73, 75, 77, 78, 79, 80, 93 and 99 already received quality revisions and must not be reverted indiscriminately.

## New design briefs and strict acceptance gates

### Level 52 — Double Threshold

**Current failure:** Repeats 47's switch/route order and nearly the same board.  
**Rebuild brief:** One normal step should appear to solve the current lane but accidentally close an alternative dependency; a *different* setup resolves the ordering. Gate closure must have actual causal value, not just an animation.  
**Acceptance:** Distinct first required insight from 47, exact Unity BFS minimum, valid alternative win, a demonstrable route consequence of the switch state, no irrelevant extra moves.

### Level 56 — Hidden Hand Off

**Current failure:** Nearly a copy of 48's chain preparation.  
**Rebuild brief:** A target/color that reaches its objective should first prepare an *unexpected* next-color movement. Make the handoff necessary for the best path rather than another independent lane.  
**Acceptance:** Different board and interaction topology from 48, solution relies on the handoff, not decorative helpers; readable reaction order, proper two-color targets and independently verified routes.

### Level 57 — False Shortcut

**Current failure:** Reuses 45's first-order sequence in a longer single-target puzzle.  
**Rebuild brief:** Present two genuinely plausible paths: the obvious short-looking one requires an extra move, while the optimal path uses an indirect chain. No unplayable or arbitrary bait.  
**Acceptance:** A provably valid but longer route and a different optimal opening, no copy of 45's action path, player can infer why the shortcut is false from the board.

### Level 95 — Interlocked

**Current failure:** 15/16 placements exactly match Level 91.  
**Rebuild brief:** Chapter milestone tests **mutual dependence**: first action prepares one remote receiver, the gate on another stream permits the remote release, and a final different-colored route depends on that result. Do not copy 93's hold/release or 99's two-gate step sequence either.  
**Acceptance:** Independently meaningful gate channels and productive remote signals; novel opening and topology; no high similarity with 91, 93, 96 or 99; short and longer solutions; supported three-color objective.

### Level 100 — The Open Horizon

**Current failure:** Closely reproduces Level 80's board and eight ordered taps.  
**Rebuild brief:** A true three-current convergence. The player must choose **which** of multiple routes to prepare first, not just fire two familiar signals. A late decision should release at least two understandable consequences, while the final-world restoration remains tied only to an actual victory.  
**Acceptance:** Different level geometry/topology or substantially different placement graph, different solution **insight** (not just rotated geometry), three distinct color objectives, productive signals/gates, demonstrable late chain, no simulated Perfect certificate without Unity proof. Budget and exact route must be determined by an engine-authoritative solver, never guessed.

## Gameplay rhythm and emotion

- **41–60:** Recover the first stable lines. Novel solutions use classic pushes, redirects and gates, not a new mechanic family. Level 60 is the finale of *preparing and opening connected routes*.
- **61–80:** Distant Rezonans decisions; Level 80 is the finale of *two remote consequences*. Reduce runs of repeated solo advancement, especially where the plan is already solved by the player.
- **81–100:** Mutual dependencies between three currents; Level 100 must not be an expanded Level 80.
- Avoid turning every board into fireworks. Differentiate *quiet but difficult planning* and *short satisfying cascades*. Four or more simple taps with no new decision are a review flag, not automatic failure.
- Show world restoration via existing saved-completion milestones. Never fake progress when levels are only unlocked; keep Reduced Motion/static states and bilingual strings.

## Definition of done for any redesigned LevelData

1. Preserve original file path and `.meta` GUID; change only isolated draft asset.
2. Write one line each for: **required insight, tempting mistake, aha moment, chain payoff**.
3. Have Unity `LevelValidation.VerifySolution` succeed and `CampaignCertification.Prove` certify an exact minimum. Record and verify at least one valid longer win if applicable.
4. Run relevant EditMode mechanic/regression suites and full 41–100 comparisons. No newly introduced HIGH pairs.
5. Ensure Resonance receiver movement is real; gates constrain paths; helper pieces are not decorative. No source-only claims of gameplay certification.
6. Run bilingual hint/title checks; confirm title does not reveal the optimal route by default.
7. Check touch targets, animation causality, board legibility, undo/restart, save/frontier, no progression changes to Levels 1–40.
8. After authoring completes, run blind-player trials and rate perceived boredom, confusion, surprise, satisfaction and desire to play next. Player delight is not an algorithm output.

## Local Unity QA instructions

1. Check out `feature/post40-gameplay-quality-sprint01` (Unity 6.3 LTS 6000.3.23f1); wait for compilation.
2. In Test Runner / EditMode, run `Post40NoveltyAuditTests`, `ChapterDraftLocalizationTests`, `Chapter5DraftTests`, `ChapterFinaleQualityTests`, and relevant chapter mechanic suites.
3. Use `SHIFT → Quality → Export Post40 Novelty Audit 41-100`; examine the generated JSON, resolving highest-risk pairs first.
4. Run existing `SHIFT → Chapter 3 → Validate Draft Levels 41-60`, Chapter 4 checks, `SHIFT → Chapter 5 → Validate All Draft Levels 81-100`.
5. Generate/open the already-isolated 100-level Chapter Journey preview (never overwrite the production scene) and visually inspect the Level 90 milestone in TR/EN.
6. **Do not merge to main** until cross-chapter design risks are resolved, all required tests pass, and the owner approves the gameplay and feel.

## Implemented candidate redesigns — supersedes the initial open-risk list

**2026-11-29 status:** Five previously high-risk draft levels have now received **actual, source-controlled new layouts**. Their Unity asset paths and .meta GUIDs remain stable. Each optimum and longer route was replayed and independently breadth-first searched in a separate reproduction of the repository BoardManager rules. **This is model validation, NOT an authoritative Unity Editor certificate or blind-playtest finding.** The initial risk queue and briefs above are the investigation history, not the current asset state.

| Level | New shortest / alternate | Required new decision and result |
|---|---:|---|
| **52** | **8 / 9** | Two gated thresholds; a blue-then-red setup makes the second gate open before blue passes, and only closes the gate after the route is clear. Former 47 layout no longer reused. |
| **56** | **7 / 8** | Red initiates a yellow handoff/turn; a yellow target is delivered on the opening chain, the switch opens the gate, and two separate exit lanes then clear. Former 48 board no longer reused. |
| **57** | **7 / 8** | The short-looking red opening gets stuck; open the gate first, then use the prepared push to move a shared red convoy. Former Level45 route/layout is abandoned. |
| **95** | **7 / 8** | Two ordered gate dependencies and two effective remote steps, with a blue/yellow final handoff. Replaces the 15-of-16 board copy of 91. |
| **100** | **8 / 9** | A distinct two-signal, two-gate layout; a non-target helper opens the first route, a separate pushing decision opens the second gate, and the final tap delivers **three targets at once**. No longer copies the Level80 finale layout. |

The previously shipped Level90 authoring text was also made factually consistent with its **one actual Switch/Gate pair**. This is title/hint/world-milestone copy only; the Level90 puzzle route/asset GUID were not touched.

### Explicit remaining design risks (not claimed fixed)

- **87/99** and **81/89** still share substantial older board/solution structures; need a new, independently proved insight rather than coordinate shuffles.
- **44/54** share opening-move motifs; editorial comparison is still open.
- **67/71/74/75** should be scrutinized for low-reaction pacing, not mechanically changed merely to inflate event counts.
- Level100 and Level95's new chain effects are **not yet approved as visually readable or fun**. Do not mistake model-based multi-piece counts for enjoyment.
- All Level41–100 edits require complete Unity engine solver passes, EditMode tests, localized chapter preview, touch-target & Reduced Motion review, and end-of-content blind user trials. Perfect Shift rewards are still disabled.
- Existing Validation Chapter5 design report contains historical measurements of old 95 and 100 boards. The present section and new source manifest supersede those statistics.

### Files synchronously updated with every redesign

- LevelData YAML (.meta preserved), authoritative `knownSolution` and `moveLimit`.
- `Chapter3AlternateSolutions.cs` for 52/56/57 and `Chapter5Drafts.cs` LongerWins for 95/100.
- `ChapterDraftLocalization.cs` and LevelData hints for TR/EN; `Validation/chapter5_level81_100_authoring_manifest_v01.txt` for 95/100.
- Focused new `Post40NoveltyAuditTests` (52,56,57) and updated `Chapter5DraftTests` (95,100).
- Never modify old level .meta files, campaign progression, save fields or existing live Perfect registry.

## Explicit limitations of this sprint

- The new analyzer and tests are committed to GitHub, **but not yet run inside Unity**.
- The structural similarity findings were checked against level asset data; neither the new export JSON nor a human boredom score has been generated in Unity.
- Levels 52/56/57/95/100 **have been replaced by isolated candidate LevelData layouts** and their model-based optimal routes; they are still **NOT Unity-certified or player-approved**. Other flagged levels are unchanged.
