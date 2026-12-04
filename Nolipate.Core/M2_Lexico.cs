using System.Text.RegularExpressions;

namespace Nolipate.Core
{
    /// <summary>Las 13 categorías léxicas (terminales T de la gramática, sección 14).</summary>
    public enum TipoToken
    {
        RONDA,      // 12.
        COLOR,      // A Z R V
        DADO,       // d1 a d6
        BONO,       // b10 b20
        FICHA,      // A1 a V4
        CASILLA,    // 1 a 68
        PASILLO,    // p1 a p7
        CASA,       // c
        META,       // m
        OPERADOR,   // - x =
        PASO,       // *
        BARRERA,    // !
        CIERRE,     // #
        EOF
    }

    public class Token
    {
        public Token(TipoToken tipo, string lexema, int posicion)
        {
            Tipo = tipo;
            Lexema = lexema;
            Posicion = posicion;
        }

        public TipoToken Tipo { get; }
        public string Lexema { get; }

        /// <summary>Columna (base 1) donde empieza el lexema.</summary>
        public int Posicion { get; }

        public override string ToString() => $"<{Tipo}, '{Lexema}', pos {Posicion}>";
    }

    public class ResultadoLexico
    {
        public bool EsValido { get; set; } = true;
        public List<Token> Tokens { get; } = new();
        public string MensajeError { get; set; } = string.Empty;
        public int PosicionError { get; set; }

        /// <summary>Resumen para el panel de análisis: "5 tokens: DADO FICHA CASILLA OPERADOR CASILLA".</summary>
        public string Resumen
        {
            get
            {
                var visibles = Tokens.Where(t => t.Tipo != TipoToken.EOF).ToList();
                string palabra = visibles.Count == 1 ? "token" : "tokens";
                return $"{visibles.Count} {palabra}: {string.Join(" ", visibles.Select(t => t.Tipo))}";
            }
        }
    }

    /// <summary>
    /// M2 · Análisis léxico. Implementa el AFD de la figura 10 con expresiones regulares:
    /// primero se toma el lexema más largo que puede formarse desde q0 (como hace el AFD hasta
    /// encontrar un símbolo que no continúa el lexema) y después se decide en qué estado de
    /// aceptación terminó. Si no terminó en ninguno, el lexema es un error léxico; así «69» se
    /// rechaza completo en lugar de dividirse en 6 y 9, y «d7», «p8», «A5» o «b15» también.
    /// </summary>
    public class M2_Lexico
    {
        // Forma de un lexema candidato (cierre del AFD sin decidir aceptación).
        private static readonly Regex Lexema = new(
            @"\G(?:[0-9]+\.?|[db][0-9]*|p[0-9]*|[AZRV][0-9]*|[cm]|[-x=!*#.])",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Expresiones regulares de cada token (tabla de la sección 14). El orden importa:
        // FICHA antes que COLOR, y RONDA antes que CASILLA.
        private static readonly (TipoToken Tipo, Regex Patron)[] Patrones =
        {
            (TipoToken.RONDA,    Crear(@"[1-9][0-9]*\.")),
            (TipoToken.FICHA,    Crear(@"[AZRV][1-4]")),
            (TipoToken.COLOR,    Crear(@"[AZRV]")),
            (TipoToken.DADO,     Crear(@"d[1-6]")),
            (TipoToken.BONO,     Crear(@"b(?:10|20)")),
            (TipoToken.PASILLO,  Crear(@"p[1-7]")),
            (TipoToken.CASILLA,  Crear(@"[1-9]|[1-5][0-9]|6[0-8]")),
            (TipoToken.CASA,     Crear(@"c")),
            (TipoToken.META,     Crear(@"m")),
            (TipoToken.OPERADOR, Crear(@"-|x|=")),
            (TipoToken.BARRERA,  Crear(@"!")),
            (TipoToken.PASO,     Crear(@"\*")),
            (TipoToken.CIERRE,   Crear(@"#")),
        };

        private readonly string _fuente;

        public M2_Lexico(string fuente)
        {
            _fuente = fuente ?? string.Empty;
        }

        public ResultadoLexico Analizar()
        {
            var resultado = new ResultadoLexico();
            int i = 0;

            while (i < _fuente.Length)
            {
                char actual = _fuente[i];

                // Separadores: espacio, tabulación y saltos de línea.
                if (actual == ' ' || actual == '\t' || actual == '\r' || actual == '\n')
                {
                    i++;
                    continue;
                }

                if (!Constantes.Alfabeto.Contains(actual))
                    return Error(resultado, i + 1,
                        $"Error léxico: el símbolo «{actual}» no pertenece al alfabeto de NLPT (posición {i + 1}).");

                Match m = Lexema.Match(_fuente, i);
                string lexema = m.Success && m.Length > 0 ? m.Value : actual.ToString();

                TipoToken? tipo = Clasificar(lexema);
                if (tipo == null)
                    return Error(resultado, i + 1, MensajeLexemaInvalido(lexema, i + 1));

                resultado.Tokens.Add(new Token(tipo.Value, lexema, i + 1));
                i += lexema.Length;
            }

            resultado.Tokens.Add(new Token(TipoToken.EOF, string.Empty, _fuente.Length + 1));
            return resultado;
        }

        private static TipoToken? Clasificar(string lexema)
        {
            foreach (var (tipo, patron) in Patrones)
                if (patron.IsMatch(lexema))
                    return tipo;
            return null;
        }

        private static string MensajeLexemaInvalido(string lexema, int pos)
        {
            string pista = lexema[0] switch
            {
                'd' => " El dado va de d1 a d6.",
                'b' => " Los bonos son b10 o b20.",
                'p' => " El pasillo va de p1 a p7.",
                'A' or 'Z' or 'R' or 'V' => " Las fichas van del 1 al 4 (ej. A1).",
                '.' => " El punto solo se usa después del número de ronda (ej. 12.).",
                _ when char.IsDigit(lexema[0]) => " Las casillas van del 1 al 68.",
                _ => string.Empty
            };
            return $"Error léxico: «{lexema}» no es un token válido (posición {pos}).{pista}";
        }

        private static ResultadoLexico Error(ResultadoLexico r, int pos, string mensaje)
        {
            r.EsValido = false;
            r.PosicionError = pos;
            r.MensajeError = mensaje;
            return r;
        }

        private static Regex Crear(string patron) =>
            new($"^(?:{patron})$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    }
}
