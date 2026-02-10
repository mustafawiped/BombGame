using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrialApp
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        public int bombCount { get; private set; }
        public bool bombVisibility { get; private set; }

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(bombCountTxt.Text.Trim() != "") { 
                bombCount = int.Parse(bombCountTxt.Text.Trim());
            }

            if (visibilityRdBtn.Checked)
            {
                bombVisibility = true;
            }
            else if (visibleRdBtn.Checked)
            {
                bombVisibility = false;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
