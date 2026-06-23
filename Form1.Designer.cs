namespace examen
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnGestionare = new System.Windows.Forms.Button();
            this.btnRaport = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(50, 60);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Meniu Principal";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnGestionare
            this.btnGestionare.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btnGestionare.Location = new System.Drawing.Point(150, 160);
            this.btnGestionare.Name = "btnGestionare";
            this.btnGestionare.Size = new System.Drawing.Size(300, 65);
            this.btnGestionare.TabIndex = 1;
            this.btnGestionare.Text = "Gestionare Produse";
            this.btnGestionare.UseVisualStyleBackColor = true;
            this.btnGestionare.Click += new System.EventHandler(this.btnGestionare_Click);

            // btnRaport
            this.btnRaport.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btnRaport.Location = new System.Drawing.Point(150, 265);
            this.btnRaport.Name = "btnRaport";
            this.btnRaport.Size = new System.Drawing.Size(300, 65);
            this.btnRaport.TabIndex = 2;
            this.btnRaport.Text = "Raport Produse";
            this.btnRaport.UseVisualStyleBackColor = true;
            this.btnRaport.Click += new System.EventHandler(this.btnRaport_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnGestionare);
            this.Controls.Add(this.btnRaport);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aplicatie Produse";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGestionare;
        private System.Windows.Forms.Button btnRaport;
    }
}
