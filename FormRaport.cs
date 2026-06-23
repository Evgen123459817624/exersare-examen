using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Microsoft.Reporting.WinForms;

namespace examen
{
    public partial class FormRaport : Form
    {
        private const string ConnStr = "Server=localhost;Port=3306;Database=exersare;Uid=root;Pwd=;";

        public FormRaport()
        {
            InitializeComponent();
        }

        private void FormRaport_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();

                    var adapter = new MySqlDataAdapter(@"
                        SELECT
                            categorie           AS Categorie,
                            COUNT(*)            AS NrProduse,
                            MIN(pret)           AS PretMinim,
                            MAX(pret)           AS PretMaxim,
                            SUM(pret*cantitate) AS ValoareStoc
                        FROM produse
                        GROUP BY categorie
                        ORDER BY categorie", conn);

                    var table = new DataTable("ProduseCategorii");
                    adapter.Fill(table);

                    var cmdTotal = new MySqlCommand(
                        "SELECT COUNT(*), COALESCE(SUM(pret * cantitate), 0) FROM produse", conn);
                    using (var reader = cmdTotal.ExecuteReader())
                    {
                        if (reader.Read())
                            lblTotal.Text = $"Total produse: {reader[0]}     |     Valoare totala stoc: {Convert.ToDecimal(reader[1]):F2} RON";
                    }

                    reportViewer1.LocalReport.ReportEmbeddedResource = "examen.RaportProduse.rdlc";
                    reportViewer1.LocalReport.DataSources.Clear();
                    reportViewer1.LocalReport.DataSources.Add(
                        new ReportDataSource("ProduseCategorii", table));
                    reportViewer1.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                lblTotal.Text = "Eroare: " + ex.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
