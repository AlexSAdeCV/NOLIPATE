namespace Nolipate.WinForms
{
    /// <summary>Ventanas de ayuda: «Cómo se juega», «Notación NLPT» (manual de usuario, sección 16) y textos.</summary>
    internal sealed partial class FormAyuda : Form
    {
        /// <summary>Constructor para el diseñador de Visual Studio.</summary>
        public FormAyuda() : this("Notación NLPT") { }

        private FormAyuda(string titulo, int ancho = 680, int alto = 620)
        {
            InitializeComponent();
            Text = $"NOLIPATE — {titulo}";
            Icon = Tema.CrearIcono();
            lblTitulo.Text = titulo;
            ClientSize = new Size(ancho, alto);
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        }

        private void btnCerrar_Click(object? sender, EventArgs e) => Close();

        // ---------------------------------------------------------------------

        public static void ComoSeJuega(IWin32Window owner)
        {
            using var f = new FormAyuda("Cómo se juega");
            f.H("Objetivo");
            f.P("Gana el primer color que lleva sus cuatro fichas desde su casa hasta la meta. Juegan de 2 a 4 personas en la misma computadora; el orden de juego es el de la lista del menú.");
            f.H("Cómo jugar un turno");
            f.P("1. La tarjeta del jugador en turno se resalta y el dado se lanza automáticamente.");
            f.P("2. Revisa en el tablero dónde están tus fichas y qué valor tiene el dado o el bono pendiente.");
            f.P("3. Escribe la jugada en la caja «Escribe tu jugada» y presiona JUGAR o Enter.");
            f.P("4. Lee el «Análisis de la jugada»: con ✔ en las tres fases la ficha se mueve y la jugada queda en la bitácora; si alguna tiene ✖, corrige según el mensaje. El tablero, el turno y el dado no cambian mientras haya un error.");
            f.P("Las fichas no se mueven tocándolas: toda jugada se escribe en notación NLPT y pasa por el compilador.");
            f.H("Reglas del simulador");
            string[] reglas =
            {
                "1. Inicio y turnos — cada jugador empieza con sus cuatro fichas en casa; el orden de colores no cambia.",
                "2. Salir de casa — con un 5 se saca una ficha a su salida (amarillo 5, azul 22, rojo 39, verde 56). Ese 5 se consume al salir.",
                "3. Avanzar — se avanza exactamente el valor del dado, sin contar la casilla de origen. No se retrocede ni se divide la tirada.",
                "4. Otra tirada — un 6 da otro lanzamiento, después de resolver los bonos pendientes.",
                "5. Capturar — terminar en una casilla no segura con una sola ficha rival la manda a su casa y da un bono de 20.",
                "6. Casillas seguras — 5, 12, 17, 22, 29, 34, 39, 46, 51, 56, 63 y 68. Ahí no se captura ni se comparte con rivales.",
                "7. Barreras — dos fichas del mismo color en una casilla del circuito. Nadie puede atravesarla ni terminar en ella.",
                "8. Pasillo y meta — se entra al pasillo propio (p1 a p7) y se llega a meta con el número exacto. Llegar a meta da un bono de 10.",
                "9. Bonos — se usan completos con una sola ficha. Primero se resuelven los bonos y después el dado extra.",
                "10. Tres seises — al tercer 6 seguido, la ficha más adelantada vuelve a casa y el turno termina.",
                "11. Sin movimiento — si ninguna ficha puede usar el dado o el bono se registra paso (*). Pasar no es una decisión libre.",
                "12. Victoria — gana el primero con sus cuatro fichas en meta; la partida termina."
            };
            foreach (var r in reglas) f.P(r);
            f.H("Botones");
            f.P("Ayuda: ejemplos de notación.  Deshacer: restaura la última jugada sin cambiar el dado.  Exportar: guarda la bitácora en un archivo de texto.  Salir: vuelve al menú.");
            f.Mostrar(owner);
        }

        public static void Notacion(IWin32Window owner)
        {
            using var f = new FormAyuda("Notación NLPT");
            f.H("Estructura de una jugada");
            f.Code("d5   A3   c   -   5   (!)");
            f.P("Recurso (dado o bono) · Ficha (color y número) · Origen · Operador · Destino · Anotación opcional");
            f.H("Comandos aceptados");
            (string, string, string)[] comandos =
            {
                ("d5 f c-salida", "d5 A3 c-5", "Saca una ficha de casa a su salida. Requiere un 5."),
                ("r f o-t", "d4 A1 5-9", "Avanza exactamente el valor del dado o bono."),
                ("r f oxt", "d6 R2 39x45", "Avanza y captura la ficha rival que está sola en t. Genera un bono de 20."),
                ("r f o-t!", "d2 A1 12-14!", "Avanza y forma barrera con otra ficha propia."),
                ("r f o-pN", "d4 A1 66-p2", "Entra al pasillo propio (p1 a p7)."),
                ("r f o=m", "d3 V1 p5=m", "Llega a meta con la cantidad exacta. Genera un bono de 10."),
                ("b10 / b20 f o-t", "b20 R2 45-65", "Usa completo el bono pendiente con una sola ficha."),
                ("r *", "d3 *", "Paso: ninguna ficha puede usar el recurso."),
                ("d6 f o-c", "d6 A2 40-c", "Penalización del tercer 6: la ficha más adelantada vuelve a casa."),
                ("# color", "# A", "Cierre del registro: declara al ganador (la interfaz lo registra sola)."),
            };
            foreach (var (forma, ejemplo, desc) in comandos)
            {
                f.Code($"{forma,-16} {ejemplo}");
                f.P("      " + desc);
            }
            f.H("Símbolos");
            f.P("A / Z / R / V — amarillo / azul / rojo / verde.   1 a 4 después del color — número de ficha.");
            f.P("d1 a d6 — dado publicado.   b10 / b20 — bono por llegar a meta / por capturar.");
            f.P("c / p1 a p7 / m — casa / pasillo / meta.   1 a 68 — casillas del circuito.");
            f.P("- avance o retorno a casa   x captura   = llegada a meta   ! barrera   * paso   # cierre   12. número de ronda (solo en la bitácora).");
            f.H("Mensajes de error");
            f.P("Léxico — «d7» no es un token válido: revisa que los símbolos existan (dado 1 a 6, casillas 1 a 68, fichas 1 a 4).");
            f.P("Sintáctico — falta el destino después de «-»: completa la jugada en el orden recurso, ficha, origen, operador, destino.");
            f.P("Semántico — para salir de casa se necesita un 5: la jugada está bien escrita pero no es legal; elige otra ficha o movimiento.");
            f.Mostrar(owner);
        }

        public static void MostrarTexto(IWin32Window owner, string titulo, string contenido, bool monoespaciado = false)
        {
            using var f = new FormAyuda(titulo, 620, 560);
            if (monoespaciado) f.texto.Font = new Font(Tema.FuenteCodigo, 11f);
            f.texto.Text = contenido;
            f.Mostrar(owner);
        }

        // ---------------------------------------------------------------------

        private void H(string contenido)
        {
            if (texto.TextLength > 0) Agregar(Environment.NewLine, texto.Font, Tema.Texto);
            Agregar(contenido + Environment.NewLine, new Font(Tema.Fuente, 12.5f, FontStyle.Bold), Tema.Morado);
        }

        private void P(string contenido) => Agregar(contenido + Environment.NewLine, new Font(Tema.Fuente, 10.5f), Tema.Texto);

        private void Code(string contenido) => Agregar(contenido + Environment.NewLine, new Font(Tema.FuenteCodigo, 11f, FontStyle.Bold), Color.FromArgb(70, 44, 160));

        private void Agregar(string contenido, Font fuente, Color color)
        {
            texto.SelectionStart = texto.TextLength;
            texto.SelectionLength = 0;
            texto.SelectionFont = fuente;
            texto.SelectionColor = color;
            texto.AppendText(contenido);
        }

        private void Mostrar(IWin32Window owner)
        {
            texto.SelectionStart = 0;
            ShowDialog(owner);
        }
    }
}
