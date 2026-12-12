# Project Euler in C#

My C# solutions to [Project Euler](https://projecteuler.net) problems.

> Project Euler asks that answers to problems past #100 are not published. This repo therefore
> stores only SHA-256 hashes of answers (`tests/ProjectEuler.Tests/answers.json`), never the answers themselves.

## Requirements

- .NET 11 SDK (pinned in `global.json`)

## Run

```bash
dotnet run --project src/ProjectEuler.Runner -- 1          # one problem
dotnet run --project src/ProjectEuler.Runner -- 1-50       # a range
dotnet run --project src/ProjectEuler.Runner -- --all      # everything, with timings
dotnet test                                                # verify answers against stored hashes
```

Use `-c Release` for realistic timings.

## Add a new problem

1. Copy `src/ProjectEuler.Problems/Problem0001.cs` to `ProblemNNNN.cs` (4-digit, zero-padded) and rename the class.
   The class name determines the problem number; there is no registration step.
2. Set `Title` and implement `Solve()`, returning the answer as a string.
3. Run `dotnet run --project src/ProjectEuler.Runner -- --hash NNNN` and add the printed line to
   `tests/ProjectEuler.Tests/answers.json` once Project Euler confirms the answer.
4. If the problem needs an input file, drop it in `src/ProjectEuler.Problems/Data/` and read it with `ReadData("file.txt")`.

## Benchmark

```bash
EULER_PROBLEMS=1,2,3 dotnet run -c Release --project benchmarks/ProjectEuler.Benchmarks
```

## Layout

| Path | Purpose |
|---|---|
| `src/ProjectEuler.Core` | `IProblem`, registry, hashing, shared maths utilities (primes, number theory, digits) |
| `src/ProjectEuler.Problems` | One class per problem, plus embedded input data |
| `src/ProjectEuler.Runner` | Console runner |
| `tests/ProjectEuler.Tests` | Hash-based answer tests + utility unit tests |
| `benchmarks/ProjectEuler.Benchmarks` | BenchmarkDotNet harness |
| `docs/notes` | Optional write-ups |

## Progress

51 problems solved. All run well under the one-minute guideline (total: ~728 ms in Release).

| # | Title | Time (Release) |
|---|---|---|
| [1](https://projecteuler.net/problem=1) | Multiples of 3 or 5 | 0.1 ms |
| [2](https://projecteuler.net/problem=2) | Even Fibonacci Numbers | 0.1 ms |
| [3](https://projecteuler.net/problem=3) | Largest Prime Factor | 0.8 ms |
| [4](https://projecteuler.net/problem=4) | Largest Palindrome Product | 2.7 ms |
| [5](https://projecteuler.net/problem=5) | Smallest Multiple | 0.7 ms |
| [6](https://projecteuler.net/problem=6) | Sum Square Difference | < 0.1 ms |
| [7](https://projecteuler.net/problem=7) | 10001st Prime | 3.2 ms |
| [8](https://projecteuler.net/problem=8) | Largest Product in a Series | 4.0 ms |
| [9](https://projecteuler.net/problem=9) | Special Pythagorean Triplet | 0.1 ms |
| [10](https://projecteuler.net/problem=10) | Summation of Primes | 5.2 ms |
| [11](https://projecteuler.net/problem=11) | Largest Product in a Grid | 0.8 ms |
| [12](https://projecteuler.net/problem=12) | Highly Divisible Triangular Number | 5.2 ms |
| [13](https://projecteuler.net/problem=13) | Large Sum | 2.6 ms |
| [14](https://projecteuler.net/problem=14) | Longest Collatz Sequence | 9.0 ms |
| [15](https://projecteuler.net/problem=15) | Lattice Paths | 0.2 ms |
| [16](https://projecteuler.net/problem=16) | Power Digit Sum | 1.3 ms |
| [18](https://projecteuler.net/problem=18) | Maximum Path Sum I | 0.5 ms |
| [19](https://projecteuler.net/problem=19) | Counting Sundays | 0.1 ms |
| [20](https://projecteuler.net/problem=20) | Factorial Digit Sum | 0.1 ms |
| [21](https://projecteuler.net/problem=21) | Amicable Numbers | 3.5 ms |
| [22](https://projecteuler.net/problem=22) | Names Scores | 5.7 ms |
| [23](https://projecteuler.net/problem=23) | Non-Abundant Sums | 7.1 ms |
| [24](https://projecteuler.net/problem=24) | Lexicographic Permutations | 0.4 ms |
| [25](https://projecteuler.net/problem=25) | 1000-digit Fibonacci Number | 32.7 ms |
| [26](https://projecteuler.net/problem=26) | Reciprocal Cycles | 3.5 ms |
| [27](https://projecteuler.net/problem=27) | Quadratic Primes | 24.3 ms |
| [28](https://projecteuler.net/problem=28) | Number Spiral Diagonals | 0.1 ms |
| [29](https://projecteuler.net/problem=29) | Distinct Powers | 7.3 ms |
| [30](https://projecteuler.net/problem=30) | Digit Fifth Powers | 4.4 ms |
| [31](https://projecteuler.net/problem=31) | Coin Sums | 0.2 ms |
| [32](https://projecteuler.net/problem=32) | Pandigital Products | 48.9 ms |
| [33](https://projecteuler.net/problem=33) | Digit Cancelling Fractions | 0.1 ms |
| [34](https://projecteuler.net/problem=34) | Digit Factorials | 8.7 ms |
| [35](https://projecteuler.net/problem=35) | Circular Primes | 7.3 ms |
| [36](https://projecteuler.net/problem=36) | Double-base Palindromes | 12.0 ms |
| [38](https://projecteuler.net/problem=38) | Pandigital Multiples | 4.6 ms |
| [39](https://projecteuler.net/problem=39) | Integer Right Triangles | 0.1 ms |
| [40](https://projecteuler.net/problem=40) | Champernowne's Constant | 0.1 ms |
| [41](https://projecteuler.net/problem=41) | Pandigital Prime | 18.2 ms |
| [42](https://projecteuler.net/problem=42) | Coded Triangle Numbers | 1.2 ms |
| [43](https://projecteuler.net/problem=43) | Sub-string Divisibility | 0.3 ms |
| [44](https://projecteuler.net/problem=44) | Pentagon Numbers | 33.6 ms |
| [45](https://projecteuler.net/problem=45) | Triangular, Pentagonal, and Hexagonal | 1.1 ms |
| [46](https://projecteuler.net/problem=46) | Goldbach's Other Conjecture | 0.4 ms |
| [48](https://projecteuler.net/problem=48) | Self Powers | 6.3 ms |
| [49](https://projecteuler.net/problem=49) | Prime Permutations | 53.6 ms |
| [53](https://projecteuler.net/problem=53) | Combinatoric Selections | 6.5 ms |
| [58](https://projecteuler.net/problem=58) | Spiral Primes | 42.3 ms |
| [63](https://projecteuler.net/problem=63) | Powerful Digit Counts | 0.1 ms |
| [67](https://projecteuler.net/problem=67) | Maximum Path Sum II | 0.6 ms |
| [69](https://projecteuler.net/problem=69) | Totient Maximum | 305.6 ms |
