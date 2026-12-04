namespace Nolipate.Core
{
    // ============================================================
    // Nodos del árbol de análisis (sección 15.2)
    // ============================================================

    /// <summary>&lt;TIRADA&gt; ::= DADO &lt;ACCION&gt; | BONO &lt;ACCION&gt;</summary>
    public class NodoTirada
    {
        public Token Recurso { get; set; } = null!;
        public bool EsPaso { get; set; }
        public Token? Ficha { get; set; }
        public Token? Origen { get; set; }
        public Token? Operador { get; set; }
        public Token? Destino { get; set; }
        public Token? Anotacion { get; set; }

        public bool EsBono => Recurso.Tipo == TipoToken.BONO;

        /// <summary>Valor numérico del recurso: 1-6 para el dado, 10 o 20 para el bono.</summary>
        public int ValorRecurso => int.Parse(Recurso.Lexema.Substring(1));

        /// <summary>Texto canónico de la tirada, tal como se guarda en la bitácora.</summary>
        public string Texto => EsPaso
            ? $"{Recurso.Lexema} *"
            : $"{Recurso.Lexema} {Ficha!.Lexema} {Origen!.Lexema}{Operador!.Lexema}{Destino!.Lexema}{Anotacion?.Lexema}";

        /// <summary>Derivación resumida que se muestra en el panel de análisis.</summary>
        public string Derivacion => $"<TIRADA> → {Recurso.Tipo} {(EsPaso ? "PASO" : "<MOVIMIENTO>")}";

        public override string ToString() => Texto;
    }

    /// <summary>&lt;TURNO&gt; ::= COLOR &lt;TIRADA&gt; &lt;MAS_TIRADAS&gt;</summary>
    public class NodoTurno
    {
        public Token Color { get; set; } = null!;
        public List<NodoTirada> Tiradas { get; } = new();
    }

    /// <summary>&lt;RONDA&gt; ::= RONDA &lt;TURNO&gt; &lt;MAS_TURNOS&gt;</summary>
    public class NodoRonda
    {
        public Token Numero { get; set; } = null!;
        public List<NodoTurno> Turnos { get; } = new();
    }

    /// <summary>&lt;REGISTRO&gt; ::= &lt;RONDA&gt; &lt;MAS_RONDAS&gt; &lt;CIERRE_OPC&gt;</summary>
    public class NodoRegistro
    {
        public List<NodoRonda> Rondas { get; } = new();

        /// <summary>Color declarado en el cierre "# color", o null si el registro es parcial.</summary>
        public Token? Cierre { get; set; }
    }

    /// <summary>Lo que el jugador puede escribir en la caja de jugada: una tirada o el cierre.</summary>
    public class NodoEntrada
    {
        public NodoTirada? Tirada { get; set; }
        public Token? CierreColor { get; set; }

        public string Derivacion => Tirada?.Derivacion ?? "<CIERRE_OPC> → CIERRE COLOR";
    }

    public class ResultadoSintactico<T> where T : class
    {
        public bool EsValido { get; set; }
        public T? Arbol { get; set; }
        public string MensajeError { get; set; } = string.Empty;
        public int PosicionError { get; set; }
    }

    public class SintacticoException : Exception
    {
        public SintacticoException(string mensaje, int posicion) : base(mensaje)
        {
            Posicion = posicion;
        }

        public int Posicion { get; }
    }

    // ============================================================
    // M3 · Análisis sintáctico descendente recursivo LL(1) (sección 15)
    // ============================================================
    public class M3_Sintactico
    {
        private readonly List<Token> _tokens;
        private int _indice;

        public M3_Sintactico(List<Token> tokens)
        {
            _tokens = tokens is { Count: > 0 } ? tokens : new List<Token> { new(TipoToken.EOF, "", 1) };
        }

        private Token Actual => _tokens[Math.Min(_indice, _tokens.Count - 1)];

        /// <summary>Analiza una jugada escrita en la interfaz desde &lt;TIRADA&gt;.</summary>
        public ResultadoSintactico<NodoTirada> AnalizarTirada() =>
            Ejecutar(() => Tirada());

        /// <summary>
        /// Analiza lo que se escribe en la caja de jugada: una &lt;TIRADA&gt; o el cierre
        /// "CIERRE COLOR" (los conjuntos PRIMERO son disjuntos: {DADO, BONO} y {CIERRE}).
        /// </summary>
        public ResultadoSintactico<NodoEntrada> AnalizarEntrada() =>
            Ejecutar(() =>
            {
                if (Actual.Tipo == TipoToken.CIERRE)
                {
                    Avanzar();
                    return new NodoEntrada { CierreColor = Esperar(TipoToken.COLOR, "un COLOR después de «#» (A, Z, R o V)") };
                }
                return new NodoEntrada { Tirada = Tirada() };
            });

        /// <summary>Analiza la bitácora completa desde &lt;REGISTRO&gt;.</summary>
        public ResultadoSintactico<NodoRegistro> AnalizarRegistro() =>
            Ejecutar(() =>
            {
                var registro = new NodoRegistro();
                registro.Rondas.Add(Ronda());
                while (Actual.Tipo == TipoToken.RONDA)          // <MAS_RONDAS>
                    registro.Rondas.Add(Ronda());

                if (Actual.Tipo == TipoToken.CIERRE)            // <CIERRE_OPC>
                {
                    Avanzar();
                    registro.Cierre = Esperar(TipoToken.COLOR, "un COLOR después de «#» (A, Z, R o V)");
                }
                return registro;
            });

        private ResultadoSintactico<T> Ejecutar<T>(Func<T> regla) where T : class
        {
            _indice = 0;
            var r = new ResultadoSintactico<T>();
            try
            {
                T arbol = regla();
                if (Actual.Tipo != TipoToken.EOF)
                    throw new SintacticoException(
                        $"Error sintáctico: sobra «{Actual.Lexema}» después de la jugada (posición {Actual.Posicion}).",
                        Actual.Posicion);

                r.EsValido = true;
                r.Arbol = arbol;
            }
            catch (SintacticoException ex)
            {
                r.EsValido = false;
                r.MensajeError = ex.Message;
                r.PosicionError = ex.Posicion;
            }
            return r;
        }

        // <RONDA> ::= RONDA <TURNO> <MAS_TURNOS>
        private NodoRonda Ronda()
        {
            var ronda = new NodoRonda { Numero = Esperar(TipoToken.RONDA, "un número de RONDA (ej. 1.)") };
            ronda.Turnos.Add(Turno());
            while (Actual.Tipo == TipoToken.COLOR)               // <MAS_TURNOS>
                ronda.Turnos.Add(Turno());
            return ronda;
        }

        // <TURNO> ::= COLOR <TIRADA> <MAS_TIRADAS>
        private NodoTurno Turno()
        {
            var turno = new NodoTurno { Color = Esperar(TipoToken.COLOR, "un COLOR (A, Z, R o V)") };
            turno.Tiradas.Add(Tirada());
            while (Actual.Tipo is TipoToken.DADO or TipoToken.BONO)   // <MAS_TIRADAS>
                turno.Tiradas.Add(Tirada());
            return turno;
        }

        // <TIRADA> ::= DADO <ACCION> | BONO <ACCION>
        private NodoTirada Tirada()
        {
            if (Actual.Tipo is not (TipoToken.DADO or TipoToken.BONO))
                throw Falta("DADO (d1 a d6) o BONO (b10, b20) al inicio de la jugada");

            var nodo = new NodoTirada { Recurso = Actual };
            Avanzar();
            Accion(nodo);
            return nodo;
        }

        // <ACCION> ::= <MOVIMIENTO> | PASO
        private void Accion(NodoTirada nodo)
        {
            if (Actual.Tipo == TipoToken.PASO)
            {
                nodo.EsPaso = true;
                Avanzar();
                return;
            }
            if (Actual.Tipo != TipoToken.FICHA)
                throw Falta("FICHA (ej. A1) o PASO (*) después del recurso");
            Movimiento(nodo);
        }

        // <MOVIMIENTO> ::= FICHA <ORIGEN> OPERADOR <DESTINO> <ANOTACION_OPC>
        private void Movimiento(NodoTirada nodo)
        {
            nodo.Ficha = Esperar(TipoToken.FICHA, "FICHA (ej. A1)");

            // <ORIGEN> ::= CASILLA | PASILLO | CASA
            if (Actual.Tipo is not (TipoToken.CASILLA or TipoToken.PASILLO or TipoToken.CASA))
                throw Falta("el origen: CASILLA, PASILLO o CASA");
            nodo.Origen = Actual;
            Avanzar();

            nodo.Operador = Esperar(TipoToken.OPERADOR, "OPERADOR («-», «x» o «=»)");

            // <DESTINO> ::= CASILLA | PASILLO | META | CASA
            if (Actual.Tipo is not (TipoToken.CASILLA or TipoToken.PASILLO or TipoToken.META or TipoToken.CASA))
                throw Falta("CASILLA, PASILLO, META o CASA");
            nodo.Destino = Actual;
            Avanzar();

            // <ANOTACION_OPC> ::= BARRERA | ε
            if (Actual.Tipo == TipoToken.BARRERA)
            {
                nodo.Anotacion = Actual;
                Avanzar();
            }
        }

        private Token Esperar(TipoToken tipo, string descripcion)
        {
            if (Actual.Tipo != tipo)
                throw Falta(descripcion);
            Token t = Actual;
            Avanzar();
            return t;
        }

        private SintacticoException Falta(string esperado)
        {
            string encontrado = Actual.Tipo == TipoToken.EOF
                ? "el final de la jugada"
                : $"«{Actual.Lexema}»";
            return new SintacticoException(
                $"Error sintáctico: se esperaba {esperado}, pero se encontró {encontrado} (posición {Actual.Posicion}).",
                Actual.Posicion);
        }

        private void Avanzar()
        {
            if (_indice < _tokens.Count - 1)
                _indice++;
        }
    }
}
