using System;
using System.Collections.Generic;

public enum Token_Class
{
    Int, Float, String, Read, Write, Repeat, Until,
    If, ElseIf, Else, Then, Return, Endl, End, Main,

    Assignment, AddOp, SubOp, MulOp, DivOp,
    LessOp, GreaterOp, Equal, NotEqual, And, Or,

    LeftParen, RightParen, LeftBrace, RightBrace,
    Comma, Semicolon,

    Identifier, Number, StringValue
}

namespace JASON_Compiler
{
    public class Token
    {
        public string lex;
        public Token_Class token_type;
    }

    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();

        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>();
        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>();

        public Scanner()
        {
            ReservedWords.Add("int", Token_Class.Int);
            ReservedWords.Add("float", Token_Class.Float);
            ReservedWords.Add("string", Token_Class.String);
            ReservedWords.Add("read", Token_Class.Read);
            ReservedWords.Add("write", Token_Class.Write);
            ReservedWords.Add("repeat", Token_Class.Repeat);
            ReservedWords.Add("until", Token_Class.Until);
            ReservedWords.Add("if", Token_Class.If);
            ReservedWords.Add("elseif", Token_Class.ElseIf);
            ReservedWords.Add("else", Token_Class.Else);
            ReservedWords.Add("then", Token_Class.Then);
            ReservedWords.Add("return", Token_Class.Return);
            ReservedWords.Add("endl", Token_Class.Endl);
            ReservedWords.Add("end", Token_Class.End);
            ReservedWords.Add("main", Token_Class.Main);

            Operators.Add("+", Token_Class.AddOp);
            Operators.Add("-", Token_Class.SubOp);
            Operators.Add("*", Token_Class.MulOp);
            Operators.Add("/", Token_Class.DivOp);
            Operators.Add("<", Token_Class.LessOp);
            Operators.Add(">", Token_Class.GreaterOp);
            Operators.Add("=", Token_Class.Equal);
            Operators.Add("<>", Token_Class.NotEqual);
            Operators.Add("&&", Token_Class.And);
            Operators.Add("||", Token_Class.Or);
            Operators.Add(":=", Token_Class.Assignment);
            Operators.Add("(", Token_Class.LeftParen);
            Operators.Add(")", Token_Class.RightParen);
            Operators.Add("{", Token_Class.LeftBrace);
            Operators.Add("}", Token_Class.RightBrace);
            Operators.Add(",", Token_Class.Comma);
            Operators.Add(";", Token_Class.Semicolon);
        }

        public void StartScanning(string SourceCode)
        {
            Tokens.Clear();

            for (int i = 0; i < SourceCode.Length; i++)
            {
                char ch = SourceCode[i];

                if (ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r')
                    continue;

                if (char.IsLetter(ch))
                {
                    string lexeme = "";
                    int j = i;

                    while (j < SourceCode.Length && char.IsLetterOrDigit(SourceCode[j]))
                    {
                        lexeme += SourceCode[j];
                        j++;
                    }

                    FindTokenClass(lexeme);
                    i = j - 1;
                }
                else if (char.IsDigit(ch))
                {
                    string lexeme = "";
                    int j = i;

                    while (j < SourceCode.Length && char.IsDigit(SourceCode[j]))
                    {
                        lexeme += SourceCode[j];
                        j++;
                    }

                    if (j < SourceCode.Length && SourceCode[j] == '.')
                    {
                        lexeme += ".";
                        j++;

                        if (j >= SourceCode.Length || !char.IsDigit(SourceCode[j]))
                        {
                            Errors.Error_List.Add("Scanning Error: Invalid number " + lexeme + "\r\n");
                            i = j - 1;
                            continue;
                        }

                        while (j < SourceCode.Length && char.IsDigit(SourceCode[j]))
                        {
                            lexeme += SourceCode[j];
                            j++;
                        }
                    }

                    Tokens.Add(new Token { lex = lexeme, token_type = Token_Class.Number });
                    i = j - 1;
                }
                else if (ch == '"')
                {
                    string lexeme = "\"";
                    int j = i + 1;

                    while (j < SourceCode.Length && SourceCode[j] != '"' &&
                           SourceCode[j] != '\n' && SourceCode[j] != '\r')
                    {
                        lexeme += SourceCode[j];
                        j++;
                    }

                    if (j < SourceCode.Length && SourceCode[j] == '"')
                    {
                        lexeme += "\"";
                        Tokens.Add(new Token { lex = lexeme, token_type = Token_Class.StringValue });
                        i = j;
                    }
                    else
                    {
                        Errors.Error_List.Add("Scanning Error: Unclosed string " + lexeme + "\r\n");
                        i = j;
                    }
                }
                else if (ch == '/' && i + 1 < SourceCode.Length && SourceCode[i + 1] == '*')
                {
                    int j = i + 2;

                    while (j < SourceCode.Length - 1 &&
                          !(SourceCode[j] == '*' && SourceCode[j + 1] == '/'))
                    {
                        j++;
                    }

                    if (j < SourceCode.Length - 1)
                        i = j + 1;
                    else
                    {
                        Errors.Error_List.Add("Scanning Error: Unclosed comment\r\n");
                        i = SourceCode.Length;
                    }
                }
                else if (i + 1 < SourceCode.Length)
                {
                    string pair = SourceCode.Substring(i, 2);

                    if (Operators.ContainsKey(pair))
                    {
                        Tokens.Add(new Token { lex = pair, token_type = Operators[pair] });
                        i++;
                    }
                    else
                    {
                        FindTokenClass(ch.ToString());
                    }
                }
                else
                {
                    FindTokenClass(ch.ToString());
                }
            }

            JASON_Compiler.TokenStream = Tokens;
        }

        void FindTokenClass(string Lex)
        {
            if (ReservedWords.ContainsKey(Lex))
                Tokens.Add(new Token { lex = Lex, token_type = ReservedWords[Lex] });

            else if (Operators.ContainsKey(Lex))
                Tokens.Add(new Token { lex = Lex, token_type = Operators[Lex] });

            else if (isIdentifier(Lex))
                Tokens.Add(new Token { lex = Lex, token_type = Token_Class.Identifier });

            else
                Errors.Error_List.Add("Scanning Error: Unidentified Token " + Lex + "\r\n");
        }

        bool isIdentifier(string lex)
        {
            if (lex.Length == 0 || !char.IsLetter(lex[0]))
                return false;

            for (int i = 1; i < lex.Length; i++)
            {
                if (!char.IsLetterOrDigit(lex[i]))
                    return false;
            }

            return true;
        }
    }
}
