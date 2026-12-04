using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Nolipate.WinForms
{
    /// <summary>Panel con esquinas redondeadas y fondo transparente alrededor.</summary>
    internal class PanelRedondeado : Panel
    {
        public PanelRedondeado()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("NOLIPATE")]
        public Color Relleno { get; set; } = Color.White;

        [Category("NOLIPATE")]
        public Color Borde { get; set; } = Color.Empty;

        /// <summary>Radio de las esquinas como fracción del lado menor.</summary>
        [Category("NOLIPATE")]
        public float Radio { get; set; } = 0.12f;

        [Category("NOLIPATE")]
        public float GrosorBorde { get; set; } = 2f;

        [Category("NOLIPATE")]
        public bool Sombra { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float radio = Math.Min(Width, Height) * Radio;
            float gb = Borde.IsEmpty ? 0 : GrosorBorde;
            var r = new RectangleF(gb / 2, gb / 2, Width - gb - 1, Height - gb - 1);
            if (Sombra)
            {
                r.Height -= Height * 0.02f;
                Tema.RellenarRedondeado(g, Color.FromArgb(40, 20, 10, 60), new RectangleF(r.X, r.Y + Height * 0.02f, r.Width, r.Height), radio);
            }
            using var path = Tema.Redondeado(r, radio);
            using (var b = new SolidBrush(Relleno)) g.FillPath(b, path);
            if (!Borde.IsEmpty)
                using (var pen = new Pen(Borde, gb)) g.DrawPath(pen, path);
        }
    }

    /// <summary>Botón redondeado con borde inferior en relieve, como los de los juegos de celular.</summary>
    internal class BotonRedondo : Button
    {
        private bool _sobre;
        private bool _presionado;

        public BotonRedondo()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        [Category("NOLIPATE")]
        public Color Relleno { get; set; } = Tema.Lavanda;
        [Category("NOLIPATE")]
        public Color RellenoSobre { get; set; } = Tema.LavandaHover;
        [Category("NOLIPATE")]
        public Color Relieve { get; set; } = Tema.LavandaSombra;
        [Category("NOLIPATE")]
        public Color ColorTexto { get; set; } = Tema.Morado;
        [Category("NOLIPATE")]
        public float Radio { get; set; } = 0.22f;
        [Category("NOLIPATE")]
        public float AlturaRelieve { get; set; } = 0.08f;

        public void Estilo(Color relleno, Color sobre, Color relieve, Color texto)
        {
            Relleno = relleno;
            RellenoSobre = sobre;
            Relieve = relieve;
            ColorTexto = texto;
            Invalidate();
        }

        /// <summary>Pinta lo que hay detrás (el contenedor) para que las esquinas redondeadas sean transparentes.</summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Parent == null)
            {
                base.OnPaintBackground(e);
                return;
            }
            var estado = e.Graphics.Save();
            e.Graphics.TranslateTransform(-Left, -Top);
            using var pe = new PaintEventArgs(e.Graphics, new Rectangle(Left, Top, Width, Height));
            InvokePaintBackground(Parent, pe);
            InvokePaint(Parent, pe);
            e.Graphics.Restore(estado);
        }

        protected override void OnMouseEnter(EventArgs e) { _sobre = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _sobre = false; _presionado = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _presionado = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _presionado = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            OnPaintBackground(e);
            var g = e.Graphics;
            Tema.Calidad(g);
            float relieve = Height * AlturaRelieve;
            float radio = Height * Radio;
            float desplazar = _presionado ? relieve * 0.6f : 0;

            var cuerpo = new RectangleF(0.5f, 0.5f + desplazar, Width - 1.5f, Height - relieve - 1);
            var sombra = new RectangleF(0.5f, 0.5f + relieve, Width - 1.5f, Height - relieve - 1);

            Color relleno = !Enabled ? Color.FromArgb(150, Relleno) : _sobre ? RellenoSobre : Relleno;
            if (relieve > 0.5f) Tema.RellenarRedondeado(g, Enabled ? Relieve : Color.FromArgb(120, Relieve), sombra, radio);
            Tema.RellenarRedondeado(g, relleno, cuerpo, radio);

            Color texto = Enabled ? ColorTexto : Color.FromArgb(140, ColorTexto);
            Tema.TextoCentrado(g, Text, Font, texto, cuerpo);
        }
    }

    /// <summary>Círculo de color con la inicial (A, Z, R, V).</summary>
    internal class CirculoColor : Control
    {
        public CirculoColor()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("NOLIPATE")]
        public char ColorJugador { get; set; } = 'A';

        [Category("NOLIPATE")]
        public bool Apagado { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float d = Math.Min(Width, Height) - 1;
            var r = new RectangleF((Width - d) / 2, (Height - d) / 2, d, d);
            Color c = Tema.ColorFicha(ColorJugador);
            if (Apagado) c = Tema.Aclarar(c, 0.6f);
            using (var b = new SolidBrush(c)) g.FillEllipse(b, r);
            using var f = new Font(Tema.Fuente, d * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel);
            Tema.TextoCentrado(g, ColorJugador.ToString(), f, Color.White, new RectangleF(r.X, r.Y + d * 0.02f, r.Width, r.Height));
        }
    }

    /// <summary>Tarjeta de jugador: color, nombre y fichas en meta; se resalta en su turno.</summary>
    internal class TarjetaJugador : UserControl
    {
        private char _color = 'A';
        private string _nombre = "";
        private int _enMeta;
        private bool _activo;
        private bool _ganador;

        public TarjetaJugador()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("NOLIPATE")]
        public char ColorJugador { get => _color; set { _color = value; Invalidate(); } }

        [Category("NOLIPATE")]
        public string Nombre { get => _nombre; set { _nombre = value ?? ""; Invalidate(); } }

        [Category("NOLIPATE")]
        public int EnMeta { get => _enMeta; set { _enMeta = Math.Clamp(value, 0, 4); Invalidate(); } }

        [Category("NOLIPATE")]
        public bool Activo { get => _activo; set { _activo = value; Invalidate(); } }

        public void Actualizar(char color, string nombre, int enMeta, bool activo, bool ganador)
        {
            if (color == _color && nombre == _nombre && enMeta == _enMeta && activo == _activo && ganador == _ganador) return;
            _color = color; _nombre = nombre; _enMeta = enMeta; _activo = activo; _ganador = ganador;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float h = Height, w = Width;
            float borde = _activo ? h * 0.075f : 0;
            float radio = h * 0.16f;
            var caja = new RectangleF(borde / 2 + 1, borde / 2 + 1, w - borde - 3, h - borde - 4);

            Tema.RellenarRedondeado(g, Color.FromArgb(50, 20, 10, 60), new RectangleF(caja.X, caja.Y + h * 0.04f, caja.Width, caja.Height), radio);
            Tema.RellenarRedondeado(g, Color.White, caja, radio);
            if (_activo)
            {
                using var path = Tema.Redondeado(caja, radio);
                using var pen = new Pen(Color.FromArgb(255, 212, 59), borde);
                g.DrawPath(pen, path);
            }

            // Avatar
            Color c = Tema.ColorFicha(_color);
            float d = h * 0.6f;
            var av = new RectangleF(caja.X + h * 0.18f, caja.Y + (caja.Height - d) / 2, d, d);
            if (_activo)
            {
                using var pen = new Pen(c, h * 0.045f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(pen, Tema.Inflar(av, h * 0.07f), 110, 250);
            }
            using (var b = new SolidBrush(c)) g.FillEllipse(b, av);
            using (var f = new Font(Tema.Fuente, d * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                Tema.TextoCentrado(g, _color.ToString(), f, Color.White, new RectangleF(av.X, av.Y + d * 0.02f, av.Width, av.Height));

            // Nombre y fichas en meta
            float xTexto = av.Right + h * 0.15f;
            float anchoTexto = caja.Right - xTexto - h * 0.72f;
            using (var fN = new Font(Tema.Fuente, h * 0.2f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Tema.Texto))
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                g.DrawString(_nombre, fN, b, new RectangleF(xTexto, caja.Y + caja.Height * 0.18f, anchoTexto, h * 0.32f), sf);
            using (var fM = new Font(Tema.Fuente, h * 0.155f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(_ganador ? Tema.ColorTexto(_color) : Tema.TextoSuave))
                g.DrawString(_ganador ? $"¡Ganador! {_enMeta}/4" : $"En meta: {_enMeta}/4", fM, b, xTexto, caja.Y + caja.Height * 0.55f);

            // Puntos 2×2: fichas en meta
            float p = h * 0.17f, sep = h * 0.07f;
            float x0 = caja.Right - h * 0.2f - 2 * p - sep;
            float y0 = caja.Y + (caja.Height - 2 * p - sep) / 2;
            for (int i = 0; i < 4; i++)
            {
                float x = x0 + (i % 2) * (p + sep), y = y0 + (i / 2) * (p + sep);
                using var b = new SolidBrush(i < _enMeta ? c : Color.FromArgb(222, 222, 230));
                g.FillEllipse(b, x, y, p, p);
            }
        }
    }

    /// <summary>Dado publicado: PictureBox dibujado con GDI+ y un Timer para la animación de giro.</summary>
    internal class DadoControl : PictureBox
    {
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 35 };
        private readonly Random _rng = new();
        private int _cara = 6;
        private float _angulo;
        private int _pasos;
        private Action? _alTerminar;

        public DadoControl()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            _timer.Tick += (_, _) => Tick();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? Valor { get; private set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? Texto { get; private set; }

        [Browsable(false)]
        public bool Animando => _timer.Enabled;

        /// <summary>Cara que se dibuja (también en el diseñador).</summary>
        [Category("NOLIPATE"), DefaultValue(6)]
        public int Cara
        {
            get => _cara;
            set { _cara = Math.Clamp(value, 1, 6); Invalidate(); }
        }

        /// <summary>Muestra un valor fijo (sin animación). Texto se usa para el bono (b10, b20) o «—».</summary>
        public void Mostrar(int? valor, string? texto = null)
        {
            _timer.Stop();
            Valor = valor;
            Texto = texto;
            _cara = valor ?? _cara;
            _angulo = 0;
            Invalidate();
        }

        /// <summary>Gira el dado unos instantes y termina mostrando el valor publicado.</summary>
        public void Lanzar(int valor, Action? alTerminar = null)
        {
            _alTerminar?.Invoke();
            Valor = valor;
            Texto = null;
            _pasos = 16;
            _alTerminar = alTerminar;
            _timer.Start();
        }

        private void Tick()
        {
            _pasos--;
            if (_pasos <= 0)
            {
                _timer.Stop();
                _cara = Valor ?? _cara;
                _angulo = 0;
                Invalidate();
                var fin = _alTerminar;
                _alTerminar = null;
                fin?.Invoke();
                return;
            }
            int nueva;
            do nueva = _rng.Next(1, 7); while (nueva == _cara);
            _cara = nueva;
            _angulo = (float)(Math.Sin(_pasos * 1.3) * 24 * (_pasos / 16f));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            var g = pe.Graphics;
            Tema.Calidad(g);
            float lado = Math.Min(Width, Height) * 0.84f;
            var r = new RectangleF((Width - lado) / 2, (Height - lado) / 2 - lado * 0.03f, lado, lado);
            Tema.DibujarDado(g, r, _cara, Animando ? null : Texto, _angulo);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Fila del panel «Análisis de la jugada»: ✔/✖, nombre de la fase y detalle.</summary>
    internal class FilaFase : Control
    {
        private readonly ToolTip _tip = new();

        public FilaFase()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("NOLIPATE")]
        public string Titulo { get; set; } = "";
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool? Exito { get; private set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Detalle { get; private set; } = "";

        public void Mostrar(bool? exito, string detalle)
        {
            Exito = exito;
            Detalle = detalle;
            _tip.SetToolTip(this, detalle);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float h = Height;
            (Color fondo, Color tinta, string marca) = Exito switch
            {
                true => (Tema.OkFondo, Tema.OkTexto, "✔"),
                false => (Tema.ErrFondo, Tema.ErrTexto, "✖"),
                _ => (Tema.PendFondo, Tema.PendTexto, "–")
            };
            Tema.RellenarRedondeado(g, fondo, new RectangleF(0, 0, Width - 1, Height - 1), h * 0.16f);

            using (var fM = new Font("Segoe UI Symbol", h * 0.46f, FontStyle.Bold, GraphicsUnit.Pixel))
                Tema.TextoCentrado(g, marca, fM, tinta, new RectangleF(h * 0.1f, 0, h * 0.75f, h));

            float x = h * 0.95f;
            using (var fT = new Font(Tema.Fuente, h * 0.36f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(tinta))
                g.DrawString(Titulo, fT, b, x, h * 0.02f);

            using var fD = new Font(Tema.Fuente, h * 0.3f, FontStyle.Regular, GraphicsUnit.Pixel);
            using var bD = new SolidBrush(Exito == null ? Tema.PendTexto : Tema.Texto);
            using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(Detalle, fD, bD, new RectangleF(x, h * 0.5f, Width - x - h * 0.2f, h * 0.48f), sf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tip.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>Recuadro amarillo «Resultado:» con ajuste automático del texto.</summary>
    internal class CuadroResultado : Control
    {
        public CuadroResultado()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        public string Titulo { get; private set; } = "Resultado:";
        public string Mensaje { get; private set; } = "";
        public bool EsError { get; private set; }

        public void Mostrar(string titulo, string mensaje, bool esError)
        {
            Titulo = titulo;
            Mensaje = mensaje;
            EsError = esError;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float h = Height;
            float u = h / 34f;   // unidad de diseño
            Color fondo = EsError ? Tema.ErrFondo : Tema.ResultadoFondo;
            Color titulo = EsError ? Tema.ErrTexto : Tema.ResultadoTitulo;
            Color texto = EsError ? Color.FromArgb(150, 36, 36) : Tema.ResultadoTexto;
            Tema.RellenarRedondeado(g, fondo, new RectangleF(0, 0, Width - 1, Height - 1), 6 * u);

            float x = 10 * u;
            using (var fT = new Font(Tema.Fuente, 10 * u, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(titulo))
                g.DrawString(Titulo, fT, b, x, 3 * u);

            var area = new RectangleF(x, 15 * u, Width - x - 8 * u, h - 16 * u);
            float tam = 8.6f * u;
            using var bT = new SolidBrush(texto);
            using var sf = new StringFormat { Trimming = StringTrimming.EllipsisWord };
            while (true)
            {
                using var f = new Font(Tema.Fuente, tam, FontStyle.Regular, GraphicsUnit.Pixel);
                var med = g.MeasureString(Mensaje, f, (int)area.Width, sf);
                if (med.Height <= area.Height + 1 || tam <= 6.2f * u)
                {
                    g.DrawString(Mensaje, f, bT, area, sf);
                    break;
                }
                tam -= 0.4f * u;
            }
        }
    }

    /// <summary>Título «NOLIPATE» amarillo con contorno granate (menú).</summary>
    internal class TituloNolipate : Control
    {
        public TituloNolipate()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Text = "NOLIPATE";
        }

        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Tema.Calidad(e.Graphics);
            float h = Height;
            Tema.TextoConContorno(e.Graphics, Text, Tema.FuenteTitulo, FontStyle.Regular, h * 0.83f,
                new RectangleF(0, 0, Width, Height), Color.FromArgb(255, 210, 63), Color.FromArgb(122, 28, 58), h * 0.1f);
        }
    }

    /// <summary>Trofeo de la pantalla de victoria.</summary>
    internal class TrofeoControl : Control
    {
        public TrofeoControl()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.Calidad(g);
            float w = Width, h = Height;
            var copa = new[] { new PointF(w * 0.13f, h * 0.1f), new PointF(w * 0.87f, h * 0.1f), new PointF(w * 0.74f, h * 0.74f), new PointF(w * 0.26f, h * 0.74f) };
            using (var b = new SolidBrush(Color.FromArgb(255, 233, 128))) g.FillPolygon(b, copa);
            using (var pen = new Pen(Color.FromArgb(196, 146, 0), Math.Max(1.5f, w * 0.035f))) g.DrawPolygon(pen, copa);
            using (var b = new SolidBrush(Color.FromArgb(196, 146, 0))) g.FillRectangle(b, w * 0.42f, h * 0.74f, w * 0.16f, h * 0.11f);
            using (var b = new SolidBrush(Color.FromArgb(122, 76, 36))) g.FillRectangle(b, w * 0.22f, h * 0.85f, w * 0.56f, h * 0.1f);
        }
    }

    /// <summary>Línea de la bitácora.</summary>
    internal sealed record LineaBitacora(string Texto, bool Ultima);

    /// <summary>Bitácora: ListBox dibujado a mano, con la última jugada en rojo.</summary>
    internal class ListaBitacora : ListBox
    {
        public ListaBitacora()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            BorderStyle = BorderStyle.None;
            IntegralHeight = false;
            SelectionMode = SelectionMode.None;
            BackColor = Color.White;
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        public void AjustarAlto()
        {
            int alto = (int)Math.Ceiling(Font.GetHeight() * 1.55f);
            if (alto > 0 && ItemHeight != alto) ItemHeight = alto;
        }

        /// <summary>Cantidad de caracteres que caben en una línea con la fuente actual.</summary>
        public int CaracteresPorLinea()
        {
            int ancho = TextRenderer.MeasureText("0000000000", Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            return Math.Max(20, (int)((ClientSize.Width - 6) / (ancho / 10f)) - 1);
        }

        public void Cargar(IList<LineaBitacora> lineas)
        {
            BeginUpdate();
            Items.Clear();
            foreach (var l in lineas) Items.Add(l);
            EndUpdate();
            if (Items.Count > 0) TopIndex = Math.Max(0, Items.Count - 1);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.White, e.Bounds);
            if (e.Index < 0 || e.Index >= Items.Count) return;
            var l = (LineaBitacora)Items[e.Index];
            Color c = l.Ultima ? Color.FromArgb(206, 30, 40) : Tema.Texto;
            string texto = l.Ultima ? l.Texto + "   ◄ última" : l.Texto;
            TextRenderer.DrawText(e.Graphics, texto, Font, new Rectangle(e.Bounds.X + 2, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height), c,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }
}
