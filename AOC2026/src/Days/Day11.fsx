#!/usr/bin/env -S dotnet fsi
#load "../Core/Runner.fsx"
#i "nuget: /Users/cross/AOC/AOC2026/packages"
#r "nuget: Microsoft.Z3"

open System
open System.IO
open System.Reflection
open System.Runtime.InteropServices
open System.Text.RegularExpressions
open Microsoft.Z3

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        Some(List.tail [ for g in m.Groups -> g.Value ])
    else
        None

let solvePart01 (input: string array) =
    let mutable acc = 2026L

    for instruction in input do
        let split = instruction.Split "if"

        let updated =
            match split[0].Split('=')[1] with
            | Regex @"acc \+ \s*(-?\d+)" [ x ] -> acc + int64 x
            | Regex @"acc \- \s*(-?\d+)" [ x ] -> acc - int64 x
            | Regex @"\s*(-?\d+) \+ acc" [ x ] -> int64 x + acc
            | Regex @"\s*(-?\d+) \- acc" [ x ] -> int64 x - acc
            | _ -> failwithf "Unrecognized operation %s" split[0]

        if split.Length > 1 then
            match split[1] with
            | Regex @"acc <\s*(-?\d+)" [ x ] ->
                if acc < int64 x then
                    acc <- updated
            | Regex @"acc >\s*(-?\d+)" [ x ] ->
                if acc > int64 x then
                    acc <- updated
            | _ -> failwithf "Unrecognized conditional %s" split[1]
        else
            acc <- updated

    acc

[<Struct; StructLayout(LayoutKind.Sequential)>]
type GPUInstruction =
    {
        OperationCode: int32 // 0 (Add), 1 (Subtract), 2 (SubtractFrom)
        ConditionCode: int32 // 0 (Always) 1 (ILT), 2 (IGT)
        Operand: int64
        ConditionalOperand: int64
    }

module MetalInterop =
    let private resolveRegistered =
        NativeLibrary.SetDllImportResolver(
            Assembly.GetExecutingAssembly(),
            fun libraryName assembly searchPath ->
                if libraryName = "metalsolver" then
                    let candidates =
                        [
                            Path.Combine(Environment.CurrentDirectory, "libmetalsolver.dylib")
                            Path.Combine(__SOURCE_DIRECTORY__, "libmetalsolver.dylib")
                        ]

                    candidates
                    |> List.tryFind File.Exists
                    |> Option.map NativeLibrary.Load
                    |> Option.defaultValue 0n
                else
                    0n
        )

        true

    [<DllImport("metalsolver", CallingConvention = CallingConvention.Cdecl)>]
    extern uint64 solve(string shaderPath, GPUInstruction[] instructions, uint32 instrCnt, int64 mnv, int64 mxv)

let writeUnrolledShader (path: string) (instructions: GPUInstruction array) =
    let sb = Text.StringBuilder()

    let emitPairBody (indent: string) =
        for inst in instructions do
            let line =
                match inst.ConditionCode, inst.OperationCode with
                | 0, 0 -> sprintf "%sacc0 += %dL; acc1 += %dL;" indent inst.Operand inst.Operand
                | 0, 1 -> sprintf "%sacc0 -= %dL; acc1 -= %dL;" indent inst.Operand inst.Operand
                | 0, 2 -> sprintf "%sacc0 = %dL - acc0; acc1 = %dL - acc1;" indent inst.Operand inst.Operand
                | 1, 0 ->
                    sprintf
                        "%sacc0 = (acc0 < %dL) ? (acc0 + %dL) : acc0; acc1 = (acc1 < %dL) ? (acc1 + %dL) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | 1, 1 ->
                    sprintf
                        "%sacc0 = (acc0 < %dL) ? (acc0 - %dL) : acc0; acc1 = (acc1 < %dL) ? (acc1 - %dL) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | 1, 2 ->
                    sprintf
                        "%sacc0 = (acc0 < %dL) ? (%dL - acc0) : acc0; acc1 = (acc1 < %dL) ? (%dL - acc1) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | 2, 0 ->
                    sprintf
                        "%sacc0 = (acc0 > %dL) ? (acc0 + %dL) : acc0; acc1 = (acc1 > %dL) ? (acc1 + %dL) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | 2, 1 ->
                    sprintf
                        "%sacc0 = (acc0 > %dL) ? (acc0 - %dL) : acc0; acc1 = (acc1 > %dL) ? (acc1 - %dL) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | 2, 2 ->
                    sprintf
                        "%sacc0 = (acc0 > %dL) ? (%dL - acc0) : acc0; acc1 = (acc1 > %dL) ? (%dL - acc1) : acc1;"
                        indent
                        inst.ConditionalOperand
                        inst.Operand
                        inst.ConditionalOperand
                        inst.Operand
                | _ -> failwithf "Invalid op/cond (%d, %d)" inst.OperationCode inst.ConditionCode

            sb.AppendLine line |> ignore

    let emitSingleBody (indent: string) =
        for inst in instructions do
            let expr =
                match inst.OperationCode with
                | 0 -> sprintf "acc + %dL" inst.Operand
                | 1 -> sprintf "acc - %dL" inst.Operand
                | 2 -> sprintf "%dL - acc" inst.Operand
                | _ -> failwithf "Invalid op %d" inst.OperationCode

            let line =
                match inst.ConditionCode with
                | 0 -> sprintf "%sacc = %s;" indent expr
                | 1 -> sprintf "%sacc = (acc < %dL) ? (%s) : acc;" indent inst.ConditionalOperand expr
                | 2 -> sprintf "%sacc = (acc > %dL) ? (%s) : acc;" indent inst.ConditionalOperand expr
                | _ -> failwithf "Invalid cond %d" inst.ConditionCode

            sb.AppendLine line |> ignore

    sb.AppendLine(
        """#include <metal_stdlib>
using namespace metal;

struct GPUInstruction {
    int operationCode;
    int conditionCode;
    long operand;
    long conditionalOperand;
};

kernel void evaluate_range(
    device const GPUInstruction* instructions [[buffer(0)]],
    constant uint& instrCnt                   [[buffer(1)]],
    constant long& baseAcc                    [[buffer(2)]],
    constant uint& count                      [[buffer(3)]],
    device ulong* partialCounts               [[buffer(4)]],
    uint gid                                  [[thread_position_in_grid]],
    uint tid                                  [[thread_index_in_threadgroup]],
    uint tgid                                 [[threadgroup_position_in_grid]],
    uint simd_lane_id                         [[thread_index_in_simdgroup]],
    uint simd_group_id                        [[simdgroup_index_in_threadgroup]],
    uint simd_groups                          [[simdgroups_per_threadgroup]])
{
    threadgroup uint sharedCounts[32];

    ulong startOffset = (ulong)gid * 64UL;
    uint hit = 0u;

    if (startOffset + 64UL <= (ulong)count) {
        long base = baseAcc + (long)startOffset;
        for (uint k = 0u; k < 64u; k += 2u) {
            long acc0 = base + (long)k;
            long acc1 = acc0 + 1L;
"""
    )
    |> ignore

    emitPairBody "            "

    sb.AppendLine(
        """            if (acc0 == 2026L) hit += 1u;
            if (acc1 == 2026L) hit += 1u;
        }
    } else if (startOffset < (ulong)count) {
        uint n = (uint)((ulong)count - startOffset);
        long startAcc = baseAcc + (long)startOffset;
        for (uint k = 0u; k < n; k++) {
            long acc = startAcc + (long)k;
"""
    )
    |> ignore

    emitSingleBody "            "

    sb.AppendLine(
        """            if (acc == 2026L) hit += 1u;
        }
    }

    hit = simd_sum(hit);
    if (simd_lane_id == 0u) {
        sharedCounts[simd_group_id] = hit;
    }
    threadgroup_barrier(mem_flags::mem_threadgroup);

    if (tid == 0u) {
        ulong total = 0UL;
        for (uint s = 0u; s < simd_groups; s++) {
            total += (ulong)sharedCounts[s];
        }
        partialCounts[tgid] = total;
    }
}"""
    )
    |> ignore

    File.WriteAllText(path, sb.ToString())


let solvePart02 (input: string array) =
    let GPUinstructions =
        input
        |> Array.map (fun line ->
            let split = line.Split "if"

            let conditionCode, conditionalOperand =
                if split.Length > 1 then
                    match split[1] with
                    | Regex @"acc <\s*(-?\d+)" [ x ] -> 1, int64 x
                    | Regex @"acc >\s*(-?\d+)" [ x ] -> 2, int64 x
                    | _ -> failwithf "Unrecognized conditional %s" split[1]
                else
                    0, 0L

            let operationCode, operand =
                match split[0].Split('=')[1] with
                | Regex @"acc \+\s*(-?\d+)" [ x ] -> 0, int64 x
                | Regex @"acc \-\s*(-?\d+)" [ x ] -> 1, int64 x
                | Regex @"(-?\d+)\s*\+\s*acc" [ x ] -> 0, int64 x
                | Regex @"(-?\d+)\s*\-\s*acc" [ x ] -> 2, int64 x
                | _ -> failwithf "Unrecognized operation %s" split[0]

            {
                OperationCode = operationCode
                ConditionCode = conditionCode
                Operand = operand
                ConditionalOperand = conditionalOperand
            })

    use ctx = new Context()
    let acc0 = ctx.MkIntConst "acc_0" :> ArithExpr
    let mutable acc = acc0

    for inst in GPUinstructions do
        let appliedExpression =
            match inst.OperationCode with
            | 0 -> ctx.MkAdd(acc, ctx.MkInt inst.Operand)
            | 1 -> ctx.MkSub(acc, ctx.MkInt inst.Operand)
            | 2 -> ctx.MkSub(ctx.MkInt inst.Operand, acc)
            | _ -> failwithf "Invalid operation code %d" inst.OperationCode

        acc <-
            match inst.ConditionCode with
            | 0 -> appliedExpression
            | 1 -> ctx.MkITE(ctx.MkLt(acc, ctx.MkInt inst.ConditionalOperand), appliedExpression, acc) :?> ArithExpr
            | 2 -> ctx.MkITE(ctx.MkGt(acc, ctx.MkInt inst.ConditionalOperand), appliedExpression, acc) :?> ArithExpr
            | _ -> failwithf "Invalid condition code %d" inst.ConditionCode

    let targetExpression = ctx.MkEq(acc, ctx.MkInt 2026L)

    let mnv =
        use opt = ctx.MkOptimize()
        opt.Add targetExpression
        let handle = opt.MkMinimize acc0

        match opt.Check() with
        | Status.SATISFIABLE ->
            match handle.Value with
            | :? IntNum as n -> n.Int64
            | other -> int64 (other.ToString())
        | _ -> failwith "Z3 failed min bound"

    let mxv =
        use opt = ctx.MkOptimize()
        opt.Add targetExpression
        let handle = opt.MkMaximize acc0

        match opt.Check() with
        | Status.SATISFIABLE ->
            match handle.Value with
            | :? IntNum as n -> n.Int64
            | other -> int64 (other.ToString())
        | _ -> failwith "Z3 failed max bound"

    ctx.Dispose()

    let shaderPath = Path.Combine(__SOURCE_DIRECTORY__, "solver.metal")
    writeUnrolledShader shaderPath GPUinstructions

    let matches =
        MetalInterop.solve (shaderPath, GPUinstructions, uint32 GPUinstructions.Length, mnv, mxv)

    matches

Runner.runWithSplitInput solvePart01 solvePart02
