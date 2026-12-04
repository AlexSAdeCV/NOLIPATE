using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>Menú de nueva partida (figura 4): 2, 3 o 4 jugadores, color, nombre y orden de juego.</summary>
    internal sealed partial class FormMenu : Form
    {
        private static readonly SizeF Diseno = new(1024, 590);
        private const float FilaY0 = 163f;
        private const float FilaPaso = 43.5f;

        private readonly Escalador _esc;
        private readonly BotonRedondo[] _botonesCantidad;
        private readonly List<char> _orden = new(Constantes.Colores);
        private readonly Dictionary<char, Fila> _filas = new();
        private int _cantidad = 4;
        private char? _arrastrando;

        private sealed record Fila(CirculoColor Circulo, Label Nombre, PanelRedondeado Caja, TextBox Texto, Label Asa);

        public FormMenu() : this(null) { }

        public FormMenu(ConfiguracionPartida? anterior)
        {
            InitializeComponent();
            Icon = Tema.CrearIcono();

            _esc = new Escalador(this, Diseno);
            _esc.RegistrarControles(this);
            DimensionarVentana(this, Diseno);

            _botonesCantidad = new[] { btnDos, btnTres, btnCuatro };
            for (int i = 0; i < 3; i++)
            {
                int n = i + 2;
                _botonesCantidad[i].Click += (_, _) => SeleccionarCantidad(n);
            }

            _filas['A'] = new Fila(circuloA, lblNombreA, cajaA, txtNombreA, asaA);
            _filas['Z'] = new Fila(circuloZ, lblNombreZ, cajaZ, txtNombreZ, asaZ);
            _filas['R'] = new Fila(circuloR, lblNombreR, cajaR, txtNombreR, asaR);
            _filas['V'] = new Fila(circuloV, lblNombreV, cajaV, txtNombreV, asaV);
            foreach (var (color, f) in _filas)
            {
                char c = color;
                f.Caja.Click += (_, _) => f.Texto.Focus();
                f.Asa.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) _arrastrando = c; };
                f.Asa.MouseMove += (_, e) => Arrastrar(f.Asa, e);
                f.Asa.MouseUp += (_, _) => _arrastrando = null;
                if (anterior != null && anterior.Nombres.TryGetValue(c, out var nombre) && nombre != Constantes.NombreColor(c))
                    f.Texto.Text = nombre;
            }

            if (anterior != null)
            {
                _cantidad = anterior.Colores.Count;
                _orden.Clear();
                _orden.AddRange(anterior.Colores);
                _orden.AddRange(Constantes.Colores.Where(c => !anterior.Colores.Contains(c)));
                ColocarFilas();
            }

            btnJugar.Click += (_, _) => Jugar();
            btnComoSeJuega.Click += (_, _) => FormAyuda.ComoSeJuega(this);
            btnNotacion.Click += (_, _) => FormAyuda.Notacion(this);

            SeleccionarCantidad(_cantidad);
            _esc.Aplicado += CentrarCajas;
            Resize += (_, _) => _esc.Aplicar();
            Load += (_, _) => _esc.Aplicar();
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Jugar(); };
        }

        /// <summary>Configuración elegida al presionar «¡JUGAR!», o null si se cerró la ventana.</summary>
        public ConfiguracionPartida? Configuracion { get; private set; }

        private void ColocarFilas()
        {
            for (int i = 0; i < _orden.Count; i++)
            {
                var f = _filas[_orden[i]];
                float top = FilaY0 + i * FilaPaso - 18;
                _esc.Mover(f.Circulo, 74, top + 4);
                _esc.Mover(f.Nombre, 117, top);
                _esc.Mover(f.Caja, 207, top + 3);
                _esc.Mover(f.Asa, 466, top);
            }
        }

        private void ActualizarFilas()
        {
            for (int i = 0; i < _orden.Count; i++)
            {
                char c = _orden[i];
                var f = _filas[c];
                bool juega = i < _cantidad;
                f.Circulo.Apagado = !juega;
                f.Circulo.Invalidate();
                f.Nombre.ForeColor = juega ? Tema.ColorTexto(c) : Color.FromArgb(185, 185, 195);
                f.Texto.Enabled = juega;
                f.Texto.PlaceholderText = juega ? "Nombre del jugador" : "No participa";
                f.Caja.Relleno = f.Texto.BackColor = juega ? Color.FromArgb(246, 246, 249) : Color.FromArgb(238, 238, 242);
                f.Caja.Invalidate();
            }
        }

        private void SeleccionarCantidad(int n)
        {
            _cantidad = n;
            for (int i = 0; i < 3; i++)
            {
                bool sel = i + 2 == n;
                _botonesCantidad[i].Estilo(
                    sel ? Tema.MoradoFuerte : Tema.Lavanda,
                    sel ? Color.FromArgb(120, 74, 214) : Tema.LavandaHover,
                    Color.Transparent,
                    sel ? Color.White : Tema.Morado);
            }
            ActualizarFilas();
        }

        private void Arrastrar(Label asa, MouseEventArgs e)
        {
            if (_arrastrando is not char color || e.Button != MouseButtons.Left) return;
            float yDiseno = (asa.Top + e.Y) / _esc.Escala;
            int destino = Math.Clamp((int)Math.Round((yDiseno - FilaY0) / FilaPaso), 0, _orden.Count - 1);
            int actual = _orden.IndexOf(color);
            if (destino == actual) return;
            _orden.RemoveAt(actual);
            _orden.Insert(destino, color);
            ColocarFilas();
            ActualizarFilas();
            _esc.Aplicar();
        }

        private void CentrarCajas()
        {
            foreach (var f in _filas.Values)
            {
                int pad = (int)(10 * _esc.Escala);
                f.Texto.SetBounds(pad, (f.Caja.Height - f.Texto.Height) / 2, f.Caja.Width - 2 * pad, f.Texto.Height);
            }
        }

        private void Jugar()
        {
            var colores = _orden.Take(_cantidad).ToList();
            var nombres = colores.ToDictionary(c => c, c =>
            {
                string n = _filas[c].Texto.Text.Trim();
                return n.Length > 0 ? n : Constantes.NombreColor(c);
            });
            Configuracion = new ConfiguracionPartida(colores, nombres);
            Close();
        }

        protected override void OnPaintBackground(PaintEventArgs e) => Tema.PintarFondo(e.Graphics, ClientRectangle);

        /// <summary>Tamaño inicial: el lienzo de diseño escalado al 90 % del área de trabajo.</summary>
        internal static void DimensionarVentana(Form f, SizeF diseno)
        {
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            int chromeW = f.Width - f.ClientSize.Width;
            int chromeH = f.Height - f.ClientSize.Height;
            float escala = Math.Min((area.Width * 0.92f - chromeW) / diseno.Width, (area.Height * 0.92f - chromeH) / diseno.Height);
            f.ClientSize = new Size((int)(diseno.Width * escala), (int)(diseno.Height * escala));
        }
    }
}
