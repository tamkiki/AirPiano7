# Game Mode scoring

## Mode boundaries

Only an active Game Mode run judges timing and earns points. Choose a level and press Start first. Before Start, keys are audible practice only: no scoring, recording, or song progression.

Free Mode records playing without game points or penalties. Practice provides optional unscored hints. Guidance plays the original melody at a fixed musical reference tempo, independently of the game movement budget; it and recording replay preserve the chosen mode and existing take. They cannot interrupt an active scored run. Playback ignores additional live notes until explicitly stopped. Returning to Free Mode clears live game counters, keeps scored history, and restores its previous recording. Playback and time spent in Game Mode do not become long silent gaps when continuing a free take.

Every song has a maximum score of 100. For N target notes, P Perfect judgments, G Good judgments, and W wrong inputs:

**Score = round((100 * P + 60 * G - 20 * W) / N), clamped to 0-100.**

| Judgment | Credit |
| --- | --- |
| Perfect | 100 / N |
| Good | 60 / N |
| Miss | 0 |
| Wrong | -20 / N; target remains available |
| Countdown, too early, or travel | 0; no chart progress or formal recording |

Combo affects feedback only, with no score multiplier. For ten targets, 5 Perfect, 3 Good, 2 Miss, and 2 Wrong produce 64 points.

## Timing

The gold timing bar fills toward the scheduled beat and flashes at that beat. Its animation uses the same DSP clock as judging; it is not an unrelated decorative pulse. A pale blue key previews preparation. Gold starts at the scheduled beat; the flash marks that same instant. Previous wrong-key feedback cannot obscure a new target.

| Level | Perfect window | Good window |
| --- | --- | --- |
| 1 | +/-250 ms | +/-650 ms |
| 2 | +/-220 ms | +/-550 ms |
| 3 | +/-200 ms | +/-450 ms |
| 4 | +/-180 ms | +/-380 ms |
| 5 | +/-160 ms | +/-320 ms |

Correct input inside Perfect earns full credit; other correct input within the valid window earns Good. There is no Early category. Too-early practice may sound but earns no credit and does not advance or enter the formal take.

After the deadline, the current note receives one Miss but is not skipped. Its highlight remains available. Playing it late still sounds, records, and advances the melody with zero credit for that missed note. Future beats shift forward to avoid cascading skips. Natural completion requires playing the final note; manual ending remains available.

Wrong intermediate zones earlier than the Perfect window count as unpenalized travel. Wrong input near or after the beat deducts 20% of one note's full value. Arduino timing uses the configured compensation (default 250 ms), which must be calibrated against the real hardware. Numerical edge tolerance is 0.1 microseconds.

Game Mode keys show large numbers, letter shortcuts, and visual feedback, without WAIT, PLAY NOW, or judgment text. Keyboard and apple cues use the same accepted-input state. Falling apples preview the target and highlight when playable; missed apples remain until played without a duplicate falling copy. Early Arduino travel through non-target zones adds no stray practice notes. Countdown practice remains audible.

## Results

Accuracy = Hits / (Hits + Miss + Wrong) * 100%.
Timing = (Perfect + 0.6 * Good) / Hits * 100%, or zero with no hits.

| Stars / Grade | Requirement |
| --- | --- |
| 5 / S | Score >=95 and accuracy >=98% |
| 4 / A | Score >=85 and accuracy >=90% |
| 3 / B | Score >=70 |
| 2 / C | Score >=50 |
| 1 / D | Score >0 |
| 0 | Score =0 |

Ending early marks remaining targets as Miss without double-counting a pending Miss, awards no stars, and does not save a best. Natural completions save best scores by song and speed. Existing records are not reset. Storage uses the `DesertBloom.Score100.v1` namespace and song score versions.

## Attempt history

My progress stores the most recent 100 attempts locally in PlayerPrefs. Completion, manual ending, reset, and leaving an active run are recorded once. Early-ended attempts do not qualify for best-score comparisons. Comparisons use matching song, chart version, and speed; revised arrangements retain older records without comparing incompatible charts.

Scored challenges pause when window focus is lost. Input is ignored while paused; returning shows a two-second countdown and shifts the chart clock by the full pause duration. A short acknowledgement budget is included in default hand-movement timing. Per-transition timing preserves movement allowances without slowing an entire phrase to its most difficult jump. Chart version core-themes-v7 keeps older records separate from revised comparisons.
