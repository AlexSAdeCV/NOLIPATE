using Nolipate.Core;

namespace Nolipate.Tests
{
    [TestClass]
    public class SintacticoTests
    {
        private static M3_Sintactico Parser(string s) => new(new M2_Lexico(s).Analizar().Tokens);

        [TestMethod]
        public void TiradaCompleta_ConstruyeElArbol()
        {
            var r = Parser("d6 R2 39x45").AnalizarTirada();
            Assert.IsTrue(r.EsValido, r.MensajeError);
            var t = r.Arbol!;
            Assert.AreEqual("d6", t.Recurso.Lexema);
            Assert.AreEqual("R2", t.Ficha!.Lexema);
            Assert.AreEqual("39", t.Origen!.Lexema);
            Assert.AreEqual("x", t.Operador!.Lexema);
            Assert.AreEqual("45", t.Destino!.Lexema);
            Assert.IsNull(t.Anotacion);
            Assert.AreEqual("<TIRADA> → DADO <MOVIMIENTO>", t.Derivacion);
        }

        [TestMethod]
        public void Paso_EsUnaAccion()
        {
            var r = Parser("d3 *").AnalizarTirada();
            Assert.IsTrue(r.EsValido);
            Assert.IsTrue(r.Arbol!.EsPaso);
            Assert.AreEqual("d3 *", r.Arbol.Texto);
        }

        [TestMethod]
        public void FaltaElDestino()
        {
            var r = Parser("d6 R2 39-").AnalizarTirada();
            Assert.IsFalse(r.EsValido);
            StringAssert.Contains(r.MensajeError, "se esperaba CASILLA, PASILLO, META o CASA");
        }

        [DataTestMethod]
        [DataRow("A1 5-9")]
        [DataRow("d4 A1 5 9")]
        [DataRow("d4 5-9")]
        [DataRow("d4 A1 5-9 R")]
        [DataRow("d4 A1 m-9")]
        public void EstructurasIncompletasODesordenadas(string entrada)
        {
            Assert.IsFalse(Parser(entrada).AnalizarTirada().EsValido);
        }

        [TestMethod]
        public void Entrada_AceptaElCierre()
        {
            var r = Parser("# A").AnalizarEntrada();
            Assert.IsTrue(r.EsValido);
            Assert.AreEqual("A", r.Arbol!.CierreColor!.Lexema);
            Assert.IsFalse(Parser("#").AnalizarEntrada().EsValido);
        }

        [TestMethod]
        public void Registro_DelDocumento()
        {
            const string registro = """
                1. A d5 A1 c-5 Z d3 *
                2. A d4 A1 5-9 Z d5 Z1 c-22
                3. A d6 A1 9-15 d2 A1 15-17 Z d4 Z1 22-26
                12. R d6 R2 39x45 b20 R2 45-65
                # A
                """;
            var r = Parser(registro).AnalizarRegistro();
            Assert.IsTrue(r.EsValido, r.MensajeError);
            Assert.AreEqual(4, r.Arbol!.Rondas.Count);
            Assert.AreEqual(2, r.Arbol.Rondas[2].Turnos[0].Tiradas.Count);
            Assert.AreEqual(2, r.Arbol.Rondas[3].Turnos[0].Tiradas.Count);
            Assert.AreEqual("A", r.Arbol.Cierre!.Lexema);
        }

        [TestMethod]
        public void Registro_SinCierreEsParcial()
        {
            var r = Parser("1. A d5 A1 c-5").AnalizarRegistro();
            Assert.IsTrue(r.EsValido);
            Assert.IsNull(r.Arbol!.Cierre);
        }

        [DataTestMethod]
        [DataRow("1. A")]
        [DataRow("A d5 A1 c-5")]
        [DataRow("1. A d5 A1 c-5 #")]
        public void Registro_Invalido(string entrada)
        {
            Assert.IsFalse(Parser(entrada).AnalizarRegistro().EsValido);
        }
    }
}
