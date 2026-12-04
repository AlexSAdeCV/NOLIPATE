using Nolipate.Core;

namespace Nolipate.Tests
{
    internal static class Ayudas
    {
        /// <summary>Intérprete con un estado preparado y un dado publicado.</summary>
        public static Interprete Preparar(char[] colores, Action<M5_Estado> preparar, int? dado = null)
        {
            var it = new Interprete(colores, semilla: 7);
            var e = new M5_Estado(colores);
            preparar(e);
            it.CargarEstado(e, dado, semilla: 7);
            return it;
        }

        public static Interprete Preparar(Action<M5_Estado> preparar, int? dado = null) =>
            Preparar(new[] { 'A', 'Z' }, preparar, dado);

        /// <summary>Envía una jugada usando la versión actual del estado.</summary>
        public static ResultadoJugada Jugar(this Interprete it, string texto) =>
            it.ProcesarJugada(texto, it.ConsultarEstado().Version);

        public static void Aceptada(ResultadoJugada r) =>
            Assert.IsTrue(r.Aceptada, $"Se esperaba aceptar «{r.Entrada}», pero: {r.Mensaje}");

        public static void Rechazada(ResultadoJugada r, Fase fase, string? contiene = null)
        {
            Assert.IsFalse(r.Aceptada, $"Se esperaba rechazar «{r.Entrada}».");
            Assert.AreEqual(fase, r.FaseFallida, r.Mensaje);
            if (contiene != null)
                StringAssert.Contains(r.Mensaje, contiene);
        }

        /// <summary>Cadenas candidatas para el recurso actual (las legales y muchas ilegales).</summary>
        public static List<string> Candidatas(M5_Estado e)
        {
            var lista = new List<string>();
            if (e.Ganador.HasValue) return lista;

            string recurso = e.BonoPendiente.HasValue ? $"b{e.BonoPendiente}" : $"d{e.DadoPublicado}";
            int valor = e.BonoPendiente ?? e.DadoPublicado ?? 0;
            char color = e.ColorActivo;
            var ruta = M4_Semantico.ObtenerRuta(color);

            lista.Add($"{recurso} *");
            foreach (var (ficha, pos) in e.Fichas.Where(f => f.Key[0] == color))
            {
                if (pos == "m") continue;
                var destinos = new List<string>();
                if (pos == "c") destinos.Add(Constantes.CasillasSalida[color].ToString());
                else
                {
                    destinos.Add("c");
                    int i = ruta.IndexOf(pos);
                    if (i >= 0 && i + valor < ruta.Count) destinos.Add(ruta[i + valor]);
                }
                foreach (string d in destinos)
                    foreach (string op in new[] { "-", "x", "=" })
                        foreach (string an in new[] { "", "!" })
                            lista.Add($"{recurso} {ficha} {pos}{op}{d}{an}");
            }
            return lista;
        }
    }
}
