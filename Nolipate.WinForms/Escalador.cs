namespace Nolipate.WinForms
{
    /// <summary>
    /// Coloca los controles con coordenadas de un lienzo de diseño fijo (tomado de las figuras del
    /// documento) y los escala, junto con sus fuentes, al tamaño real de la ventana sin deformarlos.
    /// </summary>
    internal sealed class Escalador
    {
        private readonly Control _raiz;
        private readonly SizeF _diseno;
        private readonly Dictionary<Control, Item> _items = new();

        private sealed class Item
        {
            public RectangleF Rect;
            public float? Fuente;
            public FontStyle Estilo;
            public string Familia = Tema.Fuente;
            public Font? Creada;
        }

        public Escalador(Control raiz, SizeF diseno)
        {
            _raiz = raiz;
            _diseno = diseno;
        }

        public float Escala { get; private set; } = 1f;
        public PointF Origen { get; private set; }

        public event Action? Aplicado;

        /// <summary>Registra un control. Las coordenadas son relativas a su contenedor, en unidades de diseño.</summary>
        public T Colocar<T>(T c, float x, float y, float w, float h, float? fuente = null,
            FontStyle estilo = FontStyle.Regular, string? familia = null) where T : Control
        {
            if (!_items.TryGetValue(c, out var item))
                _items[c] = item = new Item();
            item.Rect = new RectangleF(x, y, w, h);
            item.Fuente = fuente;
            item.Estilo = estilo;
            item.Familia = familia ?? Tema.Fuente;
            return c;
        }

        /// <summary>
        /// Registra todos los controles creados por InitializeComponent: su posición y su fuente en el
        /// diseñador (lienzo de diseño) se toman como medidas de referencia para escalar.
        /// </summary>
        public void RegistrarControles(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (!_items.ContainsKey(c))
                {
                    var f = c.Font;
                    _items[c] = new Item
                    {
                        Rect = c.Bounds,
                        Fuente = f.Unit == GraphicsUnit.Pixel ? f.Size : f.SizeInPoints * 96f / 72f,
                        Estilo = f.Style,
                        Familia = f.FontFamily.Name
                    };
                }
                if (c.Controls.Count > 0 && c is not UserControl && c is not TextBoxBase && c is not ListBox)
                    RegistrarControles(c);
            }
        }

        public void Mover(Control c, float x, float y)
        {
            if (_items.TryGetValue(c, out var item))
                item.Rect.Location = new PointF(x, y);
        }

        public void Aplicar()
        {
            var cs = _raiz.ClientSize;
            if (cs.Width <= 0 || cs.Height <= 0) return;

            Escala = Math.Min(cs.Width / _diseno.Width, cs.Height / _diseno.Height);
            Origen = new PointF((cs.Width - _diseno.Width * Escala) / 2f, (cs.Height - _diseno.Height * Escala) / 2f);

            _raiz.SuspendLayout();
            foreach (var (c, it) in _items)
            {
                Posicionar(c, it);
                if (it.Fuente.HasValue)
                {
                    float tamano = Math.Max(1f, it.Fuente.Value * Escala);
                    // Si el tamaño no cambió se conserva la fuente actual. Ojo: Control.Font ignora una fuente
                    // "igual" a la que ya tiene, así que liberar la anterior dejaría al control con una fuente liberada.
                    if (it.Creada != null && Math.Abs(it.Creada.Size - tamano) < 0.01f && ReferenceEquals(c.Font, it.Creada))
                        continue;

                    var nueva = new Font(it.Familia, tamano, it.Estilo, GraphicsUnit.Pixel);
                    c.Font = nueva;
                    if (ReferenceEquals(c.Font, nueva))
                    {
                        it.Creada?.Dispose();
                        it.Creada = nueva;
                    }
                    else
                    {
                        nueva.Dispose();   // el control conservó su fuente; no se toca
                    }
                }
            }
            _raiz.ResumeLayout(true);
            Aplicado?.Invoke();
            _raiz.Invalidate(true);
        }

        /// <summary>Reposiciona un solo control con la escala actual (sin recrear fuentes).</summary>
        public void AplicarUno(Control c)
        {
            if (_items.TryGetValue(c, out var it))
                Posicionar(c, it);
        }

        private void Posicionar(Control c, Item it)
        {
            float ox = c.Parent == _raiz ? Origen.X : 0;
            float oy = c.Parent == _raiz ? Origen.Y : 0;
            int x = (int)Math.Round(ox + it.Rect.X * Escala);
            int y = (int)Math.Round(oy + it.Rect.Y * Escala);
            int r = (int)Math.Round(ox + it.Rect.Right * Escala);
            int b = (int)Math.Round(oy + it.Rect.Bottom * Escala);
            c.Bounds = new Rectangle(x, y, Math.Max(1, r - x), Math.Max(1, b - y));
        }

        /// <summary>Transforma el Graphics del contenedor raíz para dibujar en unidades de diseño.</summary>
        public void TransformarADiseno(Graphics g)
        {
            g.TranslateTransform(Origen.X, Origen.Y);
            g.ScaleTransform(Escala, Escala);
        }
    }
}
