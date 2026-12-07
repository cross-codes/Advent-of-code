#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"
#i "nuget: /Users/cross/AOC/AOC2026/packages"
#r "nuget: Microsoft.Z3"

open System.Text.RegularExpressions
open Microsoft.Z3

type LocationInstructions =
    | At of string * int * int
    | RelativeTo of string * int * int * string
    | Between of string * string * string

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        Some(List.tail [ for g in m.Groups -> g.Value ])
    else
        None

let ctx = new Context()
let var (name: string) = ctx.MkRealConst name
let real (n: int) = ctx.MkReal n

let (==) (a: Expr) (b: Expr) = ctx.MkEq(a, b)
let (+.) (a: ArithExpr) (b: int) = ctx.MkAdd(a, ctx.MkReal b)
let (/.) (a: ArithExpr) (b: int) = ctx.MkDiv(a, ctx.MkReal b)

let getValue (solver: Solver) (target: Expr) : float =
    if solver.Check() <> Status.SATISFIABLE then
        failwith "Contradicting equations"
    else
        match solver.Model.Evaluate(target, true) with
        | :? RatNum as r -> float r.Numerator.BigInteger / float r.Denominator.BigInteger
        | :? IntNum as i -> float i.BigInteger
        | other -> float (string other)

let solvePart01 (input: string[]) =
    let instructions = ResizeArray<LocationInstructions>()

    for instruction in input do
        match instruction with
        | Regex @"^(.+?) is at ([+-]?\d+),([+-]?\d+)$" [ x; y; z ] -> instructions.Add(At(x, int y, int z))
        | Regex @"^(.+?) is ([+-]?\d+),([+-]?\d+) from (.+)$" [ x; y; z; w ] ->
            instructions.Add(RelativeTo(x, int y, int z, w))
        | Regex @"^(.+?) is between (.+?) and (.+)$" [ x; y; z ] -> instructions.Add(Between(x, y, z))
        | _ -> failwithf "Unrecognized line: %s" instruction

    let solverX = ctx.MkSolver()

    for item in instructions do
        match item with
        | At(source, x, _) -> solverX.Add(var source == real x)
        | RelativeTo(source, dx, _, reference) -> solverX.Add(var source == var reference +. dx)
        | Between(source, reference1, reference2) -> solverX.Add(var source == (var reference1 + var reference2) /. 2)

    let solverY = ctx.MkSolver()

    for item in instructions do
        match item with
        | At(source, _, y) -> solverY.Add(var source == real y)
        | RelativeTo(source, _, dy, reference) -> solverY.Add(var source == var reference +. dy)
        | Between(source, reference1, reference2) -> solverY.Add(var source == (var reference1 + var reference2) /. 2)

    getValue solverX (var "SHOVEL"), getValue solverY (var "SHOVEL")

let solvePart02 (input: string[]) =
    let instructions = ResizeArray<LocationInstructions>()

    for instruction in input do
        match instruction with
        | Regex @"^(.+?) is at ([+-]?\d+),([+-]?\d+)$" [ x; y; z ] -> instructions.Add(At(x, int y, int z))
        | Regex @"^(.+?) is ([+-]?\d+),([+-]?\d+) from (.+)$" [ x; y; z; w ] ->
            instructions.Add(RelativeTo(x, int y, int z, w))
        | Regex @"^(.+?) is between (.+?) and (.+)$" [ x; y; z ] -> instructions.Add(Between(x, y, z))
        | _ -> failwithf "Unrecognized line: %s" instruction

    let solverX = ctx.MkSolver()

    for item in instructions do
        match item with
        | At(source, x, _) -> solverX.Add(var source == real x)
        | RelativeTo(source, dx, _, reference) -> solverX.Add(var source == var reference +. dx)
        | Between(source, reference1, reference2) -> solverX.Add(var source == (var reference1 + var reference2) /. 2)

    let solverY = ctx.MkSolver()

    for item in instructions do
        match item with
        | At(source, _, y) -> solverY.Add(var source == real y)
        | RelativeTo(source, _, dy, reference) -> solverY.Add(var source == var reference +. dy)
        | Between(source, reference1, reference2) -> solverY.Add(var source == (var reference1 + var reference2) /. 2)

    getValue solverX (var "X"), getValue solverY (var "X")

Runner.runWithSplitInput solvePart01 solvePart02
