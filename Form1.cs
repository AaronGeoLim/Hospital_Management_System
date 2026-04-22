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
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        // ToolStrip button handlers
        private void toolStripButtonPatient_Click(object sender, EventArgs e)
        {
            newPatientToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonDoctor_Click(object sender, EventArgs e)
        {
            newDoctorToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonBilling_Click(object sender, EventArgs e)
        {
            newBillingToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonArrange_Click(object sender, EventArgs e)
        {
            // simple toggle: cascade
            this.LayoutMdi(MdiLayout.Cascade);
        }

        // Context menu handlers
        private void openPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newPatientToolStripMenuItem_Click(sender, e);
        }

        private void openDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newDoctorToolStripMenuItem_Click(sender, e);
        }

        private void closeAllContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            closeAllToolStripMenuItem_Click(sender, e);
        }
    }
}
