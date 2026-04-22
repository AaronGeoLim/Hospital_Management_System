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
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
            // center child form inside MDI parent and wire button events
            this.StartPosition = FormStartPosition.CenterParent;
            this.Submit.Click += Submit_Click;
            this.button1.Click += Clear_Click;
            this.button2.Click += Close_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Patient Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // optional: validate age
            string age = textBox2.Text;

            MessageBox.Show($"Patient saved:\nName: {textBox1.Text}\nAge: {age}\nAddress: {textBox3.Text}\nDiagnosis: {textBox4.Text}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
