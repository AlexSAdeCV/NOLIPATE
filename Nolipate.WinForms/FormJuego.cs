using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>
    /// M1 · Pantalla de juego (figura 2). El formulario solo recibe texto y muestra resultados:
    /// todas las decisiones pertenecen al núcleo (<see cref="Interprete"/>).
    /// Los controles están en FormJuego.Designer.cs (editable en el diseñador de Visual Studio).
    /// </summary>
    internal sealed partial class FormJuego : Form
    {
        private static readonly SizeF Diseno = new(1024, 590);
        private static readonly float[] YTarjetas = { 68, 268, 365, 467 };

        private readonly Escalador _esc;
        private readonly ConfiguracionPartida _config;
        private readonly Dictionary<char, TarjetaJugador> _tarjetas;
        private readonly Interprete _interprete;
        private int _version;
        private FormPruebas? _pruebas;
        private bool _victoriaMostrada;

        /// <summary>Constructor para el diseñador de Visual Studio (partida de ejemplo con 4 jugadores).</summary>
        public FormJuego() : this(new ConfiguracionPartida(Constantes.Colores.ToList(),
            Constantes.Colores.ToDictionary(c => c, Constantes.NombreColor))) { }

        public FormJuego(ConfiguracionPartida config)
        {
            InitializeComponent();
            Icon = Tema.CrearIcono();

            _config = config;
            _interprete = new Interprete(config.Colores);
            _tarjetas = new Dictionary<char, TarjetaJugador>
            {
                ['A'] = tarjetaA, ['Z'] = tarjetaZ, ['R'] = tarjetaR, ['V'] = tarjetaV
            };

            _esc = new Escalador(this, Diseno);
            _esc.RegistrarControles(this);
            FormMenu.DimensionarVentana(this, Diseno);

            caja.Click += (_, _) => entrada.Focus();
            entrada.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Jugar();
                }
            };
            btnJugar.Click += (_, _) => Jugar();
            btnAyuda.Click += (_, _) => FormAyuda.Notacion(this);
            btnDeshacer.Click += (_, _) => Deshacer();
            btnExportar.Click += (_, _) => Exportar();
            btnSalir.Click += (_, _) => Salir();

            _esc.Aplicado += AlEscalar;
            Resize += (_, _) => _esc.Aplicar();
            Load += (_, _) =>
            {
                _esc.Aplicar();
                Refrescar();
                MostrarInicio();
            };
            Shown += (_, _) =>
            {
                entrada.Focus();
                if (Environment.GetEnvironmentVariable("NOLIPATE_PRUEBAS") == "1") AbrirPruebas();
            };
            KeyDown += AlPresionarTecla;
        }

        protected override void OnPaintBackground(PaintEventArgs e) => Tema.PintarFondo(e.Graphics, ClientRectangle);

        /// <summary>true si la ventana se cerró para volver al menú (Salir o Nueva partida).</summary>
        public bool VolverAlMenu { get; private set; }

        public ConfiguracionPartida Configuracion => _config;

        private void AlEscalar()
        {
            int pad = (int)(10 * _esc.Escala);
            entrada.SetBounds(pad, (caja.Height - entrada.Height) / 2, caja.Width - 2 * pad, entrada.Height);
            bitacora.AjustarAlto();
            CargarBitacora();
        }

        // =====================================================================
        // Ciclo de una jugada: consultar → escribir → comprobar → responder
        // =====================================================================

        private void Jugar()
        {
            string texto = entrada.Text.Trim();
            if (texto.Length == 0)
            {
                entrada.Focus();
                return;
            }

            // Si hay una animación en curso se completa antes de procesar la siguiente jugada.
            tablero.TerminarAnimacion();

            var r = _interprete.ProcesarJugada(texto, _version);
            MostrarAnalisis(r);

            if (r.Atrasada)
            {
                Refrescar();
                return;
            }

            if (!r.Aceptada)
            {
                SeleccionarError(r.PosicionError);
                return;
            }

            entrada.Clear();
            var estado = _interprete.ConsultarEstado();
            _version = estado.Version;
            ActualizarBarra(estado);
            ActualizarTarjetas(estado);
            CargarBitacora();
            btnDeshacer.Enabled = _interprete.PuedeDeshacer;

            tablero.FichaResaltada = r.Ficha;
            tablero.CaminoResaltado = r.Ruta.ToList();
            if (r.Ficha != null) tablero.ColorCamino = r.Ficha[0];

            void AlTerminarMovimiento()
            {
                ActualizarDado(_interprete.ConsultarEstado(), animar: r.NuevoDado);
                if (r.Ganador.HasValue) BeginInvoke(MostrarVictoria);
            }

            if (r.Ficha != null && r.Ruta.Count >= 2)
                tablero.Animar(r.Ficha, r.Ruta, estado.Fichas, AlTerminarMovimiento);
            else
            {
                tablero.MostrarFichas(estado.Fichas);
                AlTerminarMovimiento();
            }
            entrada.Focus();
        }

        private void MostrarAnalisis(ResultadoJugada r)
        {
            filaLexico.Mostrar(r.Lexico.Exito, SinPrefijo(r.Lexico.Detalle));
            filaSintactico.Mostrar(r.Sintactico.Exito, SinPrefijo(r.Sintactico.Detalle));
            filaSemantico.Mostrar(r.Semantico.Exito, SinPrefijo(r.Semantico.Detalle));

            if (r.Aceptada)
                resultado.Mostrar("Resultado:", r.Mensaje, false);
            else if (r.Atrasada)
                resultado.Mostrar("Entrada atrasada:", r.Mensaje, true);
            else
            {
                string fase = r.FaseFallida switch
                {
                    Fase.Lexica => "léxico",
                    Fase.Sintactica => "sintáctico",
                    _ => "semántico"
                };
                resultado.Mostrar($"Resultado: error {fase}",
                    $"{SinPrefijo(r.Mensaje)} Corrige la jugada: el tablero, el turno y el dado no cambiaron.", true);
            }
        }

        private static string SinPrefijo(string s)
        {
            foreach (var p in new[] { "Error léxico: ", "Error sintáctico: ", "Error semántico: " })
                if (s.StartsWith(p))
                {
                    string resto = s.Substring(p.Length);
                    return resto.Length > 0 ? char.ToUpper(resto[0]) + resto.Substring(1) : resto;
                }
            return s;
        }

        private void SeleccionarError(int? posicion)
        {
            entrada.Focus();
            if (posicion is not int pos || pos < 1 || pos > entrada.Text.Length + 1)
            {
                entrada.SelectAll();
                return;
            }
            int inicio = Math.Min(pos - 1, entrada.Text.Length);
            int fin = inicio;
            while (fin < entrada.Text.Length && entrada.Text[fin] != ' ') fin++;
            entrada.Select(inicio, fin - inicio);
        }

        private void Deshacer()
        {
            tablero.TerminarAnimacion();
            if (!_interprete.Deshacer())
            {
                resultado.Mostrar("Deshacer:", "No hay ninguna jugada que deshacer.", true);
                return;
            }
            _victoriaMostrada = false;
            Refrescar();
            var e = _interprete.ConsultarEstado();
            string recurso = e.BonoPendiente.HasValue ? $"el bono b{e.BonoPendiente}" : $"el dado d{e.DadoPublicado}";
            LimpiarAnalisis();
            resultado.Mostrar("Resultado:", $"Se deshizo la última jugada. Se restauró el tablero y {recurso}; no se lanzó otro dado.", false);
        }

        private void Exportar()
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Exportar bitácora",
                Filter = "Archivo de texto (*.txt)|*.txt",
                FileName = $"bitacora_nolipate_{DateTime.Now:yyyyMMdd_HHmm}.txt",
                OverwritePrompt = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                _interprete.ExportarHistorial(dlg.FileName);
                resultado.Mostrar("Exportar:", $"Bitácora guardada en {dlg.FileName}", false);
            }
            catch (Exception ex)
            {
                resultado.Mostrar("Exportar:", $"No se pudo guardar el archivo: {ex.Message}", true);
            }
        }

        private void Salir()
        {
            var r = MessageBox.Show(this, "¿Salir de la partida y volver al menú?\nLa bitácora que no hayas exportado se perderá.",
                "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (r != DialogResult.Yes) return;
            VolverAlMenu = true;
            Close();
        }

        private void MostrarVictoria()
        {
            if (_victoriaMostrada) return;
            var e = _interprete.ConsultarEstado();
            if (!e.Ganador.HasValue) return;
            _victoriaMostrada = true;

            using var v = new FormVictoria(e.Ganador.Value, NombreDe(e.Ganador.Value), e.RondaActual, _interprete.Estadisticas, _esc.Escala);
            v.ExportarSolicitado += Exportar;
            v.BitacoraSolicitada += () => FormAyuda.MostrarTexto(this, "Bitácora de la partida", _interprete.TextoRegistro(), monoespaciado: true);
            if (FormVictoria.MostrarSobre(this, v) == DialogResult.Retry)
            {
                VolverAlMenu = true;
                Close();
            }
        }

        // =====================================================================
        // Refresco de la pantalla a partir de ConsultarEstado()
        // =====================================================================

        private void Refrescar()
        {
            var e = _interprete.ConsultarEstado();
            _version = e.Version;
            tablero.Participantes = new HashSet<char>(e.Jugadores);
            tablero.FichaResaltada = null;
            tablero.CaminoResaltado = new List<string>();
            tablero.MostrarFichas(e.Fichas);
            ActualizarBarra(e);
            ActualizarTarjetas(e);
            ActualizarDado(e, animar: false);
            CargarBitacora();
            btnDeshacer.Enabled = _interprete.PuedeDeshacer;
        }

        private void MostrarInicio()
        {
            var e = _interprete.ConsultarEstado();
            LimpiarAnalisis();
            resultado.Mostrar("Resultado:",
                $"Partida iniciada. Turno de {NombreDe(e.ColorActivo)} ({Constantes.NombreColor(e.ColorActivo).ToLowerInvariant()}). " +
                "Todas las fichas están en casa: se necesita un 5 para salir.", false);
            if (e.DadoPublicado is int d) dado.Lanzar(d, () => ActualizarDado(_interprete.ConsultarEstado(), false));
        }

        private void LimpiarAnalisis()
        {
            filaLexico.Mostrar(null, "Esperando jugada");
            filaSintactico.Mostrar(null, "Esperando jugada");
            filaSemantico.Mostrar(null, "Esperando jugada");
        }

        private void ActualizarBarra(M5_Estado e)
        {
            lblRonda.Text = $"Ronda {e.RondaActual}";
            if (e.Ganador.HasValue)
            {
                lblTurno.Text = $"Ganó:  {Constantes.NombreColor(e.Ganador.Value).ToUpperInvariant()}";
                lblInfo.Text = $"Registro cerrado con # {e.Ganador.Value}";
                return;
            }
            lblTurno.Text = $"Turno de:  {Constantes.NombreColor(e.ColorActivo).ToUpperInvariant()}";
            string bono = e.BonoPendiente.HasValue ? $"b{e.BonoPendiente}" : "—";
            lblInfo.Text = $"Seises seguidos: {e.SeisesConsecutivos}    Bono pendiente: {bono}    Tirada extra: {(e.TiradaExtra ? "sí" : "no")}";
        }

        private void ActualizarTarjetas(M5_Estado e)
        {
            foreach (var t in _tarjetas.Values) t.Visible = false;
            for (int i = 0; i < e.Jugadores.Count; i++)
            {
                char c = e.Jugadores[i];
                var t = _tarjetas[c];
                _esc.Colocar(t, 22, YTarjetas[i], 143, 54);
                _esc.AplicarUno(t);
                t.Actualizar(c, NombreDe(c), e.FichasEnMeta(c), !e.Ganador.HasValue && e.ColorActivo == c, e.Ganador == c);
                t.Visible = true;
            }
        }

        private void ActualizarDado(M5_Estado e, bool animar)
        {
            if (e.Ganador.HasValue)
            {
                dado.Mostrar(null, "—");
                lblPublicado.Text = "partida terminada";
            }
            else if (e.BonoPendiente.HasValue)
            {
                dado.Mostrar(null, $"b{e.BonoPendiente}");
                lblPublicado.Text = "bono pendiente";
            }
            else if (e.DadoPublicado is int d)
            {
                if (animar)
                {
                    lblPublicado.Text = "lanzando…";
                    dado.Lanzar(d, () => lblPublicado.Text = $"publicado: {d}");
                }
                else
                {
                    dado.Mostrar(d);
                    lblPublicado.Text = $"publicado: {d}";
                }
            }
        }

        private void CargarBitacora()
        {
            int ancho = bitacora.CaracteresPorLinea() - 11;   // espacio para «◄ última»
            var lineas = new List<LineaBitacora>();
            var rondas = _interprete.BitacoraAgrupada();

            for (int ri = 0; ri < rondas.Count; ri++)
            {
                var (numero, turnos) = rondas[ri];
                string prefijo = $"{numero}.".PadRight(4);
                string sangria = new(' ', prefijo.Length);
                string actual = prefijo;
                bool vacia = true;          // la línea solo tiene el número de ronda o la sangría
                int turnosEnLinea = 0;

                void Cortar(bool ultima, string siguiente)
                {
                    lineas.Add(new LineaBitacora(actual, ultima));
                    actual = siguiente;
                    vacia = true;
                    turnosEnLinea = 0;
                }

                for (int ti = 0; ti < turnos.Count; ti++)
                {
                    bool esUltimo = ri == rondas.Count - 1 && ti == turnos.Count - 1 && !_interprete.Cierre.HasValue;
                    var (color, tiradas) = turnos[ti];
                    var partes = new List<string> { $"{color} {tiradas[0]}" };
                    partes.AddRange(tiradas.Skip(1));
                    string turno = string.Join(" ", partes);

                    // Dos turnos por línea; el último turno va en su propia línea, marcado en rojo.
                    if (!vacia && (turnosEnLinea >= 2 || actual.Length + 3 + turno.Length > ancho || esUltimo))
                        Cortar(false, sangria);

                    // Un turno muy largo (bonos encadenados) se reparte en varias líneas.
                    for (int pi = 0; pi < partes.Count; pi++)
                    {
                        string sep = vacia ? "" : (pi == 0 ? "   " : " ");
                        if (!vacia && actual.Length + sep.Length + partes[pi].Length > ancho)
                        {
                            Cortar(false, sangria + "  ");
                            sep = "";
                        }
                        actual += sep + partes[pi];
                        vacia = false;
                    }
                    turnosEnLinea++;

                    if (esUltimo) Cortar(true, sangria);
                }
                if (!vacia) lineas.Add(new LineaBitacora(actual, false));
            }

            if (_interprete.Cierre is char ganador)
                lineas.Add(new LineaBitacora($"# {ganador}", true));
            bitacora.Cargar(lineas);
        }

        private string NombreDe(char color) =>
            _config.Nombres.TryGetValue(color, out var n) && !string.IsNullOrWhiteSpace(n) ? n : Constantes.NombreColor(color);

        // =====================================================================
        // Panel de pruebas controladas (Ctrl + Shift + D)
        // =====================================================================

        private void AlPresionarTecla(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.D)
            {
                e.SuppressKeyPress = true;
                AbrirPruebas();
            }
        }

        private void AbrirPruebas()
        {
            if (_pruebas == null || _pruebas.IsDisposed)
                _pruebas = new FormPruebas(this);
            _pruebas.Show(this);
            _pruebas.Activate();
        }

        internal void ForzarDado(int valor)
        {
            tablero.TerminarAnimacion();
            if (!_interprete.ForzarDadoPublicado(valor))
            {
                resultado.Mostrar("Prueba controlada:", "No se puede forzar el dado ahora (hay un bono pendiente o la partida terminó).", true);
                return;
            }
            Refrescar();
            resultado.Mostrar("Prueba controlada:", $"Dado publicado reemplazado por d{valor}.", false);
        }

        internal void CargarEscenario(Escenario escenario)
        {
            tablero.TerminarAnimacion();
            var estado = new M5_Estado(escenario.Colores);
            escenario.Preparar(estado);
            _interprete.CargarEstado(estado, escenario.Dado);
            _victoriaMostrada = false;
            Refrescar();
            LimpiarAnalisis();
            resultado.Mostrar($"Escenario: {escenario.Nombre}", escenario.Indicacion, false);
            entrada.Focus();
        }

        internal Interprete Interprete => _interprete;
    }
}
