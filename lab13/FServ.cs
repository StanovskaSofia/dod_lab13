using lab13;
using System;
using System.Windows.Forms;

namespace lab13
{
    public partial class FServ : Form
    {
        public FServ()
        {
            InitializeComponent();
            FServTB.Text = Form1.GlStringParameter;
        }

        private void FservBOk_Click(object sender, EventArgs e)
        {
            Form1.GlStringParameter = FServTB.Text;
            Close();
        }
    }
}