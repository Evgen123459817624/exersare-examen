using System;
using System.Windows.Forms;

namespace examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGestionare_Click(object 
            
            sender, EventArgs e)
        {
            new FormGestionare().Show();
        }

        private void btnRaport_Click(object sender, EventArgs e)
        {
            new FormRaport().Show();
        }
    }
}
