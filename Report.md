# Benchmark Result

Average of 2 samples per scramble length (lengths 0 to 6). All three solvers solved every sample, and every solution length equals the scramble length, so all three returned optimal solutions in this range.

## 1. Execution time (ms)

| Scramble length | Iterative deepening | Bidirectional | IDA* |
|---|---|---|---|
| 1 | 0.07 | 0.17 | 0.08 |
| 2 | 0.32 | 0.14 | 0.12 |
| 3 | 5.05 | 0.52 | 0.49 |
| 4 | 51.9 | 0.87 | 1.10 |
| 5 | 164.8 | 1.91 | 12.96 |
| 6 | 2 958 | 8.93 | 194.5 |

### Conclusion

Up to length 2 the differences are noise. From length 3, iterative deepening grows about ×15 per move and reaches about 3 s at length 6. At length 6, bidirectional is about 330× faster and IDA* is about 15× faster.

## 2. States examined

| Scramble length | Iterative deepening | Bidirectional | IDA* |
|---|---|---|---|
| 1 | 9.5 | 1 | 8.5 |
| 2 | 91 | 2 | 18.5 |
| 3 | 2 759 | 15.5 | 101 |
| 4 | 26 514 | 25.5 | 290 |
| 5 | 190 590 | 93.5 | 7 105 |
| 6 | 5 423 149 | 409 | 117 724 |

### Conclusion

Bidirectional examines about 13 000× fewer states and grows only about ×4 to 5 per move. IDA* examines 46× fewer states but still grows about ×15 per move, so its pattern database lowers the constant factor, not the branching factor. IDA* is only 15× faster despite 46× fewer states because each state is more expensive (heuristic lookup, more allocation).

## 3. Peak stored states

| Scramble length | Iterative deepening | Bidirectional | IDA* |
|---|---|---|---|
| 3 | 186 | 210 | 8.5 |
| 4 | 1 705 | 343 | 24 |
| 5 | 12 055 | 1 252 | 426 |
| 6 | 355 719 | 5 465 | 7 650 |

### Conclusion

IDA* keeps storage smallest because it is depth-first. Bidirectional stores about 13 states per state examined and grows about ×4 per level, so it is the solver whose storage will become a problem first.

## 4. Allocated memory (total bytes allocated, not peak RSS)

| Scramble length | Iterative deepening | Bidirectional | IDA* |
|---|---|---|---|
| 3 | 10.2 MB | 0.85 MB | 0.66 MB |
| 4 | 98 MB | 1.4 MB | 1.9 MB |
| 5 | 705 MB | 5.0 MB | 46 MB |
| 6 | 20.0 GB | 22 MB | 769 MB |

### Conclusion

Iterative deepening allocates 20 GB at length 6, mostly short-lived state objects, which also explains its slowness. Bidirectional allocates about 900× less and IDA* about 26× less. This measures GC pressure, not the memory held at once.

## 5. Answers to the questions

### Up to which depth can you find a solution in acceptable time?

| Solver | Measured | Extrapolated, under about 1 minute |
|---|---|---|
| Iterative deepening | 3 s at depth 6 | depth 7 (~50 s); depth 8 would take ~13 min |
| IDA* | 0.2 s at depth 6 | depth 8 (~45 s) |
| Bidirectional | 9 ms at depth 6 | depth 11 to 12 (~25 s at 12) |

#### Conclusion

Bidirectional reaches about 4 to 5 moves deeper than the other two. Depths beyond 6 are extrapolations, not measurements.

### Time and memory compared with the earlier approach (depth 6)

| | Time | States examined | Allocated memory |
|---|---|---|---|
| Bidirectional vs iterative deepening | 330× faster | 13 000× fewer | 900× less |
| IDA* vs iterative deepening | 15× faster | 46× fewer | 26× less |

#### Conclusion

Both new solvers beat the earlier approach on every measure. Bidirectional gains the most, and IDA* needs a stronger heuristic to catch up.

### When does storing states become the limiting factor?

- **Iterative deepening:** time is the limit first (hours at depth 9).
- **IDA\*:** time is the limit first, because memory stays modest.
- **Bidirectional:** about 20 million stored states at depth 12 and about 300 million at depth 14 (extrapolated at ×4 per level). That is several GB, so memory runs out around depth 12 to 13.

#### Conclusion

Only bidirectional search is limited by state storage. The other two run out of time first.

### How often can you solve a scramble of at most 20 moves in acceptable time?

- Measured: 2/2 (100%) for all three solvers up to length 6.
- Beyond length 6 there is no data. The realistic reach is about depth 8 for IDA* and about depth 12 for bidirectional.
- To measure it, run `-- 20 100 --ida-only` with a time budget per sample (for example 30 s) and report "solved within the limit / attempts" per length.

#### Conclusion

The solvers are reliable up to length 6. For random 18 to 20 move scrambles the success rate would be close to 0% without a much stronger heuristic (a full pattern database) or Kociemba's two-phase algorithm.


## Overall conclusion

Bidirectional search is the best solver here in time, states examined and allocation, but it is the only one that can run out of memory (around depth 12 to 13). IDA* clearly improves on iterative deepening but keeps the same ×15 growth, so a stronger pattern database is the most valuable next step. Iterative deepening is only practical up to depth 6 to 7. Solving 20-move scrambles is out of reach with the current approach.