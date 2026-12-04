namespace Nolipate.WinForms
{
    partial class FormAyuda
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

        private void InitializeComponent()
        {
            this.cabecera = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pie = new System.Windows.Forms.Panel();
            this.btnCerrar = new Nolipate.WinForms.BotonRedondo();
            this.marco = new System.Windows.Forms.Panel();
            this.texto = new System.Windows.Forms.RichTextBox();
            this.cabecera.SuspendLayout();
            this.pie.SuspendLayout();
            this.marco.SuspendLayout();
            this.SuspendLayout();
            //
            // cabecera
            //
            this.cabecera.BackColor = System.Drawing.Color.FromArgb(55, 41, 134);
            this.cabecera.Controls.Add(this.lblTitulo);
            this.cabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.cabecera.Location = new System.Drawing.Point(0, 0);
            this.cabecera.Name = "cabecera";
            this.cabecera.Size = new System.Drawing.Size(680, 54);
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(680, 54);
            this.lblTitulo.Text = "Notación NLPT";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pie
            //
            this.pie.BackColor = System.Drawing.Color.White;
            this.pie.Controls.Add(this.btnCerrar);
            this.pie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pie.Location = new System.Drawing.Point(0, 562);
            this.pie.Name = "pie";
            this.pie.Padding = new System.Windows.Forms.Padding(0, 10, 18, 10);
            this.pie.Size = new System.Drawing.Size(680, 58);
            //
            // btnCerrar
            //
            this.btnCerrar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.Location = new System.Drawing.Point(542, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(120, 38);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // marco
            //
            this.marco.BackColor = System.Drawing.Color.White;
            this.marco.Controls.Add(this.texto);
            this.marco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marco.Location = new System.Drawing.Point(0, 54);
            this.marco.Name = "marco";
            this.marco.Padding = new System.Windows.Forms.Padding(22, 14, 14, 4);
            this.marco.Size = new System.Drawing.Size(680, 508);
            //
            // texto
            //
            this.texto.BackColor = System.Drawing.Color.White;
            this.texto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.texto.DetectUrls = false;
            this.texto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.texto.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.texto.ForeColor = System.Drawing.Color.FromArgb(38, 36, 54);
            this.texto.Location = new System.Drawing.Point(22, 14);
            this.texto.Name = "texto";
            this.texto.ReadOnly = true;
            this.texto.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.texto.Size = new System.Drawing.Size(644, 490);
            this.texto.TabStop = false;
            this.texto.Text = "";
            //
            // FormAyuda
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(680, 620);
            this.Controls.Add(this.marco);
            this.Controls.Add(this.pie);
            this.Controls.Add(this.cabecera);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "FormAyuda";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NOLIPATE — Ayuda";
            this.cabecera.ResumeLayout(false);
            this.pie.ResumeLayout(false);
            this.marco.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel cabecera;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pie;
        private Nolipate.WinForms.BotonRedondo btnCerrar;
        private System.Windows.Forms.Panel marco;
        private System.Windows.Forms.RichTextBox texto;
    }
}
