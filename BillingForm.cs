using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.Submit.Click += Submit_Click;
            this.button1.Click += Clear_Click;
            this.button2.Click += Close_Click;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Patient Name is required for billing.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amt = 0;
            decimal.TryParse(textBox2.Text, out amt);

            MessageBox.Show($"Billing saved:\nPatient: {textBox1.Text}\nAmount: {amt:C}\nStatus: {textBox3.Text}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
