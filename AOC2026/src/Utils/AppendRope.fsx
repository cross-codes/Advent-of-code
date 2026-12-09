namespace AOC2026.Utils

open System
open System.Text


module rec AppendRope =
    type Rope =
        | Empty
        | Leaf of string
        | Concat of Rope * Rope * int64
        | Rev of Rope * int64

        member this.Length = length this
        member this.Item(index: int64) = charAt index this

        member this.GetSlice(start: int64 option, finish: int64 option) =
            let s = defaultArg start 0L
            let f = defaultArg finish (length this - 1L)
            slice s (f - s + 1L) this

    let length =
        function
        | Empty -> 0L
        | Leaf s -> int64 s.Length
        | Concat(_, _, len) -> len
        | Rev(_, len) -> len

    let concat a b =
        match a, b with
        | Empty, r -> r
        | l, Empty -> l
        | l, r -> Concat(l, r, length l + length r)

    let rev =
        function
        | Empty -> Empty
        | Leaf s ->
            let arr = s.ToCharArray()
            Array.Reverse arr
            Leaf(String arr)
        | Concat(_, _, len) as r -> Rev(r, len)
        | Rev(inner, _) -> inner

    let rec private slice (start: int64) (count: int64) rope =
        let tot = length rope

        if count = 0L then
            Empty
        elif start = 0L && count = tot then
            rope
        else
            match rope with
            | Empty -> Empty
            | Leaf s -> Leaf(s.Substring(int start, int count))
            | Rev(inner, len) ->
                (* fedcba (expected) -> abcdef *)
                (*   ^                     ^   *)
                let reverseStart = len - start - count
                rev (slice reverseStart count inner)
            | Concat(left, right, _) ->
                let leftLen = length left

                if start + count <= leftLen then
                    slice start count left
                elif start >= leftLen then
                    slice (start - leftLen) count right
                else
                    let leftCount = leftLen - start
                    concat (slice start leftCount left) (slice 0L (count - leftCount) right)

    let charAt (index: int64) rope =
        let rec go idx reversed =
            function
            | Leaf s ->
                let pos = if reversed then s.Length - 1 - int idx else int idx
                s[pos]
            | Rev(inner, _) -> go idx (not reversed) inner
            | Concat(left, right, len) ->
                let actualIdx = if reversed then len - 1L - idx else idx
                let leftLen = length left

                if actualIdx < leftLen then
                    go actualIdx false left
                else
                    go (actualIdx - leftLen) false right
            | Empty -> failwith "Index out of range"

        go index false rope

    let substring (start: int64) (count: int64) rope =
        let subRope = slice start count rope
        let sb = StringBuilder(int count)

        let rec write reversed =
            function
            | Empty -> ()
            | Leaf s ->
                if not reversed then
                    sb.Append s |> ignore
                else
                    for i = s.Length - 1 downto 0 do
                        sb.Append(s[i]) |> ignore
            | Rev(inner, _) -> write (not reversed) inner
            | Concat(left, right, _) ->
                if not reversed then
                    write false left
                    write false right
                else
                    write true right
                    write true left

        write false subRope
        sb.ToString()

    let toString (rope: Rope) = rope |> substring 0 (rope |> length)

    let fromString (s: String) =
        if s |> String.IsNullOrEmpty then Empty else Leaf s

    type Builder() =
        let stack = ResizeArray<int * Rope>()
        let mutable cached: Rope option = None

        member val size = 0L with get, set

        new(initial: Rope) as this =
            Builder()
            then this.append initial |> ignore

        static member Empty = Builder()

        member this.append(chunk: Rope) =
            this.size <- this.size + length chunk
            cached <- None

            if chunk <> Empty then
                let mutable size = 1
                let mutable current = chunk

                while stack.Count > 0 && fst stack[stack.Count - 1] = size do
                    let _, prev = stack[stack.Count - 1]
                    stack.RemoveAt(stack.Count - 1)
                    current <- concat prev current
                    size <- size <<< 1

                stack.Add(size, current)

            this

        member _.toRope() =
            match cached with
            | Some r -> r
            | None ->
                let mutable result = Empty

                for i = stack.Count - 1 downto 0 do
                    let _, tree = stack[i]
                    result <- concat tree result

                cached <- Some result
                result

        member this.Item(index: int64) = charAt index (this.toRope ())

        member this.GetSlice(start: int64 option, finish: int64 option) =
            let s = defaultArg start 0L
            let f = defaultArg finish (this.size - 1L)
            slice s (f - s + 1L) (this.toRope ())

        member private this.slice(start: int64, count: int64) = slice start count (this.toRope ())

        override this.ToString() = toString (this.toRope ())
