using Nolipate.Core;
using static Nolipate.Tests.Ayudas;

namespace Nolipate.Tests
{
    [TestClass]
    public class InterpreteTests
    {
        [TestMethod]
        public void ErrorConservaTableroTurnoYDado()
        {
            var it = Preparar(e => e.Fichas["A1"] = "5", dado: 4);
            var antes = it.ConsultarEstado();
            foreach (var s in new[] { "d7 A1 5-9", "d4 A1 5-", "d4 A1 5-8" })
                Assert.IsFalse(it.Jugar(s).Aceptada);
            var despues = it.ConsultarEstado();
            CollectionAssert.AreEquivalent(antes.Fichas, despues.Fichas);
            Assert.AreEqual(antes.ColorActivo, despues.ColorActivo);
            Assert.AreEqual(antes.DadoPublicado, despues.DadoPublicado);
            Assert.AreEqual(antes.Version, despues.Version);
        }

        [TestMethod]
        public void PanelIndicaLaFaseQueFallo()
        {
            var it = Preparar(e => e.Fichas["A1"] = "5", dado: 4);

            var lex = it.Jugar("d7 R2 39-46");
            Assert.AreEqual(false, lex.Lexico.Exito);
            Assert.IsNull(lex.Sintactico.Exito);

            var sin = it.Jugar("d6 R2 39-");
            Assert.AreEqual(true, sin.Lexico.Exito);
            Assert.AreEqual(false, sin.Sintactico.Exito);
            Assert.IsNull(sin.Semantico.Exito);

            var sem = it.Jugar("d3 A3 c-5");
            Assert.AreEqual(true, sem.Sintactico.Exito);
            Assert.AreEqual(false, sem.Semantico.Exito);

            Assert.AreEqual(1, it.Estadisticas.RechazosLexicos);
            Assert.AreEqual(1, it.Estadisticas.RechazosSintacticos);
            Assert.AreEqual(1, it.Estadisticas.RechazosSemanticos);
        }

        [TestMethod]
        public void EntradaAtrasadaSeRechaza()
        {
            var it = Preparar(_ => { }, dado: 5);
            int version = it.ConsultarEstado().Version;
            Aceptada(it.ProcesarJugada("d5 A1 c-5", version));
            var r = it.ProcesarJugada("d5 A2 c-5", version);
            Assert.IsTrue(r.Atrasada);
            Assert.IsFalse(r.Aceptada);
        }

        [TestMethod]
        public void DeshacerRestauraEstadoYDadoSinCambiarElAzar()
        {
            var it = new Interprete(new[] { 'A', 'Z' }, semilla: 3);
            // Avanza hasta tener una jugada aceptada que publique un dado nuevo.
            var e0 = it.ConsultarEstado();
            string jugada = M4_Semantico.BuscarMovimientoLegal('A', e0.DadoPublicado!.Value, e0) is { } m
                ? $"d{e0.DadoPublicado} {m}" : $"d{e0.DadoPublicado} *";
            Aceptada(it.Jugar(jugada));
            var e1 = it.ConsultarEstado();

            Assert.IsTrue(it.Deshacer());
            var e2 = it.ConsultarEstado();
            CollectionAssert.AreEquivalent(e0.Fichas, e2.Fichas);
            Assert.AreEqual(e0.DadoPublicado, e2.DadoPublicado);
            Assert.AreEqual(e0.ColorActivo, e2.ColorActivo);
            Assert.AreNotEqual(e1.Version, e2.Version);
            Assert.AreEqual(0, it.Bitacora.Count);

            // Repetir la misma jugada publica exactamente el mismo dado que antes.
            Aceptada(it.Jugar(jugada));
            Assert.AreEqual(e1.DadoPublicado, it.ConsultarEstado().DadoPublicado);
        }

        [TestMethod]
        public void DeshacerSoloLaUltimaAccion()
        {
            var it = Preparar(_ => { }, dado: 3);
            Aceptada(it.Jugar("d3 *"));
            Assert.IsTrue(it.Deshacer());
            Assert.IsFalse(it.Deshacer());
        }

        [TestMethod]
        public void DeshacerSigueDisponibleDespuesDeUnRechazo()
        {
            var it = Preparar(_ => { }, dado: 3);
            Aceptada(it.Jugar("d3 *"));
            Assert.IsFalse(it.Jugar("d9").Aceptada);
            Assert.IsFalse(it.Jugar("d1 Z1 c-22").Aceptada);
            Assert.IsTrue(it.PuedeDeshacer);
            Assert.IsTrue(it.Deshacer());
        }

        [TestMethod]
        public void BitacoraAgrupaPorRondaYTurno()
        {
            var it = Preparar(_ => { }, dado: 5);
            Aceptada(it.Jugar("d5 A1 c-5"));
            it.ForzarDadoPublicado(3);
            Aceptada(it.Jugar("d3 *"));
            it.ForzarDadoPublicado(4);
            Aceptada(it.Jugar("d4 A1 5-9"));
            StringAssert.StartsWith(it.TextoRegistro(), "1. A d5 A1 c-5 Z d3 *" + Environment.NewLine + "2. A d4 A1 5-9");
        }

        [TestMethod]
        public void ExportarGeneraUnRegistroAnalizable()
        {
            var it = Preparar(_ => { }, dado: 5);
            Aceptada(it.Jugar("d5 A1 c-5"));
            string ruta = Path.Combine(Path.GetTempPath(), $"nolipate_{Guid.NewGuid():N}.txt");
            try
            {
                it.ExportarHistorial(ruta);
                string texto = File.ReadAllText(ruta);
                var r = new M3_Sintactico(new M2_Lexico(texto).Analizar().Tokens).AnalizarRegistro();
                Assert.IsTrue(r.EsValido, r.MensajeError);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [DataTestMethod]
        [DataRow(2, 11)]
        [DataRow(3, 23)]
        [DataRow(4, 42)]
        public void PartidaCompletaHastaElGanador(int jugadores, int semilla)
        {
            var colores = Constantes.Colores.Take(jugadores).ToArray();
            var it = new Interprete(colores, semilla);
            var rng = new Random(semilla);

            int jugadas = 0;
            while (!it.ConsultarEstado().Ganador.HasValue)
            {
                Assert.IsTrue(++jugadas < 20000, "La partida no terminó.");
                var estado = it.ConsultarEstado();
                var candidatas = Candidatas(estado).OrderBy(_ => rng.Next()).ToList();
                bool aceptada = false;
                foreach (var c in candidatas)
                {
                    var r = it.ProcesarJugada(c, estado.Version);
                    if (r.Aceptada) { aceptada = true; break; }
                }
                Assert.IsTrue(aceptada, "Siempre debe existir al menos una jugada legal (o el paso).");

                // Invariantes: máximo dos fichas por casilla, nunca rivales juntos.
                var e = it.ConsultarEstado();
                foreach (var g in e.Fichas.Where(f => f.Value != "c" && f.Value != "m").GroupBy(f => f.Value))
                {
                    Assert.IsTrue(g.Count() <= 2, $"Más de dos fichas en {g.Key}");
                    Assert.AreEqual(1, g.Select(f => f.Key[0]).Distinct().Count(), $"Rivales compartiendo {g.Key}");
                }
            }

            var fin = it.ConsultarEstado();
            Assert.AreEqual(4, fin.FichasEnMeta(fin.Ganador!.Value));
            Assert.AreEqual(fin.Ganador, it.Cierre);
            Assert.AreEqual(it.Bitacora.Count, it.Estadisticas.Aceptadas);

            var registro = new M3_Sintactico(new M2_Lexico(it.TextoRegistro()).Analizar().Tokens).AnalizarRegistro();
            Assert.IsTrue(registro.EsValido, registro.MensajeError);
            Assert.AreEqual(fin.Ganador.ToString(), registro.Arbol!.Cierre!.Lexema);
        }
    }
}
