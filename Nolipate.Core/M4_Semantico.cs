namespace Nolipate.Core
{
    public enum TipoAccion { Salida, Avance, Captura, Meta, Paso, Penalizacion, Cierre }

    public class ResultadoSemantico
    {
        public bool EsValido { get; set; }

        /// <summary>Si es válida: explicación para el panel (ej. "Captura válida: V1 está sola en 45 (no segura)").
        /// Si no: el mensaje de error semántico.</summary>
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>Qué pasó en el tablero (ej. "R2 pasa de 39 a 45; V1 vuelve a casa.").</summary>
        public string Efecto { get; set; } = string.Empty;

        public string JugadaRegistrada { get; set; } = string.Empty;
        public TipoAccion Accion { get; set; }
        public string? Ficha { get; set; }

        /// <summary>Posiciones que recorre la ficha, desde el origen hasta el destino (para animarla).</summary>
        public List<string> Ruta { get; set; } = new();

        public string? FichaCapturada { get; set; }
    }

    /// <summary>
    /// M4 · Análisis semántico. Consulta el estado y las doce reglas del apartado 1.5.3 para
    /// decidir si una tirada bien escrita es legal y, si lo es, aplica la transición δ sobre
    /// el estado recibido (el intérprete le entrega una copia y la confirma solo si es válida).
    /// </summary>
    public static class M4_Semantico
    {
        /// <summary>Ruta de un color: salida … entrada al pasillo, p1 … p7, m.</summary>
        public static List<string> ObtenerRuta(char color)
        {
            var ruta = new List<string>();
            int actual = Constantes.CasillasSalida[color];
            int fin = Constantes.EntradasPasillo[color];
            while (true)
            {
                ruta.Add(actual.ToString());
                if (actual == fin) break;
                actual = actual % Constantes.CasillasCircuito + 1;
            }
            for (int i = 1; i <= Constantes.CasillasPasillo; i++)
                ruta.Add($"p{i}");
            ruta.Add("m");
            return ruta;
        }

        /// <summary>Regla 10: ficha propia más adelantada fuera de casa y de meta (en empate, la de índice menor).</summary>
        public static string? FichaMasAdelantada(char color, M5_Estado estado)
        {
            var ruta = ObtenerRuta(color);
            return estado.Fichas
                .Where(f => f.Key[0] == color && f.Value != "c" && f.Value != "m")
                .Select(f => (Ficha: f.Key, Progreso: ruta.IndexOf(f.Value), Indice: f.Key[1]))
                .Where(x => x.Progreso >= 0)
                .OrderByDescending(x => x.Progreso)
                .ThenBy(x => x.Indice)
                .Select(x => x.Ficha)
                .FirstOrDefault();
        }

        public static ResultadoSemantico ValidarYAplicar(NodoTirada t, M5_Estado e, M0_Dado dado)
        {
            // Regla 12: una vez que hay ganador no se aceptan jugadas.
            if (e.Ganador.HasValue)
                return Error($"la partida terminó; ganó {Nombre(e.Ganador.Value)}.");

            // Regla 10: tercer 6 consecutivo.
            if (e.SeisesConsecutivos >= 3 && !e.BonoPendiente.HasValue && e.DadoPublicado == 6)
                return Penalizacion(t, e, dado);

            // Regla 9 y recurso publicado: primero el bono, después el dado.
            if (t.EsBono)
            {
                if (!e.BonoPendiente.HasValue)
                    return Error($"no hay ningún bono pendiente; el dado publicado es d{e.DadoPublicado}.");
                if (e.BonoPendiente != t.ValorRecurso)
                    return Error($"el bono pendiente es b{e.BonoPendiente}, no {t.Recurso.Lexema}.");
            }
            else
            {
                if (e.BonoPendiente.HasValue)
                    return Error($"primero debe usarse el bono pendiente b{e.BonoPendiente} (escribe b{e.BonoPendiente} …).");
                if (e.DadoPublicado != t.ValorRecurso)
                    return Error($"el dado publicado es d{e.DadoPublicado}, pero la jugada declara {t.Recurso.Lexema}.");
            }

            int valor = t.ValorRecurso;
            char color = e.ColorActivo;

            // Regla 11: paso solo si ningún movimiento es posible.
            if (t.EsPaso)
            {
                string? ejemplo = BuscarMovimientoLegal(color, valor, e);
                if (ejemplo != null)
                    return Error($"no se puede pasar: existe una jugada legal con {t.Recurso.Lexema} (por ejemplo, {t.Recurso.Lexema} {ejemplo}).");

                var paso = new ResultadoSemantico
                {
                    EsValido = true,
                    Accion = TipoAccion.Paso,
                    JugadaRegistrada = t.Texto,
                    Mensaje = $"Paso válido: ninguna ficha de {Nombre(color).ToLowerInvariant()} puede usar {t.Recurso.Lexema}.",
                    Efecto = $"Se registra paso y se consume {t.Recurso.Lexema}."
                };
                ConsumirRecurso(e, t);
                if (!t.EsBono && valor == 6) e.TiradaExtra = true;
                AvanzarTurnoORecurso(e, dado);
                return paso;
            }

            // Regla 1: la ficha debe ser del color activo y estar donde se dice.
            string ficha = t.Ficha!.Lexema;
            if (ficha[0] != color)
                return Error($"la ficha {ficha} no es de {Nombre(color).ToLowerInvariant()}, que es quien tiene el turno.");
            if (!e.Fichas.TryGetValue(ficha, out string? origen))
                return Error($"la ficha {ficha} no participa en esta partida.");
            if (origen != t.Origen!.Lexema)
                return Error($"{ficha} está en {Lugar(origen)}, no en {Lugar(t.Origen.Lexema)}.");
            if (origen == "m")
                return Error($"{ficha} ya está en la meta y no puede moverse.");

            string op = t.Operador!.Lexema;
            string destinoEscrito = t.Destino!.Lexema;
            bool anotaBarrera = t.Anotacion != null;

            // Regla 2: salir de casa.
            if (origen == "c")
                return Salida(t, e, dado, ficha, color, valor, op, destinoEscrito, anotaBarrera);

            if (destinoEscrito == "c")
                return Error("una ficha solo vuelve a casa por captura o por la penalización del tercer 6.");

            // Regla 3: avanzar exactamente el valor del recurso sobre la ruta del color.
            var ruta = ObtenerRuta(color);
            int iOrigen = ruta.IndexOf(origen);
            if (iOrigen < 0)
                return Error($"{Lugar(origen)} no está en la ruta de {Nombre(color).ToLowerInvariant()}.");

            int iDestino = iOrigen + valor;
            if (iDestino >= ruta.Count)
            {
                int faltan = ruta.Count - 1 - iOrigen;
                return Error($"para llegar a meta se necesita el número exacto: a {ficha} le faltan {faltan} y el recurso es {valor}.");
            }

            string destino = ruta[iDestino];
            if (destino != destinoEscrito)
                return Error($"con {valor} pasos desde {Lugar(origen)}, {ficha} llega a {Lugar(destino)}, no a {Lugar(destinoEscrito)}.");

            // Regla 7: ninguna ficha atraviesa una barrera.
            for (int i = iOrigen + 1; i < iDestino; i++)
            {
                if (e.HayBarrera(ruta[i]))
                {
                    var b = e.ObtenerOcupacion(ruta[i]);
                    return Error($"hay una barrera en {ruta[i]} ({b[0]} y {b[1]}) y no se puede atravesar.");
                }
            }

            var ocupantes = e.ObtenerOcupacion(destino);
            string? rival = ocupantes.FirstOrDefault(f => f[0] != color);
            int propias = ocupantes.Count(f => f[0] == color);
            var res = new ResultadoSemantico { EsValido = true, Ficha = ficha, Ruta = ruta.GetRange(iOrigen, valor + 1) };

            if (destino == "m")
            {
                // Regla 8: llegada exacta con «=».
                if (op != "=")
                    return Error($"la llegada a meta se escribe con «=» (ej. {t.Recurso.Lexema} {ficha} {origen}=m).");
                if (anotaBarrera)
                    return Error("la anotación de barrera «!» no se usa al llegar a meta.");
                res.Accion = TipoAccion.Meta;
                res.Mensaje = $"Llegada exacta: {ficha} recorre {valor} {Pasos(valor)} hasta la meta.";
                res.Efecto = $"{ficha} llega a la meta.";
            }
            else
            {
                if (op == "=")
                    return Error($"«=» solo se usa para llegar a meta; para avanzar a {Lugar(destino)} usa «-».");
                if (e.HayBarrera(destino))
                    return Error($"en {destino} hay una barrera; no se puede terminar allí.");

                if (rival != null)
                {
                    // Reglas 5 y 6: captura fuera de los seguros.
                    if (Constantes.EsSegura(destino))
                        return Error($"{destino} es casilla segura y la ocupa {rival}; no se puede capturar ni compartir.");
                    if (op != "x")
                        return Error($"{destino} está ocupada por {rival}; para capturar se usa «x» ({ficha} {origen}x{destino}).");
                    if (anotaBarrera)
                        return Error("una captura no forma barrera; quita la anotación «!».");
                    res.Accion = TipoAccion.Captura;
                    res.FichaCapturada = rival;
                    res.Mensaje = $"Captura válida: {rival} está sola en {destino} (no segura)";
                    res.Efecto = $"{ficha} pasa de {origen} a {destino}; {rival} vuelve a casa.";
                }
                else
                {
                    if (op == "x")
                        return Error($"se indicó captura «x», pero no hay ninguna ficha rival en {Lugar(destino)}.");
                    if (propias >= 2)
                        return Error($"{Lugar(destino)} ya tiene dos fichas propias.");
                    if (anotaBarrera)
                    {
                        if (Constantes.EsPasillo(destino))
                            return Error("las barreras solo se forman en el circuito, no en el pasillo.");
                        if (propias != 1)
                            return Error($"se anotó barrera «!», pero {destino} no quedará con dos fichas de {Nombre(color).ToLowerInvariant()}.");
                    }

                    res.Accion = TipoAccion.Avance;
                    bool entraPasillo = Constantes.EsPasillo(destino) && !Constantes.EsPasillo(origen);
                    res.Mensaje = anotaBarrera
                        ? $"Barrera válida: {ficha} se une a {ocupantes[0]} en {destino}."
                        : entraPasillo
                            ? $"Avance válido: {valor} {Pasos(valor)}; {ficha} entra a su pasillo."
                            : $"Avance válido: {valor} {Pasos(valor)} por la ruta de {Nombre(color).ToLowerInvariant()}, sin barreras.";
                    res.Efecto = anotaBarrera
                        ? $"{ficha} avanza de {Lugar(origen)} a {Lugar(destino)} y forma barrera."
                        : $"{ficha} avanza de {Lugar(origen)} a {Lugar(destino)}.";
                }
            }

            res.JugadaRegistrada = t.Texto;

            // Transición: se consume el recurso y después se generan los premios (regla 9).
            ConsumirRecurso(e, t);
            e.Fichas[ficha] = destino;

            if (res.Accion == TipoAccion.Captura)
            {
                e.Fichas[res.FichaCapturada!] = "c";
                e.BonoPendiente = 20;
            }
            else if (res.Accion == TipoAccion.Meta)
            {
                if (e.FichasEnMeta(color) == 4)
                    DeclararGanador(e, color);
                else
                    e.BonoPendiente = 10;
            }

            if (!t.EsBono && valor == 6 && !e.Ganador.HasValue)
                e.TiradaExtra = true;     // Regla 4: el 6 da otra tirada después de los bonos.

            AvanzarTurnoORecurso(e, dado);
            return res;
        }

        /// <summary>Regla 12: el cierre "# color" solo se acepta si ese color tiene sus cuatro fichas en meta.</summary>
        public static ResultadoSemantico ValidarCierre(Token color, M5_Estado e, bool yaRegistrado)
        {
            char c = color.Lexema[0];
            if (!e.Jugadores.Contains(c))
                return Error($"{Nombre(c).ToLowerInvariant()} no participa en esta partida.");
            if (e.FichasEnMeta(c) < 4)
                return Error($"no se puede cerrar con # {c}: {Nombre(c).ToLowerInvariant()} tiene {e.FichasEnMeta(c)}/4 fichas en meta.");
            if (yaRegistrado)
                return Error($"el registro ya está cerrado con # {c}.");

            return new ResultadoSemantico
            {
                EsValido = true,
                Accion = TipoAccion.Cierre,
                JugadaRegistrada = $"# {c}",
                Mensaje = $"Cierre válido: {Nombre(c).ToLowerInvariant()} tiene sus cuatro fichas en meta.",
                Efecto = $"Registro cerrado con # {c}."
            };
        }

        // ------------------------------------------------------------------

        private static ResultadoSemantico Salida(NodoTirada t, M5_Estado e, M0_Dado dado, string ficha, char color,
            int valor, string op, string destinoEscrito, bool anotaBarrera)
        {
            string salida = Constantes.CasillasSalida[color].ToString();
            if (valor != 5)
                return Error($"para salir de casa se necesita un 5 (el recurso es {t.Recurso.Lexema}).");
            if (op != "-")
                return Error($"la salida de casa se escribe con «-» (ej. {t.Recurso.Lexema} {ficha} c-{salida}).");
            if (destinoEscrito != salida)
                return Error($"la salida de {Nombre(color).ToLowerInvariant()} es la casilla {salida}, no {Lugar(destinoEscrito)}.");

            var ocupantes = e.ObtenerOcupacion(salida);
            string? rival = ocupantes.FirstOrDefault(f => f[0] != color);
            int propias = ocupantes.Count(f => f[0] == color);
            if (rival != null)
                return Error($"la salida {salida} es segura y la ocupa {rival}; no se puede salir.");
            if (propias >= 2)
                return Error($"la salida {salida} ya tiene dos fichas propias.");
            if (anotaBarrera && propias != 1)
                return Error($"se anotó barrera «!», pero en {salida} no hay otra ficha de {Nombre(color).ToLowerInvariant()}.");

            var res = new ResultadoSemantico
            {
                EsValido = true,
                Accion = TipoAccion.Salida,
                Ficha = ficha,
                Ruta = new List<string> { "c", salida },
                JugadaRegistrada = t.Texto,
                Mensaje = $"Salida válida: {ficha} está en casa, el recurso es 5 y la salida {salida} está libre.",
                Efecto = $"{ficha} sale de casa a la casilla {salida}."
            };

            ConsumirRecurso(e, t);
            e.Fichas[ficha] = salida;
            AvanzarTurnoORecurso(e, dado);
            return res;
        }

        private static ResultadoSemantico Penalizacion(NodoTirada t, M5_Estado e, M0_Dado dado)
        {
            char color = e.ColorActivo;
            string? penalizable = FichaMasAdelantada(color, e);

            if (t.EsBono || t.ValorRecurso != 6)
                return Error($"es el tercer 6 seguido: se debe registrar la penalización con d6, no {t.Recurso.Lexema}.");

            var res = new ResultadoSemantico { EsValido = true, Accion = TipoAccion.Penalizacion };

            if (penalizable == null)
            {
                if (!t.EsPaso)
                    return Error("tercer 6 sin fichas fuera de casa: se registra paso (d6 *).");
                res.JugadaRegistrada = "d6 *";
                res.Mensaje = "Tercer 6: no hay fichas fuera de casa que penalizar.";
                res.Efecto = "Tercer 6 seguido: termina el turno.";
            }
            else
            {
                string pos = e.Fichas[penalizable];
                string esperado = $"d6 {penalizable} {pos}-c";
                if (t.EsPaso || t.Ficha!.Lexema != penalizable || t.Origen!.Lexema != pos
                    || t.Operador!.Lexema != "-" || t.Destino!.Lexema != "c" || t.Anotacion != null)
                    return Error($"tercer 6 seguido: la ficha más adelantada es {penalizable} en {Lugar(pos)}; escribe {esperado}.");

                e.Fichas[penalizable] = "c";
                res.Ficha = penalizable;
                res.Ruta = new List<string> { pos, "c" };
                res.JugadaRegistrada = esperado;
                res.Mensaje = $"Tercer 6: {penalizable} es la ficha más adelantada.";
                res.Efecto = $"{penalizable} vuelve a casa desde {Lugar(pos)}; termina el turno.";
            }

            e.DadoPublicado = null;
            CambiarTurno(e, dado);
            return res;
        }

        /// <summary>Devuelve una jugada legal de ejemplo para el recurso, o null si no existe (regla 11).</summary>
        public static string? BuscarMovimientoLegal(char color, int valor, M5_Estado e)
        {
            var ruta = ObtenerRuta(color);
            foreach (var (ficha, pos) in e.Fichas.Where(f => f.Key[0] == color).OrderBy(f => f.Key))
            {
                if (pos == "m") continue;

                if (pos == "c")
                {
                    if (valor != 5) continue;
                    string salida = Constantes.CasillasSalida[color].ToString();
                    var oc = e.ObtenerOcupacion(salida);
                    if (oc.All(f => f[0] == color) && oc.Count < 2)
                        return $"{ficha} c-{salida}";
                    continue;
                }

                int i = ruta.IndexOf(pos);
                if (i < 0 || i + valor >= ruta.Count) continue;
                string destino = ruta[i + valor];

                bool bloqueado = false;
                for (int k = i + 1; k < i + valor && !bloqueado; k++)
                    bloqueado = e.HayBarrera(ruta[k]);
                if (bloqueado) continue;

                if (destino == "m") return $"{ficha} {pos}=m";
                if (e.HayBarrera(destino)) continue;

                var ocupantes = e.ObtenerOcupacion(destino);
                string? rival = ocupantes.FirstOrDefault(f => f[0] != color);
                if (rival != null)
                {
                    if (!Constantes.EsSegura(destino)) return $"{ficha} {pos}x{destino}";
                }
                else if (ocupantes.Count < 2)
                {
                    return $"{ficha} {pos}-{destino}";
                }
            }
            return null;
        }

        private static void ConsumirRecurso(M5_Estado e, NodoTirada t)
        {
            if (t.EsBono) e.BonoPendiente = null;
            else e.DadoPublicado = null;
        }

        private static void DeclararGanador(M5_Estado e, char color)
        {
            // Regla 12: termina la partida y se cancelan los recursos pendientes.
            e.Ganador = color;
            e.BonoPendiente = null;
            e.TiradaExtra = false;
            e.DadoPublicado = null;
        }

        private static void AvanzarTurnoORecurso(M5_Estado e, M0_Dado dado)
        {
            if (e.Ganador.HasValue) return;
            if (e.BonoPendiente.HasValue) return;          // Regla 9: primero los bonos.
            if (e.TiradaExtra)                              // Regla 4: después el dado extra.
            {
                e.TiradaExtra = false;
                dado.Lanzar(e);
                return;
            }
            CambiarTurno(e, dado);
        }

        private static void CambiarTurno(M5_Estado e, M0_Dado dado)
        {
            e.SeisesConsecutivos = 0;
            e.TiradaExtra = false;
            e.TurnoIndex = (e.TurnoIndex + 1) % e.Jugadores.Count;
            if (e.TurnoIndex == 0)
                e.RondaActual++;
            dado.Lanzar(e);
        }

        private static ResultadoSemantico Error(string motivo) =>
            new() { EsValido = false, Mensaje = $"Error semántico: {motivo}" };

        private static string Nombre(char color) => Constantes.NombreColor(color);

        private static string Pasos(int n) => n == 1 ? "paso" : "pasos";

        private static string Lugar(string pos) => pos switch
        {
            "c" => "casa",
            "m" => "la meta",
            _ when Constantes.EsPasillo(pos) => pos,
            _ => pos
        };
    }
}
