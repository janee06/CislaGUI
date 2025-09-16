using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CislaGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnVypocitat_Click(object sender, EventArgs e)
        {
            string vstup = txtVstup.Text;

            if (string.IsNullOrWhiteSpace(vstup))
            {
                lblVysledek.Text = "Nebyl zadán žádný vstup.";
                return;
            }

            string[] casti = vstup.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (casti.Length == 0)
            {
                lblVysledek.Text = "Nebyla zadána žádná čísla.";
                return;
            }

            int prvni;
            if (!int.TryParse(casti[0], out prvni))
            {
                lblVysledek.Text = "První hodnota není platné číslo.";
                return;
            }

            int nejvetsi = prvni;
            int nejmensi = prvni;

            for (int i = 1; i < casti.Length; i++)
            {
                int cislo;
                if (!int.TryParse(casti[i], out cislo))
                {
                    lblVysledek.Text = "Hodnota \"" + casti[i] + "\" není platné číslo.";
                    return;
                }

                if (cislo > nejvetsi)
                    nejvetsi = cislo;

                if (cislo < nejmensi)
                    nejmensi = cislo;
            }

            lblVysledek.Text = "Největší číslo: " + nejvetsi + "   Nejmenší číslo: " + nejmensi;
        }
    }
}
