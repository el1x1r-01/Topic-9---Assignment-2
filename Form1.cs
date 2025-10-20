using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9___Assignment_2
{
    public partial class Calculations : Form
    {
        public Calculations()
        {
            InitializeComponent();
        }

        private void Calculations_Load(object sender, EventArgs e)
        {
            lblAdd.Text = ("9 + 9 = " + (9 + 9));
            lblSubtract.Text = ("9 + 9 = " + (9 - 9));
            lblMultiply.Text = ("9 + 9 = " + (9 * 9));
            lblDivide.Text = ("9 + 9 = " + (9 / 9));
        }

        private void lblAdd_Click(object sender, EventArgs e)
        {

        }

        public string LabelAdd
        {
            get { return lblAdd.Text; }
            set { lblAdd.Text = ("9 + 9 = " + (9 + 9)); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = true;
            lblSubtract.Visible = false;
            lblMultiply.Visible = false;
            lblDivide.Visible = false;

            btnAdd.Enabled = false;
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblSubtract.Visible = true;
            lblMultiply.Visible = false;
            lblDivide.Visible = false;

            btnSubtract.Enabled = false;
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblSubtract.Visible = false;
            lblMultiply.Visible = true;
            lblDivide.Visible = false;

            btnMultiply.Enabled = false;
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblSubtract.Visible = false;
            lblMultiply.Visible = false;
            lblDivide.Visible = true;

            btnDivide.Enabled = false;
        }

        private void lblSubtract_Click(object sender, EventArgs e)
        {

        }

    }
}
