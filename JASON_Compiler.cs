using System.Collections.Generic;

namespace JASON_Compiler
{
    public static class JASON_Compiler
    {
        public static Scanner Jason_Scanner = new Scanner();
        public static Parser Jason_Parser = new Parser();
        public static List<Token> TokenStream = new List<Token>();
        public static Node treeroot;

        public static void Start_Compiling(string SourceCode)
        {
            Errors.Error_List.Clear();
            TokenStream.Clear();
            Jason_Scanner.Tokens.Clear();

            Jason_Scanner.StartScanning(SourceCode);
            TokenStream = Jason_Scanner.Tokens;

            Jason_Parser.StartParsing(TokenStream);
            treeroot = Jason_Parser.root;
        }
    }
}
