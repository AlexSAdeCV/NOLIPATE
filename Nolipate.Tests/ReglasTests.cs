using Nolipate.Core;
using static Nolipate.Tests.Ayudas;

namespace Nolipate.Tests
{
    /// <summary>Una prueba (o más) por cada regla del apartado 1.5.3 y por los casos de la sección 13.</summary>
    [TestClass]
    public class ReglasTests
    {
        // Regla 1 ---------------------------------------------------------
        [TestMethod]
        public void R1_SoloJuegaElColorActivo()
        {
            var it = Preparar(e => e.Fichas["Z1"] = "30", dado: 4);
            Rechazada(it.Jugar("d4 Z1 30-34"), Fase.Semantica, "no es de amarillo");
        }

        // Regla 2 ---------------------------------------------------------
        [TestMethod]
        public void R2_SalirConCinco()
        {
            var it = Preparar(_ => { }, dado: 5);
            var r = it.Jugar("d5 A3 c-5");
            Aceptada(r);
            var e = it.ConsultarEstado();
            Assert.AreEqual("5", e.Fichas["A3"]);
            Assert.AreEqual('Z', e.ColorActivo);
            Assert.AreEqual("A3 sale de casa a la casilla 5.", r.Mensaje.Split(" Turno")[0]);
        }

        [TestMethod]
        public void R2_SalirSinCinco_EsErrorSemantico()
        {
            var it = Preparar(_ => { }, dado: 3);
            Rechazada(it.Jugar("d3 A3 c-5"), Fase.Semantica, "para salir de casa se necesita un 5");
        }

        [TestMethod]
        public void R2_SalidaACasillaEquivocada()
        {
            var it = Preparar(_ => { }, dado: 5);
            Rechazada(it.Jugar("d5 A3 c-22"), Fase.Semantica, "la salida de amarillo es la casilla 5");
        }

        // Regla 3 ---------------------------------------------------------
        [TestMethod]
        public void R3_AvanzarExactamente()
        {
            var it = Preparar(e => e.Fichas["A1"] = "5", dado: 4);
            Rechazada(it.Jugar("d4 A1 5-8"), Fase.Semantica, "llega a 9");
            Aceptada(it.Jugar("d4 A1 5-9"));
            Assert.AreEqual("9", it.ConsultarEstado().Fichas["A1"]);
        }

        [TestMethod]
        public void R3_OrigenDebeSerElReal()
        {
            var it = Preparar(e => e.Fichas["A1"] = "5", dado: 4);
            Rechazada(it.Jugar("d4 A1 6-10"), Fase.Semantica, "está en 5");
        }

        [TestMethod]
        public void R3_IgualSoloParaMeta()
        {
            var it = Preparar(e => e.Fichas["A1"] = "5", dado: 4);
            Rechazada(it.Jugar("d4 A1 5=9"), Fase.Semantica, "«=» solo se usa para llegar a meta");
        }

        [TestMethod]
        public void R3_EntrarAlPasillo()
        {
            var it = Preparar(e => e.Fichas["A1"] = "66", dado: 4);
            Rechazada(it.Jugar("d4 A1 66-2"), Fase.Semantica);
            Aceptada(it.Jugar("d4 A1 66-p2"));
        }

        // Regla 4 ---------------------------------------------------------
        [TestMethod]
        public void R4_SeisDaOtraTirada()
        {
            var it = Preparar(e => e.Fichas["A1"] = "9", dado: 6);
            var r = it.Jugar("d6 A1 9-15");
            Aceptada(r);
            var e = it.ConsultarEstado();
            Assert.AreEqual('A', e.ColorActivo);
            Assert.IsNotNull(e.DadoPublicado);
            Assert.IsTrue(r.NuevoDado);
            StringAssert.Contains(r.Mensaje, "Amarillo tiene otra tirada");
        }

        // Regla 5 ---------------------------------------------------------
        [TestMethod]
        public void R5_CapturaYBonoDeVeinteAntesDeLaTiradaExtra()
        {
            var it = Preparar(new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "39"; e.Fichas["V1"] = "45"; }, dado: 6);
            var r = it.Jugar("d6 R2 39x45");
            Aceptada(r);
            Assert.AreEqual("Captura válida: V1 está sola en 45 (no segura)", r.Semantico.Detalle);
            Assert.AreEqual("R2 pasa de 39 a 45; V1 vuelve a casa. Pendiente: bono 20 y otra tirada.", r.Mensaje);
            var e = it.ConsultarEstado();
            Assert.AreEqual("c", e.Fichas["V1"]);
            Assert.AreEqual(20, e.BonoPendiente);
            Assert.IsNull(e.DadoPublicado);

            Rechazada(it.Jugar("b10 R2 45-55"), Fase.Semantica, "el bono pendiente es b20");
            Aceptada(it.Jugar("b20 R2 45-65"));
            e = it.ConsultarEstado();
            Assert.IsNull(e.BonoPendiente);
            Assert.AreEqual('R', e.ColorActivo, "Después del bono, rojo recibe la tirada extra del 6.");
            Assert.IsNotNull(e.DadoPublicado);
        }

        [TestMethod]
        public void R5_CapturaSinRival()
        {
            var it = Preparar(new[] { 'R', 'V' }, e => e.Fichas["R2"] = "39", dado: 6);
            Rechazada(it.Jugar("d6 R2 39x45"), Fase.Semantica, "no hay ninguna ficha rival");
        }

        [TestMethod]
        public void R5_OcupadaPorRivalExigeX()
        {
            var it = Preparar(new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "39"; e.Fichas["V1"] = "45"; }, dado: 6);
            Rechazada(it.Jugar("d6 R2 39-45"), Fase.Semantica, "para capturar se usa «x»");
        }

        // Regla 6 ---------------------------------------------------------
        [TestMethod]
        public void R6_NoSeCapturaEnSeguro()
        {
            var it = Preparar(new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "40"; e.Fichas["V1"] = "46"; }, dado: 6);
            Rechazada(it.Jugar("d6 R2 40x46"), Fase.Semantica, "46 es casilla segura");
        }

        [TestMethod]
        public void R6_SePuedePasarPorUnSeguroConRival()
        {
            // V1 sola en el seguro 46 no forma barrera: R2 puede pasar por encima.
            var it = Preparar(new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "44"; e.Fichas["V1"] = "46"; }, dado: 4);
            Aceptada(it.Jugar("d4 R2 44-48"));
            Assert.AreEqual("46", it.ConsultarEstado().Fichas["V1"]);
        }

        // Regla 7 ---------------------------------------------------------
        [TestMethod]
        public void R7_BarreraNoSeAtraviesaNiSeOcupa()
        {
            var it = Preparar(e => { e.Fichas["A1"] = "10"; e.Fichas["Z1"] = "14"; e.Fichas["Z2"] = "14"; }, dado: 6);
            Rechazada(it.Jugar("d6 A1 10-16"), Fase.Semantica, "barrera en 14");

            var it2 = Preparar(e => { e.Fichas["A1"] = "8"; e.Fichas["Z1"] = "14"; e.Fichas["Z2"] = "14"; }, dado: 6);
            Rechazada(it2.Jugar("d6 A1 8-14"), Fase.Semantica, "barrera");
            Aceptada(it2.Jugar("d6 *"));   // ninguna otra ficha puede moverse
        }

        [TestMethod]
        public void R7_FormarBarrera()
        {
            var it = Preparar(e => { e.Fichas["A1"] = "12"; e.Fichas["A2"] = "14"; }, dado: 2);
            Aceptada(it.Jugar("d2 A1 12-14!"));
            Assert.IsTrue(it.ConsultarEstado().HayBarrera("14"));
        }

        [TestMethod]
        public void R7_AnotacionDeBarreraSinCompanera()
        {
            var it = Preparar(e => e.Fichas["A1"] = "12", dado: 2);
            Rechazada(it.Jugar("d2 A1 12-14!"), Fase.Semantica, "no quedará con dos fichas");
        }

        [TestMethod]
        public void R7_NoHayBarrerasEnElPasillo()
        {
            var it = Preparar(e => { e.Fichas["A1"] = "p1"; e.Fichas["A2"] = "p3"; }, dado: 2);
            Rechazada(it.Jugar("d2 A1 p1-p3!"), Fase.Semantica, "solo se forman en el circuito");
            Aceptada(it.Jugar("d2 A1 p1-p3"));
        }

        // Regla 8 ---------------------------------------------------------
        [TestMethod]
        public void R8_MetaExactaYBonoDeDiez()
        {
            var it = Preparar(new[] { 'V', 'A' }, e => e.Fichas["V1"] = "p5", dado: 3);
            Aceptada(it.Jugar("d3 V1 p5=m"));
            var e = it.ConsultarEstado();
            Assert.AreEqual("m", e.Fichas["V1"]);
            Assert.AreEqual(10, e.BonoPendiente);
        }

        [TestMethod]
        public void R8_SiSobranPasosNoSePuedeUsar()
        {
            var it = Preparar(new[] { 'V', 'A' }, e => e.Fichas["V1"] = "p5", dado: 4);
            Rechazada(it.Jugar("d4 V1 p5=m"), Fase.Semantica, "número exacto");
        }

        [TestMethod]
        public void R8_MetaConGuionEsIlegal()
        {
            var it = Preparar(new[] { 'V', 'A' }, e => e.Fichas["V1"] = "p5", dado: 3);
            Rechazada(it.Jugar("d3 V1 p5-m"), Fase.Semantica, "se escribe con «=»");
        }

        // Regla 9 ---------------------------------------------------------
        [TestMethod]
        public void R9_PrimeroElBono()
        {
            var it = Preparar(new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "45"; e.BonoPendiente = 20; e.DadoPublicado = null; });
            Rechazada(it.Jugar("d4 R2 45-49"), Fase.Semantica, "primero debe usarse el bono");
        }

        [TestMethod]
        public void R9_BonoQueCapturaGeneraOtroBono()
        {
            var it = Preparar(new[] { 'R', 'V' },
                e => { e.Fichas["R2"] = "45"; e.Fichas["V1"] = "65"; e.BonoPendiente = 20; e.DadoPublicado = null; });
            var r = it.Jugar("b20 R2 45x65");
            Aceptada(r);
            var e = it.ConsultarEstado();
            Assert.AreEqual(20, e.BonoPendiente, "La captura durante un bono debe generar un nuevo bono de 20.");
            Assert.AreEqual("c", e.Fichas["V1"]);
            Assert.AreEqual('R', e.ColorActivo);
        }

        [TestMethod]
        public void R9_BonoQueLlegaAMetaGeneraBonoDeDiez()
        {
            var it = Preparar(new[] { 'A', 'Z' },
                e => { e.Fichas["A1"] = "60"; e.BonoPendiente = 20; e.DadoPublicado = null; });
            // 60 → 68 son 8 pasos, p1..p7 son 7 más, m es el 16.º paso; con 20 se pasa.
            Rechazada(it.Jugar("b20 A1 60=m"), Fase.Semantica, "número exacto");

            var it2 = Preparar(new[] { 'A', 'Z' },
                e => { e.Fichas["A1"] = "56"; e.BonoPendiente = 20; e.DadoPublicado = null; });
            Aceptada(it2.Jugar("b20 A1 56=m"));
            Assert.AreEqual(10, it2.ConsultarEstado().BonoPendiente);
        }

        [TestMethod]
        public void R9_BonoSinFichasElegibles_SeConsumeConPaso()
        {
            var it = Preparar(e => { e.BonoPendiente = 20; e.DadoPublicado = null; });
            var r = it.Jugar("b20 *");
            Aceptada(r);
            Assert.IsNull(it.ConsultarEstado().BonoPendiente);
        }

        // Regla 10 --------------------------------------------------------
        [TestMethod]
        public void R10_TercerSeisRegresaLaMasAdelantada()
        {
            var it = Preparar(e => { e.Fichas["A1"] = "10"; e.Fichas["A2"] = "8"; }, dado: 6);
            Aceptada(it.Jugar("d6 A1 10-16"));
            Assert.IsTrue(it.ForzarDadoPublicado(6));
            Aceptada(it.Jugar("d6 A1 16-22"));
            Assert.IsTrue(it.ForzarDadoPublicado(6));
            Assert.AreEqual(3, it.ConsultarEstado().SeisesConsecutivos);

            Rechazada(it.Jugar("d6 A2 8-14"), Fase.Semantica, "escribe d6 A1 22-c");
            Rechazada(it.Jugar("d6 A2 8-c"), Fase.Semantica, "la ficha más adelantada es A1");
            Aceptada(it.Jugar("d6 A1 22-c"));

            var e = it.ConsultarEstado();
            Assert.AreEqual("c", e.Fichas["A1"]);
            Assert.AreEqual('Z', e.ColorActivo, "Ese 6 no se avanza y el turno termina.");
            Assert.AreEqual(0, e.SeisesConsecutivos);
        }

        [TestMethod]
        public void R10_EmpateLaDeIndiceMenor()
        {
            var e = new M5_Estado(new[] { 'A', 'Z' });
            e.Fichas["A3"] = "20";
            e.Fichas["A2"] = "20";
            Assert.AreEqual("A2", M4_Semantico.FichaMasAdelantada('A', e));
        }

        [TestMethod]
        public void R10_SinFichasFueraDeCasaSeRegistraPaso()
        {
            var it = Preparar(e => { e.SeisesConsecutivos = 3; e.DadoPublicado = 6; });
            Aceptada(it.Jugar("d6 *"));
            Assert.AreEqual('Z', it.ConsultarEstado().ColorActivo);
        }

        // Regla 11 --------------------------------------------------------
        [TestMethod]
        public void R11_PasoSoloSiNoHayMovimiento()
        {
            var it = Preparar(_ => { }, dado: 3);
            Aceptada(it.Jugar("d3 *"));
            Assert.AreEqual('Z', it.ConsultarEstado().ColorActivo);

            var it2 = Preparar(_ => { }, dado: 5);
            Rechazada(it2.Jugar("d5 *"), Fase.Semantica, "no se puede pasar");
        }

        // Regla 12 --------------------------------------------------------
        [TestMethod]
        public void R12_VictoriaYCierre()
        {
            var it = Preparar(e =>
            {
                e.Fichas["A1"] = e.Fichas["A2"] = e.Fichas["A3"] = "m";
                e.Fichas["A4"] = "p5";
                e.Fichas["Z1"] = "30";
            }, dado: 3);

            Rechazada(it.Jugar("# A"), Fase.Semantica, "3/4 fichas en meta");
            var r = it.Jugar("d3 A4 p5=m");
            Aceptada(r);
            Assert.AreEqual('A', r.Ganador);
            Assert.AreEqual('A', it.Cierre);
            var e = it.ConsultarEstado();
            Assert.IsNull(e.BonoPendiente, "La victoria cancela los recursos pendientes.");
            Assert.IsTrue(it.TextoRegistro().TrimEnd().EndsWith("# A"));

            Rechazada(it.Jugar("d3 Z1 30-33"), Fase.Semantica, "la partida terminó");
        }
    }
}
