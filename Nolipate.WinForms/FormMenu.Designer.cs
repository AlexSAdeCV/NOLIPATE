namespace Nolipate.WinForms
{
    partial class FormMenu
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
        /// Las posiciones están en el lienzo de diseño de 1024 × 590 (figura 4 del documento).
        /// Al ejecutar, el Escalador las adapta al tamaño real de la ventana.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dadoIzquierdo = new Nolipate.WinForms.DadoControl();
            this.dadoDerecho = new Nolipate.WinForms.DadoControl();
            this.titulo = new Nolipate.WinForms.TituloNolipate();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.tarjeta = new Nolipate.WinForms.PanelRedondeado();
            this.lblPregunta = new System.Windows.Forms.Label();
            this.btnDos = new Nolipate.WinForms.BotonRedondo();
            this.btnTres = new Nolipate.WinForms.BotonRedondo();
            this.btnCuatro = new Nolipate.WinForms.BotonRedondo();
            this.lblColores = new System.Windows.Forms.Label();
            this.circuloA = new Nolipate.WinForms.CirculoColor();
            this.lblNombreA = new System.Windows.Forms.Label();
            this.cajaA = new Nolipate.WinForms.PanelRedondeado();
            this.txtNombreA = new System.Windows.Forms.TextBox();
            this.asaA = new System.Windows.Forms.Label();
            this.circuloZ = new Nolipate.WinForms.CirculoColor();
            this.lblNombreZ = new System.Windows.Forms.Label();
            this.cajaZ = new Nolipate.WinForms.PanelRedondeado();
            this.txtNombreZ = new System.Windows.Forms.TextBox();
            this.asaZ = new System.Windows.Forms.Label();
            this.circuloR = new Nolipate.WinForms.CirculoColor();
            this.lblNombreR = new System.Windows.Forms.Label();
            this.cajaR = new Nolipate.WinForms.PanelRedondeado();
            this.txtNombreR = new System.Windows.Forms.TextBox();
            this.asaR = new System.Windows.Forms.Label();
            this.circuloV = new Nolipate.WinForms.CirculoColor();
            this.lblNombreV = new System.Windows.Forms.Label();
            this.cajaV = new Nolipate.WinForms.PanelRedondeado();
            this.txtNombreV = new System.Windows.Forms.TextBox();
            this.asaV = new System.Windows.Forms.Label();
            this.btnJugar = new Nolipate.WinForms.BotonRedondo();
            this.btnComoSeJuega = new Nolipate.WinForms.BotonRedondo();
            this.btnNotacion = new Nolipate.WinForms.BotonRedondo();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tarjeta.SuspendLayout();
            this.cajaA.SuspendLayout();
            this.cajaZ.SuspendLayout();
            this.cajaR.SuspendLayout();
            this.cajaV.SuspendLayout();
            this.SuspendLayout();
            //
            // dadoIzquierdo
            //
            this.dadoIzquierdo.Cara = 5;
            this.dadoIzquierdo.Location = new System.Drawing.Point(247, 43);
            this.dadoIzquierdo.Name = "dadoIzquierdo";
            this.dadoIzquierdo.Size = new System.Drawing.Size(52, 52);
            this.dadoIzquierdo.TabStop = false;
            //
            // dadoDerecho
            //
            this.dadoDerecho.Cara = 6;
            this.dadoDerecho.Location = new System.Drawing.Point(727, 43);
            this.dadoDerecho.Name = "dadoDerecho";
            this.dadoDerecho.Size = new System.Drawing.Size(52, 52);
            this.dadoDerecho.TabStop = false;
            //
            // titulo
            //
            this.titulo.Location = new System.Drawing.Point(312, 22);
            this.titulo.Name = "titulo";
            this.titulo.Size = new System.Drawing.Size(400, 72);
            this.titulo.TabStop = false;
            this.titulo.Text = "NOLIPATE";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(300, 90);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(424, 28);
            this.lblSubtitulo.Text = "Parchís por texto";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // tarjeta
            //
            this.tarjeta.Controls.Add(this.lblPregunta);
            this.tarjeta.Controls.Add(this.btnDos);
            this.tarjeta.Controls.Add(this.btnTres);
            this.tarjeta.Controls.Add(this.btnCuatro);
            this.tarjeta.Controls.Add(this.lblColores);
            this.tarjeta.Controls.Add(this.circuloA);
            this.tarjeta.Controls.Add(this.lblNombreA);
            this.tarjeta.Controls.Add(this.cajaA);
            this.tarjeta.Controls.Add(this.asaA);
            this.tarjeta.Controls.Add(this.circuloZ);
            this.tarjeta.Controls.Add(this.lblNombreZ);
            this.tarjeta.Controls.Add(this.cajaZ);
            this.tarjeta.Controls.Add(this.asaZ);
            this.tarjeta.Controls.Add(this.circuloR);
            this.tarjeta.Controls.Add(this.lblNombreR);
            this.tarjeta.Controls.Add(this.cajaR);
            this.tarjeta.Controls.Add(this.asaR);
            this.tarjeta.Controls.Add(this.circuloV);
            this.tarjeta.Controls.Add(this.lblNombreV);
            this.tarjeta.Controls.Add(this.cajaV);
            this.tarjeta.Controls.Add(this.asaV);
            this.tarjeta.Controls.Add(this.btnJugar);
            this.tarjeta.Location = new System.Drawing.Point(212, 140);
            this.tarjeta.Name = "tarjeta";
            this.tarjeta.Radio = 0.07F;
            this.tarjeta.Relleno = System.Drawing.Color.White;
            this.tarjeta.Sombra = true;
            this.tarjeta.Size = new System.Drawing.Size(600, 390);
            //
            // lblPregunta
            //
            this.lblPregunta.BackColor = System.Drawing.Color.Transparent;
            this.lblPregunta.Font = new System.Drawing.Font("Segoe UI", 17.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPregunta.ForeColor = System.Drawing.Color.FromArgb(58, 40, 140);
            this.lblPregunta.Location = new System.Drawing.Point(0, 10);
            this.lblPregunta.Name = "lblPregunta";
            this.lblPregunta.Size = new System.Drawing.Size(600, 32);
            this.lblPregunta.Text = "¿Cuántos jugadores?";
            this.lblPregunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnDos
            //
            this.btnDos.AlturaRelieve = 0F;
            this.btnDos.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnDos.Location = new System.Drawing.Point(112, 49);
            this.btnDos.Name = "btnDos";
            this.btnDos.Radio = 0.2F;
            this.btnDos.Size = new System.Drawing.Size(112, 52);
            this.btnDos.Text = "2 jugadores";
            //
            // btnTres
            //
            this.btnTres.AlturaRelieve = 0F;
            this.btnTres.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnTres.Location = new System.Drawing.Point(244, 49);
            this.btnTres.Name = "btnTres";
            this.btnTres.Radio = 0.2F;
            this.btnTres.Size = new System.Drawing.Size(112, 52);
            this.btnTres.Text = "3 jugadores";
            //
            // btnCuatro
            //
            this.btnCuatro.AlturaRelieve = 0F;
            this.btnCuatro.ColorTexto = System.Drawing.Color.White;
            this.btnCuatro.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnCuatro.Location = new System.Drawing.Point(375, 49);
            this.btnCuatro.Name = "btnCuatro";
            this.btnCuatro.Radio = 0.2F;
            this.btnCuatro.Relleno = System.Drawing.Color.FromArgb(108, 60, 202);
            this.btnCuatro.Size = new System.Drawing.Size(112, 52);
            this.btnCuatro.Text = "4 jugadores";
            //
            // lblColores
            //
            this.lblColores.BackColor = System.Drawing.Color.Transparent;
            this.lblColores.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblColores.ForeColor = System.Drawing.Color.FromArgb(112, 112, 130);
            this.lblColores.Location = new System.Drawing.Point(0, 113);
            this.lblColores.Name = "lblColores";
            this.lblColores.Size = new System.Drawing.Size(600, 24);
            this.lblColores.Text = "Colores y nombres (el orden de juego es el de la lista)";
            this.lblColores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Fila Amarillo (y = 145)
            //
            this.circuloA.ColorJugador = 'A';
            this.circuloA.Location = new System.Drawing.Point(74, 149);
            this.circuloA.Name = "circuloA";
            this.circuloA.Size = new System.Drawing.Size(27, 27);
            this.lblNombreA.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreA.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreA.ForeColor = System.Drawing.Color.FromArgb(184, 134, 0);
            this.lblNombreA.Location = new System.Drawing.Point(117, 145);
            this.lblNombreA.Name = "lblNombreA";
            this.lblNombreA.Size = new System.Drawing.Size(95, 36);
            this.lblNombreA.Text = "Amarillo";
            this.lblNombreA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cajaA.Borde = System.Drawing.Color.FromArgb(196, 196, 206);
            this.cajaA.Controls.Add(this.txtNombreA);
            this.cajaA.GrosorBorde = 1.5F;
            this.cajaA.Location = new System.Drawing.Point(207, 148);
            this.cajaA.Name = "cajaA";
            this.cajaA.Radio = 0.16F;
            this.cajaA.Relleno = System.Drawing.Color.FromArgb(246, 246, 249);
            this.cajaA.Size = new System.Drawing.Size(226, 29);
            this.txtNombreA.BackColor = System.Drawing.Color.FromArgb(246, 246, 249);
            this.txtNombreA.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombreA.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNombreA.Location = new System.Drawing.Point(10, 6);
            this.txtNombreA.MaxLength = 18;
            this.txtNombreA.Name = "txtNombreA";
            this.txtNombreA.PlaceholderText = "Nombre del jugador";
            this.txtNombreA.Size = new System.Drawing.Size(205, 17);
            this.asaA.BackColor = System.Drawing.Color.Transparent;
            this.asaA.Cursor = System.Windows.Forms.Cursors.SizeNS;
            this.asaA.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.asaA.ForeColor = System.Drawing.Color.FromArgb(150, 150, 165);
            this.asaA.Location = new System.Drawing.Point(466, 145);
            this.asaA.Name = "asaA";
            this.asaA.Size = new System.Drawing.Size(26, 36);
            this.asaA.Text = "☰";
            this.asaA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.asaA, "Arrastra para cambiar el orden de juego");
            //
            // Fila Azul (y = 188)
            //
            this.circuloZ.ColorJugador = 'Z';
            this.circuloZ.Location = new System.Drawing.Point(74, 192);
            this.circuloZ.Name = "circuloZ";
            this.circuloZ.Size = new System.Drawing.Size(27, 27);
            this.lblNombreZ.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreZ.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreZ.ForeColor = System.Drawing.Color.FromArgb(30, 92, 190);
            this.lblNombreZ.Location = new System.Drawing.Point(117, 188);
            this.lblNombreZ.Name = "lblNombreZ";
            this.lblNombreZ.Size = new System.Drawing.Size(95, 36);
            this.lblNombreZ.Text = "Azul";
            this.lblNombreZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cajaZ.Borde = System.Drawing.Color.FromArgb(196, 196, 206);
            this.cajaZ.Controls.Add(this.txtNombreZ);
            this.cajaZ.GrosorBorde = 1.5F;
            this.cajaZ.Location = new System.Drawing.Point(207, 191);
            this.cajaZ.Name = "cajaZ";
            this.cajaZ.Radio = 0.16F;
            this.cajaZ.Relleno = System.Drawing.Color.FromArgb(246, 246, 249);
            this.cajaZ.Size = new System.Drawing.Size(226, 29);
            this.txtNombreZ.BackColor = System.Drawing.Color.FromArgb(246, 246, 249);
            this.txtNombreZ.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombreZ.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNombreZ.Location = new System.Drawing.Point(10, 6);
            this.txtNombreZ.MaxLength = 18;
            this.txtNombreZ.Name = "txtNombreZ";
            this.txtNombreZ.PlaceholderText = "Nombre del jugador";
            this.txtNombreZ.Size = new System.Drawing.Size(205, 17);
            this.asaZ.BackColor = System.Drawing.Color.Transparent;
            this.asaZ.Cursor = System.Windows.Forms.Cursors.SizeNS;
            this.asaZ.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.asaZ.ForeColor = System.Drawing.Color.FromArgb(150, 150, 165);
            this.asaZ.Location = new System.Drawing.Point(466, 188);
            this.asaZ.Name = "asaZ";
            this.asaZ.Size = new System.Drawing.Size(26, 36);
            this.asaZ.Text = "☰";
            this.asaZ.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.asaZ, "Arrastra para cambiar el orden de juego");
            //
            // Fila Rojo (y = 232)
            //
            this.circuloR.ColorJugador = 'R';
            this.circuloR.Location = new System.Drawing.Point(74, 236);
            this.circuloR.Name = "circuloR";
            this.circuloR.Size = new System.Drawing.Size(27, 27);
            this.lblNombreR.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreR.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreR.ForeColor = System.Drawing.Color.FromArgb(180, 28, 34);
            this.lblNombreR.Location = new System.Drawing.Point(117, 232);
            this.lblNombreR.Name = "lblNombreR";
            this.lblNombreR.Size = new System.Drawing.Size(95, 36);
            this.lblNombreR.Text = "Rojo";
            this.lblNombreR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cajaR.Borde = System.Drawing.Color.FromArgb(196, 196, 206);
            this.cajaR.Controls.Add(this.txtNombreR);
            this.cajaR.GrosorBorde = 1.5F;
            this.cajaR.Location = new System.Drawing.Point(207, 235);
            this.cajaR.Name = "cajaR";
            this.cajaR.Radio = 0.16F;
            this.cajaR.Relleno = System.Drawing.Color.FromArgb(246, 246, 249);
            this.cajaR.Size = new System.Drawing.Size(226, 29);
            this.txtNombreR.BackColor = System.Drawing.Color.FromArgb(246, 246, 249);
            this.txtNombreR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombreR.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNombreR.Location = new System.Drawing.Point(10, 6);
            this.txtNombreR.MaxLength = 18;
            this.txtNombreR.Name = "txtNombreR";
            this.txtNombreR.PlaceholderText = "Nombre del jugador";
            this.txtNombreR.Size = new System.Drawing.Size(205, 17);
            this.asaR.BackColor = System.Drawing.Color.Transparent;
            this.asaR.Cursor = System.Windows.Forms.Cursors.SizeNS;
            this.asaR.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.asaR.ForeColor = System.Drawing.Color.FromArgb(150, 150, 165);
            this.asaR.Location = new System.Drawing.Point(466, 232);
            this.asaR.Name = "asaR";
            this.asaR.Size = new System.Drawing.Size(26, 36);
            this.asaR.Text = "☰";
            this.asaR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.asaR, "Arrastra para cambiar el orden de juego");
            //
            // Fila Verde (y = 275)
            //
            this.circuloV.ColorJugador = 'V';
            this.circuloV.Location = new System.Drawing.Point(74, 279);
            this.circuloV.Name = "circuloV";
            this.circuloV.Size = new System.Drawing.Size(27, 27);
            this.lblNombreV.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreV.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreV.ForeColor = System.Drawing.Color.FromArgb(24, 128, 54);
            this.lblNombreV.Location = new System.Drawing.Point(117, 275);
            this.lblNombreV.Name = "lblNombreV";
            this.lblNombreV.Size = new System.Drawing.Size(95, 36);
            this.lblNombreV.Text = "Verde";
            this.lblNombreV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cajaV.Borde = System.Drawing.Color.FromArgb(196, 196, 206);
            this.cajaV.Controls.Add(this.txtNombreV);
            this.cajaV.GrosorBorde = 1.5F;
            this.cajaV.Location = new System.Drawing.Point(207, 278);
            this.cajaV.Name = "cajaV";
            this.cajaV.Radio = 0.16F;
            this.cajaV.Relleno = System.Drawing.Color.FromArgb(246, 246, 249);
            this.cajaV.Size = new System.Drawing.Size(226, 29);
            this.txtNombreV.BackColor = System.Drawing.Color.FromArgb(246, 246, 249);
            this.txtNombreV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombreV.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNombreV.Location = new System.Drawing.Point(10, 6);
            this.txtNombreV.MaxLength = 18;
            this.txtNombreV.Name = "txtNombreV";
            this.txtNombreV.PlaceholderText = "Nombre del jugador";
            this.txtNombreV.Size = new System.Drawing.Size(205, 17);
            this.asaV.BackColor = System.Drawing.Color.Transparent;
            this.asaV.Cursor = System.Windows.Forms.Cursors.SizeNS;
            this.asaV.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.asaV.ForeColor = System.Drawing.Color.FromArgb(150, 150, 165);
            this.asaV.Location = new System.Drawing.Point(466, 275);
            this.asaV.Name = "asaV";
            this.asaV.Size = new System.Drawing.Size(26, 36);
            this.asaV.Text = "☰";
            this.asaV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.asaV, "Arrastra para cambiar el orden de juego");
            //
            // btnJugar
            //
            this.btnJugar.AlturaRelieve = 0.09F;
            this.btnJugar.ColorTexto = System.Drawing.Color.FromArgb(70, 40, 8);
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnJugar.Location = new System.Drawing.Point(187, 328);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Radio = 0.2F;
            this.btnJugar.Relieve = System.Drawing.Color.FromArgb(200, 200, 205);
            this.btnJugar.Relleno = System.Drawing.Color.FromArgb(253, 182, 40);
            this.btnJugar.RellenoSobre = System.Drawing.Color.FromArgb(255, 196, 70);
            this.btnJugar.Size = new System.Drawing.Size(226, 48);
            this.btnJugar.Text = "¡JUGAR!";
            //
            // btnComoSeJuega
            //
            this.btnComoSeJuega.AlturaRelieve = 0.1F;
            this.btnComoSeJuega.ColorTexto = System.Drawing.Color.White;
            this.btnComoSeJuega.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnComoSeJuega.Location = new System.Drawing.Point(300, 545);
            this.btnComoSeJuega.Name = "btnComoSeJuega";
            this.btnComoSeJuega.Radio = 0.24F;
            this.btnComoSeJuega.Relieve = System.Drawing.Color.FromArgb(78, 54, 160);
            this.btnComoSeJuega.Relleno = System.Drawing.Color.FromArgb(120, 92, 206);
            this.btnComoSeJuega.RellenoSobre = System.Drawing.Color.FromArgb(134, 108, 216);
            this.btnComoSeJuega.Size = new System.Drawing.Size(105, 30);
            this.btnComoSeJuega.Text = "Cómo se juega";
            //
            // btnNotacion
            //
            this.btnNotacion.AlturaRelieve = 0.1F;
            this.btnNotacion.ColorTexto = System.Drawing.Color.White;
            this.btnNotacion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNotacion.Location = new System.Drawing.Point(622, 545);
            this.btnNotacion.Name = "btnNotacion";
            this.btnNotacion.Radio = 0.24F;
            this.btnNotacion.Relieve = System.Drawing.Color.FromArgb(78, 54, 160);
            this.btnNotacion.Relleno = System.Drawing.Color.FromArgb(120, 92, 206);
            this.btnNotacion.RellenoSobre = System.Drawing.Color.FromArgb(134, 108, 216);
            this.btnNotacion.Size = new System.Drawing.Size(106, 30);
            this.btnNotacion.Text = "Notación NLPT";
            //
            // FormMenu
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(80, 52, 170);
            this.ClientSize = new System.Drawing.Size(1024, 590);
            this.Controls.Add(this.dadoIzquierdo);
            this.Controls.Add(this.dadoDerecho);
            this.Controls.Add(this.titulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.tarjeta);
            this.Controls.Add(this.btnComoSeJuega);
            this.Controls.Add(this.btnNotacion);
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "FormMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NOLIPATE — Nueva partida";
            this.cajaA.ResumeLayout(false);
            this.cajaA.PerformLayout();
            this.cajaZ.ResumeLayout(false);
            this.cajaZ.PerformLayout();
            this.cajaR.ResumeLayout(false);
            this.cajaR.PerformLayout();
            this.cajaV.ResumeLayout(false);
            this.cajaV.PerformLayout();
            this.tarjeta.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Nolipate.WinForms.DadoControl dadoIzquierdo;
        private Nolipate.WinForms.DadoControl dadoDerecho;
        private Nolipate.WinForms.TituloNolipate titulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Nolipate.WinForms.PanelRedondeado tarjeta;
        private System.Windows.Forms.Label lblPregunta;
        private Nolipate.WinForms.BotonRedondo btnDos;
        private Nolipate.WinForms.BotonRedondo btnTres;
        private Nolipate.WinForms.BotonRedondo btnCuatro;
        private System.Windows.Forms.Label lblColores;
        private Nolipate.WinForms.CirculoColor circuloA;
        private System.Windows.Forms.Label lblNombreA;
        private Nolipate.WinForms.PanelRedondeado cajaA;
        private System.Windows.Forms.TextBox txtNombreA;
        private System.Windows.Forms.Label asaA;
        private Nolipate.WinForms.CirculoColor circuloZ;
        private System.Windows.Forms.Label lblNombreZ;
        private Nolipate.WinForms.PanelRedondeado cajaZ;
        private System.Windows.Forms.TextBox txtNombreZ;
        private System.Windows.Forms.Label asaZ;
        private Nolipate.WinForms.CirculoColor circuloR;
        private System.Windows.Forms.Label lblNombreR;
        private Nolipate.WinForms.PanelRedondeado cajaR;
        private System.Windows.Forms.TextBox txtNombreR;
        private System.Windows.Forms.Label asaR;
        private Nolipate.WinForms.CirculoColor circuloV;
        private System.Windows.Forms.Label lblNombreV;
        private Nolipate.WinForms.PanelRedondeado cajaV;
        private System.Windows.Forms.TextBox txtNombreV;
        private System.Windows.Forms.Label asaV;
        private Nolipate.WinForms.BotonRedondo btnJugar;
        private Nolipate.WinForms.BotonRedondo btnComoSeJuega;
        private Nolipate.WinForms.BotonRedondo btnNotacion;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
