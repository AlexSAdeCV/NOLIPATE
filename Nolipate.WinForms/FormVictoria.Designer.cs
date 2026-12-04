namespace Nolipate.WinForms
{
    partial class FormVictoria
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

        /// <summary>Lienzo de diseño de 375 × 315 (figura 9 del documento).</summary>
        private void InitializeComponent()
        {
            this.franja = new System.Windows.Forms.Panel();
            this.trofeo = new Nolipate.WinForms.TrofeoControl();
            this.lblGanador = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.lblAceptadasTexto = new System.Windows.Forms.Label();
            this.lblAceptadas = new System.Windows.Forms.Label();
            this.lblCapturasTexto = new System.Windows.Forms.Label();
            this.lblCapturas = new System.Windows.Forms.Label();
            this.lblRechazadasTexto = new System.Windows.Forms.Label();
            this.lblRechazadas = new System.Windows.Forms.Label();
            this.lblRegistro = new System.Windows.Forms.Label();
            this.btnExportar = new Nolipate.WinForms.BotonRedondo();
            this.btnVerBitacora = new Nolipate.WinForms.BotonRedondo();
            this.btnNuevaPartida = new Nolipate.WinForms.BotonRedondo();
            this.franja.SuspendLayout();
            this.SuspendLayout();
            //
            // franja
            //
            this.franja.BackColor = System.Drawing.Color.FromArgb(246, 194, 20);
            this.franja.Controls.Add(this.trofeo);
            this.franja.Location = new System.Drawing.Point(0, 0);
            this.franja.Name = "franja";
            this.franja.Size = new System.Drawing.Size(375, 82);
            //
            // trofeo
            //
            this.trofeo.Location = new System.Drawing.Point(150, 8);
            this.trofeo.Name = "trofeo";
            this.trofeo.Size = new System.Drawing.Size(76, 72);
            this.trofeo.TabStop = false;
            //
            // lblGanador
            //
            this.lblGanador.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblGanador.ForeColor = System.Drawing.Color.FromArgb(184, 134, 0);
            this.lblGanador.Location = new System.Drawing.Point(0, 88);
            this.lblGanador.Name = "lblGanador";
            this.lblGanador.Size = new System.Drawing.Size(375, 36);
            this.lblGanador.Text = "¡GANÓ AMARILLO!";
            this.lblGanador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDetalle
            //
            this.lblDetalle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetalle.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.lblDetalle.Location = new System.Drawing.Point(0, 125);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(375, 20);
            this.lblDetalle.Text = "Llevó sus cuatro fichas a la meta en la ronda 31";
            this.lblDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAceptadasTexto
            //
            this.lblAceptadasTexto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAceptadasTexto.ForeColor = System.Drawing.Color.FromArgb(70, 70, 86);
            this.lblAceptadasTexto.Location = new System.Drawing.Point(27, 152);
            this.lblAceptadasTexto.Name = "lblAceptadasTexto";
            this.lblAceptadasTexto.Size = new System.Drawing.Size(150, 20);
            this.lblAceptadasTexto.Text = "Jugadas aceptadas";
            this.lblAceptadasTexto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAceptadas
            //
            this.lblAceptadas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAceptadas.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.lblAceptadas.Location = new System.Drawing.Point(150, 152);
            this.lblAceptadas.Name = "lblAceptadas";
            this.lblAceptadas.Size = new System.Drawing.Size(200, 20);
            this.lblAceptadas.Text = "214";
            this.lblAceptadas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblCapturasTexto
            //
            this.lblCapturasTexto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCapturasTexto.ForeColor = System.Drawing.Color.FromArgb(70, 70, 86);
            this.lblCapturasTexto.Location = new System.Drawing.Point(27, 173);
            this.lblCapturasTexto.Name = "lblCapturasTexto";
            this.lblCapturasTexto.Size = new System.Drawing.Size(150, 20);
            this.lblCapturasTexto.Text = "Capturas";
            this.lblCapturasTexto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCapturas
            //
            this.lblCapturas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCapturas.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.lblCapturas.Location = new System.Drawing.Point(150, 173);
            this.lblCapturas.Name = "lblCapturas";
            this.lblCapturas.Size = new System.Drawing.Size(200, 20);
            this.lblCapturas.Text = "6";
            this.lblCapturas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblRechazadasTexto
            //
            this.lblRechazadasTexto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRechazadasTexto.ForeColor = System.Drawing.Color.FromArgb(70, 70, 86);
            this.lblRechazadasTexto.Location = new System.Drawing.Point(27, 194);
            this.lblRechazadasTexto.Name = "lblRechazadasTexto";
            this.lblRechazadasTexto.Size = new System.Drawing.Size(130, 20);
            this.lblRechazadasTexto.Text = "Jugadas rechazadas";
            this.lblRechazadasTexto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblRechazadas
            //
            this.lblRechazadas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRechazadas.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.lblRechazadas.Location = new System.Drawing.Point(150, 194);
            this.lblRechazadas.Name = "lblRechazadas";
            this.lblRechazadas.Size = new System.Drawing.Size(200, 20);
            this.lblRechazadas.Text = "17 (5 léx. · 4 sint. · 8 sem.)";
            this.lblRechazadas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblRegistro
            //
            this.lblRegistro.Font = new System.Drawing.Font("Consolas", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRegistro.ForeColor = System.Drawing.Color.FromArgb(58, 40, 140);
            this.lblRegistro.Location = new System.Drawing.Point(0, 222);
            this.lblRegistro.Name = "lblRegistro";
            this.lblRegistro.Size = new System.Drawing.Size(375, 22);
            this.lblRegistro.Text = "Registro cerrado con:  # A";
            this.lblRegistro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnExportar
            //
            this.btnExportar.AlturaRelieve = 0.1F;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnExportar.Location = new System.Drawing.Point(22, 259);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(105, 38);
            this.btnExportar.Text = "Exportar";
            //
            // btnVerBitacora
            //
            this.btnVerBitacora.AlturaRelieve = 0.1F;
            this.btnVerBitacora.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnVerBitacora.Location = new System.Drawing.Point(135, 259);
            this.btnVerBitacora.Name = "btnVerBitacora";
            this.btnVerBitacora.Size = new System.Drawing.Size(105, 38);
            this.btnVerBitacora.Text = "Ver bitácora";
            //
            // btnNuevaPartida
            //
            this.btnNuevaPartida.AlturaRelieve = 0.1F;
            this.btnNuevaPartida.ColorTexto = System.Drawing.Color.FromArgb(70, 40, 8);
            this.btnNuevaPartida.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNuevaPartida.Location = new System.Drawing.Point(248, 259);
            this.btnNuevaPartida.Name = "btnNuevaPartida";
            this.btnNuevaPartida.Relieve = System.Drawing.Color.FromArgb(200, 200, 205);
            this.btnNuevaPartida.Relleno = System.Drawing.Color.FromArgb(253, 182, 40);
            this.btnNuevaPartida.RellenoSobre = System.Drawing.Color.FromArgb(255, 196, 70);
            this.btnNuevaPartida.Size = new System.Drawing.Size(105, 38);
            this.btnNuevaPartida.Text = "Nueva partida";
            //
            // FormVictoria
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(375, 315);
            this.Controls.Add(this.franja);
            this.Controls.Add(this.lblGanador);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.lblAceptadasTexto);
            this.Controls.Add(this.lblAceptadas);
            this.Controls.Add(this.lblCapturasTexto);
            this.Controls.Add(this.lblCapturas);
            this.Controls.Add(this.lblRechazadasTexto);
            this.Controls.Add(this.lblRechazadas);
            this.Controls.Add(this.lblRegistro);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnVerBitacora);
            this.Controls.Add(this.btnNuevaPartida);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "FormVictoria";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Victoria";
            this.franja.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel franja;
        private Nolipate.WinForms.TrofeoControl trofeo;
        private System.Windows.Forms.Label lblGanador;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.Label lblAceptadasTexto;
        private System.Windows.Forms.Label lblAceptadas;
        private System.Windows.Forms.Label lblCapturasTexto;
        private System.Windows.Forms.Label lblCapturas;
        private System.Windows.Forms.Label lblRechazadasTexto;
        private System.Windows.Forms.Label lblRechazadas;
        private System.Windows.Forms.Label lblRegistro;
        private Nolipate.WinForms.BotonRedondo btnExportar;
        private Nolipate.WinForms.BotonRedondo btnVerBitacora;
        private Nolipate.WinForms.BotonRedondo btnNuevaPartida;
    }
}
