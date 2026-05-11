open System

let boardSize = 16
let rowSize = 4
let pairSymbols = [| 'A' .. 'H' |]
let random = Random()

let shuffledCards () =
    let cards = Array.append pairSymbols pairSymbols
    for i in cards.Length - 1 .. -1 .. 1 do
        let j = random.Next(i + 1)
        let temp = cards[i]
        cards[i] <- cards[j]
        cards[j] <- temp
    cards

let printBoard (cards: char array) (matched: bool array) (revealed: Set<int>) =
    for i in 0 .. boardSize - 1 do
        let text =
            if matched[i] || revealed.Contains i then
                string cards[i]
            else
                string (i + 1)

        printf "%2s " text

        if (i + 1) % rowSize = 0 then
            printfn ""

let parsePositions (input: string) =
    let parts =
        input.Split([| ' '; '\t'; ',' |], StringSplitOptions.RemoveEmptyEntries)

    if parts.Length <> 2 then
        None
    else
        match Int32.TryParse parts[0], Int32.TryParse parts[1] with
        | (true, first), (true, second) -> Some(first, second)
        | _ -> None

let validateGuess (matched: bool array) first second =
    let inRange value = value >= 1 && value <= boardSize

    if not (inRange first && inRange second) then
        Error "Please enter two numbers from 1 to 16."
    elif first = second then
        Error "Please choose two different positions."
    elif matched[first - 1] || matched[second - 1] then
        Error "Please choose only hidden unmatched cards."
    else
        Ok(first - 1, second - 1)

let printState cards matched attempts =
    printBoard cards matched Set.empty
    printfn ""
    printfn "Attempts: %d" attempts

let rec play cards matched attempts =
    if matched |> Array.forall id then
        printfn "All pairs were found!"
        printfn "Final attempts: %d" attempts
    else
        printState cards matched attempts
        printf "Choose two cards: "

        match Console.ReadLine() |> parsePositions with
        | None ->
            printfn "Invalid input. Enter two positions such as: 1 5"
            printfn ""
            play cards matched attempts
        | Some(first, second) ->
            match validateGuess matched first second with
            | Error message ->
                printfn "%s" message
                printfn ""
                play cards matched attempts
            | Ok(firstIndex, secondIndex) ->
                let nextAttempts = attempts + 1
                let revealed = Set.ofList [ firstIndex; secondIndex ]

                printfn ""
                printfn "Revealed cards:"
                printBoard cards matched revealed
                printfn ""

                if cards[firstIndex] = cards[secondIndex] then
                    printfn "Match!"
                    matched[firstIndex] <- true
                    matched[secondIndex] <- true
                else
                    printfn "Not a match."

                printfn ""
                play cards matched nextAttempts

[<EntryPoint>]
let main _ =
    printfn "CLI Memory Match"
    printfn ""

    let cards = shuffledCards ()
    let matched = Array.create boardSize false

    play cards matched 0
    0
