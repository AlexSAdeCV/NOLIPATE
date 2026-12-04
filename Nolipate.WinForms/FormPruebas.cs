using System.Text;
using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>
    /// Panel de pruebas controladas (oculto; se abre con Ctrl + Shift + D). Sirve para la demostración:
    /// fija el dado, carga escenarios de cada regla y ejecuta los casos de la sección 13 del documento.
    /// </summary>
    internal sealed partial class FormPruebas : Form
    {
        private readonly FormJuego? _juego;

        /// <summary>Constructor para el diseñador de Visual Studio.</summary>
        public FormPruebas()
        {
            InitializeComponent();
        }

        public FormPruebas(FormJuego juego) : this()
        {
            _juego = juego;
            Location = new Point(juego.Right - Width - 20, juego.Top + 80);

            var dados = new[] { btnD1, btnD2, btnD3, btnD4, btnD5, btnD6 };
            for (int i = 0; i < dados.Length; i++)
            {
                int valor = i + 1;
                dados[i].Click += (_, _) => _juego.ForzarDado(valor);
            }

            var botones = new[] { btnCaptura, btnBonoEncadenado, btnBarrera, btnFormarBarrera, btnPasillo, btnTresSeises, btnPaso, btnVictoria };
            foreach (var b in botones)
            {
                var escenario = Escenarios.Todos.First(x => x.Nombre == b.Text);
                b.Click += (_, _) => _juego.CargarEscenario(escenario);
            }

            btnAuditoria.Click += (_, _) => Auditoria();
        }

        /// <summary>Ejecuta los ocho casos de la tabla de la sección 13 sobre intérpretes nuevos.</summary>
        private void Auditoria()
        {
            var casos = new (string Entrada, char[] Colores, Action<M5_Estado> Preparar, int? Dado, bool DebeAceptar, Fase? Fase)[]
            {
                ("d5 A3 c-5", new[] { 'A', 'Z' }, _ => { }, 5, true, null),
                ("d4 A1 5-9", new[] { 'A', 'Z' }, e => e.Fichas["A1"] = "5", 4, true, null),
                ("d6 A1 9-15", new[] { 'A', 'Z' }, e => e.Fichas["A1"] = "9", 6, true, null),
                ("d6 R2 39x45", new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "39"; e.Fichas["V1"] = "45"; }, 6, true, null),
                ("b20 *", new[] { 'A', 'Z' }, e => e.BonoPendiente = 20, null, true, null),
                ("d7 R2 39-46", new[] { 'R', 'V' }, e => e.Fichas["R2"] = "39", 6, false, Fase.Lexica),
                ("d6 R2 39-", new[] { 'R', 'V' }, e => e.Fichas["R2"] = "39", 6, false, Fase.Sintactica),
                ("d3 A3 c-5", new[] { 'A', 'Z' }, _ => { }, 3, false, Fase.Semantica),
            };

            var sb = new StringBuilder();
            sb.AppendLine("Casos de la sección 13 («¿Cómo será la entrega al final?»)");
            sb.AppendLine();
            int ok = 0;
            foreach (var c in casos)
            {
                var it = new Interprete(c.Colores);
                var e = new M5_Estado(c.Colores);
                c.Preparar(e);
                it.CargarEstado(e, c.Dado);
                var r = it.ProcesarJugada(c.Entrada, it.ConsultarEstado().Version);
                bool paso = r.Aceptada == c.DebeAceptar && r.FaseFallida == c.Fase;
                if (paso) ok++;
                sb.AppendLine($"{(paso ? "✔" : "✖")} {c.Entrada,-13} → {(r.Aceptada ? "Aceptada" : $"Error {r.FaseFallida}")}");
                sb.AppendLine($"    {r.Mensaje}");
                sb.AppendLine();
            }
            sb.AppendLine($"Resultado: {ok} de {casos.Length} casos se comportan como indica el documento.");
            FormAyuda.MostrarTexto(this, "Auditoría de la sección 13", sb.ToString(), monoespaciado: true);
        }
    }
}
