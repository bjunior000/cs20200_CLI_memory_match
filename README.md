# CLI Memory Match

CLI Memory Match is a single-player command-line card matching game written in F# using .NET 10.

## Requirements

- .NET 10 SDK

## How to Run

Run the game from the repository root:

```sh
dotnet run
```

The game prints a 4x4 board with hidden cards numbered from `1` to `16`. Enter two positions separated by a space, for example:

```text
1 5
```

If the cards match, they remain visible. If they do not match, they are shown for that turn and then hidden again. The game ends when all pairs are found and prints the final attempt count.

## LLM Usage

I used an LLM to help draft the requirements document and implement the initial F# console version of the game. I manually adjusted the requirements to simplify the game from a player-versus-random-enemy version into a single-player memory matching game with an attempt counter.

The main corrections were keeping the requirements concrete and testable, removing unnecessary AI behavior, and making sure invalid input does not increase the attempt count.
