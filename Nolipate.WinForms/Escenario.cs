using Nolipate.Core;

namespace Nolipate.WinForms
{
    /// <summary>Estado preparado para repetir una situación sin jugar desde cero.</summary>
    internal sealed record Escenario(string Nombre, char[] Colores, Action<M5_Estado> Preparar, int? Dado, string Indicacion);


    /// <summary>Escenarios del panel de pruebas controladas.</summary>
    internal static class Escenarios
    {
        public static readonly Escenario[] Todos =
        {
            new("Captura", new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "39"; e.Fichas["V1"] = "45"; }, 6,
                "R2 está en 39 y V1 sola en 45. Dado 6. Escribe d6 R2 39x45 y después b20 R2 45-65."),
            new("Bono encadenado", new[] { 'R', 'V' }, e => { e.Fichas["R2"] = "45"; e.Fichas["V1"] = "65"; e.BonoPendiente = 20; }, null,
                "Bono de 20 pendiente. R2 en 45 y V1 en 65: b20 R2 45x65 captura otra vez y genera un nuevo bono."),
            new("Barrera", new[] { 'A', 'Z' }, e => { e.Fichas["A1"] = "8"; e.Fichas["Z1"] = "14"; e.Fichas["Z2"] = "14"; }, 6,
                "Barrera azul en 14. A1 en 8 con dado 6 caería en la barrera: d6 A1 8-14 se rechaza; la única opción es d6 *."),
            new("Formar barrera", new[] { 'A', 'Z' }, e => { e.Fichas["A1"] = "12"; e.Fichas["A2"] = "14"; }, 2,
                "A1 en 12 y A2 en 14. Dado 2: escribe d2 A1 12-14!"),
            new("Pasillo", new[] { 'A', 'Z' }, e => e.Fichas["A1"] = "66", 4,
                "A1 en 66 con dado 4: recorre 67, 68, p1 y p2. Prueba d4 A1 66-2 (error) y d4 A1 66-p2."),
            new("Tres seises", new[] { 'A', 'Z' }, e => { e.Fichas["A1"] = "20"; e.Fichas["A2"] = "40"; e.SeisesConsecutivos = 3; e.DadoPublicado = 6; }, null,
                "Amarillo sacó su tercer 6. La ficha más adelantada es A2 en 40: escribe d6 A2 40-c."),
            new("Paso", new[] { 'A', 'Z' }, _ => { }, 3,
                "Todas las fichas en casa y dado 3: ninguna puede moverse. Escribe d3 *."),
            new("Victoria", new[] { 'A', 'Z' }, e => { e.Fichas["A1"] = e.Fichas["A2"] = e.Fichas["A3"] = "m"; e.Fichas["A4"] = "p5"; e.Fichas["Z1"] = "30"; }, 3,
                "A1, A2 y A3 en meta; A4 en p5 con dado 3. Escribe d3 A4 p5=m."),
        };

    }
}
