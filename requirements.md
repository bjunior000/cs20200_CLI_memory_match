# Requirements Document: CLI Memory Match

## Overview

CLI Memory Match is a command-line card matching game. The game uses a 4x4 board containing 8 pairs of cards. Each card has a symbol from `A` to `H`, and each symbol appears exactly twice.

At the start of each game, the cards are shuffled and placed face down. On each turn, the user chooses two hidden cards. If the two selected cards have the same symbol, the pair remains visible. If the two selected cards do not match, the cards are shown for that turn and then become hidden again. The game counts how many pair guesses the user has attempted. The game ends when all the pairs are matched and visible.

## Requirements

1. When the game starts, the system shall create and shuffle a 4x4 board with 16 cards. The board shall contain exactly two cards for each symbol from `A` to `H`.

2. The board shall display matched cards by their symbols and unmatched hidden cards by their position numbers from `1` to `16`.

3. The game shall start with the attempt count set to 0, and it shall print the current board and attempt count during play.

4. On each turn, the system shall ask the user to enter two card positions.

5. The system shall reject invalid input with an error message. Invalid input shall not change the board or attempt count.

6. User input shall be valid only if both positions are numbers from `1` to `16`, the two positions are different, and both selected cards are currently hidden unmatched cards. After valid user input, the system shall increase the attempt count by 1 and reveal the two selected cards.

7. If the two selected cards match, the system shall mark that pair as matched and keep it visible. If they do not match, the system shall show both symbols for that turn and then keep those cards hidden on the next board.

8. The game shall end when all 8 pairs have been matched. At the end, the system shall print the final attempt count and a completion message.

## Example Interaction

The game starts and prints a 4x4 board:

```text
 1  2  3  4
 5  6  7  8
 9 10 11 12
13 14 15 16

Attempts: 0
Choose two cards:
```

The user enters `1 5`. The game increases the attempt count to 1 and reveals the cards at positions `1` and `5`. If both cards are `C`, the game marks them as matched and prints the updated board with `C` visible in positions `1` and `5`:

```text
 C  2  3  4
 C  6  7  8
 9 10 11 12
13 14 15 16
```

If the cards do not match, the game prints both symbols for that turn, then those positions remain hidden on the next printed board. First, the game briefly shows the selected cards:

```text
 A  2  3  4
 B  6  7  8
 9 10 11 12
13 14 15 16
```

Then the game makes those cards hidden again:

```text
 1  2  3  4
 5  6  7  8
 9 10 11 12
13 14 15 16
```

The game continues until every pair has been matched. Then the game prints the final attempt count and a completion message.
