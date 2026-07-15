using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JASON_Compiler
{
    public class Node
    {
        public List<Node> Children = new List<Node>();
        public string Name;

        public Node(string N)
        {
            Name = N;
        }
    }

    public class Parser
    {
        int InputPointer = 0;
        List<Token> TokenStream;
        public Node root;

        public Node StartParsing(List<Token> TokenStream)
        {
            InputPointer = 0;
            this.TokenStream = TokenStream;

            root = new Node("Program");
            root.Children.Add(Program());

            if (InputPointer < TokenStream.Count)
                Errors.Error_List.Add("Parsing Error: Extra tokens after program end\r\n");

            if (Errors.Error_List.Count == 0)
                MessageBox.Show("Parsing Success");

            return root;
        }

        Node Program()
        {
            Node program = new Node("Program");

            while (IsDatatype(Current()) && LookAhead(1) != Token_Class.Main)
            {
                program.Children.Add(Function_Statement());
            }

            program.Children.Add(Main_Function());
            return program;
        }

        Node Function_Statement()
        {
            Node node = new Node("Function_Statement");
            node.Children.Add(Function_Declaration());
            node.Children.Add(Function_Body());
            return node;
        }

        Node Main_Function()
        {
            Node node = new Node("Main_Function");
            node.Children.Add(Datatype());
            node.Children.Add(match(Token_Class.Main));
            node.Children.Add(match(Token_Class.LeftParen));
            node.Children.Add(match(Token_Class.RightParen));
            node.Children.Add(Function_Body());
            return node;
        }

        Node Function_Declaration()
        {
            Node node = new Node("Function_Declaration");
            node.Children.Add(Datatype());
            node.Children.Add(match(Token_Class.Identifier));
            node.Children.Add(match(Token_Class.LeftParen));

            if (IsDatatype(Current()))
            {
                node.Children.Add(Parameter());

                while (Current() == Token_Class.Comma)
                {
                    node.Children.Add(match(Token_Class.Comma));
                    node.Children.Add(Parameter());
                }
            }

            node.Children.Add(match(Token_Class.RightParen));
            return node;
        }

        Node Parameter()
        {
            Node node = new Node("Parameter");
            node.Children.Add(Datatype());
            node.Children.Add(match(Token_Class.Identifier));
            return node;
        }

        Node Function_Body()
        {
            Node node = new Node("Function_Body");
            node.Children.Add(match(Token_Class.LeftBrace));

            while (InputPointer < TokenStream.Count &&
                   Current() != Token_Class.Return &&
                   Current() != Token_Class.RightBrace)
            {
                node.Children.Add(Statement());
            }

            node.Children.Add(Return_Statement());
            node.Children.Add(match(Token_Class.RightBrace));
            return node;
        }

        Node Statement()
        {
            Node node = new Node("Statement");

            if (IsDatatype(Current()))
                node.Children.Add(Declaration_Statement());

            else if (Current() == Token_Class.Identifier)
                node.Children.Add(Assignment_Statement());

            else if (Current() == Token_Class.Read)
                node.Children.Add(Read_Statement());

            else if (Current() == Token_Class.Write)
                node.Children.Add(Write_Statement());

            else if (Current() == Token_Class.If)
                node.Children.Add(If_Statement());

            else if (Current() == Token_Class.Repeat)
                node.Children.Add(Repeat_Statement());

            else if (Current() == Token_Class.Return)
                node.Children.Add(Return_Statement());

            else
            {
                Errors.Error_List.Add("Parsing Error: Unexpected token " + Current().ToString() + "\r\n");
                InputPointer++;
            }

            return node;
        }

        Node Declaration_Statement()
        {
            Node node = new Node("Declaration_Statement");
            node.Children.Add(Datatype());
            node.Children.Add(Declaration_Item());

            while (Current() == Token_Class.Comma)
            {
                node.Children.Add(match(Token_Class.Comma));
                node.Children.Add(Declaration_Item());
            }

            node.Children.Add(match(Token_Class.Semicolon));
            return node;
        }

        Node Declaration_Item()
        {
            Node node = new Node("Declaration_Item");
            node.Children.Add(match(Token_Class.Identifier));

            if (Current() == Token_Class.Assignment)
            {
                node.Children.Add(match(Token_Class.Assignment));
                node.Children.Add(Expression());
            }

            return node;
        }

        Node Assignment_Statement()
        {
            Node node = new Node("Assignment_Statement");
            node.Children.Add(match(Token_Class.Identifier));
            node.Children.Add(match(Token_Class.Assignment));
            node.Children.Add(Expression());
            node.Children.Add(match(Token_Class.Semicolon));
            return node;
        }

        Node Read_Statement()
        {
            Node node = new Node("Read_Statement");
            node.Children.Add(match(Token_Class.Read));
            node.Children.Add(match(Token_Class.Identifier));
            node.Children.Add(match(Token_Class.Semicolon));
            return node;
        }

        Node Write_Statement()
        {
            Node node = new Node("Write_Statement");
            node.Children.Add(match(Token_Class.Write));

            if (Current() == Token_Class.Endl)
                node.Children.Add(match(Token_Class.Endl));
            else
                node.Children.Add(Expression());

            node.Children.Add(match(Token_Class.Semicolon));
            return node;
        }

        Node Return_Statement()
        {
            Node node = new Node("Return_Statement");
            node.Children.Add(match(Token_Class.Return));
            node.Children.Add(Expression());
            node.Children.Add(match(Token_Class.Semicolon));
            return node;
        }

        Node If_Statement()
        {
            Node node = new Node("If_Statement");
            node.Children.Add(match(Token_Class.If));
            node.Children.Add(Condition_Statement());
            node.Children.Add(match(Token_Class.Then));

            while (InputPointer < TokenStream.Count &&
                   Current() != Token_Class.ElseIf &&
                   Current() != Token_Class.Else &&
                   Current() != Token_Class.End)
            {
                node.Children.Add(Statement());
            }

            while (Current() == Token_Class.ElseIf)
                node.Children.Add(ElseIf_Statement());

            if (Current() == Token_Class.Else)
                node.Children.Add(Else_Statement());
            else
                node.Children.Add(match(Token_Class.End));

            return node;
        }

        Node ElseIf_Statement()
        {
            Node node = new Node("ElseIf_Statement");
            node.Children.Add(match(Token_Class.ElseIf));
            node.Children.Add(Condition_Statement());
            node.Children.Add(match(Token_Class.Then));

            while (InputPointer < TokenStream.Count &&
                   Current() != Token_Class.ElseIf &&
                   Current() != Token_Class.Else &&
                   Current() != Token_Class.End)
            {
                node.Children.Add(Statement());
            }

            return node;
        }

        Node Else_Statement()
        {
            Node node = new Node("Else_Statement");
            node.Children.Add(match(Token_Class.Else));

            while (InputPointer < TokenStream.Count && Current() != Token_Class.End)
                node.Children.Add(Statement());

            node.Children.Add(match(Token_Class.End));
            return node;
        }

        Node Repeat_Statement()
        {
            Node node = new Node("Repeat_Statement");
            node.Children.Add(match(Token_Class.Repeat));

            while (InputPointer < TokenStream.Count && Current() != Token_Class.Until)
                node.Children.Add(Statement());

            node.Children.Add(match(Token_Class.Until));
            node.Children.Add(Condition_Statement());
            return node;
        }

        Node Condition_Statement()
        {
            Node node = new Node("Condition_Statement");
            node.Children.Add(Condition());

            while (Current() == Token_Class.And || Current() == Token_Class.Or)
            {
                if (Current() == Token_Class.And)
                    node.Children.Add(match(Token_Class.And));
                else
                    node.Children.Add(match(Token_Class.Or));

                node.Children.Add(Condition());
            }

            return node;
        }

        Node Condition()
        {
            Node node = new Node("Condition");
            node.Children.Add(match(Token_Class.Identifier));
            node.Children.Add(Condition_Operator());
            node.Children.Add(Term());
            return node;
        }

        Node Condition_Operator()
        {
            Node node = new Node("Condition_Operator");

            if (Current() == Token_Class.LessOp)
                node.Children.Add(match(Token_Class.LessOp));
            else if (Current() == Token_Class.GreaterOp)
                node.Children.Add(match(Token_Class.GreaterOp));
            else if (Current() == Token_Class.Equal)
                node.Children.Add(match(Token_Class.Equal));
            else if (Current() == Token_Class.NotEqual)
                node.Children.Add(match(Token_Class.NotEqual));
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected condition operator\r\n");
                InputPointer++;
            }

            return node;
        }

        Node Expression()
        {
            Node node = new Node("Expression");

            if (Current() == Token_Class.StringValue)
                node.Children.Add(match(Token_Class.StringValue));
            else
                node.Children.Add(Equation());

            return node;
        }

        Node Equation()
        {
            Node node = new Node("Equation");
            node.Children.Add(Term());

            while (Current() == Token_Class.AddOp ||
                   Current() == Token_Class.SubOp ||
                   Current() == Token_Class.MulOp ||
                   Current() == Token_Class.DivOp)
            {
                node.Children.Add(Arithmetic_Operator());
                node.Children.Add(Term());
            }

            return node;
        }

        Node Term()
        {
            Node node = new Node("Term");

            if (Current() == Token_Class.Number)
                node.Children.Add(match(Token_Class.Number));

            else if (Current() == Token_Class.Identifier)
            {
                if (LookAhead(1) == Token_Class.LeftParen)
                    node.Children.Add(Function_Call());
                else
                    node.Children.Add(match(Token_Class.Identifier));
            }

            else if (Current() == Token_Class.LeftParen)
            {
                node.Children.Add(match(Token_Class.LeftParen));
                node.Children.Add(Equation());
                node.Children.Add(match(Token_Class.RightParen));
            }

            else
            {
                Errors.Error_List.Add("Parsing Error: Expected term\r\n");
                InputPointer++;
            }

            return node;
        }

        Node Function_Call()
        {
            Node node = new Node("Function_Call");
            node.Children.Add(match(Token_Class.Identifier));
            node.Children.Add(match(Token_Class.LeftParen));

            if (Current() == Token_Class.Identifier)
            {
                node.Children.Add(match(Token_Class.Identifier));

                while (Current() == Token_Class.Comma)
                {
                    node.Children.Add(match(Token_Class.Comma));
                    node.Children.Add(match(Token_Class.Identifier));
                }
            }

            node.Children.Add(match(Token_Class.RightParen));
            return node;
        }

        Node Arithmetic_Operator()
        {
            Node node = new Node("Arithmetic_Operator");

            if (Current() == Token_Class.AddOp)
                node.Children.Add(match(Token_Class.AddOp));
            else if (Current() == Token_Class.SubOp)
                node.Children.Add(match(Token_Class.SubOp));
            else if (Current() == Token_Class.MulOp)
                node.Children.Add(match(Token_Class.MulOp));
            else if (Current() == Token_Class.DivOp)
                node.Children.Add(match(Token_Class.DivOp));
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected arithmetic operator\r\n");
                InputPointer++;
            }

            return node;
        }

        Node Datatype()
        {
            Node node = new Node("Datatype");

            if (Current() == Token_Class.Int)
                node.Children.Add(match(Token_Class.Int));
            else if (Current() == Token_Class.Float)
                node.Children.Add(match(Token_Class.Float));
            else if (Current() == Token_Class.String)
                node.Children.Add(match(Token_Class.String));
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected datatype\r\n");
                InputPointer++;
            }

            return node;
        }

        bool IsDatatype(Token_Class token)
        {
            return token == Token_Class.Int ||
                   token == Token_Class.Float ||
                   token == Token_Class.String;
        }

        Token_Class Current()
        {
            if (InputPointer < TokenStream.Count)
                return TokenStream[InputPointer].token_type;

            return Token_Class.Semicolon;
        }

        Token_Class LookAhead(int step)
        {
            if (InputPointer + step < TokenStream.Count)
                return TokenStream[InputPointer + step].token_type;

            return Token_Class.Semicolon;
        }

        public Node match(Token_Class ExpectedToken)
        {
            if (InputPointer < TokenStream.Count)
            {
                if (ExpectedToken == TokenStream[InputPointer].token_type)
                {
                    Node newNode = new Node(ExpectedToken.ToString() + " : " + TokenStream[InputPointer].lex);
                    InputPointer++;
                    return newNode;
                }
                else
                {
                    Errors.Error_List.Add("Parsing Error: Expected "
                        + ExpectedToken.ToString() + " and "
                        + TokenStream[InputPointer].token_type.ToString()
                        + " found\r\n");

                    InputPointer++;
                    return null;
                }
            }
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected " + ExpectedToken.ToString() + "\r\n");
                InputPointer++;
                return null;
            }
        }

        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree = new TreeNode("Parse Tree");
            TreeNode treeRoot = PrintTree(root);

            if (treeRoot != null)
                tree.Nodes.Add(treeRoot);

            return tree;
        }

        static TreeNode PrintTree(Node root)
        {
            if (root == null || root.Name == null)
                return null;

            TreeNode tree = new TreeNode(root.Name);

            foreach (Node child in root.Children)
            {
                if (child != null)
                    tree.Nodes.Add(PrintTree(child));
            }

            return tree;
        }
    }
}
