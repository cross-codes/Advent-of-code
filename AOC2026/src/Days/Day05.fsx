#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"

open System
open System.Collections.Generic

type Button =
    | Append of int
    | Multiply of int
    | Divide of int
    | Replace of int * int
    | ToOctal
    | Backspace

    member this.Apply(curr: int) : int =
        let res =
            match this with
            | Append e -> curr * 10 + e
            | Multiply e -> curr * e
            | Divide e -> curr / e
            | Replace(from, into) -> curr.ToString().Replace(from.ToString(), into.ToString()) |> int
            | ToOctal -> Convert.ToString(curr, 8) |> int
            | Backspace -> curr / 10

        if res >= 10000 then curr else res

let (|Int|_|) (s: string) =
    match Int32.TryParse s with
    | true, n -> Some n
    | false, _ -> None

let parseButton (button: string) =
    if button.StartsWith '[' && button.EndsWith ']' then
        let inner = button[1 .. button.Length - 2]

        if inner = "oct" then
            ToOctal
        elif inner = "bksp" then
            Backspace
        elif inner.StartsWith '*' then
            match inner[1..] with
            | Int e -> Multiply e
            | _ -> failwith "Invalid multiply operand"
        elif inner.StartsWith '/' then
            match inner[1..] with
            | Int e -> Divide e
            | _ -> failwith "Invalid divide operand"
        elif inner.Length = 1 then
            match inner with
            | Int e -> Append e
            | _ -> failwith "Invalid append operand"
        else
            match inner.Split "->" with
            | [| Int a; Int b |] -> Replace(a, b)
            | _ -> failwith "Invalid replace operands"
    else
        failwith "Missing []"

let solvePart01 (input: string) =
    let buttons = input.Split ' ' |> Array.map parseButton

    let results =
        [|
            for btn1 in buttons do
                for btn2 in buttons do
                    for btn3 in buttons do
                        yield 0 |> btn1.Apply |> btn2.Apply |> btn3.Apply
        |]

    results |> Array.distinct |> Array.sum

let solvePart02 (input: string) =
    let buttons = input.Split ' ' |> Array.map parseButton
    let seen = HashSet<int>()

    let rec dfs curr =
        if seen.Add curr then
            for btn in buttons do
                dfs (btn.Apply curr)

    dfs 0
    seen |> Seq.sum

Runner.runWithUnmodifiedInput solvePart01 solvePart02
