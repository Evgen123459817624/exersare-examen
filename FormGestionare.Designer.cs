namespace examen
{
    partial class FormGestionare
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
            this.dgvProduse = new System.Windows.Forms.DataGridView();
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblPret = new System.Windows.Forms.Label();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.lblCantitate = new System.Windows.Forms.Label();
            this.txtCantitate = new System.Windows.Forms.TextBox();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.txtCategorie = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).BeginInit();
            this.SuspendLayout();

            // dgvProduse
            this.dgvProduse.AllowUserToAddRows = false;
            this.dgvProduse.AllowUserToDeleteRows = false;
            this.dgvProduse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProduse.Location = new System.Drawing.Point(12, 12);
            this.dgvProduse.MultiSelect = false;
            this.dgvProduse.Name = "dgvProduse";
            this.dgvProduse.ReadOnly = true;
            this.dgvProduse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduse.Size = new System.Drawing.Size(860, 260);
            this.dgvProduse.TabIndex = 0;
            this.dgvProduse.SelectionChanged += new System.EventHandler(this.dgvProduse_SelectionChanged);

            // lblNume
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(12, 292);
            this.lblNume.Name = "lblNume";
            this.lblNume.Text = "Nume:";

            // txtNume
            this.txtNume.Location = new System.Drawing.Point(60, 289);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(160, 20);
            this.txtNume.TabIndex = 1;

            // lblPret
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(232, 292);
            this.lblPret.Name = "lblPret";
            this.lblPret.Text = "Pret:";

            // txtPret
            this.txtPret.Location = new System.Drawing.Point(267, 289);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(90, 20);
            this.txtPret.TabIndex = 2;

            // lblCantitate
            this.lblCantitate.AutoSize = true;
            this.lblCantitate.Location = new System.Drawing.Point(369, 292);
            this.lblCantitate.Name = "lblCantitate";
            this.lblCantitate.Text = "Cantitate:";

            // txtCantitate
            this.txtCantitate.Location = new System.Drawing.Point(436, 289);
            this.txtCantitate.Name = "txtCantitate";
            this.txtCantitate.Size = new System.Drawing.Size(80, 20);
            this.txtCantitate.TabIndex = 3;

            // lblCategorie
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Location = new System.Drawing.Point(528, 292);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Text = "Categorie:";

            // txtCategorie
            this.txtCategorie.Location = new System.Drawing.Point(596, 289);
            this.txtCategorie.Name = "txtCategorie";
            this.txtCategorie.Size = new System.Drawing.Size(140, 20);
            this.txtCategorie.TabIndex = 4;

            // btnAdauga
            this.btnAdauga.Location = new System.Drawing.Point(12, 330);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(110, 30);
            this.btnAdauga.TabIndex = 5;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);

            // btnModifica
            this.btnModifica.Location = new System.Drawing.Point(130, 330);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(110, 30);
            this.btnModifica.TabIndex = 6;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);

            // btnSterge
            this.btnSterge.Location = new System.Drawing.Point(248, 330);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(110, 30);
            this.btnSterge.TabIndex = 7;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(366, 330);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Location = new System.Drawing.Point(12, 375);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "";

            // FormGestionare
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 410);
            this.Controls.Add(this.dgvProduse);
            this.Controls.Add(this.lblNume);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblPret);
            this.Controls.Add(this.txtPret);
            this.Controls.Add(this.lblCantitate);
            this.Controls.Add(this.txtCantitate);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.txtCategorie);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormGestionare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestionare Produse";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvProduse;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.Label lblCantitate;
        private System.Windows.Forms.TextBox txtCantitate;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.TextBox txtCategorie;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblStatus;
    }
}
