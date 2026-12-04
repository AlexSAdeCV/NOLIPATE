using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace Nolipate.WinForms
{
    /// <summary>Paleta y utilidades de dibujo (GDI+) con el estilo de los juegos de parchís para celular.</summary>
    internal static class Tema
    {
        public const string Fuente = "Segoe UI";
        public const string FuenteCodigo = "Consolas";
        public static readonly string FuenteTitulo = Existe("Segoe UI Black") ? "Segoe UI Black" : "Arial Black";

        // Fondo morado degradado
        public static readonly Color FondoArriba = Color.FromArgb(55, 41, 134);
        public static readonly Color FondoAbajo = Color.FromArgb(109, 64, 205);
        public static readonly Color BarraSuperior = Color.FromArgb(46, 34, 112);
        public static readonly Color PanelDado = Color.FromArgb(58, 43, 142);

        // Texto y controles
        public static readonly Color Morado = Color.FromArgb(58, 40, 140);
        public static readonly Color MoradoFuerte = Color.FromArgb(108, 60, 202);
        public static readonly Color Lavanda = Color.FromArgb(236, 231, 253);
        public static readonly Color LavandaHover = Color.FromArgb(222, 214, 251);
        public static readonly Color LavandaSombra = Color.FromArgb(196, 186, 232);
        public static readonly Color Naranja = Color.FromArgb(253, 182, 40);
        public static readonly Color NaranjaHover = Color.FromArgb(255, 196, 70);
        public static readonly Color NaranjaSombra = Color.FromArgb(214, 140, 18);
        public static readonly Color RosaSalir = Color.FromArgb(252, 226, 228);
        public static readonly Color RojoSalir = Color.FromArgb(214, 52, 58);
        public static readonly Color Texto = Color.FromArgb(38, 36, 54);
        public static readonly Color TextoSuave = Color.FromArgb(112, 112, 130);
        public static readonly Color AmarilloTurno = Color.FromArgb(255, 200, 92);
        public static readonly Color AmarilloDato = Color.FromArgb(255, 216, 77);

        // Panel de análisis
        public static readonly Color OkFondo = Color.FromArgb(232, 247, 237);
        public static readonly Color OkTexto = Color.FromArgb(28, 140, 66);
        public static readonly Color ErrFondo = Color.FromArgb(253, 234, 234);
        public static readonly Color ErrTexto = Color.FromArgb(206, 44, 44);
        public static readonly Color PendFondo = Color.FromArgb(243, 242, 247);
        public static readonly Color PendTexto = Color.FromArgb(150, 150, 166);
        public static readonly Color ResultadoFondo = Color.FromArgb(255, 244, 214);
        public static readonly Color ResultadoTitulo = Color.FromArgb(150, 92, 0);
        public static readonly Color ResultadoTexto = Color.FromArgb(120, 74, 0);

        // Tablero
        public static readonly Color Madera = Color.FromArgb(124, 76, 36);
        public static readonly Color MaderaClara = Color.FromArgb(150, 98, 52);
        public static readonly Color Crema = Color.FromArgb(247, 236, 218);
        public static readonly Color BordeCasilla = Color.FromArgb(214, 200, 178);
        public static readonly Color NumeroCasilla = Color.FromArgb(84, 70, 56);
        public static readonly Color SeguroFondo = Color.FromArgb(234, 224, 207);
        public static readonly Color Estrella = Color.FromArgb(201, 180, 143);

        public static Color ColorFicha(char c) => c switch
        {
            'A' => Color.FromArgb(245, 194, 17),
            'Z' => Color.FromArgb(48, 126, 228),
            'R' => Color.FromArgb(229, 57, 53),
            'V' => Color.FromArgb(44, 176, 76),
            _ => Color.Gray
        };

        /// <summary>Tono oscuro del color, para textos (nombre del color en el menú, títulos).</summary>
        public static Color ColorTexto(char c) => c switch
        {
            'A' => Color.FromArgb(184, 134, 0),
            'Z' => Color.FromArgb(30, 92, 190),
            'R' => Color.FromArgb(180, 28, 34),
            'V' => Color.FromArgb(24, 128, 54),
            _ => Texto
        };

        public static Color Aclarar(Color c, float f) => Color.FromArgb(c.A,
            (int)(c.R + (255 - c.R) * f), (int)(c.G + (255 - c.G) * f), (int)(c.B + (255 - c.B) * f));

        public static Color Oscurecer(Color c, float f) => Color.FromArgb(c.A,
            (int)(c.R * (1 - f)), (int)(c.G * (1 - f)), (int)(c.B * (1 - f)));

        public static void Calidad(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        public static GraphicsPath Redondeado(RectangleF r, float radio)
        {
            var p = new GraphicsPath();
            float d = Math.Min(radio * 2, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void RellenarRedondeado(Graphics g, Color c, RectangleF r, float radio)
        {
            using var path = Redondeado(r, radio);
            using var b = new SolidBrush(c);
            g.FillPath(b, path);
        }

        public static void PintarFondo(Graphics g, Rectangle r)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using var b = new LinearGradientBrush(r, FondoArriba, FondoAbajo, LinearGradientMode.Vertical);
            g.FillRectangle(b, r);
        }

        /// <summary>Texto con contorno (título NOLIPATE, etiquetas de las fichas, META).</summary>
        public static void TextoConContorno(Graphics g, string texto, string familia, FontStyle estilo, float tamano,
            RectangleF r, Color relleno, Color contorno, float grosor)
        {
            using var fam = new FontFamily(familia);
            using var path = new GraphicsPath();
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            path.AddString(texto, fam, (int)estilo, tamano, r, sf);
            if (grosor > 0)
            {
                using var pen = new Pen(contorno, grosor) { LineJoin = LineJoin.Round };
                g.DrawPath(pen, path);
            }
            using var b = new SolidBrush(relleno);
            g.FillPath(b, path);
        }

        public static void TextoCentrado(Graphics g, string texto, Font f, Color c, RectangleF r)
        {
            using var b = new SolidBrush(c);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.None };
            sf.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
            g.DrawString(texto, f, b, r, sf);
        }

        /// <summary>Cara de dado blanca con puntos (o un texto, para el bono).</summary>
        public static void DibujarDado(Graphics g, RectangleF r, int valor, string? texto = null, float angulo = 0)
        {
            var estado = g.Save();
            if (angulo != 0)
            {
                var c = new PointF(r.X + r.Width / 2, r.Y + r.Height / 2);
                g.TranslateTransform(c.X, c.Y);
                g.RotateTransform(angulo);
                g.TranslateTransform(-c.X, -c.Y);
            }

            float radio = r.Width * 0.18f;
            var sombra = new RectangleF(r.X + r.Width * 0.03f, r.Y + r.Height * 0.06f, r.Width, r.Height);
            RellenarRedondeado(g, Color.FromArgb(70, 20, 10, 50), sombra, radio);
            RellenarRedondeado(g, Color.FromArgb(214, 214, 224), r, radio);
            var cara = new RectangleF(r.X, r.Y, r.Width, r.Height * 0.94f);
            RellenarRedondeado(g, Color.White, cara, radio);

            if (texto != null)
            {
                using var f = new Font(Fuente, r.Height * 0.32f, FontStyle.Bold, GraphicsUnit.Pixel);
                TextoCentrado(g, texto, f, Morado, cara);
            }
            else
            {
                float p = r.Width * 0.13f;
                float[] col = { 0.27f, 0.5f, 0.73f };
                var puntos = valor switch
                {
                    1 => new[] { (1, 1) },
                    2 => new[] { (0, 0), (2, 2) },
                    3 => new[] { (0, 0), (1, 1), (2, 2) },
                    4 => new[] { (0, 0), (2, 0), (0, 2), (2, 2) },
                    5 => new[] { (0, 0), (2, 0), (1, 1), (0, 2), (2, 2) },
                    6 => new[] { (0, 0), (2, 0), (0, 1), (2, 1), (0, 2), (2, 2) },
                    _ => Array.Empty<(int, int)>()
                };
                using var b = new SolidBrush(Color.FromArgb(30, 30, 36));
                foreach (var (x, y) in puntos)
                {
                    float cx = cara.X + cara.Width * col[x];
                    float cy = cara.Y + cara.Height * col[y];
                    g.FillEllipse(b, cx - p / 2, cy - p / 2, p, p);
                }
            }
            g.Restore(estado);
        }

        /// <summary>Ficha redonda con brillo, borde y su identificador (ej. «R2»).</summary>
        public static void DibujarFicha(Graphics g, PointF c, float d, char color, string etiqueta, bool resaltada = false)
        {
            Color fill = ColorFicha(color);
            var r = new RectangleF(c.X - d / 2, c.Y - d / 2, d, d);

            if (resaltada)
            {
                float h = d * 1.42f;
                var halo = new RectangleF(c.X - h / 2, c.Y - h / 2, h, h);
                using (var b = new SolidBrush(Color.FromArgb(120, 255, 214, 60))) g.FillEllipse(b, halo);
                using (var pen = new Pen(Color.FromArgb(255, 224, 64), d * 0.09f)) g.DrawEllipse(pen, Inflar(r, d * 0.14f));
            }

            using (var b = new SolidBrush(Color.FromArgb(70, 30, 20, 40)))
                g.FillEllipse(b, r.X + d * 0.05f, r.Y + d * 0.09f, d, d);
            using (var b = new SolidBrush(Color.White))
                g.FillEllipse(b, Inflar(r, d * 0.04f));
            using (var b = new SolidBrush(fill))
                g.FillEllipse(b, r);
            using (var pen = new Pen(Oscurecer(fill, 0.18f), Math.Max(1f, d * 0.035f)))
                g.DrawEllipse(pen, r);
            using (var b = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
                g.FillEllipse(b, c.X - d * 0.33f, c.Y - d * 0.36f, d * 0.3f, d * 0.24f);

            float tam = d * 0.46f;
            TextoConContorno(g, etiqueta, Fuente, FontStyle.Bold, tam,
                new RectangleF(r.X - d, r.Y + d * 0.02f, r.Width + 2 * d, r.Height),
                Color.White, Oscurecer(fill, 0.45f), Math.Max(1f, d * 0.07f));
        }

        public static void DibujarEstrella(Graphics g, PointF c, float radio, Color relleno, Color borde)
        {
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double ang = -Math.PI / 2 + i * Math.PI / 5;
                float rr = i % 2 == 0 ? radio : radio * 0.45f;
                pts[i] = new PointF(c.X + (float)(Math.Cos(ang) * rr), c.Y + (float)(Math.Sin(ang) * rr));
            }
            using var b = new SolidBrush(relleno);
            g.FillPolygon(b, pts);
            using var pen = new Pen(borde, Math.Max(1f, radio * 0.08f)) { LineJoin = LineJoin.Round };
            g.DrawPolygon(pen, pts);
        }

        public static RectangleF Inflar(RectangleF r, float d) => new(r.X - d, r.Y - d, r.Width + 2 * d, r.Height + 2 * d);

        /// <summary>Icono «N» granate de la ventana.</summary>
        public static Icon CrearIcono()
        {
            using var bmp = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(bmp))
            {
                Calidad(g);
                g.Clear(Color.Transparent);
                using var b = new SolidBrush(Color.FromArgb(122, 28, 58));
                g.FillEllipse(b, 2, 2, 60, 60);
                using var f = new Font(Fuente, 34, FontStyle.Bold, GraphicsUnit.Pixel);
                TextoCentrado(g, "N", f, Color.White, new RectangleF(0, 2, 64, 60));
            }
            IntPtr h = bmp.GetHicon();
            using var tmp = Icon.FromHandle(h);
            var icono = (Icon)tmp.Clone();
            DestroyIcon(h);
            return icono;
        }

        private static bool Existe(string familia)
        {
            using var fonts = new InstalledFontCollection();
            return fonts.Families.Any(f => f.Name.Equals(familia, StringComparison.OrdinalIgnoreCase));
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr handle);
    }
}
