namespace PTZManagement.CustomUserControls
{
    partial class Creacionpanelcamaras
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pnlTitulo = new Guna.UI2.WinForms.Guna2Panel();
            lblSubcat = new System.Windows.Forms.Label();
            pnlFlow = new System.Windows.Forms.FlowLayoutPanel();
            pnlTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 20;
            guna2Elipse1.TargetControl = this;
            // 
            // pnlTitulo
            // 
            pnlTitulo.BorderRadius = 10;
            pnlTitulo.Controls.Add(lblSubcat);
            customizableEdges1.BottomLeft = false;
            customizableEdges1.BottomRight = false;
            pnlTitulo.CustomizableEdges = customizableEdges1;
            pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTitulo.FillColor = System.Drawing.Color.FromArgb(0, 113, 197);
            pnlTitulo.Location = new System.Drawing.Point(14, 17);
            pnlTitulo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlTitulo.Size = new System.Drawing.Size(543, 85);
            pnlTitulo.TabIndex = 0;
            // 
            // lblSubcat
            // 
            lblSubcat.AutoSize = true;
            lblSubcat.BackColor = System.Drawing.Color.FromArgb(0, 113, 197);
            lblSubcat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblSubcat.Location = new System.Drawing.Point(27, 25);
            lblSubcat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSubcat.Name = "lblSubcat";
            lblSubcat.Size = new System.Drawing.Size(98, 32);
            lblSubcat.TabIndex = 0;
            lblSubcat.Text = "label1";
            // 
            // pnlFlow
            // 
            pnlFlow.BackColor = System.Drawing.Color.FromArgb(48, 48, 48);
            pnlFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlFlow.Location = new System.Drawing.Point(14, 102);
            pnlFlow.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pnlFlow.Name = "pnlFlow";
            pnlFlow.Padding = new System.Windows.Forms.Padding(7, 8, 7, 8);
            pnlFlow.Size = new System.Drawing.Size(543, 0);
            pnlFlow.TabIndex = 0;
            // 
            // Creacionpanelcamaras
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            BackColor = System.Drawing.Color.Transparent;
            Controls.Add(pnlFlow);
            Controls.Add(pnlTitulo);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximumSize = new System.Drawing.Size(571, 0);
            Name = "Creacionpanelcamaras";
            Padding = new System.Windows.Forms.Padding(14, 17, 14, 17);
            Size = new System.Drawing.Size(571, 0);
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel pnlTitulo;
        private System.Windows.Forms.Label lblSubcat;
        public System.Windows.Forms.FlowLayoutPanel pnlFlow;
    }
}
