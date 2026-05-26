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

I used an LLM to help draft the requirements document and implement the initial F# console version of the game while considering requirements.md. 

I manually adjusted the requirements to simplify the game from a player-versus-random-enemy version into a single-player memory matching game with an attempt counter.

The main corrections I gave to LLM were keeping the requirements concrete and testable, removing unnecessary AI behavior, and making sure invalid input does not increase the attempt count.

The prompt given to the LLM was:

```
spec 내용을 보고, Requirements Document 작성을 해 줘. command-line 상에서 돌아가고, 랜덤으로 동작하는 AI를 상대로 카드 짝 맞추기 게임을 만들려고 해. 구현부는 가능한 한 간단하게 할 거니까, 거기에 맞춰서 requirement를 초안으로 한번 짜 봐.
```
```
조금 스펙을 바꿔 보자. 상대 AI를 없애고, 혼자서 플레이하도록 하면서, 카드 쌍을 추측 시도한 횟수를 옆에 카운트하도록 하는 버전으로. 이러면 좀 더 구현이 간단해질 것 같아.
```
```
내용을 조금 수정했어. 형식만 한번 더 정리해 줘. 1번 requirement는 딱히 필요 없어서 지웠으니 반영해.
```
```
requirement에 나열된 부분을 좀 더 깔끔하게, 분량 적게 만들 수 있나? 저거 결국 누가 봐야 하는데, 16개나 되는 걸 다 체크하기는 어려울 수도 있을 것 같아서
```
```
6번의 valid user input의 상세한 조건은 빼먹으면 안 될 것 같아. 1. 아직 hidden인 지점이고, 1~16 이내이고 이런 것들.
```
```
https://github.com/bjunior000/cs20200_CLI_memory_match.git 여기가 레포지토리 주소야. 이때까지의 명세를 생각해서 구현하고 여기에 푸시해 볼래?
```