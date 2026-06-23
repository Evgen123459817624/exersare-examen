using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace examen
{
    public partial class FormGestionare : Form
    {
        private const string ConnStr = "Server=localhost;Port=3306;Database=exersare;Uid=root;Pwd=;";

        public FormGestionare()
        {
            InitializeComponent();
            EnsureTableExists();
            LoadData();
        }

        private void EnsureTableExists()
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
                    CREATE TABLE IF NOT EXISTS produse (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        nume VARCHAR(100) NOT NULL,
                        pret DECIMAL(10,2) NOT NULL,
                        cantitate INT NOT NULL,
                        categorie VARCHAR(50) NOT NULL
                    )", conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    var adapter = new MySqlDataAdapter("SELECT * FROM produse ORDER BY id", conn);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvProduse.DataSource = table;
                }
                lblStatus.Text = "";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Eroare: " + ex.Message;
            }
        }

        private void dgvProduse_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProduse.CurrentRow == null) return;
            var row = dgvProduse.CurrentRow;
            txtNume.Text = row.Cells["nume"].Value?.ToString() ?? "";
            txtPret.Text = row.Cells["pret"].Value?.ToString() ?? "";
            txtCantitate.Text = row.Cells["cantitate"].Value?.ToString() ?? "";
            txtCategorie.Text = row.Cells["categorie"].Value?.ToString() ?? "";
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "INSERT INTO produse (nume, pret, cantitate, categorie) VALUES (@n, @p, @c, @cat)", conn);
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPret.Text.Trim()));
                    cmd.Parameters.AddWithValue("@c", int.Parse(txtCantitate.Text.Trim()));
                    cmd.Parameters.AddWithValue("@cat", txtCategorie.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                lblStatus.Text = "Produs adaugat cu succes.";
                ClearInputs();
                LoadData();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Eroare: " + ex.Message;
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvProduse.CurrentRow == null) { lblStatus.Text = "Selectati un rand din tabel."; return; }
            if (!ValidateInputs()) return;
            int id = Convert.ToInt32(dgvProduse.CurrentRow.Cells["id"].Value);
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "UPDATE produse SET nume=@n, pret=@p, cantitate=@c, categorie=@cat WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPret.Text.Trim()));
                    cmd.Parameters.AddWithValue("@c", int.Parse(txtCantitate.Text.Trim()));
                    cmd.Parameters.AddWithValue("@cat", txtCategorie.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                lblStatus.Text = "Produs modificat cu succes.";
                LoadData();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Eroare: " + ex.Message;
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvProduse.CurrentRow == null) { lblStatus.Text = "Selectati un rand din tabel."; return; }
            if (MessageBox.Show("Sigur doriti sa stergeti acest produs?", "Confirmare stergere",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgvProduse.CurrentRow.Cells["id"].Value);
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    var cmd = new MySqlCommand("DELETE FROM produse WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                lblStatus.Text = "Produs sters cu succes.";
                ClearInputs();
                LoadData();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Eroare: " + ex.Message;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearInputs();
            lblStatus.Text = "Date reincarcate.";
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            { lblStatus.Text = "Completati campul Nume."; return false; }
            if (!decimal.TryParse(txtPret.Text.Trim(), out _))
            { lblStatus.Text = "Pretul trebuie sa fie un numar (ex: 12.50)."; return false; }
            if (!int.TryParse(txtCantitate.Text.Trim(), out _))
            { lblStatus.Text = "Cantitatea trebuie sa fie un numar intreg."; return false; }
            if (string.IsNullOrWhiteSpace(txtCategorie.Text))
            { lblStatus.Text = "Completati campul Categorie."; return false; }
            return true;
        }

        private void ClearInputs()
        {
            txtNume.Text = "";
            txtPret.Text = "";
            txtCantitate.Text = "";
            txtCategorie.Text = "";
        }
    }
}
