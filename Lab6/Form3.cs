using System;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form3 : Form
    {
        private const int MinRows = 3;
        private const int MaxRows = 10;
        private const int MinCols = 3;
        private const int MaxCols = 10;
        private const int MinTime = 10;
        private const int MaxTime = 60;
        private const int MinDydelf = 1;
        private const int MaxDydelf = 6;
        private const int MinSzop = 3;
        private const int MaxSzop = 8;
        private const int MinKrokodyl = 0;
        private const int MaxKrokodyl = 1;

        public Form3()
        {
            InitializeComponent();
            Load += Form3_Load;

            var nuds = new NumericUpDown[] { numericUpDown1, numericUpDown2, numericUpDown3, numericUpDown4, numericUpDown5, numericUpDown6 };
            foreach (var nud in nuds)
            {
                if (nud != null)
                    nud.ValueChanged += Settings_ValueChanged;
            }

            if (button1 != null) button1.Click += button1_Click;
            if (button2 != null) button2.Click += button2_Click;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (numericUpDown2 != null)
            {
                numericUpDown2.Minimum = MinRows;
                numericUpDown2.Maximum = MaxRows;
                numericUpDown2.Value = Math.Clamp(Form1.Rows, MinRows, MaxRows);
            }

            if (numericUpDown3 != null)
            {
                numericUpDown3.Minimum = MinCols;
                numericUpDown3.Maximum = MaxCols;
                numericUpDown3.Value = Math.Clamp(Form1.Cols, MinCols, MaxCols);
            }

            if (numericUpDown1 != null)
            {
                numericUpDown1.Minimum = MinTime;
                numericUpDown1.Maximum = MaxTime;
                numericUpDown1.Value = Math.Clamp(Form1.TimeSeconds, MinTime, MaxTime);
            }

            if (numericUpDown4 != null)
            {
                numericUpDown4.Minimum = MinDydelf;
                numericUpDown4.Maximum = MaxDydelf;
                numericUpDown4.Value = Math.Clamp(Form1.DydelfCount, MinDydelf, MaxDydelf);
            }

            if (numericUpDown5 != null)
            {
                numericUpDown5.Minimum = MinSzop;
                numericUpDown5.Maximum = MaxSzop;
                numericUpDown5.Value = Math.Clamp(Form1.SzopCount, MinSzop, MaxSzop);
            }

            if (numericUpDown6 != null)
            {
                numericUpDown6.Minimum = MinKrokodyl;
                numericUpDown6.Maximum = MaxKrokodyl;
                numericUpDown6.Value = Math.Clamp(Form1.KrokodylCount, MinKrokodyl, MaxKrokodyl);
            }

            UpdateConstraints();
        }

        private void Settings_ValueChanged(object sender, EventArgs e)
        {
            UpdateConstraints();
        }

        private void UpdateConstraints()
        {
            if (numericUpDown2 == null || numericUpDown3 == null || numericUpDown4 == null || numericUpDown5 == null || numericUpDown6 == null)
                return;

            int W = (int)numericUpDown2.Value;
            int K = (int)numericUpDown3.Value;
            int Mapa = W * K;

            int curD = (int)numericUpDown4.Value;
            int curS = (int)numericUpDown5.Value;
            int curK = (int)numericUpDown6.Value;
            int specMaxD = MaxDydelf;
            int specMaxS = MaxSzop;
            int specMaxK = MaxKrokodyl;
            numericUpDown4.Maximum = Math.Min(specMaxD, Math.Max((int)numericUpDown4.Minimum, Mapa - curS - curK));
            if (numericUpDown4.Value > numericUpDown4.Maximum) numericUpDown4.Value = numericUpDown4.Maximum;

            numericUpDown5.Maximum = Math.Min(specMaxS, Math.Max((int)numericUpDown5.Minimum, Mapa - curD - curK));
            if (numericUpDown5.Value > numericUpDown5.Maximum) numericUpDown5.Value = numericUpDown5.Maximum;

            numericUpDown6.Maximum = Math.Min(specMaxK, Math.Max((int)numericUpDown6.Minimum, Mapa - curD - curS));
            if (numericUpDown6.Value > numericUpDown6.Maximum) numericUpDown6.Value = numericUpDown6.Maximum;

            if (button1 != null)
            {
                int sum = (int)(numericUpDown4.Value + numericUpDown5.Value + numericUpDown6.Value);
                button1.Enabled = sum <= Mapa;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numericUpDown2 == null || numericUpDown3 == null || numericUpDown1 == null || numericUpDown4 == null || numericUpDown5 == null || numericUpDown6 == null)
                return;

            int W = (int)numericUpDown2.Value;
            int K = (int)numericUpDown3.Value;
            int Mapa = W * K;
            int dyd = (int)numericUpDown4.Value;
            int szop = (int)numericUpDown5.Value;
            int krok = (int)numericUpDown6.Value;

            if (dyd + szop + krok > Mapa)
            {
                MessageBox.Show("Za dużo zwierząt w porównaniu do rozmiaru mapy", "Niepoprawne ustawienia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form1.Rows = W;
            Form1.Cols = K;
            Form1.TimeSeconds = (int)numericUpDown1.Value;
            Form1.DydelfCount = dyd;
            Form1.SzopCount = szop;
            Form1.KrokodylCount = krok;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
