
using System;
using System.IO;
using System.Runtime.Serialization;
using com.calitha.goldparser.lalr;
using com.calitha.commons;

namespace com.calitha.goldparser
{

    [Serializable()]
    public class SymbolException : System.Exception
    {
        public SymbolException(string message) : base(message)
        {
        }

        public SymbolException(string message,
            Exception inner) : base(message, inner)
        {
        }

        protected SymbolException(SerializationInfo info,
            StreamingContext context) : base(info, context)
        {
        }

    }

    [Serializable()]
    public class RuleException : System.Exception
    {

        public RuleException(string message) : base(message)
        {
        }

        public RuleException(string message,
                             Exception inner) : base(message, inner)
        {
        }

        protected RuleException(SerializationInfo info,
                                StreamingContext context) : base(info, context)
        {
        }

    }

    enum SymbolConstants : int
    {
        SYMBOL_EOF            =   0, // (EOF)
        SYMBOL_ERROR          =   1, // (Error)
        SYMBOL_WHITESPACE     =   2, // Whitespace
        SYMBOL_MINUS          =   3, // '-'
        SYMBOL_DOLLAR         =   4, // '$'
        SYMBOL_LPAREN         =   5, // '('
        SYMBOL_RPAREN         =   6, // ')'
        SYMBOL_TIMES          =   7, // '*'
        SYMBOL_COMMA          =   8, // ','
        SYMBOL_DIV            =   9, // '/'
        SYMBOL_COLON          =  10, // ':'
        SYMBOL_SEMI           =  11, // ';'
        SYMBOL_QUESTION       =  12, // '?'
        SYMBOL_CARET          =  13, // '^'
        SYMBOL_PLUS           =  14, // '+'
        SYMBOL_LT             =  15, // '<'
        SYMBOL_LTEQ           =  16, // '<='
        SYMBOL_LTGT           =  17, // '<>'
        SYMBOL_EQ             =  18, // '='
        SYMBOL_EQLT           =  19, // '=<'
        SYMBOL_EQGT           =  20, // '=>'
        SYMBOL_GT             =  21, // '>'
        SYMBOL_GTLT           =  22, // '><'
        SYMBOL_GTEQ           =  23, // '>='
        SYMBOL_ABS            =  24, // ABS
        SYMBOL_AND            =  25, // AND
        SYMBOL_ASC            =  26, // ASC
        SYMBOL_ATN            =  27, // ATN
        SYMBOL_CHAR           =  28, // CHAR
        SYMBOL_CHR            =  29, // CHR
        SYMBOL_CIR            =  30, // CIR
        SYMBOL_CLEAR          =  31, // CLEAR
        SYMBOL_CLOSEG         =  32, // CLOSEG
        SYMBOL_CLOSEW         =  33, // CLOSEW
        SYMBOL_CLS            =  34, // CLS
        SYMBOL_CONT           =  35, // CONT
        SYMBOL_COS            =  36, // COS
        SYMBOL_CUR            =  37, // CUR
        SYMBOL_DATA           =  38, // DATA
        SYMBOL_DEF            =  39, // DEF
        SYMBOL_DIM            =  40, // DIM
        SYMBOL_DMEM           =  41, // DMEM
        SYMBOL_DOT            =  42, // DOT
        SYMBOL_DRAW           =  43, // DRAW
        SYMBOL_END            =  44, // END
        SYMBOL_EXIT           =  45, // EXIT
        SYMBOL_EXP            =  46, // EXP
        SYMBOL_FN             =  47, // FN
        SYMBOL_FOR            =  48, // FOR
        SYMBOL_FRE            =  49, // FRE
        SYMBOL_GOSUB          =  50, // GOSUB
        SYMBOL_GOTO           =  51, // GOTO
        SYMBOL_ID             =  52, // ID
        SYMBOL_IF             =  53, // IF
        SYMBOL_INKEY          =  54, // INKEY
        SYMBOL_INPUT          =  55, // INPUT
        SYMBOL_INT            =  56, // INT
        SYMBOL_INTEGER        =  57, // Integer
        SYMBOL_INV            =  58, // INV
        SYMBOL_LABEL          =  59, // Label
        SYMBOL_LEFT           =  60, // LEFT
        SYMBOL_LEN            =  61, // LEN
        SYMBOL_LETTER         =  62, // LETTER
        SYMBOL_LIST           =  63, // LIST
        SYMBOL_LMEM           =  64, // LMEM
        SYMBOL_LNK            =  65, // LNK
        SYMBOL_LOAD           =  66, // LOAD
        SYMBOL_LOADC          =  67, // LOADC
        SYMBOL_LOG            =  68, // LOG
        SYMBOL_MID            =  69, // MID
        SYMBOL_MODE           =  70, // MODE
        SYMBOL_MOVE           =  71, // MOVE
        SYMBOL_NEW            =  72, // NEW
        SYMBOL_NEWLINE        =  73, // NewLine
        SYMBOL_NEXT           =  74, // NEXT
        SYMBOL_NOT            =  75, // NOT
        SYMBOL_ON             =  76, // ON
        SYMBOL_OPENG          =  77, // OPENG
        SYMBOL_OPENW          =  78, // OPENW
        SYMBOL_OR             =  79, // OR
        SYMBOL_PDL            =  80, // PDL
        SYMBOL_PEEK           =  81, // PEEK
        SYMBOL_PLOT           =  82, // PLOT
        SYMBOL_POKE           =  83, // POKE
        SYMBOL_POS            =  84, // POS
        SYMBOL_PRINT          =  85, // PRINT
        SYMBOL_PTR            =  86, // PTR
        SYMBOL_RATE           =  87, // RATE
        SYMBOL_READ           =  88, // READ
        SYMBOL_REAL           =  89, // Real
        SYMBOL_REM            =  90, // REM
        SYMBOL_RESTORE        =  91, // RESTORE
        SYMBOL_RETURN         =  92, // RETURN
        SYMBOL_RIGHT          =  93, // RIGHT
        SYMBOL_RND            =  94, // RND
        SYMBOL_RUN            =  95, // RUN
        SYMBOL_SAVE           =  96, // SAVE
        SYMBOL_SCREEN         =  97, // SCREEN
        SYMBOL_SGN            =  98, // SGN
        SYMBOL_SIN            =  99, // SIN
        SYMBOL_SMOVE          = 100, // SMOVE
        SYMBOL_SOUND          = 101, // SOUND
        SYMBOL_SPC            = 102, // SPC
        SYMBOL_SQR            = 103, // SQR
        SYMBOL_STEP           = 104, // STEP
        SYMBOL_STOP           = 105, // STOP
        SYMBOL_STR            = 106, // STR
        SYMBOL_STRING         = 107, // String
        SYMBOL_TAB            = 108, // TAB
        SYMBOL_TAN            = 109, // TAN
        SYMBOL_TGAP           = 110, // TGAP
        SYMBOL_THEN           = 111, // THEN
        SYMBOL_TO             = 112, // TO
        SYMBOL_USR            = 113, // USR
        SYMBOL_VAL            = 114, // VAL
        SYMBOL_VDU            = 115, // VDU
        SYMBOL_WRITE          = 116, // WRITE
        SYMBOL_ADDEXP         = 117, // <Add Exp>
        SYMBOL_ANDEXP         = 118, // <And Exp>
        SYMBOL_COMMAND        = 119, // <Command>
        SYMBOL_COMPAREEXP     = 120, // <Compare Exp>
        SYMBOL_CONSTANT       = 121, // <Constant>
        SYMBOL_EXPRESSION     = 122, // <Expression>
        SYMBOL_EXPRESSIONLIST = 123, // <Expression List>
        SYMBOL_IDLIST         = 124, // <ID List>
        SYMBOL_LINES          = 125, // <Lines>
        SYMBOL_MULTEXP        = 126, // <Mult Exp>
        SYMBOL_NEGATEEXP      = 127, // <Negate Exp>
        SYMBOL_NOTEXP         = 128, // <Not Exp>
        SYMBOL_POWEREXP       = 129, // <Power Exp>
        SYMBOL_PRINTLIST      = 130, // <Print List>
        SYMBOL_STATEMENT      = 131, // <Statement>
        SYMBOL_STATEMENTS     = 132, // <Statements>
        SYMBOL_VALUE          = 133, // <Value>
        SYMBOL_VALUELIST      = 134  // <Value List>
    };

    enum RuleConstants : int
    {
        RULE_LINES_LABEL_NEWLINE                  =   0, // <Lines> ::= Label <Statements> NewLine <Lines>
        RULE_LINES_LABEL_NEWLINE2                 =   1, // <Lines> ::= Label <Statements> NewLine
        RULE_LINES_INTEGER_NEWLINE                =   2, // <Lines> ::= Integer <Statements> NewLine <Lines>
        RULE_LINES_INTEGER_NEWLINE2               =   3, // <Lines> ::= Integer <Statements> NewLine
        RULE_LINES_NEWLINE                        =   4, // <Lines> ::= <Statements> NewLine <Lines>
        RULE_LINES_NEWLINE2                       =   5, // <Lines> ::= <Statements> NewLine
        RULE_STATEMENTS_COLON                     =   6, // <Statements> ::= <Statement> ':' <Statements>
        RULE_STATEMENTS                           =   7, // <Statements> ::= <Statement>
        RULE_STATEMENTS_COLON2                    =   8, // <Statements> ::= ':' <Statements>
        RULE_STATEMENTS2                          =   9, // <Statements> ::= 
        RULE_STATEMENT                            =  10, // <Statement> ::= <Command>
        RULE_STATEMENT_FOR_EQ_TO                  =  11, // <Statement> ::= FOR <Value> '=' <Expression> TO <Expression>
        RULE_STATEMENT_FOR_EQ_TO_STEP             =  12, // <Statement> ::= FOR <Value> '=' <Expression> TO <Expression> STEP <Expression>
        RULE_STATEMENT_IF_THEN                    =  13, // <Statement> ::= IF <Expression> THEN <Statement>
        RULE_STATEMENT_IF_THEN2                   =  14, // <Statement> ::= IF <Expression> THEN <Constant>
        RULE_STATEMENT_IF_GOTO                    =  15, // <Statement> ::= IF <Expression> GOTO <Expression List>
        RULE_COMMAND_CIR_COMMA_COMMA              =  16, // <Command> ::= CIR <Expression> ',' <Expression> ',' <Expression>
        RULE_COMMAND_CLS                          =  17, // <Command> ::= CLS
        RULE_COMMAND_CLEAR                        =  18, // <Command> ::= CLEAR
        RULE_COMMAND_CHAR_COMMA                   =  19, // <Command> ::= CHAR <Expression> ',' <Expression>
        RULE_COMMAND_OPENW_STRING                 =  20, // <Command> ::= OPENW String
        RULE_COMMAND_WRITE_COMMA                  =  21, // <Command> ::= WRITE <Expression> ',' <Expression>
        RULE_COMMAND_CLOSEW                       =  22, // <Command> ::= CLOSEW
        RULE_COMMAND_OPENG_STRING                 =  23, // <Command> ::= OPENG String
        RULE_COMMAND_CLOSEG                       =  24, // <Command> ::= CLOSEG
        RULE_COMMAND_CONT                         =  25, // <Command> ::= CONT
        RULE_COMMAND_DEF_FN_EQ                    =  26, // <Command> ::= DEF FN <Value> '=' <Expression>
        RULE_COMMAND_DIM                          =  27, // <Command> ::= DIM <Expression List>
        RULE_COMMAND_DMEM_STRING_COMMA            =  28, // <Command> ::= DMEM String ',' <Expression List>
        RULE_COMMAND_DRAW_COMMA                   =  29, // <Command> ::= DRAW <Expression> ',' <Expression>
        RULE_COMMAND_DRAW_COMMA_COMMA_COMMA       =  30, // <Command> ::= DRAW <Expression> ',' <Expression> ',' <Expression> ',' <Expression>
        RULE_COMMAND_DATA                         =  31, // <Command> ::= DATA
        RULE_COMMAND_END                          =  32, // <Command> ::= END
        RULE_COMMAND_EXIT                         =  33, // <Command> ::= EXIT
        RULE_COMMAND_GOSUB                        =  34, // <Command> ::= GOSUB <Expression List>
        RULE_COMMAND_GOTO                         =  35, // <Command> ::= GOTO <Expression List>
        RULE_COMMAND_INKEY_ID                     =  36, // <Command> ::= INKEY ID
        RULE_COMMAND_INPUT_STRING_SEMI            =  37, // <Command> ::= INPUT String ';' <Expression List>
        RULE_COMMAND_INPUT_ID_LPAREN_RPAREN       =  38, // <Command> ::= INPUT ID '(' <Expression List> ')'
        RULE_COMMAND_INPUT_ID_LPAREN_RPAREN_COMMA =  39, // <Command> ::= INPUT ID '(' <Expression List> ')' ',' <Expression List>
        RULE_COMMAND_INPUT                        =  40, // <Command> ::= INPUT <ID List>
        RULE_COMMAND_LETTER_COMMA_COMMA           =  41, // <Command> ::= LETTER <Value> ',' <Value> ',' <Value>
        RULE_COMMAND_LIST                         =  42, // <Command> ::= LIST <Value List>
        RULE_COMMAND_LMEM_STRING_COMMA            =  43, // <Command> ::= LMEM String ',' <Value>
        RULE_COMMAND_LOAD_STRING                  =  44, // <Command> ::= LOAD String
        RULE_COMMAND_LOADC                        =  45, // <Command> ::= LOADC
        RULE_COMMAND_MOVE_COMMA                   =  46, // <Command> ::= MOVE <Expression> ',' <Expression>
        RULE_COMMAND_NEXT                         =  47, // <Command> ::= NEXT <ID List>
        RULE_COMMAND_NEXT2                        =  48, // <Command> ::= NEXT
        RULE_COMMAND_NEW                          =  49, // <Command> ::= NEW
        RULE_COMMAND_ON_GOTO                      =  50, // <Command> ::= ON <Expression> GOTO <Expression List>
        RULE_COMMAND_ON_GOSUB                     =  51, // <Command> ::= ON <Expression> GOSUB <Expression List>
        RULE_COMMAND_PLOT_COMMA                   =  52, // <Command> ::= PLOT <Expression> ',' <Expression>
        RULE_COMMAND_POKE_COMMA                   =  53, // <Command> ::= POKE <Expression> ',' <Expression>
        RULE_COMMAND_PRINT                        =  54, // <Command> ::= PRINT <Print List>
        RULE_COMMAND_QUESTION                     =  55, // <Command> ::= '?' <Print List>
        RULE_COMMAND_PTR                          =  56, // <Command> ::= PTR <Expression>
        RULE_COMMAND_RATE                         =  57, // <Command> ::= RATE <Expression>
        RULE_COMMAND_READ                         =  58, // <Command> ::= READ <Value List>
        RULE_COMMAND_RESTORE                      =  59, // <Command> ::= RESTORE
        RULE_COMMAND_RETURN                       =  60, // <Command> ::= RETURN
        RULE_COMMAND_RUN                          =  61, // <Command> ::= RUN
        RULE_COMMAND_SAVE_STRING                  =  62, // <Command> ::= SAVE String
        RULE_COMMAND_ID_EQ                        =  63, // <Command> ::= ID '=' <Expression>
        RULE_COMMAND_ID_LPAREN_RPAREN_EQ          =  64, // <Command> ::= ID '(' <Expression List> ')' '=' <Expression>
        RULE_COMMAND_SMOVE_COMMA                  =  65, // <Command> ::= SMOVE <Expression> ',' <Expression>
        RULE_COMMAND_SOUND_COMMA                  =  66, // <Command> ::= SOUND <Expression> ',' <Expression>
        RULE_COMMAND_STOP                         =  67, // <Command> ::= STOP
        RULE_COMMAND_TGAP                         =  68, // <Command> ::= TGAP <Expression>
        RULE_COMMAND_VDU_COMMA                    =  69, // <Command> ::= VDU <Expression> ',' <Expression>
        RULE_COMMAND_VDU_COMMA_COMMA_COMMA        =  70, // <Command> ::= VDU <Expression> ',' <Expression> ',' <Expression> ',' <Expression>
        RULE_COMMAND_VDU                          =  71, // <Command> ::= VDU
        RULE_COMMAND_AND                          =  72, // <Command> ::= AND
        RULE_COMMAND_NOT                          =  73, // <Command> ::= NOT
        RULE_COMMAND_OR                           =  74, // <Command> ::= OR
        RULE_COMMAND_CUR_COMMA                    =  75, // <Command> ::= CUR <Expression> ',' <Expression>
        RULE_COMMAND_INV                          =  76, // <Command> ::= INV <Expression>
        RULE_COMMAND_LNK                          =  77, // <Command> ::= LNK <Expression>
        RULE_COMMAND_MODE                         =  78, // <Command> ::= MODE <Expression>
        RULE_COMMAND_REM                          =  79, // <Command> ::= REM
        RULE_PRINTLIST                            =  80, // <Print List> ::= 
        RULE_PRINTLIST_SEMI                       =  81, // <Print List> ::= ';' <Print List>
        RULE_PRINTLIST_COMMA                      =  82, // <Print List> ::= ',' <Print List>
        RULE_PRINTLIST_COMMA2                     =  83, // <Print List> ::= <Expression> ',' <Print List>
        RULE_PRINTLIST_SEMI2                      =  84, // <Print List> ::= <Expression> ';' <Print List>
        RULE_PRINTLIST2                           =  85, // <Print List> ::= <Expression>
        RULE_PRINTLIST_TAB_LPAREN_RPAREN          =  86, // <Print List> ::= TAB '(' <Expression> ')' <Print List>
        RULE_IDLIST_ID_COMMA                      =  87, // <ID List> ::= ID ',' <ID List>
        RULE_IDLIST_ID                            =  88, // <ID List> ::= ID
        RULE_VALUELIST_COMMA                      =  89, // <Value List> ::= <Value> ',' <Value List>
        RULE_VALUELIST                            =  90, // <Value List> ::= <Value>
        RULE_EXPRESSIONLIST_COMMA                 =  91, // <Expression List> ::= <Expression> ',' <Expression List>
        RULE_EXPRESSIONLIST                       =  92, // <Expression List> ::= <Expression>
        RULE_EXPRESSION_OR                        =  93, // <Expression> ::= <And Exp> OR <Expression>
        RULE_EXPRESSION                           =  94, // <Expression> ::= <And Exp>
        RULE_ANDEXP_AND                           =  95, // <And Exp> ::= <Not Exp> AND <And Exp>
        RULE_ANDEXP                               =  96, // <And Exp> ::= <Not Exp>
        RULE_NOTEXP_NOT                           =  97, // <Not Exp> ::= NOT <Compare Exp>
        RULE_NOTEXP                               =  98, // <Not Exp> ::= <Compare Exp>
        RULE_COMPAREEXP_EQ                        =  99, // <Compare Exp> ::= <Add Exp> '=' <Compare Exp>
        RULE_COMPAREEXP_LTGT                      = 100, // <Compare Exp> ::= <Add Exp> '<>' <Compare Exp>
        RULE_COMPAREEXP_GTLT                      = 101, // <Compare Exp> ::= <Add Exp> '><' <Compare Exp>
        RULE_COMPAREEXP_GT                        = 102, // <Compare Exp> ::= <Add Exp> '>' <Compare Exp>
        RULE_COMPAREEXP_GTEQ                      = 103, // <Compare Exp> ::= <Add Exp> '>=' <Compare Exp>
        RULE_COMPAREEXP_EQGT                      = 104, // <Compare Exp> ::= <Add Exp> '=>' <Compare Exp>
        RULE_COMPAREEXP_LT                        = 105, // <Compare Exp> ::= <Add Exp> '<' <Compare Exp>
        RULE_COMPAREEXP_LTEQ                      = 106, // <Compare Exp> ::= <Add Exp> '<=' <Compare Exp>
        RULE_COMPAREEXP_EQLT                      = 107, // <Compare Exp> ::= <Add Exp> '=<' <Compare Exp>
        RULE_COMPAREEXP                           = 108, // <Compare Exp> ::= <Add Exp>
        RULE_ADDEXP_PLUS                          = 109, // <Add Exp> ::= <Mult Exp> '+' <Add Exp>
        RULE_ADDEXP_MINUS                         = 110, // <Add Exp> ::= <Mult Exp> '-' <Add Exp>
        RULE_ADDEXP                               = 111, // <Add Exp> ::= <Mult Exp>
        RULE_MULTEXP_TIMES                        = 112, // <Mult Exp> ::= <Negate Exp> '*' <Mult Exp>
        RULE_MULTEXP_DIV                          = 113, // <Mult Exp> ::= <Negate Exp> '/' <Mult Exp>
        RULE_MULTEXP                              = 114, // <Mult Exp> ::= <Negate Exp>
        RULE_NEGATEEXP_MINUS                      = 115, // <Negate Exp> ::= '-' <Power Exp>
        RULE_NEGATEEXP                            = 116, // <Negate Exp> ::= <Power Exp>
        RULE_POWEREXP_CARET                       = 117, // <Power Exp> ::= <Power Exp> '^' <Value>
        RULE_POWEREXP                             = 118, // <Power Exp> ::= <Value>
        RULE_VALUE_LPAREN_RPAREN                  = 119, // <Value> ::= '(' <Expression List> ')'
        RULE_VALUE_ID                             = 120, // <Value> ::= ID
        RULE_VALUE_ID_LPAREN_RPAREN               = 121, // <Value> ::= ID '(' <Expression List> ')'
        RULE_VALUE                                = 122, // <Value> ::= <Constant>
        RULE_VALUE_LEN                            = 123, // <Value> ::= LEN <Value>
        RULE_VALUE_ABS                            = 124, // <Value> ::= ABS <Value>
        RULE_VALUE_ASC                            = 125, // <Value> ::= ASC <Value>
        RULE_VALUE_ATN                            = 126, // <Value> ::= ATN <Value>
        RULE_VALUE_CHR_DOLLAR                     = 127, // <Value> ::= CHR '$' <Value>
        RULE_VALUE_COS                            = 128, // <Value> ::= COS <Value>
        RULE_VALUE_EXP                            = 129, // <Value> ::= EXP <Value>
        RULE_VALUE_FRE                            = 130, // <Value> ::= FRE <Value>
        RULE_VALUE_INT                            = 131, // <Value> ::= INT <Value>
        RULE_VALUE_LOG                            = 132, // <Value> ::= LOG <Value>
        RULE_VALUE_MID_DOLLAR                     = 133, // <Value> ::= MID '$' <Value>
        RULE_VALUE_PEEK                           = 134, // <Value> ::= PEEK <Value>
        RULE_VALUE_RIGHT_DOLLAR                   = 135, // <Value> ::= RIGHT '$' <Value>
        RULE_VALUE_LEFT_DOLLAR                    = 136, // <Value> ::= LEFT '$' <Value>
        RULE_VALUE_RND                            = 137, // <Value> ::= RND <Value>
        RULE_VALUE_SGN                            = 138, // <Value> ::= SGN <Value>
        RULE_VALUE_SIN                            = 139, // <Value> ::= SIN <Value>
        RULE_VALUE_SQR                            = 140, // <Value> ::= SQR <Value>
        RULE_VALUE_STR_DOLLAR                     = 141, // <Value> ::= STR '$' <Value>
        RULE_VALUE_TAN                            = 142, // <Value> ::= TAN <Value>
        RULE_VALUE_VAL                            = 143, // <Value> ::= VAL <Value>
        RULE_VALUE_POS                            = 144, // <Value> ::= POS <Value>
        RULE_VALUE_SPC                            = 145, // <Value> ::= SPC <Value>
        RULE_VALUE_PDL                            = 146, // <Value> ::= PDL
        RULE_VALUE_FN                             = 147, // <Value> ::= FN <Value>
        RULE_VALUE_SCREEN_DOLLAR                  = 148, // <Value> ::= SCREEN '$'
        RULE_VALUE_DOT                            = 149, // <Value> ::= DOT
        RULE_VALUE_USR                            = 150, // <Value> ::= USR <Value>
        RULE_CONSTANT_INTEGER                     = 151, // <Constant> ::= Integer
        RULE_CONSTANT_STRING                      = 152, // <Constant> ::= String
        RULE_CONSTANT_REAL                        = 153, // <Constant> ::= Real
        RULE_CONSTANT_LABEL                       = 154  // <Constant> ::= Label
    };

    public class MyParser
    {
        private LALRParser parser;

        public MyParser(string filename)
        {
            FileStream stream = new FileStream(filename,
                                               FileMode.Open, 
                                               FileAccess.Read, 
                                               FileShare.Read);
            Init(stream);
            stream.Close();
        }

        public MyParser(string baseName, string resourceName)
        {
            byte[] buffer = ResourceUtil.GetByteArrayResource(
                System.Reflection.Assembly.GetExecutingAssembly(),
                baseName,
                resourceName);
            MemoryStream stream = new MemoryStream(buffer);
            Init(stream);
            stream.Close();
        }

        public MyParser(Stream stream)
        {
            Init(stream);
        }

        private void Init(Stream stream)
        {
            CGTReader reader = new CGTReader(stream);
            parser = reader.CreateNewParser();
            parser.TrimReductions = false;
            parser.StoreTokens = LALRParser.StoreTokensMode.NoUserObject;

            parser.OnTokenError += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            parser.OnParseError += new LALRParser.ParseErrorHandler(ParseErrorEvent);
        }

        public void Parse(string source)
        {
            NonterminalToken token = parser.Parse(source);
            if (token != null)
            {
                Object obj = CreateObject(token);
                //todo: Use your object any way you like
            }
        }

        private Object CreateObject(Token token)
        {
            if (token is TerminalToken)
                return CreateObjectFromTerminal((TerminalToken)token);
            else
                return CreateObjectFromNonterminal((NonterminalToken)token);
        }

        private Object CreateObjectFromTerminal(TerminalToken token)
        {
            switch (token.Symbol.Id)
            {
                case (int)SymbolConstants.SYMBOL_EOF :
                //(EOF)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ERROR :
                //(Error)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_WHITESPACE :
                //Whitespace
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MINUS :
                //'-'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DOLLAR :
                //'$'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LPAREN :
                //'('
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RPAREN :
                //')'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TIMES :
                //'*'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COMMA :
                //','
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DIV :
                //'/'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COLON :
                //':'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SEMI :
                //';'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_QUESTION :
                //'?'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CARET :
                //'^'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PLUS :
                //'+'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LT :
                //'<'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LTEQ :
                //'<='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LTGT :
                //'<>'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EQ :
                //'='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EQLT :
                //'=<'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EQGT :
                //'=>'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GT :
                //'>'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GTLT :
                //'><'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GTEQ :
                //'>='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ABS :
                //ABS
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_AND :
                //AND
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ASC :
                //ASC
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ATN :
                //ATN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CHAR :
                //CHAR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CHR :
                //CHR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CIR :
                //CIR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CLEAR :
                //CLEAR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CLOSEG :
                //CLOSEG
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CLOSEW :
                //CLOSEW
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CLS :
                //CLS
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CONT :
                //CONT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COS :
                //COS
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CUR :
                //CUR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DATA :
                //DATA
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DEF :
                //DEF
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DIM :
                //DIM
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DMEM :
                //DMEM
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DOT :
                //DOT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DRAW :
                //DRAW
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_END :
                //END
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXIT :
                //EXIT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXP :
                //EXP
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FN :
                //FN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FOR :
                //FOR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FRE :
                //FRE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GOSUB :
                //GOSUB
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GOTO :
                //GOTO
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ID :
                //ID
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_IF :
                //IF
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INKEY :
                //INKEY
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INPUT :
                //INPUT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INT :
                //INT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INTEGER :
                //Integer
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INV :
                //INV
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LABEL :
                //Label
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LEFT :
                //LEFT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LEN :
                //LEN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LETTER :
                //LETTER
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LIST :
                //LIST
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LMEM :
                //LMEM
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LNK :
                //LNK
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LOAD :
                //LOAD
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LOADC :
                //LOADC
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LOG :
                //LOG
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MID :
                //MID
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MODE :
                //MODE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MOVE :
                //MOVE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NEW :
                //NEW
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NEWLINE :
                //NewLine
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NEXT :
                //NEXT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NOT :
                //NOT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ON :
                //ON
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_OPENG :
                //OPENG
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_OPENW :
                //OPENW
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_OR :
                //OR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PDL :
                //PDL
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PEEK :
                //PEEK
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PLOT :
                //PLOT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_POKE :
                //POKE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_POS :
                //POS
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PRINT :
                //PRINT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PTR :
                //PTR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RATE :
                //RATE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_READ :
                //READ
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_REAL :
                //Real
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_REM :
                //REM
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RESTORE :
                //RESTORE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RETURN :
                //RETURN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RIGHT :
                //RIGHT
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RND :
                //RND
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RUN :
                //RUN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SAVE :
                //SAVE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SCREEN :
                //SCREEN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SGN :
                //SGN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SIN :
                //SIN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SMOVE :
                //SMOVE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SOUND :
                //SOUND
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SPC :
                //SPC
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SQR :
                //SQR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STEP :
                //STEP
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STOP :
                //STOP
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STR :
                //STR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STRING :
                //String
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TAB :
                //TAB
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TAN :
                //TAN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TGAP :
                //TGAP
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_THEN :
                //THEN
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TO :
                //TO
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_USR :
                //USR
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VAL :
                //VAL
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VDU :
                //VDU
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_WRITE :
                //WRITE
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ADDEXP :
                //<Add Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ANDEXP :
                //<And Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COMMAND :
                //<Command>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COMPAREEXP :
                //<Compare Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CONSTANT :
                //<Constant>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXPRESSION :
                //<Expression>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXPRESSIONLIST :
                //<Expression List>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_IDLIST :
                //<ID List>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LINES :
                //<Lines>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MULTEXP :
                //<Mult Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NEGATEEXP :
                //<Negate Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NOTEXP :
                //<Not Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_POWEREXP :
                //<Power Exp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PRINTLIST :
                //<Print List>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STATEMENT :
                //<Statement>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STATEMENTS :
                //<Statements>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VALUE :
                //<Value>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VALUELIST :
                //<Value List>
                //todo: Create a new object that corresponds to the symbol
                return null;

            }
            throw new SymbolException("Unknown symbol");
        }

        public Object CreateObjectFromNonterminal(NonterminalToken token)
        {
            switch (token.Rule.Id)
            {
                case (int)RuleConstants.RULE_LINES_LABEL_NEWLINE :
                //<Lines> ::= Label <Statements> NewLine <Lines>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_LINES_LABEL_NEWLINE2 :
                //<Lines> ::= Label <Statements> NewLine
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_LINES_INTEGER_NEWLINE :
                //<Lines> ::= Integer <Statements> NewLine <Lines>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_LINES_INTEGER_NEWLINE2 :
                //<Lines> ::= Integer <Statements> NewLine
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_LINES_NEWLINE :
                //<Lines> ::= <Statements> NewLine <Lines>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_LINES_NEWLINE2 :
                //<Lines> ::= <Statements> NewLine
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENTS_COLON :
                //<Statements> ::= <Statement> ':' <Statements>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENTS :
                //<Statements> ::= <Statement>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENTS_COLON2 :
                //<Statements> ::= ':' <Statements>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENTS2 :
                //<Statements> ::= 
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT :
                //<Statement> ::= <Command>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT_FOR_EQ_TO :
                //<Statement> ::= FOR <Value> '=' <Expression> TO <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT_FOR_EQ_TO_STEP :
                //<Statement> ::= FOR <Value> '=' <Expression> TO <Expression> STEP <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT_IF_THEN :
                //<Statement> ::= IF <Expression> THEN <Statement>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT_IF_THEN2 :
                //<Statement> ::= IF <Expression> THEN <Constant>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STATEMENT_IF_GOTO :
                //<Statement> ::= IF <Expression> GOTO <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CIR_COMMA_COMMA :
                //<Command> ::= CIR <Expression> ',' <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CLS :
                //<Command> ::= CLS
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CLEAR :
                //<Command> ::= CLEAR
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CHAR_COMMA :
                //<Command> ::= CHAR <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_OPENW_STRING :
                //<Command> ::= OPENW String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_WRITE_COMMA :
                //<Command> ::= WRITE <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CLOSEW :
                //<Command> ::= CLOSEW
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_OPENG_STRING :
                //<Command> ::= OPENG String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CLOSEG :
                //<Command> ::= CLOSEG
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CONT :
                //<Command> ::= CONT
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DEF_FN_EQ :
                //<Command> ::= DEF FN <Value> '=' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DIM :
                //<Command> ::= DIM <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DMEM_STRING_COMMA :
                //<Command> ::= DMEM String ',' <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DRAW_COMMA :
                //<Command> ::= DRAW <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DRAW_COMMA_COMMA_COMMA :
                //<Command> ::= DRAW <Expression> ',' <Expression> ',' <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_DATA :
                //<Command> ::= DATA
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_END :
                //<Command> ::= END
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_EXIT :
                //<Command> ::= EXIT
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_GOSUB :
                //<Command> ::= GOSUB <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_GOTO :
                //<Command> ::= GOTO <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INKEY_ID :
                //<Command> ::= INKEY ID
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INPUT_STRING_SEMI :
                //<Command> ::= INPUT String ';' <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INPUT_ID_LPAREN_RPAREN :
                //<Command> ::= INPUT ID '(' <Expression List> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INPUT_ID_LPAREN_RPAREN_COMMA :
                //<Command> ::= INPUT ID '(' <Expression List> ')' ',' <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INPUT :
                //<Command> ::= INPUT <ID List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LETTER_COMMA_COMMA :
                //<Command> ::= LETTER <Value> ',' <Value> ',' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LIST :
                //<Command> ::= LIST <Value List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LMEM_STRING_COMMA :
                //<Command> ::= LMEM String ',' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LOAD_STRING :
                //<Command> ::= LOAD String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LOADC :
                //<Command> ::= LOADC
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_MOVE_COMMA :
                //<Command> ::= MOVE <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_NEXT :
                //<Command> ::= NEXT <ID List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_NEXT2 :
                //<Command> ::= NEXT
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_NEW :
                //<Command> ::= NEW
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_ON_GOTO :
                //<Command> ::= ON <Expression> GOTO <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_ON_GOSUB :
                //<Command> ::= ON <Expression> GOSUB <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_PLOT_COMMA :
                //<Command> ::= PLOT <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_POKE_COMMA :
                //<Command> ::= POKE <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_PRINT :
                //<Command> ::= PRINT <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_QUESTION :
                //<Command> ::= '?' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_PTR :
                //<Command> ::= PTR <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_RATE :
                //<Command> ::= RATE <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_READ :
                //<Command> ::= READ <Value List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_RESTORE :
                //<Command> ::= RESTORE
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_RETURN :
                //<Command> ::= RETURN
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_RUN :
                //<Command> ::= RUN
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_SAVE_STRING :
                //<Command> ::= SAVE String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_ID_EQ :
                //<Command> ::= ID '=' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_ID_LPAREN_RPAREN_EQ :
                //<Command> ::= ID '(' <Expression List> ')' '=' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_SMOVE_COMMA :
                //<Command> ::= SMOVE <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_SOUND_COMMA :
                //<Command> ::= SOUND <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_STOP :
                //<Command> ::= STOP
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_TGAP :
                //<Command> ::= TGAP <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_VDU_COMMA :
                //<Command> ::= VDU <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_VDU_COMMA_COMMA_COMMA :
                //<Command> ::= VDU <Expression> ',' <Expression> ',' <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_VDU :
                //<Command> ::= VDU
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_AND :
                //<Command> ::= AND
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_NOT :
                //<Command> ::= NOT
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_OR :
                //<Command> ::= OR
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_CUR_COMMA :
                //<Command> ::= CUR <Expression> ',' <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_INV :
                //<Command> ::= INV <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_LNK :
                //<Command> ::= LNK <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_MODE :
                //<Command> ::= MODE <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMMAND_REM :
                //<Command> ::= REM
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST :
                //<Print List> ::= 
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST_SEMI :
                //<Print List> ::= ';' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST_COMMA :
                //<Print List> ::= ',' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST_COMMA2 :
                //<Print List> ::= <Expression> ',' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST_SEMI2 :
                //<Print List> ::= <Expression> ';' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST2 :
                //<Print List> ::= <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PRINTLIST_TAB_LPAREN_RPAREN :
                //<Print List> ::= TAB '(' <Expression> ')' <Print List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_IDLIST_ID_COMMA :
                //<ID List> ::= ID ',' <ID List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_IDLIST_ID :
                //<ID List> ::= ID
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUELIST_COMMA :
                //<Value List> ::= <Value> ',' <Value List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUELIST :
                //<Value List> ::= <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPRESSIONLIST_COMMA :
                //<Expression List> ::= <Expression> ',' <Expression List>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPRESSIONLIST :
                //<Expression List> ::= <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPRESSION_OR :
                //<Expression> ::= <And Exp> OR <Expression>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPRESSION :
                //<Expression> ::= <And Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ANDEXP_AND :
                //<And Exp> ::= <Not Exp> AND <And Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ANDEXP :
                //<And Exp> ::= <Not Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_NOTEXP_NOT :
                //<Not Exp> ::= NOT <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_NOTEXP :
                //<Not Exp> ::= <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_EQ :
                //<Compare Exp> ::= <Add Exp> '=' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_LTGT :
                //<Compare Exp> ::= <Add Exp> '<>' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_GTLT :
                //<Compare Exp> ::= <Add Exp> '><' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_GT :
                //<Compare Exp> ::= <Add Exp> '>' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_GTEQ :
                //<Compare Exp> ::= <Add Exp> '>=' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_EQGT :
                //<Compare Exp> ::= <Add Exp> '=>' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_LT :
                //<Compare Exp> ::= <Add Exp> '<' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_LTEQ :
                //<Compare Exp> ::= <Add Exp> '<=' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP_EQLT :
                //<Compare Exp> ::= <Add Exp> '=<' <Compare Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_COMPAREEXP :
                //<Compare Exp> ::= <Add Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ADDEXP_PLUS :
                //<Add Exp> ::= <Mult Exp> '+' <Add Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ADDEXP_MINUS :
                //<Add Exp> ::= <Mult Exp> '-' <Add Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ADDEXP :
                //<Add Exp> ::= <Mult Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_MULTEXP_TIMES :
                //<Mult Exp> ::= <Negate Exp> '*' <Mult Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_MULTEXP_DIV :
                //<Mult Exp> ::= <Negate Exp> '/' <Mult Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_MULTEXP :
                //<Mult Exp> ::= <Negate Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_NEGATEEXP_MINUS :
                //<Negate Exp> ::= '-' <Power Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_NEGATEEXP :
                //<Negate Exp> ::= <Power Exp>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_POWEREXP_CARET :
                //<Power Exp> ::= <Power Exp> '^' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_POWEREXP :
                //<Power Exp> ::= <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_LPAREN_RPAREN :
                //<Value> ::= '(' <Expression List> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_ID :
                //<Value> ::= ID
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_ID_LPAREN_RPAREN :
                //<Value> ::= ID '(' <Expression List> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE :
                //<Value> ::= <Constant>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_LEN :
                //<Value> ::= LEN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_ABS :
                //<Value> ::= ABS <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_ASC :
                //<Value> ::= ASC <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_ATN :
                //<Value> ::= ATN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_CHR_DOLLAR :
                //<Value> ::= CHR '$' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_COS :
                //<Value> ::= COS <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_EXP :
                //<Value> ::= EXP <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_FRE :
                //<Value> ::= FRE <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_INT :
                //<Value> ::= INT <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_LOG :
                //<Value> ::= LOG <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_MID_DOLLAR :
                //<Value> ::= MID '$' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_PEEK :
                //<Value> ::= PEEK <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_RIGHT_DOLLAR :
                //<Value> ::= RIGHT '$' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_LEFT_DOLLAR :
                //<Value> ::= LEFT '$' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_RND :
                //<Value> ::= RND <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_SGN :
                //<Value> ::= SGN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_SIN :
                //<Value> ::= SIN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_SQR :
                //<Value> ::= SQR <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_STR_DOLLAR :
                //<Value> ::= STR '$' <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_TAN :
                //<Value> ::= TAN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_VAL :
                //<Value> ::= VAL <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_POS :
                //<Value> ::= POS <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_SPC :
                //<Value> ::= SPC <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_PDL :
                //<Value> ::= PDL
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_FN :
                //<Value> ::= FN <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_SCREEN_DOLLAR :
                //<Value> ::= SCREEN '$'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_DOT :
                //<Value> ::= DOT
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VALUE_USR :
                //<Value> ::= USR <Value>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CONSTANT_INTEGER :
                //<Constant> ::= Integer
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CONSTANT_STRING :
                //<Constant> ::= String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CONSTANT_REAL :
                //<Constant> ::= Real
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CONSTANT_LABEL :
                //<Constant> ::= Label
                //todo: Create a new object using the stored tokens.
                return null;

            }
            throw new RuleException("Unknown rule");
        }

        private void TokenErrorEvent(LALRParser parser, TokenErrorEventArgs args)
        {
            string message = "Token error with input: '"+args.Token.ToString()+"'";
            //todo: Report message to UI?
        }

        private void ParseErrorEvent(LALRParser parser, ParseErrorEventArgs args)
        {
            string message = "Parse error caused by token: '"+args.UnexpectedToken.ToString()+"'";
            //todo: Report message to UI?
        }

    }
}
