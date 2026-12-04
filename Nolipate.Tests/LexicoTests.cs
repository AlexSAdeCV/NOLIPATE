using Nolipate.Core;

namespace Nolipate.Tests
{
    [TestClass]
    public class LexicoTests
    {
        private static List<TipoToken> Tipos(string s) =>
            new M2_Lexico(s).Analizar().Tokens.Where(t => t.Tipo != TipoToken.EOF).Select(t => t.Tipo).ToList();

        [TestMethod]
        public void Captura_ProduceLosCincoTokensDelDocumento()
        {
            var r = new M2_Lexico("d6 R2 39x45").Analizar();
            Assert.IsTrue(r.EsValido);
            Assert.AreEqual("5 tokens: DADO FICHA CASILLA OPERADOR CASILLA", r.Resumen);
        }

        [TestMethod]
        public void PasilloMetaYBarrera()
        {
            CollectionAssert.AreEqual(
                new[] { TipoToken.DADO, TipoToken.FICHA, TipoToken.PASILLO, TipoToken.OPERADOR, TipoToken.META },
                Tipos("d3 V1 p5=m"));
            CollectionAssert.AreEqual(
                new[] { TipoToken.DADO, TipoToken.FICHA, TipoToken.CASILLA, TipoToken.OPERADOR, TipoToken.CASILLA, TipoToken.BARRERA },
                Tipos("d2 A1 12-14!"));
            CollectionAssert.AreEqual(
                new[] { TipoToken.BONO, TipoToken.PASO }, Tipos("b20 *"));
        }

        [TestMethod]
        public void RondaSeDistingueDeCasilla()
        {
            CollectionAssert.AreEqual(new[] { TipoToken.RONDA }, Tipos("12."));
            CollectionAssert.AreEqual(new[] { TipoToken.CASILLA }, Tipos("12"));
            CollectionAssert.AreEqual(new[] { TipoToken.CIERRE, TipoToken.COLOR }, Tipos("# A"));
        }

        [DataTestMethod]
        [DataRow("d7 R2 39-46", "d7")]
        [DataRow("d6 A1 p7-p8", "p8")]
        [DataRow("d6 A5 1-7", "A5")]
        [DataRow("b15 A1 5-20", "b15")]
        [DataRow("d1 A1 68-69", "69")]
        [DataRow("d1 A1 0-1", "0")]
        [DataRow("d1 A1 123-1", "123")]
        public void LexemasFueraDelLenguaje_SonErrorLexico(string entrada, string lexema)
        {
            var r = new M2_Lexico(entrada).Analizar();
            Assert.IsFalse(r.EsValido);
            StringAssert.Contains(r.MensajeError, $"«{lexema}» no es un token válido");
        }

        [TestMethod]
        public void SimboloFueraDelAlfabeto_IndicaPosicion()
        {
            var r = new M2_Lexico("d5 a1 c-5").Analizar();
            Assert.IsFalse(r.EsValido);
            Assert.AreEqual(4, r.PosicionError);
        }

        [TestMethod]
        public void SesentaYNueveNoSeDivideEnSeisYNueve()
        {
            var r = new M2_Lexico("69").Analizar();
            Assert.IsFalse(r.EsValido);
            Assert.AreEqual(0, r.Tokens.Count);
        }
    }
}
