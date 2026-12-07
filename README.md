# Advent of Code 2026 🎄

My solutions for [Advent of Code 2026](https://adventofcode.com/2026) — a daily
programming puzzle event that runs each December. Every puzzle has two parts, and
each solved part earns a star.

This repo holds one folder per day, so each day's work stays self-contained and
can be solved in whatever language or style that day calls for. There is no
shared toolchain or single entry point on purpose: some days are small scripts,
others may be a program with tests, and the language may differ from folder to
folder.

Each day's problem is located at [https://adventofcode.com/2026/day/N](https://adventofcode.com/2026/day/N). For
example - Day 1 is at [https://adventofcode.com/2026/day/1](https://adventofcode.com/2026/day/1).

## Repository layout

```
advent-of-code-2026/
├── README.md
├── .gitignore
├── Day01/
│   ├── input-test.txt   # puzzle input from site
│   ├── input.txt        # puzzle input (personal)
│   ├── solution.*       # whatever language the day needed
│   └── notes.md         # approach, gotchas, complexity
├── Day02/
│   └── ...
└── ...
```

Within a day folder:

- **`input-test.txt`** — the puzzle input from the story.
- **`input.txt`** — my puzzle input from the site.
- **`solution.*`** — the code for both parts, using the language and structure
  that fit the problem.
- **`notes.md`** — a short write-up: what the puzzle actually asked, the approach,
  and anything interesting (edge cases, why the naive version was too slow).

## Conventions

- One folder per day, named `DayNN` (zero-padded) so they sort in order.
- Parts are run as separate entry points or with a flag such as `--part 2`,
  whichever suits that day's solution.
- Every solution reads its input from a file path rather than from stdin, so it
  can be run the same way each day and pointed at the sample input when debugging.
- No dependencies are assumed to be installed globally. If a day needs anything
  beyond its language's standard library, the day's `notes.md` says how to set it
  up.

## Running a solution

Each day folder is self-contained:

```bash
cd DayNN
# run the solution with that day's input file, e.g.
# <interpreter or build command> solution.* input.txt
```

## Notes to self

- Read the puzzle carefully before coding; most wrong answers come from misreading
  the rules, not from bugs.
- Keep the example input from the puzzle page around to test against — it is
  usually enough to catch off-by-one errors.
- Commit the solution, not the input.

## `.gitignore`

Suggested contents, so personal inputs and build artifacts stay out of the repo:

```gitignore
# Personal puzzle inputs
day-*/input.txt
**/input.txt

# Build output / local caches
bin/
obj/
dist/
build/
node_modules/
__pycache__/
*.pyc
.venv/
target/

# Editors / OS
.vscode/
.idea/
.DS_Store
```

---

*Puzzle text, titles and inputs are © [Eric Wastl](https://was.tl/) and used here
only as reference for my own solutions.*
