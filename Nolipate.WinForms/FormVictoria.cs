using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>Pantalla de victoria (figura 9): ganador, estadísticas y botones Exportar, Ver bitácora y Nueva partida.</summary>
    internal sealed partial class FormVictoria : Form
    {
        private static readonly SizeF Diseno = new(375, 315);
        private readonly Escalador _esc;

        public event Action? ExportarSolicitado;
        public event Action? BitacoraSolicitada;

        /// <summary>Constructor para el diseñador de Visual Studio.</summary>
        public FormVictoria() : this('A', "Amarillo", 31, new Estadisticas(), 1f) { }

        public FormVictoria(char ganador, string nombre, int ronda, Estadisticas stats, float escala)
        {
            InitializeComponent();

            string color = Constantes.NombreColor(ganador);
            lblGanador.Text = $"¡GANÓ {color.ToUpperInvariant()}!";
            lblGanador.ForeColor = Tema.ColorTexto(ganador);
            string quien = nombre != color ? $"{nombre} llevó" : "Llevó";
            lblDetalle.Text = $"{quien} sus cuatro fichas a la meta en la ronda {ronda}";
            lblAceptadas.Text = stats.Aceptadas.ToString();
            lblCapturas.Text = stats.Capturas.ToString();
            lblRechazadas.Text = $"{stats.Rechazadas} ({stats.RechazosLexicos} léx. · {stats.RechazosSintacticos} sint. · {stats.RechazosSemanticos} sem.)";
            lblRegistro.Text = $"Registro cerrado con:  # {ganador}";

            _esc = new Escalador(this, Diseno);
            _esc.RegistrarControles(this);
            ClientSize = new Size((int)(Diseno.Width * escala), (int)(Diseno.Height * escala));

            btnExportar.Click += (_, _) => ExportarSolicitado?.Invoke();
            btnVerBitacora.Click += (_, _) => BitacoraSolicitada?.Invoke();
            btnNuevaPartida.Click += (_, _) => { DialogResult = DialogResult.Retry; Close(); };
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); } };
            Load += (_, _) =>
            {
                _esc.Aplicar();
                using var path = Tema.Redondeado(new RectangleF(0, 0, Width, Height), 18 * _esc.Escala);
                Region = new Region(path);
            };
        }

        /// <summary>Muestra la ventana centrada sobre el juego, con el fondo oscurecido.</summary>
        public static DialogResult MostrarSobre(Form juego, FormVictoria v)
        {
            using var velo = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(14, 10, 30),
                Opacity = 0.55,
                Bounds = juego.RectangleToScreen(juego.ClientRectangle)
            };
            velo.Show(juego);
            var centro = juego.RectangleToScreen(juego.ClientRectangle);
            v.Location = new Point(centro.X + (centro.Width - v.Width) / 2, centro.Y + (centro.Height - v.Height) / 2);
            var r = v.ShowDialog(velo);
            velo.Close();
            return r;
        }
    }
}
