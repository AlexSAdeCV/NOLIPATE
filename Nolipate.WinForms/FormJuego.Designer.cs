namespace Nolipate.WinForms
{
    partial class FormJuego
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Las posiciones están en el lienzo de diseño de 1024 × 590 (figura 2 del documento).
        /// Al ejecutar, el Escalador las adapta al tamaño real de la ventana.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.barra = new Nolipate.WinForms.PanelRedondeado();
            this.lblRonda = new System.Windows.Forms.Label();
            this.lblTurno = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.tarjetaA = new Nolipate.WinForms.TarjetaJugador();
            this.tarjetaZ = new Nolipate.WinForms.TarjetaJugador();
            this.tarjetaR = new Nolipate.WinForms.TarjetaJugador();
            this.tarjetaV = new Nolipate.WinForms.TarjetaJugador();
            this.panelDado = new Nolipate.WinForms.PanelRedondeado();
            this.lblDado = new System.Windows.Forms.Label();
            this.dado = new Nolipate.WinForms.DadoControl();
            this.lblPublicado = new System.Windows.Forms.Label();
            this.tablero = new Nolipate.WinForms.TableroControl();
            this.panel = new Nolipate.WinForms.PanelRedondeado();
            this.lblEscribe = new System.Windows.Forms.Label();
            this.caja = new Nolipate.WinForms.PanelRedondeado();
            this.entrada = new System.Windows.Forms.TextBox();
            this.btnJugar = new Nolipate.WinForms.BotonRedondo();
            this.lblEjemplos = new System.Windows.Forms.Label();
            this.lblAnalisis = new System.Windows.Forms.Label();
            this.filaLexico = new Nolipate.WinForms.FilaFase();
            this.filaSintactico = new Nolipate.WinForms.FilaFase();
            this.filaSemantico = new Nolipate.WinForms.FilaFase();
            this.resultado = new Nolipate.WinForms.CuadroResultado();
            this.lblBitacora = new System.Windows.Forms.Label();
            this.cajaBitacora = new Nolipate.WinForms.PanelRedondeado();
            this.bitacora = new Nolipate.WinForms.ListaBitacora();
            this.btnAyuda = new Nolipate.WinForms.BotonRedondo();
            this.btnDeshacer = new Nolipate.WinForms.BotonRedondo();
            this.btnExportar = new Nolipate.WinForms.BotonRedondo();
            this.btnSalir = new Nolipate.WinForms.BotonRedondo();
            this.lblPie = new System.Windows.Forms.Label();
            this.barra.SuspendLayout();
            this.panelDado.SuspendLayout();
            this.panel.SuspendLayout();
            this.caja.SuspendLayout();
            this.cajaBitacora.SuspendLayout();
            this.SuspendLayout();
            //
            // barra
            //
            this.barra.Controls.Add(this.lblRonda);
            this.barra.Controls.Add(this.lblTurno);
            this.barra.Controls.Add(this.lblInfo);
            this.barra.Location = new System.Drawing.Point(15, 9);
            this.barra.Name = "barra";
            this.barra.Radio = 0.32F;
            this.barra.Relleno = System.Drawing.Color.FromArgb(46, 34, 112);
            this.barra.Size = new System.Drawing.Size(645, 34);
            //
            // lblRonda
            //
            this.lblRonda.BackColor = System.Drawing.Color.Transparent;
            this.lblRonda.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRonda.ForeColor = System.Drawing.Color.White;
            this.lblRonda.Location = new System.Drawing.Point(16, 0);
            this.lblRonda.Name = "lblRonda";
            this.lblRonda.Size = new System.Drawing.Size(92, 34);
            this.lblRonda.Text = "Ronda 1";
            this.lblRonda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRonda.UseMnemonic = false;
            //
            // lblTurno
            //
            this.lblTurno.BackColor = System.Drawing.Color.Transparent;
            this.lblTurno.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTurno.ForeColor = System.Drawing.Color.FromArgb(255, 200, 92);
            this.lblTurno.Location = new System.Drawing.Point(110, 0);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(196, 34);
            this.lblTurno.Text = "Turno de:  AMARILLO";
            this.lblTurno.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTurno.UseMnemonic = false;
            //
            // lblInfo
            //
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(308, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(334, 34);
            this.lblInfo.Text = "Seises seguidos: 0    Bono pendiente: —    Tirada extra: no";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInfo.UseMnemonic = false;
            //
            // tarjetaA
            //
            this.tarjetaA.Activo = true;
            this.tarjetaA.ColorJugador = 'A';
            this.tarjetaA.Location = new System.Drawing.Point(22, 68);
            this.tarjetaA.Name = "tarjetaA";
            this.tarjetaA.Nombre = "Amarillo";
            this.tarjetaA.Size = new System.Drawing.Size(143, 54);
            //
            // tarjetaZ
            //
            this.tarjetaZ.ColorJugador = 'Z';
            this.tarjetaZ.Location = new System.Drawing.Point(22, 268);
            this.tarjetaZ.Name = "tarjetaZ";
            this.tarjetaZ.Nombre = "Azul";
            this.tarjetaZ.Size = new System.Drawing.Size(143, 54);
            //
            // tarjetaR
            //
            this.tarjetaR.ColorJugador = 'R';
            this.tarjetaR.Location = new System.Drawing.Point(22, 365);
            this.tarjetaR.Name = "tarjetaR";
            this.tarjetaR.Nombre = "Rojo";
            this.tarjetaR.Size = new System.Drawing.Size(143, 54);
            //
            // tarjetaV
            //
            this.tarjetaV.ColorJugador = 'V';
            this.tarjetaV.Location = new System.Drawing.Point(22, 467);
            this.tarjetaV.Name = "tarjetaV";
            this.tarjetaV.Nombre = "Verde";
            this.tarjetaV.Size = new System.Drawing.Size(143, 54);
            //
            // panelDado
            //
            this.panelDado.Controls.Add(this.lblDado);
            this.panelDado.Controls.Add(this.dado);
            this.panelDado.Controls.Add(this.lblPublicado);
            this.panelDado.Location = new System.Drawing.Point(52, 133);
            this.panelDado.Name = "panelDado";
            this.panelDado.Radio = 0.14F;
            this.panelDado.Relleno = System.Drawing.Color.FromArgb(58, 43, 142);
            this.panelDado.Size = new System.Drawing.Size(90, 112);
            //
            // lblDado
            //
            this.lblDado.BackColor = System.Drawing.Color.Transparent;
            this.lblDado.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDado.ForeColor = System.Drawing.Color.White;
            this.lblDado.Location = new System.Drawing.Point(0, 5);
            this.lblDado.Name = "lblDado";
            this.lblDado.Size = new System.Drawing.Size(90, 22);
            this.lblDado.Text = "DADO";
            this.lblDado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dado
            //
            this.dado.Location = new System.Drawing.Point(17, 27);
            this.dado.Name = "dado";
            this.dado.Size = new System.Drawing.Size(56, 56);
            this.dado.TabStop = false;
            //
            // lblPublicado
            //
            this.lblPublicado.BackColor = System.Drawing.Color.Transparent;
            this.lblPublicado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPublicado.ForeColor = System.Drawing.Color.FromArgb(255, 216, 77);
            this.lblPublicado.Location = new System.Drawing.Point(0, 84);
            this.lblPublicado.Name = "lblPublicado";
            this.lblPublicado.Size = new System.Drawing.Size(90, 22);
            this.lblPublicado.Text = "publicado: 6";
            this.lblPublicado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // tablero
            //
            this.tablero.Location = new System.Drawing.Point(170, 55);
            this.tablero.Name = "tablero";
            this.tablero.Size = new System.Drawing.Size(470, 470);
            //
            // panel
            //
            this.panel.Controls.Add(this.lblEscribe);
            this.panel.Controls.Add(this.caja);
            this.panel.Controls.Add(this.btnJugar);
            this.panel.Controls.Add(this.lblEjemplos);
            this.panel.Controls.Add(this.lblAnalisis);
            this.panel.Controls.Add(this.filaLexico);
            this.panel.Controls.Add(this.filaSintactico);
            this.panel.Controls.Add(this.filaSemantico);
            this.panel.Controls.Add(this.resultado);
            this.panel.Controls.Add(this.lblBitacora);
            this.panel.Controls.Add(this.cajaBitacora);
            this.panel.Controls.Add(this.btnAyuda);
            this.panel.Controls.Add(this.btnDeshacer);
            this.panel.Controls.Add(this.btnExportar);
            this.panel.Controls.Add(this.btnSalir);
            this.panel.Controls.Add(this.lblPie);
            this.panel.Location = new System.Drawing.Point(667, 9);
            this.panel.Name = "panel";
            this.panel.Radio = 0.045F;
            this.panel.Relleno = System.Drawing.Color.White;
            this.panel.Sombra = true;
            this.panel.Size = new System.Drawing.Size(342, 563);
            //
            // lblEscribe
            //
            this.lblEscribe.BackColor = System.Drawing.Color.Transparent;
            this.lblEscribe.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblEscribe.ForeColor = System.Drawing.Color.FromArgb(58, 40, 140);
            this.lblEscribe.Location = new System.Drawing.Point(17, 7);
            this.lblEscribe.Name = "lblEscribe";
            this.lblEscribe.Size = new System.Drawing.Size(300, 24);
            this.lblEscribe.Text = "Escribe tu jugada (NLPT)";
            this.lblEscribe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // caja
            //
            this.caja.Borde = System.Drawing.Color.FromArgb(58, 40, 140);
            this.caja.Controls.Add(this.entrada);
            this.caja.GrosorBorde = 2.2F;
            this.caja.Location = new System.Drawing.Point(17, 35);
            this.caja.Name = "caja";
            this.caja.Radio = 0.18F;
            this.caja.Relleno = System.Drawing.Color.White;
            this.caja.Size = new System.Drawing.Size(225, 34);
            //
            // entrada
            //
            this.entrada.BackColor = System.Drawing.Color.White;
            this.entrada.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entrada.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.entrada.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.entrada.Location = new System.Drawing.Point(10, 6);
            this.entrada.MaxLength = 60;
            this.entrada.Name = "entrada";
            this.entrada.PlaceholderText = "Escribe tu jugada";
            this.entrada.Size = new System.Drawing.Size(205, 22);
            this.entrada.TabIndex = 0;
            //
            // btnJugar
            //
            this.btnJugar.AlturaRelieve = 0.1F;
            this.btnJugar.ColorTexto = System.Drawing.Color.FromArgb(66, 40, 12);
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnJugar.Location = new System.Drawing.Point(251, 35);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Radio = 0.2F;
            this.btnJugar.Relieve = System.Drawing.Color.FromArgb(214, 140, 18);
            this.btnJugar.Relleno = System.Drawing.Color.FromArgb(253, 182, 40);
            this.btnJugar.RellenoSobre = System.Drawing.Color.FromArgb(255, 196, 70);
            this.btnJugar.Size = new System.Drawing.Size(75, 34);
            this.btnJugar.Text = "JUGAR ▶";
            //
            // lblEjemplos
            //
            this.lblEjemplos.BackColor = System.Drawing.Color.Transparent;
            this.lblEjemplos.Font = new System.Drawing.Font("Segoe UI", 8.6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEjemplos.ForeColor = System.Drawing.Color.FromArgb(112, 112, 130);
            this.lblEjemplos.Location = new System.Drawing.Point(17, 71);
            this.lblEjemplos.Name = "lblEjemplos";
            this.lblEjemplos.Size = new System.Drawing.Size(320, 16);
            this.lblEjemplos.Text = "Ejemplos: d5 A3 c-5  ·  d4 A1 5-9  ·  b20 R2 45-65  ·  d3 *";
            this.lblEjemplos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEjemplos.UseMnemonic = false;
            //
            // lblAnalisis
            //
            this.lblAnalisis.BackColor = System.Drawing.Color.Transparent;
            this.lblAnalisis.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAnalisis.ForeColor = System.Drawing.Color.FromArgb(58, 40, 140);
            this.lblAnalisis.Location = new System.Drawing.Point(17, 90);
            this.lblAnalisis.Name = "lblAnalisis";
            this.lblAnalisis.Size = new System.Drawing.Size(300, 24);
            this.lblAnalisis.Text = "Análisis de la jugada";
            this.lblAnalisis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // filaLexico
            //
            this.filaLexico.Location = new System.Drawing.Point(17, 118);
            this.filaLexico.Name = "filaLexico";
            this.filaLexico.Size = new System.Drawing.Size(309, 28);
            this.filaLexico.Titulo = "Léxico";
            //
            // filaSintactico
            //
            this.filaSintactico.Location = new System.Drawing.Point(17, 152);
            this.filaSintactico.Name = "filaSintactico";
            this.filaSintactico.Size = new System.Drawing.Size(309, 28);
            this.filaSintactico.Titulo = "Sintáctico";
            //
            // filaSemantico
            //
            this.filaSemantico.Location = new System.Drawing.Point(17, 187);
            this.filaSemantico.Name = "filaSemantico";
            this.filaSemantico.Size = new System.Drawing.Size(309, 28);
            this.filaSemantico.Titulo = "Semántico";
            //
            // resultado
            //
            this.resultado.Location = new System.Drawing.Point(17, 226);
            this.resultado.Name = "resultado";
            this.resultado.Size = new System.Drawing.Size(309, 36);
            //
            // lblBitacora
            //
            this.lblBitacora.BackColor = System.Drawing.Color.Transparent;
            this.lblBitacora.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBitacora.ForeColor = System.Drawing.Color.FromArgb(58, 40, 140);
            this.lblBitacora.Location = new System.Drawing.Point(17, 268);
            this.lblBitacora.Name = "lblBitacora";
            this.lblBitacora.Size = new System.Drawing.Size(300, 24);
            this.lblBitacora.Text = "Bitácora de la partida";
            this.lblBitacora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cajaBitacora
            //
            this.cajaBitacora.Borde = System.Drawing.Color.FromArgb(206, 206, 218);
            this.cajaBitacora.Controls.Add(this.bitacora);
            this.cajaBitacora.GrosorBorde = 1.5F;
            this.cajaBitacora.Location = new System.Drawing.Point(17, 295);
            this.cajaBitacora.Name = "cajaBitacora";
            this.cajaBitacora.Radio = 0.045F;
            this.cajaBitacora.Relleno = System.Drawing.Color.White;
            this.cajaBitacora.Size = new System.Drawing.Size(309, 176);
            //
            // bitacora
            //
            this.bitacora.Font = new System.Drawing.Font("Consolas", 9.7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bitacora.Location = new System.Drawing.Point(8, 7);
            this.bitacora.Name = "bitacora";
            this.bitacora.Size = new System.Drawing.Size(293, 162);
            this.bitacora.TabStop = false;
            //
            // btnAyuda
            //
            this.btnAyuda.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAyuda.Location = new System.Drawing.Point(17, 490);
            this.btnAyuda.Name = "btnAyuda";
            this.btnAyuda.Size = new System.Drawing.Size(72, 30);
            this.btnAyuda.Text = "Ayuda";
            //
            // btnDeshacer
            //
            this.btnDeshacer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnDeshacer.Location = new System.Drawing.Point(96, 490);
            this.btnDeshacer.Name = "btnDeshacer";
            this.btnDeshacer.Size = new System.Drawing.Size(72, 30);
            this.btnDeshacer.Text = "Deshacer";
            //
            // btnExportar
            //
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnExportar.Location = new System.Drawing.Point(174, 490);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(72, 30);
            this.btnExportar.Text = "Exportar";
            //
            // btnSalir
            //
            this.btnSalir.ColorTexto = System.Drawing.Color.FromArgb(214, 52, 58);
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSalir.Location = new System.Drawing.Point(253, 490);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Relieve = System.Drawing.Color.FromArgb(236, 190, 194);
            this.btnSalir.Relleno = System.Drawing.Color.FromArgb(252, 226, 228);
            this.btnSalir.RellenoSobre = System.Drawing.Color.FromArgb(250, 212, 215);
            this.btnSalir.Size = new System.Drawing.Size(73, 30);
            this.btnSalir.Text = "Salir";
            //
            // lblPie
            //
            this.lblPie.BackColor = System.Drawing.Color.Transparent;
            this.lblPie.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPie.ForeColor = System.Drawing.Color.FromArgb(112, 112, 130);
            this.lblPie.Location = new System.Drawing.Point(17, 534);
            this.lblPie.Name = "lblPie";
            this.lblPie.Size = new System.Drawing.Size(320, 18);
            this.lblPie.Text = "La interfaz no mueve fichas por sí sola: toda jugada pasa por el compilador.";
            this.lblPie.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FormJuego
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(80, 52, 170);
            this.ClientSize = new System.Drawing.Size(1024, 590);
            this.Controls.Add(this.barra);
            this.Controls.Add(this.tarjetaA);
            this.Controls.Add(this.tarjetaZ);
            this.Controls.Add(this.tarjetaR);
            this.Controls.Add(this.tarjetaV);
            this.Controls.Add(this.panelDado);
            this.Controls.Add(this.tablero);
            this.Controls.Add(this.panel);
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormJuego";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NOLIPATE — Parchís por texto";
            this.barra.ResumeLayout(false);
            this.panelDado.ResumeLayout(false);
            this.caja.ResumeLayout(false);
            this.caja.PerformLayout();
            this.cajaBitacora.ResumeLayout(false);
            this.panel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Nolipate.WinForms.PanelRedondeado barra;
        private System.Windows.Forms.Label lblRonda;
        private System.Windows.Forms.Label lblTurno;
        private System.Windows.Forms.Label lblInfo;
        private Nolipate.WinForms.TarjetaJugador tarjetaA;
        private Nolipate.WinForms.TarjetaJugador tarjetaZ;
        private Nolipate.WinForms.TarjetaJugador tarjetaR;
        private Nolipate.WinForms.TarjetaJugador tarjetaV;
        private Nolipate.WinForms.PanelRedondeado panelDado;
        private System.Windows.Forms.Label lblDado;
        private Nolipate.WinForms.DadoControl dado;
        private System.Windows.Forms.Label lblPublicado;
        private Nolipate.WinForms.TableroControl tablero;
        private Nolipate.WinForms.PanelRedondeado panel;
        private System.Windows.Forms.Label lblEscribe;
        private Nolipate.WinForms.PanelRedondeado caja;
        private System.Windows.Forms.TextBox entrada;
        private Nolipate.WinForms.BotonRedondo btnJugar;
        private System.Windows.Forms.Label lblEjemplos;
        private System.Windows.Forms.Label lblAnalisis;
        private Nolipate.WinForms.FilaFase filaLexico;
        private Nolipate.WinForms.FilaFase filaSintactico;
        private Nolipate.WinForms.FilaFase filaSemantico;
        private Nolipate.WinForms.CuadroResultado resultado;
        private System.Windows.Forms.Label lblBitacora;
        private Nolipate.WinForms.PanelRedondeado cajaBitacora;
        private Nolipate.WinForms.ListaBitacora bitacora;
        private Nolipate.WinForms.BotonRedondo btnAyuda;
        private Nolipate.WinForms.BotonRedondo btnDeshacer;
        private Nolipate.WinForms.BotonRedondo btnExportar;
        private Nolipate.WinForms.BotonRedondo btnSalir;
        private System.Windows.Forms.Label lblPie;
    }
}
