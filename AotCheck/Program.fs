// Runs a few parsers after Native AOT compiled them, see AotCheck.fsproj.
// Nothing here may use printf, which needs reflection.

open FParsec

let ws = spaces

let symbol s = pstring s >>. ws

let opp = OperatorPrecedenceParser<float, unit, unit>()

let expr = opp.ExpressionParser

opp.TermParser <- (pfloat .>> ws) <|> between (symbol "(") (symbol ")") expr
opp.AddOperator(InfixOperator("+", ws, 1, Associativity.Left, (+)))
opp.AddOperator(InfixOperator("*", ws, 2, Associativity.Left, (*)))
opp.AddOperator(PrefixOperator("-", ws, 3, true, fun x -> -x))

let calculate s =
    match run (ws >>. expr .>> eof) s with
    | Success(v, _, _) -> Some v
    | Failure _ -> None

[<EntryPoint>]
let main _ =
    let checks =
        [ "calculation", calculate " 1 + 2 * (3 + -4)" = Some -1.0
          "error", calculate "1 +" = None
          "result text", string (run pint32 "42") = "Success: 42"
          "reply equality", Reply([| 1; 2 |]) = Reply([| 1; 2 |]) ]
    let failed = checks |> List.filter (snd >> not) |> List.map fst
    for name in failed do
        System.Console.Error.WriteLine("failed: " + name)
    if List.isEmpty failed then 0 else 1
