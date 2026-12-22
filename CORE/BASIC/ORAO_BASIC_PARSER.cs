/******************************************************************************
 * Class name    : ORAO BASIC PARSER                                          *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko used Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 12.12.2026                                                 *
 * Time created  : 14:37                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Standalone C# (.NET 10) lexical and syntax analyzer    *
 *                     for ORAO BASIC v.103 (ROM 13: BAS13.ROM + CRT13.ROM).  *
 *                     Supports two validation modes:                         *
 *                     1. OsnovniDokument                                     *
 *                        (unnumbered source with :LABEL: tags)               *
 *                     2. FinalniDokument                                     *
 *                        (strict numbered ORAO BASIC ROM 13)                 *
 *                                                                            *
 *                                                                            *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  28.7.2018  , Perić Željko                                 *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/
/************************************
 * List Of Revisions                *
 ************************************
 ************************************/


/******************************************************************************
 * Program name  : ORAO BASKET                                                *
 * File name     : ORAO_BASIC_PARSER.cs                                       *
 * Code author   : Perić Željko                                               *
 * Description   : Standalone C# (.NET 10) lexical and syntax analyzer for    *
 *                 ORAO BASIC v.103 (ROM 13: BAS13.ROM + CRT13.ROM).          *
 *                 Supports two validation modes:                             *
 *                 1. OsnovniDokument (unnumbered source with :LABEL: tags)   *
 *                 2. FinalniDokument (strict numbered ORAO BASIC ROM 13)     *
 ******************************************************************************/

using ORAO_BASKET.HELPERS;

namespace ORAO_BASKET.CORE.BASIC
{
    public enum BasicParseMode
    {
        OsnovniDokument,
        FinalniDokument
    }

    public sealed class BasicParseResult
    {
        public bool IsValid { get; init; }
        public int ErrorLine { get; init; }
        public int ErrorColumn { get; init; }
        public string ErrorMessage { get; init; } = string.Empty;

        public static BasicParseResult Ok() => new() { IsValid = true };

        public static BasicParseResult Fail(int line, int column, string message) => new()
        {
            IsValid = false,
            ErrorLine = Math.Max(0, line),
            ErrorColumn = Math.Max(0, column),
            ErrorMessage = message
        };
    }

    public sealed class ORAO_BASIC_PARSER
    {
        private enum TokenType
        {
            Eof,
            NewLine,
            Integer,
            Real,
            String,
            Identifier,
            Label,
            Keyword,
            Operator,
            Comma,
            Semicolon,
            Colon,
            LParen,
            RParen,
            QuestionMark,
            RemText,
            DataText
        }

        private readonly record struct Token(
            TokenType Type,
            string Text,
            int Line,
            int Column);

        private sealed class ParseException : Exception
        {
            public int Line { get; }
            public int Column { get; }

            public ParseException(int line, int column, string message) : base(message)
            {
                Line = line;
                Column = column;
            }
        }

        // Ključne reči iz BAS13.ROM i CRT13.ROM (ORAO BASIC v1.3)
        private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
        {
            // BAS13.ROM
            "END", "FOR", "NEXT", "DATA", "INPUT", "DIM", "READ", "DDT", "LET",
            "GOTO", "GO", "RUN", "IF", "RESTORE", "GOSUB", "RETURN", "REM", "STOP",
            "ON", "DRAW", "WAIT", "LOAD", "SAVE", "DEF", "POKE", "PRINT", "CONT",
            "LIST", "CLEAR", "GET", "NEW", "TAB", "TO", "FN", "SPC", "THEN", "NOT",
            "STEP", "AND", "OR", "SGN", "INT", "ABS", "USR", "FRE", "POS", "SQR",
            "RND", "LOG", "EXP", "COS", "SIN", "TAN", "ATN", "PEEK", "LEN", "STR$",
            "VAL", "ASC", "CHR$", "LEFT$", "RIGHT$", "MID$",
            // CRT13.ROM
            "MODE", "MOVE", "EXIT", "LNK", "LETTER", "DMEM", "LMEM", "INKEY",
            "OPENW", "WRITE", "CLOSEW", "OPENG", "CLOSEG", "SOUND", "CLS", "VDU",
            "RATE", "CUR", "TGAP", "SCREEN$", "DOT", "CRT", "INV", "SMOVE", "CIR",
            "PLOT", "PTR", "DOSI", "DOS", "COMM", "ATEOF", "TAPE", "DISK", "CHAR"
        };

        private static readonly HashSet<string> SingleArgFunctions = new(StringComparer.Ordinal)
        {
            "SGN", "INT", "ABS", "USR", "FRE", "POS", "SQR", "RND", "LOG", "EXP",
            "COS", "SIN", "TAN", "ATN", "PEEK", "LEN", "STR$", "VAL", "ASC", "CHR$"
        };

        private static readonly HashSet<string> ZeroArgFunctions = new(StringComparer.Ordinal)
        {
            "SCREEN$", "DOT", "ATEOF"
        };

        // Najduže ključne reči prve (npr. SCREEN$ pre SCREEN, CLOSEW pre CLOSE)
        private static readonly string[] SortedKeywords = BuildSortedKeywords();

        private static string[] BuildSortedKeywords()
        {
            var list = new List<string>(Keywords);
            list.Sort((a, b) => b.Length != a.Length ? b.Length.CompareTo(a.Length) : string.CompareOrdinal(a, b));
            return list.ToArray();
        }

        private BasicParseMode _mode;
        private List<Token> _tokens = new();
        private int _pos;

        private readonly Dictionary<string, int> _definedLabels = new(StringComparer.Ordinal);
        private readonly List<(string Name, int Line, int Column)> _referencedLabels = new();

        public BasicParseResult ParseProgram(string text, BasicParseMode mode, int maxLineLength = 0)
        {
            return ParseInternal(text, mode, checkWholeDocumentSemantics: true, maxLineLength: maxLineLength);
        }

        public BasicParseResult ParseSingleLine(string lineText, BasicParseMode mode, int maxLineLength = 0)
        {
            return ParseInternal(lineText, mode, checkWholeDocumentSemantics: false, maxLineLength: maxLineLength);
        }

        private BasicParseResult ParseInternal(string text, BasicParseMode mode, bool checkWholeDocumentSemantics, int maxLineLength = 0)
        {
            _mode = mode;
            _definedLabels.Clear();
            _referencedLabels.Clear();

            if (mode == BasicParseMode.FinalniDokument && maxLineLength > 0 && !string.IsNullOrEmpty(text))
            {
                string[] rawLines = text.Split('\n');
                for (int i = 0; i < rawLines.Length; i++)
                {
                    string line = rawLines[i].TrimEnd('\r');
                    if (line.Length > maxLineLength)
                    {
                        return BasicParseResult.Fail(
                            i,
                            maxLineLength,
                            LOCALIZATION_HELPER.Format("ed.err.line_too_long", line.Length, maxLineLength));
                    }
                }
            }

            try
            {
                _tokens = Tokenize(text ?? string.Empty);
                _pos = 0;

                int? previousLineNumber = null;

                while (!IsAtEnd)
                {
                    if (Current.Type == TokenType.NewLine)
                    {
                        Advance();
                        continue;
                    }

                    ParseLine(ref previousLineNumber, checkWholeDocumentSemantics);

                    if (Current.Type == TokenType.NewLine)
                    {
                        Advance();
                    }
                    else if (!IsAtEnd)
                    {
                        throw new ParseException(Current.Line, Current.Column,
                            LOCALIZATION_HELPER.Format("bas.err.unexpected_eol_token", Current.Text));
                    }
                }

                if (checkWholeDocumentSemantics && _mode == BasicParseMode.OsnovniDokument)
                {
                    foreach (var (name, line, col) in _referencedLabels)
                    {
                        if (!_definedLabels.ContainsKey(name))
                        {
                            throw new ParseException(line, col,
                                LOCALIZATION_HELPER.Format("bas.err.undefined_label", name));
                        }
                    }
                }

                return BasicParseResult.Ok();
            }
            catch (ParseException ex)
            {
                return BasicParseResult.Fail(ex.Line, ex.Column, ex.Message);
            }
        }

        private void ParseLine(ref int? previousLineNumber, bool checkWholeDocumentSemantics)
        {
            if (_mode == BasicParseMode.FinalniDokument)
            {
                if (Current.Type != TokenType.Integer)
                {
                    throw new ParseException(Current.Line, Current.Column,
                        LOCALIZATION_HELPER.GetString("bas.err.line_must_start_num"));
                }

                Token numTok = Advance();
                if (!int.TryParse(numTok.Text, out int lineNum) || lineNum < 0 || lineNum > 63999)
                {
                    throw new ParseException(numTok.Line, numTok.Column,
                        LOCALIZATION_HELPER.Format("bas.err.line_num_range", numTok.Text));
                }

                if (checkWholeDocumentSemantics && previousLineNumber.HasValue && lineNum <= previousLineNumber.Value)
                {
                    throw new ParseException(numTok.Line, numTok.Column,
                        LOCALIZATION_HELPER.Format("bas.err.line_num_order", lineNum, previousLineNumber.Value));
                }

                previousLineNumber = lineNum;
            }
            else
            {
                // Osnovni dokument: može početi labelom :L1:, opcionim brojem linije, ili direktno naredbom
                if (Current.Type == TokenType.Label)
                {
                    Token lbl = Advance();
                    if (checkWholeDocumentSemantics)
                    {
                        if (_definedLabels.ContainsKey(lbl.Text))
                        {
                            throw new ParseException(lbl.Line, lbl.Column,
                                LOCALIZATION_HELPER.Format("bas.err.dup_label", lbl.Text));
                        }
                        _definedLabels[lbl.Text] = lbl.Line;
                    }
                }
                else if (Current.Type == TokenType.Integer)
                {
                    Token numTok = Advance();
                    if (!int.TryParse(numTok.Text, out int lineNum) || lineNum < 0 || lineNum > 63999)
                    {
                        throw new ParseException(numTok.Line, numTok.Column,
                            LOCALIZATION_HELPER.Format("bas.err.invalid_line_num", numTok.Text));
                    }
                }
            }

            // Prazan ostatak linije je dozvoljen posle broja linije ili labele
            if (IsLineEnd)
                return;

            ParseStatements();
        }

        private void ParseStatements()
        {
            while (true)
            {
                // Dozvoljene su prazne naredbe između dvotački (npr. PRINT : : PRINT)
                while (Current.Type == TokenType.Colon)
                {
                    Advance();
                }

                if (IsLineEnd)
                    break;

                ParseStatement();

                if (Current.Type == TokenType.Colon)
                {
                    Advance();
                    continue;
                }

                if (!IsLineEnd)
                {
                    throw new ParseException(Current.Line, Current.Column,
                        LOCALIZATION_HELPER.Format("bas.err.expected_colon_or_eol", Current.Text));
                }

                break;
            }
        }

        private void ParseStatement()
        {
            Token tok = Current;

            if (tok.Type == TokenType.RemText)
            {
                Advance();
                return;
            }

            if (tok.Type == TokenType.DataText)
            {
                Advance();
                return;
            }

            if (tok.Type == TokenType.QuestionMark)
            {
                Advance();
                ParsePrintList();
                return;
            }

            if (tok.Type == TokenType.Identifier)
            {
                ParseAssignment();
                return;
            }

            if (tok.Type != TokenType.Keyword)
            {
                throw new ParseException(tok.Line, tok.Column,
                    LOCALIZATION_HELPER.Format("bas.err.expected_stmt_or_assign", tok.Text));
            }

            Advance(); // konzumiraj ključnu reč

            switch (tok.Text)
            {
                case "REM":
                    if (Current.Type == TokenType.RemText)
                        Advance();
                    break;

                case "DATA":
                    if (Current.Type == TokenType.DataText)
                        Advance();
                    break;

                case "LET":
                case "DDT":
                    if (Current.Type != TokenType.Identifier)
                        throw new ParseException(Current.Line, Current.Column,
                            LOCALIZATION_HELPER.Format("bas.err.expected_var_after", tok.Text));
                    ParseAssignment();
                    break;

                case "PRINT":
                    ParsePrintList();
                    break;

                case "CLS":
                case "CLEAR":
                    if (!IsStatementEnd && tok.Text == "CLEAR")
                    {
                        ParseExpression();
                        if (MatchOperator(","))
                            ParseExpression();
                    }
                    break;

                case "END":
                case "STOP":
                case "CONT":
                case "NEW":
                case "RETURN":
                case "EXIT":
                case "CLOSEW":
                case "CLOSEG":
                case "DOSI":
                case "DOS":
                case "TAPE":
                case "DISK":
                    break;

                case "RESTORE":
                case "RUN":
                    if (!IsStatementEnd)
                        ParseJumpTarget();
                    break;

                case "LIST":
                    if (!IsStatementEnd)
                    {
                        if (Current.Type == TokenType.Integer)
                            Advance();
                        if (MatchOperator("-"))
                        {
                            if (Current.Type == TokenType.Integer)
                                Advance();
                        }
                    }
                    break;

                case "GOTO":
                case "GOSUB":
                    ParseJumpTarget();
                    break;

                case "GO":
                    if (MatchKeyword("TO") || MatchKeyword("SUB"))
                    {
                        ParseJumpTarget();
                    }
                    else
                    {
                        throw new ParseException(Current.Line, Current.Column,
                            LOCALIZATION_HELPER.GetString("bas.err.go_to_sub"));
                    }
                    break;

                case "ON":
                    ParseExpression();
                    if (MatchKeyword("GOTO") || MatchKeyword("GOSUB"))
                    {
                        ParseJumpTargetList();
                    }
                    else if (MatchKeyword("GO") && (MatchKeyword("TO") || MatchKeyword("SUB")))
                    {
                        ParseJumpTargetList();
                    }
                    else
                    {
                        throw new ParseException(Current.Line, Current.Column,
                            LOCALIZATION_HELPER.GetString("bas.err.on_goto_gosub"));
                    }
                    break;

                case "IF":
                    ParseIfStatement();
                    break;

                case "FOR":
                    ParseForStatement();
                    break;

                case "NEXT":
                    if (!IsStatementEnd)
                    {
                        ParseIdentifierOnly();
                        while (Match(TokenType.Comma))
                        {
                            ParseIdentifierOnly();
                        }
                    }
                    break;

                case "DIM":
                    ParseDimList();
                    break;

                case "READ":
                case "GET":
                case "INKEY":
                    ParseVariableList(singleOnly: tok.Text == "GET" || tok.Text == "INKEY");
                    break;

                case "INPUT":
                    ParseInputStatement();
                    break;

                case "DEF":
                    ExpectKeyword("FN", LOCALIZATION_HELPER.GetString("bas.err.def_fn"));
                    ParseIdentifierOnly();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.GetString("bas.err.def_lparen"));
                    ParseIdentifierOnly();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.def_rparen"));
                    ExpectOperator("=", LOCALIZATION_HELPER.GetString("bas.err.def_eq"));
                    ParseExpression();
                    break;

                // Naredbe sa 1 opcionim ili obaveznim izrazom
                case "MODE":
                case "LNK":
                case "RATE":
                case "TGAP":
                case "INV":
                case "PTR":
                case "CRT":
                    ParseExpression();
                    break;

                // Naredbe sa 1 stringom (opciono u LOAD/SAVE)
                case "LOAD":
                case "SAVE":
                    if (!IsStatementEnd)
                        ParseExpression();
                    break;

                case "OPENW":
                case "OPENG":
                case "COMM":
                    ParseExpression();
                    break;

                // Naredbe sa 2 izraza: CMD expr1, expr2
                case "WRITE":
                    ParseExpression();
                    while (Match(TokenType.Comma))
                        ParseExpression();
                    break;

                case "POKE":
                case "MOVE":
                case "PLOT":
                case "SOUND":
                case "CUR":
                case "SMOVE":
                case "CHAR":
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.Format("bas.err.stmt_comma", tok.Text));
                    ParseExpression();
                    break;

                // Naredbe sa 2 ili 3 izraza
                case "WAIT":
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.wait_args"));
                    ParseExpression();
                    if (Match(TokenType.Comma))
                        ParseExpression();
                    break;

                // Naredbe sa 3 izraza
                case "CIR":
                case "LETTER":
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.Format("bas.err.stmt_3args", tok.Text));
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.Format("bas.err.stmt_3args", tok.Text));
                    ParseExpression();
                    break;

                // Naredbe sa 2 ili 4 izraza (DRAW, VDU)
                case "DRAW":
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.draw_2args"));
                    ParseExpression();
                    if (Match(TokenType.Comma))
                    {
                        ParseExpression();
                        Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.draw_4args"));
                        ParseExpression();
                    }
                    break;

                case "VDU":
                    if (!IsStatementEnd)
                    {
                        ParseExpression();
                        Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.vdu_4or0"));
                        ParseExpression();
                        Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.vdu_4"));
                        ParseExpression();
                        Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.vdu_4"));
                        ParseExpression();
                    }
                    break;

                // LMEM "ime" [, adresa]  |  DMEM "ime", od, do
                case "LMEM":
                    ParseExpression();
                    if (Match(TokenType.Comma))
                        ParseExpression();
                    break;

                case "DMEM":
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.dmem_3args"));
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.dmem_3args"));
                    ParseExpression();
                    break;

                default:
                    throw new ParseException(tok.Line, tok.Column,
                        LOCALIZATION_HELPER.Format("bas.err.kw_not_stmt", tok.Text));
            }
        }

        private void ParseAssignment()
        {
            ParseLValue();
            ExpectOperator("=", LOCALIZATION_HELPER.GetString("bas.err.assign_eq"));
            ParseExpression();
        }

        private void ParseLValue()
        {
            if (Current.Type != TokenType.Identifier)
            {
                throw new ParseException(Current.Line, Current.Column,
                    LOCALIZATION_HELPER.Format("bas.err.expected_var", Current.Text));
            }

            Advance();

            if (Match(TokenType.LParen))
            {
                ParseExpression();
                while (Match(TokenType.Comma))
                    ParseExpression();
                Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.arr_rparen"));
            }
        }

        private void ParseIdentifierOnly()
        {
            if (Current.Type != TokenType.Identifier)
            {
                throw new ParseException(Current.Line, Current.Column,
                    LOCALIZATION_HELPER.Format("bas.err.expected_var_name", Current.Text));
            }
            Advance();
        }

        private void ParseVariableList(bool singleOnly)
        {
            ParseLValue();
            if (!singleOnly)
            {
                while (Match(TokenType.Comma))
                    ParseLValue();
            }
        }

        private void ParseDimList()
        {
            while (true)
            {
                ParseIdentifierOnly();
                Expect(TokenType.LParen, LOCALIZATION_HELPER.GetString("bas.err.dim_lparen"));
                ParseExpression();
                while (Match(TokenType.Comma))
                    ParseExpression();
                Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.dim_rparen"));

                if (!Match(TokenType.Comma))
                    break;
            }
        }

        private void ParseInputStatement()
        {
            if (Current.Type == TokenType.String)
            {
                Advance();
                if (!Match(TokenType.Semicolon) && !Match(TokenType.Comma))
                {
                    throw new ParseException(Current.Line, Current.Column,
                        LOCALIZATION_HELPER.GetString("bas.err.input_sep"));
                }
            }
            ParseVariableList(singleOnly: false);
        }

        private void ParseForStatement()
        {
            ParseIdentifierOnly();
            ExpectOperator("=", LOCALIZATION_HELPER.GetString("bas.err.for_eq"));
            ParseExpression();
            ExpectKeyword("TO", LOCALIZATION_HELPER.GetString("bas.err.for_to"));
            ParseExpression();
            if (MatchKeyword("STEP"))
            {
                ParseExpression();
            }
        }

        private void ParseIfStatement()
        {
            ParseExpression();

            if (MatchKeyword("GOTO") || (MatchKeyword("GO") && MatchKeyword("TO")))
            {
                ParseJumpTarget();
                return;
            }

            ExpectKeyword("THEN", LOCALIZATION_HELPER.GetString("bas.err.if_then"));

            if (Current.Type == TokenType.Integer || Current.Type == TokenType.Label)
            {
                ParseJumpTarget();
                return;
            }

            // IF uslov THEN naredba [: naredba ...]
            ParseStatements();
        }

        private void ParseJumpTargetList()
        {
            ParseJumpTarget();
            while (Match(TokenType.Comma))
            {
                ParseJumpTarget();
            }
        }

        private void ParseJumpTarget()
        {
            if (Current.Type == TokenType.Integer)
            {
                Token numTok = Advance();
                if (!int.TryParse(numTok.Text, out int target) || target < 0 || target > 63999)
                {
                    throw new ParseException(numTok.Line, numTok.Column,
                        LOCALIZATION_HELPER.Format("bas.err.target_line_range", numTok.Text));
                }
                return;
            }

            if (Current.Type == TokenType.Label)
            {
                if (_mode == BasicParseMode.FinalniDokument)
                {
                    throw new ParseException(Current.Line, Current.Column,
                        LOCALIZATION_HELPER.Format("bas.err.label_not_allowed_final", Current.Text));
                }

                Token lbl = Advance();
                _referencedLabels.Add((lbl.Text, lbl.Line, lbl.Column));
                return;
            }

            throw new ParseException(Current.Line, Current.Column,
                _mode == BasicParseMode.OsnovniDokument
                    ? LOCALIZATION_HELPER.GetString("bas.err.expected_line_or_label")
                    : LOCALIZATION_HELPER.GetString("bas.err.expected_line_jump"));
        }

        private void ParsePrintList()
        {
            while (!IsStatementEnd)
            {
                if (Current.Type == TokenType.Semicolon || Current.Type == TokenType.Comma)
                {
                    Advance();
                    continue;
                }

                if (Current.Type == TokenType.Keyword && (Current.Text == "TAB" || Current.Text == "SPC"))
                {
                    Token fn = Advance();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.Format("bas.err.fn_lparen_name", fn.Text));
                    ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.Format("bas.err.fn_rparen_name", fn.Text));
                }
                else
                {
                    ParseExpression();
                }

                if (Current.Type == TokenType.Semicolon || Current.Type == TokenType.Comma)
                {
                    Advance();
                }
                else if (!IsStatementEnd)
                {
                    // U ORAO BASIC-u PRINT "A"B ili PRINT TAB(5)"X" bez ';' može se javiti,
                    // ali ako je sledeći token nešto nevalidno, uhvatiće ga sledeća iteracija.
                    continue;
                }
            }
        }

        // Hijerarhija izraza: OR -> AND -> NOT -> Compare -> Add -> Mult -> Unary -> Power -> Primary
        private void ParseExpression() => ParseOr();

        private void ParseOr()
        {
            ParseAnd();
            while (MatchKeyword("OR"))
                ParseAnd();
        }

        private void ParseAnd()
        {
            ParseNot();
            while (MatchKeyword("AND"))
                ParseNot();
        }

        private void ParseNot()
        {
            if (MatchKeyword("NOT"))
                ParseNot();
            else
                ParseCompare();
        }

        private void ParseCompare()
        {
            ParseAdd();
            while (Current.Type == TokenType.Operator && IsComparisonOperator(Current.Text))
            {
                Advance();
                ParseAdd();
            }
        }

        private void ParseAdd()
        {
            ParseMult();
            while (Current.Type == TokenType.Operator && (Current.Text == "+" || Current.Text == "-"))
            {
                Advance();
                ParseMult();
            }
        }

        private void ParseMult()
        {
            ParseUnary();
            while (Current.Type == TokenType.Operator && (Current.Text == "*" || Current.Text == "/"))
            {
                Advance();
                ParseUnary();
            }
        }

        private void ParseUnary()
        {
            if (Current.Type == TokenType.Operator && (Current.Text == "+" || Current.Text == "-"))
            {
                Advance();
                ParseUnary();
                return;
            }
            ParsePower();
        }

        private void ParsePower()
        {
            ParsePrimary();
            while (Current.Type == TokenType.Operator && (Current.Text == "^" || Current.Text == "`"))
            {
                Advance();
                ParseUnary();
            }
        }

        private void ParsePrimary()
        {
            Token tok = Current;

            if (tok.Type == TokenType.Integer || tok.Type == TokenType.Real || tok.Type == TokenType.String)
            {
                Advance();
                return;
            }

            if (Match(TokenType.LParen))
            {
                ParseExpression();
                Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.missing_rparen"));
                return;
            }

            if (tok.Type == TokenType.Identifier)
            {
                Advance();
                if (Match(TokenType.LParen))
                {
                    ParseExpression();
                    while (Match(TokenType.Comma))
                        ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.missing_rparen_index"));
                }
                return;
            }

            if (tok.Type == TokenType.Keyword)
            {
                if (ZeroArgFunctions.Contains(tok.Text))
                {
                    Advance();
                    return;
                }

                if (SingleArgFunctions.Contains(tok.Text))
                {
                    Advance();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.Format("bas.err.fn_requires_arg", tok.Text));
                    ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.Format("bas.err.fn_missing_rparen", tok.Text));
                    return;
                }

                if (tok.Text == "LEFT$" || tok.Text == "RIGHT$")
                {
                    Advance();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.Format("bas.err.fn_requires_parens", tok.Text));
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.Format("bas.err.fn_requires_2args", tok.Text));
                    ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.Format("bas.err.fn_missing_rparen", tok.Text));
                    return;
                }

                if (tok.Text == "MID$")
                {
                    Advance();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.GetString("bas.err.mid_parens"));
                    ParseExpression();
                    Expect(TokenType.Comma, LOCALIZATION_HELPER.GetString("bas.err.mid_2args"));
                    ParseExpression();
                    if (Match(TokenType.Comma))
                        ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.mid_rparen"));
                    return;
                }

                if (tok.Text == "FN")
                {
                    Advance();
                    ParseIdentifierOnly();
                    Expect(TokenType.LParen, LOCALIZATION_HELPER.GetString("bas.err.fn_user_arg"));
                    ParseExpression();
                    Expect(TokenType.RParen, LOCALIZATION_HELPER.GetString("bas.err.fn_user_rparen"));
                    return;
                }
            }

            throw new ParseException(tok.Line, tok.Column,
                LOCALIZATION_HELPER.Format("bas.err.unexpected_expr", tok.Text));
        }

        private static bool IsComparisonOperator(string op) =>
            op is "=" or "<>" or "><" or "<" or ">" or "<=" or "=<" or ">=" or "=>";

        // =====================================================================
        // LEKSIČKI ANALIZATOR (TOKENIZER)
        // =====================================================================

        private List<Token> Tokenize(string text)
        {
            var tokens = new List<Token>();
            int line = 0;
            int col = 0;
            int i = 0;
            bool atLineStart = true;

            while (i < text.Length)
            {
                char ch = text[i];

                // Novi red
                if (ch == '\r' || ch == '\n')
                {
                    tokens.Add(new Token(TokenType.NewLine, "\n", line, col));
                    if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i += 2;
                    else
                        i++;
                    line++;
                    col = 0;
                    atLineStart = true;
                    continue;
                }

                // Beline (razmak i tab)
                if (ch == ' ' || ch == '\t')
                {
                    i++;
                    col++;
                    continue;
                }

                // String literal "..."
                if (ch == '"')
                {
                    int startCol = col;
                    int start = i;
                    i++;
                    col++;
                    while (i < text.Length && text[i] != '"' && text[i] != '\r' && text[i] != '\n')
                    {
                        i++;
                        col++;
                    }
                    if (i >= text.Length || text[i] != '"')
                    {
                        throw new ParseException(line, startCol, LOCALIZATION_HELPER.GetString("bas.err.unclosed_string"));
                    }
                    int stringContentLength = i - start - 1;
                    if (stringContentLength > 255)
                    {
                        throw new ParseException(line, startCol, LOCALIZATION_HELPER.GetString("bas.err.string_too_long"));
                    }
                    i++;
                    col++;
                    tokens.Add(new Token(TokenType.String, text.Substring(start, i - start), line, startCol));
                    atLineStart = false;
                    continue;
                }

                // ':' — može biti :LABEL: ili separator naredbi ':'
                if (ch == ':')
                {
                    if (TryReadLabel(text, i, atLineStart, tokens, out int labelLen))
                    {
                        tokens.Add(new Token(TokenType.Label, text.Substring(i, labelLen), line, col));
                        i += labelLen;
                        col += labelLen;
                        atLineStart = false;
                        continue;
                    }

                    tokens.Add(new Token(TokenType.Colon, ":", line, col));
                    i++;
                    col++;
                    atLineStart = false;
                    continue;
                }

                // Brojevi (Integer ili Real sa mogućim E-eksponentom)
                if (char.IsDigit(ch) || (ch == '.' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
                {
                    int startCol = col;
                    int start = i;
                    bool isReal = false;

                    while (i < text.Length && char.IsDigit(text[i]))
                    { i++; col++; }

                    if (i < text.Length && text[i] == '.')
                    {
                        isReal = true;
                        i++;
                        col++;
                        while (i < text.Length && char.IsDigit(text[i]))
                        { i++; col++; }
                    }

                    if (i < text.Length && text[i] == 'E')
                    {
                        isReal = true;
                        i++;
                        col++;
                        if (i < text.Length && (text[i] == '+' || text[i] == '-'))
                        {
                            i++;
                            col++;
                        }
                        if (i >= text.Length || !char.IsDigit(text[i]))
                        {
                            throw new ParseException(line, startCol, LOCALIZATION_HELPER.GetString("bas.err.invalid_exponent"));
                        }
                        while (i < text.Length && char.IsDigit(text[i]))
                        { i++; col++; }
                    }

                    tokens.Add(new Token(isReal ? TokenType.Real : TokenType.Integer,
                        text.Substring(start, i - start), line, startCol));
                    atLineStart = false;
                    continue;
                }

                // Relacioni operatori sa 2 znaka
                if (i + 1 < text.Length)
                {
                    string two = text.Substring(i, 2);
                    if (two is "<>" or "><" or "<=" or "=<" or ">=" or "=>")
                    {
                        tokens.Add(new Token(TokenType.Operator, two, line, col));
                        i += 2;
                        col += 2;
                        atLineStart = false;
                        continue;
                    }
                }

                // Jednoznakovni operatori i interpunkcija
                if (ch is '+' or '-' or '*' or '/' or '^' or '`' or '=' or '<' or '>')
                {
                    tokens.Add(new Token(TokenType.Operator, ch.ToString(), line, col));
                    i++;
                    col++;
                    atLineStart = false;
                    continue;
                }

                switch (ch)
                {
                    case ',':
                        tokens.Add(new Token(TokenType.Comma, ",", line, col));
                        i++;
                        col++;
                        atLineStart = false;
                        continue;
                    case ';':
                        tokens.Add(new Token(TokenType.Semicolon, ";", line, col));
                        i++;
                        col++;
                        atLineStart = false;
                        continue;
                    case '(':
                        tokens.Add(new Token(TokenType.LParen, "(", line, col));
                        i++;
                        col++;
                        atLineStart = false;
                        continue;
                    case ')':
                        tokens.Add(new Token(TokenType.RParen, ")", line, col));
                        i++;
                        col++;
                        atLineStart = false;
                        continue;
                    case '?':
                        tokens.Add(new Token(TokenType.QuestionMark, "?", line, col));
                        i++;
                        col++;
                        atLineStart = false;
                        continue;
                }

                // Ključne reči ili identifikatori (slova uključujući ČĆŽŠĐ)
                if (IsOraoLetter(ch))
                {
                    int startCol = col;

                    // Proveri ključne reči po dužini (da npr. SCREEN$ dobije prednost, ali i FORI=1TO10 radi kao u BASIC-u!)
                    string? matchedKeyword = MatchKeywordAt(text, i);
                    if (matchedKeyword != null)
                    {
                        tokens.Add(new Token(TokenType.Keyword, matchedKeyword, line, startCol));
                        i += matchedKeyword.Length;
                        col += matchedKeyword.Length;
                        atLineStart = false;

                        if (matchedKeyword == "REM")
                        {
                            int remStart = i;
                            while (i < text.Length && text[i] != '\r' && text[i] != '\n')
                            {
                                i++;
                                col++;
                            }
                            if (i > remStart)
                                tokens.Add(new Token(TokenType.RemText, text.Substring(remStart, i - remStart), line, startCol + 3));
                        }
                        else if (matchedKeyword == "DATA")
                        {
                            int dataStart = i;
                            bool inQuotes = false;
                            while (i < text.Length && text[i] != '\r' && text[i] != '\n')
                            {
                                if (text[i] == '"')
                                    inQuotes = !inQuotes;
                                else if (text[i] == ':' && !inQuotes)
                                    break;
                                i++;
                                col++;
                            }
                            if (i > dataStart)
                                tokens.Add(new Token(TokenType.DataText, text.Substring(dataStart, i - dataStart), line, startCol + 4));
                        }
                        continue;
                    }

                    // Promenljiva: slovo + opciono slovo/cifra + opciono '$'
                    int idStart = i;
                    i++;
                    col++;
                    while (i < text.Length && (IsOraoLetter(text[i]) || char.IsDigit(text[i])))
                    {
                        // Ako u sredini počinje ključna reč (npr. I=1 ili TO), stani ako bi se spojilo,
                        // ali standardno čitamo alfanumeričko ime promenljive (u ORAO BASIC-u značajna su prva 2 znaka).
                        if (MatchKeywordAt(text, i) != null)
                            break;
                        i++;
                        col++;
                    }
                    if (i < text.Length && text[i] == '$')
                    {
                        i++;
                        col++;
                    }

                    tokens.Add(new Token(TokenType.Identifier, text.Substring(idStart, i - idStart), line, startCol));
                    atLineStart = false;
                    continue;
                }

                throw new ParseException(line, col, LOCALIZATION_HELPER.Format("bas.err.unknown_char", ch));
            }

            tokens.Add(new Token(TokenType.Eof, string.Empty, line, col));
            return tokens;
        }

        private static bool TryReadLabel(
            string text,
            int index,
            bool atLineStart,
            List<Token> previousTokens,
            out int length)
        {
            length = 0;

            // Labela može biti samo na početku linije ili neposredno posle skoka (GOTO, GOSUB, THEN, ON..., ',')
            bool allowedContext = atLineStart || IsJumpContext(previousTokens);
            if (!allowedContext)
                return false;

            int j = index + 1;
            if (j >= text.Length || !IsLabelChar(text[j]))
                return false;

            while (j < text.Length && IsLabelChar(text[j]))
                j++;

            if (j < text.Length && text[j] == ':')
            {
                length = (j - index) + 1;
                return true;
            }

            return false;
        }

        private static bool IsJumpContext(List<Token> tokens)
        {
            if (tokens.Count == 0)
                return true;
            var prev = tokens[tokens.Count - 1];
            if (prev.Type == TokenType.NewLine)
                return true;
            if (prev.Type == TokenType.Keyword && prev.Text is "GOTO" or "GOSUB" or "THEN" or "TO" or "SUB")
                return true;
            if (prev.Type == TokenType.Comma)
            {
                // npr. ON X GOTO :L1:, :L2:
                for (int k = tokens.Count - 2; k >= 0; k--)
                {
                    if (tokens[k].Type == TokenType.NewLine)
                        break;
                    if (tokens[k].Type == TokenType.Keyword && tokens[k].Text is "GOTO" or "GOSUB" or "TO" or "SUB")
                        return true;
                }
            }
            return false;
        }

        private static string? MatchKeywordAt(string text, int index)
        {
            foreach (string kw in SortedKeywords)
            {
                if (index + kw.Length > text.Length)
                    continue;
                if (string.Compare(text, index, kw, 0, kw.Length, StringComparison.Ordinal) == 0)
                {
                    // Ako ključna reč ne završava na '$', a odmah posle nje je '$' (npr. A$ gde bi A bilo nešto drugo - nema takve ključne reči),
                    // ali pazi na npr. STR vs STR$ (SortedKeywords je već sortiran po dužini opadajuće).
                    return kw;
                }
            }
            return null;
        }

        private static bool IsOraoLetter(char c) =>
            (c >= 'A' && c <= 'Z') ||
            (c >= 'a' && c <= 'z') ||
            c is 'Č' or 'Ć' or 'Ž' or 'Š' or 'Đ' or 'č' or 'ć' or 'ž' or 'š' or 'đ';

        private static bool IsLabelChar(char c) => IsOraoLetter(c) || char.IsDigit(c) || c == '_';

        // =====================================================================
        // POMOĆNE METODE PARSERA
        // =====================================================================

        private Token Current => _pos < _tokens.Count ? _tokens[_pos] : _tokens[_tokens.Count - 1];
        private bool IsAtEnd => Current.Type == TokenType.Eof;
        private bool IsLineEnd => Current.Type == TokenType.NewLine || Current.Type == TokenType.Eof;
        private bool IsStatementEnd => IsLineEnd || Current.Type == TokenType.Colon;

        private Token Advance()
        {
            Token t = Current;
            if (!IsAtEnd)
                _pos++;
            return t;
        }

        private bool Match(TokenType type)
        {
            if (Current.Type != type)
                return false;
            Advance();
            return true;
        }

        private bool MatchKeyword(string kw)
        {
            if (Current.Type == TokenType.Keyword && Current.Text == kw)
            {
                Advance();
                return true;
            }
            return false;
        }

        private bool MatchOperator(string op)
        {
            if (Current.Type == TokenType.Operator && Current.Text == op)
            {
                Advance();
                return true;
            }
            return false;
        }

        private void Expect(TokenType type, string errorMessage)
        {
            if (Current.Type != type)
                throw new ParseException(Current.Line, Current.Column, errorMessage);
            Advance();
        }

        private void ExpectKeyword(string kw, string errorMessage)
        {
            if (Current.Type != TokenType.Keyword || Current.Text != kw)
                throw new ParseException(Current.Line, Current.Column, errorMessage);
            Advance();
        }

        private void ExpectOperator(string op, string errorMessage)
        {
            if (Current.Type != TokenType.Operator || Current.Text != op)
                throw new ParseException(Current.Line, Current.Column, errorMessage);
            Advance();
        }
    }
}