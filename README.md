# TINY Language Compiler — Scanner & Parser

A compiler frontend for a custom programming language called **TINY**, built in C# with a Windows Forms GUI. Implements a full lexical scanner and recursive descent parser that produces a visual parse tree.

Built as part of the Compilers course — Computer & AI Engineering, Ain Shams University.

## What It Does

The compiler takes TINY language source code as input and performs two stages:

**1. Scanning (Lexical Analysis)**
- Tokenizes the source code into a classified token stream
- Recognizes reserved words, operators, identifiers, numbers, and string literals
- Handles `/* block comments */` and multi-character operators (`:=`, `<>`, `&&`, `||`)
- Reports scanning errors (unclosed strings, unclosed comments, unrecognized tokens)

**2. Parsing (Syntax Analysis)**
- Applies recursive descent parsing using the TINY grammar rules
- Builds a parse tree node by node as it processes the token stream
- Reports parsing errors with the expected and found token types
- Displays the full parse tree visually in a collapsible tree view

## The TINY Language

TINY is a simple, statically-typed language supporting:

**Data types:** `int`, `float`, `string`

**Statements:**
- Variable declarations and assignments (`:=` operator)
- `read` and `write` statements
- `if / elseif / else / end` conditionals
- `repeat / until` loops
- Function declarations and calls
- `return` statements

**Example TINY program:**
```
int sum(int a, int b)
{
    int x;
    x := a + b;
    return x;
}

int main()
{
    int a, b, y;
    read a;
    read b;
    y := sum(a, b);
    if y > 10 then
        write "big";
    elseif y = 10 then
        write endl;
    else
        write y;
    end
    repeat
        y := y - 1;
    until y = 0
    return y;
}
```

## How to Run

### Requirements
- Windows OS
- .NET Framework 4.x
- Visual Studio 2017 or later (recommended)

### Steps
1. Open `JASON_Compiler.sln` in Visual Studio
2. Build the solution (`Ctrl + Shift + B`)
3. Run (`F5` or `Ctrl + F5`)
4. Paste TINY source code into the left text box
5. Click **Compile**
6. View the token table, parse tree, and any errors

A sample test case is included in `TinyTestCase.txt`.

## Project Structure

```
JASON_Compiler/
├── Scanner.cs          — Lexical analyzer: tokenizes source code
├── Parser.cs           — Recursive descent parser: builds parse tree
├── JASON_Compiler.cs   — Entry point: coordinates scanner and parser
├── Errors.cs           — Shared error list
├── Form1.cs            — Main GUI: input, token table, parse tree, errors
├── Form1.Designer.cs   — Auto-generated UI layout
└── TinyTestCase.txt    — Sample TINY program for testing
```

## Supported Token Types

| Category | Tokens |
|---|---|
| Data Types | `int`, `float`, `string` |
| Control Flow | `if`, `elseif`, `else`, `then`, `end`, `repeat`, `until`, `return` |
| I/O | `read`, `write`, `endl` |
| Entry Point | `main` |
| Arithmetic | `+`, `-`, `*`, `/` |
| Comparison | `<`, `>`, `=`, `<>` |
| Logical | `&&`, `\|\|` |
| Assignment | `:=` |
| Delimiters | `(`, `)`, `{`, `}`, `,`, `;` |
| Values | Identifiers, Numbers, String literals |

## Grammar Rules (Summary)

```
Program         → Function* Main_Function
Function        → Datatype Identifier ( Parameters ) Body
Main_Function   → Datatype main ( ) Body
Body            → { Statement* Return_Statement }
Statement       → Declaration | Assignment | Read | Write | If | Repeat
If              → if Condition then Statement* (elseif | else | end)
Repeat          → repeat Statement* until Condition
Expression      → StringValue | Equation
Equation        → Term ((+|-|*|/) Term)*
Condition       → Identifier (<|>|=|<>) Term (&&/|| Condition)*
```

## Built With
- C# (.NET Framework 4.x)
- Windows Forms (GUI)
- Visual Studio

## Authors
Computer & AI Engineering — Ain Shams University, 2024
