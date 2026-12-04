using System.Drawing.Drawing2D;
using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>
    /// Tablero de NOLIPATE (figura 1): panel dibujado en el evento Paint con GDI+. Muestra las 68
    /// casillas, casas, pasillos, meta, seguros y fichas, y resalta la ficha y el camino de la última jugada.
    /// La cuadrícula es de 19 × 19 celdas: casas de 8 × 8 en las esquinas y brazos de 3 celdas de ancho.
    /// </summary>
    internal class TableroControl : Panel
    {
        private const int N = 19;

        private static readonly Dictionary<int, Point> Circuito = CrearCircuito();
        private static readonly Dictionary<char, Point[]> Pasillos = new()
        {
            ['A'] = Enumerable.Range(1, 7).Select(i => new Point(9, 18 - i)).ToArray(),
            ['Z'] = Enumerable.Range(1, 7).Select(i => new Point(18 - i, 9)).ToArray(),
            ['R'] = Enumerable.Range(1, 7).Select(i => new Point(9, i)).ToArray(),
            ['V'] = Enumerable.Range(1, 7).Select(i => new Point(i, 9)).ToArray(),
        };
        private static readonly Dictionary<char, Point> Casas = new()
        {
            ['R'] = new Point(0, 0), ['Z'] = new Point(11, 0), ['V'] = new Point(0, 11), ['A'] = new Point(11, 11)
        };

        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private Dictionary<string, string> _fichas = new();
        private Dictionary<string, string>? _fichasFinales;
        private string? _fichaAnimada;
        private List<string> _rutaAnimada = new();
        private int _paso;
        private float _t;
        private Action? _alTerminar;

        // Medidas calculadas en cada Paint / Resize
        private float _celda;
        private PointF _origen;
        private float _lado;
        private RectangleF _marco;

        public TableroControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            _timer.Tick += (_, _) => Avanzar();
        }

        /// <summary>Colores que juegan (los demás se dibujan sin fichas).</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public HashSet<char> Participantes { get; set; } = new(Constantes.Colores);

        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string? FichaResaltada { get; set; }
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<string> CaminoResaltado { get; set; } = new();
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public char ColorCamino { get; set; } = 'A';
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Animando => _timer.Enabled;

        public void MostrarFichas(IReadOnlyDictionary<string, string> fichas)
        {
            TerminarAnimacion();
            _fichas = new Dictionary<string, string>(fichas);
            Invalidate();
        }

        /// <summary>Desplaza la ficha casilla por casilla por <paramref name="ruta"/> y al final muestra el estado nuevo.</summary>
        public void Animar(string ficha, IReadOnlyList<string> ruta, IReadOnlyDictionary<string, string> fichasFinales, Action? alTerminar)
        {
            TerminarAnimacion();
            if (ruta.Count < 2)
            {
                _fichas = new Dictionary<string, string>(fichasFinales);
                Invalidate();
                alTerminar?.Invoke();
                return;
            }
            _fichaAnimada = ficha;
            _rutaAnimada = ruta.ToList();
            _fichasFinales = new Dictionary<string, string>(fichasFinales);
            _alTerminar = alTerminar;
            _paso = 0;
            _t = 0;
            _timer.Start();
        }

        public void TerminarAnimacion()
        {
            if (!_timer.Enabled) return;
            _timer.Stop();
            if (_fichasFinales != null) _fichas = _fichasFinales;
            _fichasFinales = null;
            _fichaAnimada = null;
            var fin = _alTerminar;
            _alTerminar = null;
            Invalidate();
            fin?.Invoke();
        }

        private void Avanzar()
        {
            // Saltos más rápidos cuando el recorrido es largo (bonos de 20).
            float velocidad = _rutaAnimada.Count > 10 ? 0.16f : 0.11f;
            if (_rutaAnimada.Count == 2 && (_rutaAnimada[1] == "c" || _rutaAnimada[0] == "c")) velocidad = 0.06f;
            _t += velocidad;
            if (_t >= 1f)
            {
                _t = 0;
                _paso++;
                if (_paso >= _rutaAnimada.Count - 1)
                {
                    TerminarAnimacion();
                    return;
                }
            }
            Invalidate();
        }

        // =====================================================================
        // Geometría
        // =====================================================================

        private static Dictionary<int, Point> CrearCircuito()
        {
            var c = new Dictionary<int, Point>();
            for (int k = 0; k < 8; k++)
            {
                c[1 + k] = new Point(10, 18 - k);   // 1-8: columna derecha del brazo inferior, hacia arriba
                c[9 + k] = new Point(11 + k, 10);   // 9-16: fila inferior del brazo derecho, hacia la derecha
                c[18 + k] = new Point(18 - k, 8);   // 18-25: fila superior del brazo derecho, hacia la izquierda
                c[26 + k] = new Point(10, 7 - k);   // 26-33: columna derecha del brazo superior, hacia arriba
                c[35 + k] = new Point(8, k);        // 35-42: columna izquierda del brazo superior, hacia abajo
                c[43 + k] = new Point(7 - k, 8);    // 43-50: fila superior del brazo izquierdo, hacia la izquierda
                c[52 + k] = new Point(k, 10);       // 52-59: fila inferior del brazo izquierdo, hacia la derecha
                c[60 + k] = new Point(8, 11 + k);   // 60-67: columna izquierda del brazo inferior, hacia abajo
            }
            c[17] = new Point(18, 9);
            c[34] = new Point(9, 0);
            c[51] = new Point(0, 9);
            c[68] = new Point(9, 18);
            return c;
        }

        private void Medir()
        {
            _lado = Math.Min(Width, Height) - 2;
            var o = new PointF((Width - _lado) / 2f, (Height - _lado) / 2f);
            _marco = new RectangleF(o.X, o.Y, _lado, _lado);
            float margen = _lado * 0.025f;
            _celda = (_lado - 2 * margen) / N;
            _origen = new PointF(o.X + margen, o.Y + margen);
        }

        private RectangleF Celda(int col, int fila, int ancho = 1, int alto = 1) =>
            new(_origen.X + col * _celda, _origen.Y + fila * _celda, ancho * _celda, alto * _celda);

        private RectangleF Meta => Celda(8, 8, 3, 3);

        private RectangleF CasaInterior(char color)
        {
            var p = Casas[color];
            var casa = Celda(p.X, p.Y, 8, 8);
            float inset = casa.Width * 0.155f;
            return new RectangleF(casa.X + inset, casa.Y + inset, casa.Width - 2 * inset, casa.Height - 2 * inset);
        }

        /// <summary>Centro de una posición NLPT para una ficha concreta (la casa y la meta dependen de la ficha).</summary>
        private PointF Centro(string ficha, string pos)
        {
            char color = ficha[0];
            int indice = ficha[1] - '1';

            if (pos == "c")
            {
                var p = Casas[color];
                var casa = Celda(p.X, p.Y, 8, 8);
                float fx = indice % 2 == 0 ? 0.334f : 0.666f;
                float fy = indice / 2 == 0 ? 0.334f : 0.666f;
                return new PointF(casa.X + casa.Width * fx, casa.Y + casa.Height * fy);
            }

            if (pos == "m")
            {
                var m = Meta;
                float cx = m.X + m.Width / 2, cy = m.Y + m.Height / 2;
                float off = (indice - 1.5f) * _celda * 0.42f;
                return color switch
                {
                    'R' => new PointF(cx + off, m.Y + m.Height * 0.2f),
                    'A' => new PointF(cx + off, m.Bottom - m.Height * 0.2f),
                    'V' => new PointF(m.X + m.Width * 0.2f, cy + off),
                    _ => new PointF(m.Right - m.Width * 0.2f, cy + off)
                };
            }

            var celda = RectCasilla(pos, color);
            return new PointF(celda.X + celda.Width / 2, celda.Y + celda.Height / 2);
        }

        private RectangleF RectCasilla(string pos, char color)
        {
            if (Constantes.EsPasillo(pos))
            {
                var p = Pasillos[color][pos[1] - '1'];
                return Celda(p.X, p.Y);
            }
            if (int.TryParse(pos, out int n) && Circuito.TryGetValue(n, out var q))
                return Celda(q.X, q.Y);
            return RectangleF.Empty;
        }

        // =====================================================================
        // Dibujo
        // =====================================================================

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            Medir();
            if (_celda <= 2) return;

            DibujarMarco(g);
            foreach (char color in Constantes.Colores) DibujarCasa(g, color);
            DibujarCasillas(g);
            DibujarMeta(g);
            DibujarFichas(g);
        }

        private void DibujarMarco(Graphics g)
        {
            float r = _lado * 0.03f;
            Tema.RellenarRedondeado(g, Color.FromArgb(60, 20, 10, 40), new RectangleF(_marco.X + _lado * 0.006f, _marco.Y + _lado * 0.012f, _marco.Width, _marco.Height), r);
            using (var b = new LinearGradientBrush(_marco, Tema.MaderaClara, Tema.Madera, LinearGradientMode.ForwardDiagonal))
            using (var path = Tema.Redondeado(_marco, r))
                g.FillPath(b, path);
            float grosor = _lado * 0.011f;
            var interior = Tema.Inflar(_marco, -grosor);
            Tema.RellenarRedondeado(g, Tema.Crema, interior, r * 0.7f);
        }

        private void DibujarCasa(Graphics g, char color)
        {
            var p = Casas[color];
            var casa = Celda(p.X, p.Y, 8, 8);
            casa = Tema.Inflar(casa, -_celda * 0.07f);
            Color c = Tema.ColorFicha(color);
            bool juega = Participantes.Contains(color);
            if (!juega) c = Tema.Aclarar(c, 0.45f);
            Tema.RellenarRedondeado(g, c, casa, _celda * 0.42f);

            var interior = CasaInterior(color);
            Tema.RellenarRedondeado(g, Color.FromArgb(40, 0, 0, 0), new RectangleF(interior.X, interior.Y + _celda * 0.06f, interior.Width, interior.Height), interior.Width * 0.26f);
            Tema.RellenarRedondeado(g, Color.White, interior, interior.Width * 0.26f);

            using var f = new Font(Tema.Fuente, _celda * 0.3f, FontStyle.Bold, GraphicsUnit.Pixel);
            Tema.TextoCentrado(g, Constantes.NombreColor(color).ToUpperInvariant(), f, Tema.Aclarar(c, 0.5f), interior);

            // Huecos donde descansan las fichas en casa
            using var hueco = new SolidBrush(Color.FromArgb(14, 0, 0, 0));
            for (int i = 1; i <= 4; i++)
            {
                var ce = Centro($"{color}{i}", "c");
                float d = _celda * 1.3f;
                g.FillEllipse(hueco, ce.X - d / 2, ce.Y - d / 2, d, d);
            }
        }

        private void DibujarCasillas(Graphics g)
        {
            using var fNum = new Font(Tema.Fuente, _celda * 0.25f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var fPas = new Font(Tema.Fuente, _celda * 0.23f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var bordePen = new Pen(Tema.BordeCasilla, Math.Max(1f, _celda * 0.025f));
            var salidas = Constantes.CasillasSalida.ToDictionary(kv => kv.Value, kv => kv.Key);
            var camino = new HashSet<string>(CaminoResaltado.Skip(1));

            foreach (var (n, p) in Circuito)
            {
                var r = Tema.Inflar(Celda(p.X, p.Y), -_celda * 0.045f);
                bool segura = Constantes.CasillasSeguras.Contains(n);
                bool esSalida = salidas.TryGetValue(n, out char colorSalida);

                Color fondo = camino.Contains(n.ToString()) ? Color.FromArgb(255, 239, 160)
                    : esSalida ? Tema.Aclarar(Tema.ColorFicha(colorSalida), 0.78f)
                    : segura ? Tema.SeguroFondo : Color.White;
                using (var path = Tema.Redondeado(r, _celda * 0.08f))
                {
                    using var b = new SolidBrush(fondo);
                    g.FillPath(b, path);
                    g.DrawPath(bordePen, path);
                }

                if (segura)
                {
                    Color estrella = esSalida ? Tema.ColorFicha(colorSalida) : Tema.Estrella;
                    Tema.DibujarEstrella(g, new PointF(r.X + r.Width / 2, r.Y + r.Height / 2), _celda * 0.42f,
                        estrella, Tema.Oscurecer(estrella, 0.15f));
                }
                Tema.TextoCentrado(g, n.ToString(), fNum, Tema.NumeroCasilla, r);
            }

            foreach (var (color, celdas) in Pasillos)
            {
                Color c = Tema.Aclarar(Tema.ColorFicha(color), Participantes.Contains(color) ? 0.08f : 0.5f);
                for (int i = 0; i < celdas.Length; i++)
                {
                    var r = Tema.Inflar(Celda(celdas[i].X, celdas[i].Y), -_celda * 0.045f);
                    bool enCamino = ColorCamino == color && camino.Contains($"p{i + 1}");
                    Tema.RellenarRedondeado(g, enCamino ? Tema.Aclarar(c, 0.45f) : c, r, _celda * 0.08f);
                    Tema.TextoCentrado(g, $"p{i + 1}", fPas, Color.FromArgb(235, 255, 255, 255), r);
                }
            }
        }

        private void DibujarMeta(Graphics g)
        {
            var m = Meta;
            var centro = new PointF(m.X + m.Width / 2, m.Y + m.Height / 2);
            var tl = new PointF(m.Left, m.Top);
            var tr = new PointF(m.Right, m.Top);
            var br = new PointF(m.Right, m.Bottom);
            var bl = new PointF(m.Left, m.Bottom);
            var triangulos = new (char, PointF[])[]
            {
                ('R', new[] { tl, tr, centro }),
                ('Z', new[] { tr, br, centro }),
                ('A', new[] { br, bl, centro }),
                ('V', new[] { bl, tl, centro }),
            };
            using var pen = new Pen(Color.White, Math.Max(1.5f, _celda * 0.06f)) { LineJoin = LineJoin.Round };
            foreach (var (color, pts) in triangulos)
            {
                using var b = new SolidBrush(Tema.ColorFicha(color));
                g.FillPolygon(b, pts);
                g.DrawPolygon(pen, pts);
            }
            Tema.TextoConContorno(g, "META", Tema.Fuente, FontStyle.Bold, _celda * 0.42f,
                new RectangleF(m.X - _celda, centro.Y - _celda * 0.4f, m.Width + 2 * _celda, _celda * 0.8f),
                Color.White, Color.FromArgb(40, 30, 50), _celda * 0.1f);
        }

        private void DibujarFichas(Graphics g)
        {
            var fichas = _fichas.Where(f => Participantes.Contains(f.Key[0])).ToList();
            float d = _celda * 0.9f;

            // Fichas en el circuito o el pasillo, agrupadas por casilla (máximo dos por casilla).
            var porCasilla = fichas
                .Where(f => f.Key != _fichaAnimada && f.Value != "c" && f.Value != "m")
                .GroupBy(f => Constantes.EsPasillo(f.Value) ? f.Key[0] + f.Value : f.Value);

            foreach (var f in fichas.Where(f => f.Key != _fichaAnimada && (f.Value == "c" || f.Value == "m")))
            {
                float dd = f.Value == "m" ? _celda * 0.48f : _celda * 1.3f;
                Tema.DibujarFicha(g, Centro(f.Key, f.Value), dd, f.Key[0], f.Key, f.Key == FichaResaltada && _fichaAnimada == null);
            }

            foreach (var grupo in porCasilla)
            {
                var lista = grupo.OrderBy(f => f.Key).ToList();
                for (int i = 0; i < lista.Count; i++)
                {
                    var c = Centro(lista[i].Key, lista[i].Value);
                    float dd = d;
                    if (lista.Count > 1)
                    {
                        dd = _celda * 0.72f;
                        float off = _celda * 0.2f * (i == 0 ? -1 : 1);
                        c = new PointF(c.X + off, c.Y + off);
                    }
                    Tema.DibujarFicha(g, c, dd, lista[i].Key[0], lista[i].Key, lista[i].Key == FichaResaltada && _fichaAnimada == null);
                }
            }

            if (_fichaAnimada != null && _paso < _rutaAnimada.Count - 1)
            {
                var a = Centro(_fichaAnimada, _rutaAnimada[_paso]);
                var b = Centro(_fichaAnimada, _rutaAnimada[_paso + 1]);
                float t = 1 - (1 - _t) * (1 - _t);   // desaceleración
                float salto = (float)Math.Sin(_t * Math.PI) * _celda * 0.35f;
                var p = new PointF(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t - salto);
                float tam = _rutaAnimada[_paso] == "c" ? _celda * (1.3f - 0.4f * t)
                          : _rutaAnimada[_paso + 1] == "c" ? _celda * (0.9f + 0.4f * t)
                          : d * (1 + 0.1f * (float)Math.Sin(_t * Math.PI));
                Tema.DibujarFicha(g, p, tam, _fichaAnimada[0], _fichaAnimada, true);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
