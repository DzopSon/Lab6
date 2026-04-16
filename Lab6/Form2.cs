using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form2 : Form
    {
        private enum ZawartoscPola { Puste, Dydelf, Szop, Krokodyl }

        private class InfoPola
        {
            public ZawartoscPola Zawartosc;
            public bool Odkryte;
            public bool PusteKlikniete;
            public CancellationTokenSource? OczekujacyCts;
        }

        private readonly Random rnd = new();
        private System.Windows.Forms.Timer zegarGry = new() { Interval = 1000 };
        private int sekundyPozostale;
        private Button[,]? przyciski;
        private InfoPola[,]? pola;
        private int znalezioneDydelfy;
        private int razemDydelfow;

            public Form2()
        {
            InitializeComponent();

            Load += Form2_Load;
            zegarGry.Tick += ZegarGry_Tick;
            buttonClose.Click += (_, _) => Close();
        }

        private void Form2_Load(object? sender, EventArgs e)
        {
            StartNowejGry();
        }

        private void StartNowejGry()
        {
            int w = Math.Clamp(Form1.Rows, 3, 10);
            int k = Math.Clamp(Form1.Cols, 3, 10);
            sekundyPozostale = Math.Clamp(Form1.TimeSeconds, 10, 60);
            razemDydelfow = Math.Clamp(Form1.DydelfCount, 1, 6);

            znalezioneDydelfy = 0;
            AktualizujEtykiety();

            UtworzSiatke(w, k);
            RozlozZwierze(w, k);

            panelGrid.Enabled = true;
            zegarGry.Start();
        }

        private void AktualizujEtykiety()
        {
            var ts = TimeSpan.FromSeconds(Math.Max(0, sekundyPozostale));
            labelTimer.Text = $"Czas: {ts:mm\\:ss}";
            labelFound.Text = $"Znalezione: {znalezioneDydelfy} / {razemDydelfow}";
        }

        private void ZegarGry_Tick(object? sender, EventArgs e)
        {
            sekundyPozostale--;
            AktualizujEtykiety();
            if (sekundyPozostale <= 0)
            {
                zegarGry.Stop();
                KoniecGry(false, "Koniec czasu.");
            }
        }
        private void UtworzSiatke(int wiersze, int kolumny)
        {
            panelGrid.Controls.Clear();
            panelGrid.SuspendLayout();

            przyciski = new Button[wiersze, kolumny];
            pola = new InfoPola[wiersze, kolumny];

            int odst = 4;
            int dostepna = Math.Min(panelGrid.Width, panelGrid.Height);
            int rozmiar = Math.Max(30, (dostepna - odst * (Math.Max(wiersze, kolumny) + 1)) / Math.Max(wiersze, kolumny));

            for (int r = 0; r < wiersze; r++)
            {
                for (int c = 0; c < kolumny; c++)
                {
                    var btn = new Button
                    {
                        BackColor = Color.LightGray,
                        Size = new Size(rozmiar, rozmiar),
                        Tag = (r, c),
                        Text = "",
                        Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold)
                    };
                    btn.Left = c * (rozmiar + odst) + odst;
                    btn.Top = r * (rozmiar + odst) + odst;
                    btn.Click += Przyciski_Click;

                    panelGrid.Controls.Add(btn);
                    przyciski[r, c] = btn;
                    pola[r, c] = new InfoPola { Zawartosc = ZawartoscPola.Puste, Odkryte = false, PusteKlikniete = false };
                }
            }

            panelGrid.AutoScroll = true;
            panelGrid.AutoScrollMinSize = new Size(kolumny * (rozmiar + odst) + odst, wiersze * (rozmiar + odst) + odst);

            panelGrid.ResumeLayout();
        }

        private void RozlozZwierze(int wiersze, int kolumny)
        {
            var miejsca = Enumerable.Range(0, wiersze * kolumny).OrderBy(_ => rnd.Next()).ToArray();
            int idx = 0;

            int d = Math.Min(razemDydelfow, wiersze * kolumny);
            for (int i = 0; i < d; i++)
            {
                var (r, c) = ZIndexDoRC(miejsca[idx++], kolumny);
                pola[r, c]!.Zawartosc = ZawartoscPola.Dydelf;
            }

            int s = Math.Clamp(Form1.SzopCount, 3, 8);
            for (int i = 0; i < s && idx < miejsca.Length; i++)
            {
                var (r, c) = ZIndexDoRC(miejsca[idx++], kolumny);
                if (pola[r, c]!.Zawartosc == ZawartoscPola.Puste)
                    pola[r, c]!.Zawartosc = ZawartoscPola.Szop;
                else
                    i--;
            }

            int k = Math.Clamp(Form1.KrokodylCount, 0, 1);
            for (int i = 0; i < k && idx < miejsca.Length; i++)
            {
                var (r, c) = ZIndexDoRC(miejsca[idx++], kolumny);
                if (pola[r, c]!.Zawartosc == ZawartoscPola.Puste)
                    pola[r, c]!.Zawartosc = ZawartoscPola.Krokodyl;
                else
                    i--;
            }
        }

        private static (int r, int c) ZIndexDoRC(int index, int kolumny) => (index / kolumny, index % kolumny);

        private async void Przyciski_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            if (przyciski == null || pola == null) return;

            var (r, c) = ((int r, int c))btn.Tag;
            var inf = pola[r, c];
            if (inf == null) return;

            if (inf.Odkryte)
            {
                if (inf.Zawartosc == ZawartoscPola.Krokodyl && inf.OczekujacyCts != null)
                {
                    inf.OczekujacyCts.Cancel();
                    inf.OczekujacyCts.Dispose();
                    inf.OczekujacyCts = null;
                    SchowajPole(r, c);
                }
                return;
            }

            switch (inf.Zawartosc)
            {
                case ZawartoscPola.Puste:
                    OdkryjPole(r, c, "", Color.White);
                    inf.PusteKlikniete = true;
                    przyciski[r, c].Enabled = false;
                    inf.Odkryte = true;
                    break;

                case ZawartoscPola.Dydelf:
                    OdkryjPole(r, c, "D", Color.LightGreen);
                    znalezioneDydelfy++;
                    AktualizujEtykiety();
                    inf.Odkryte = true;
                    if (znalezioneDydelfy >= razemDydelfow)
                    {
                        zegarGry.Stop();
                        KoniecGry(true, "Znalazłeś wszystkie Dydelfy");
                    }
                    break;

                case ZawartoscPola.Szop:
                    OdkryjPole(r, c, "S", Color.Orange);
                    inf.Odkryte = true;
                    await Task.Delay(2000).ConfigureAwait(false);
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() => Preczszopom(r, c)));
                    }
                    else
                    {
                        Preczszopom(r, c);
                    }
                    break;

                case ZawartoscPola.Krokodyl:
                    OdkryjPole(r, c, "K", Color.IndianRed);
                    inf.Odkryte = true;
                    inf.OczekujacyCts = new CancellationTokenSource();
                    try
                    {
                        await Task.Delay(2000, inf.OczekujacyCts.Token).ConfigureAwait(false);
                        if (InvokeRequired)
                        {
                            Invoke(new Action(() => KoniecGry(false, "Ugryzł Cię krokodyl.")));
                        }
                        else
                        {
                            KoniecGry(false, "Ugryzł Cię krokodyl.");
                        }
                    }
                    catch (OperationCanceledException)
                    {
                    }
                    finally
                    {
                        inf.OczekujacyCts?.Dispose();
                        inf.OczekujacyCts = null;
                    }
                    break;
            }
        }

        private void OdkryjPole(int r, int c, string tekst, Color kolor)
        {
            var btn = przyciski![r, c];
            btn.Text = tekst;
            btn.BackColor = kolor;
        }

        private void SchowajPole(int r, int c)
        {
            var btn = przyciski![r, c];
            btn.Text = "";
            btn.BackColor = Color.LightGray;

            var inf = pola![r, c];
            inf.Odkryte = false;
            if (inf.Zawartosc == ZawartoscPola.Puste && inf.PusteKlikniete)
            {
                btn.Enabled = false;
            }
            else
            {
                btn.Enabled = true;
            }
        }
        private void Preczszopom(int r, int c)
        {
            int w = pola!.GetLength(0);
            int k = pola.GetLength(1);
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = r + dr;
                    int nk = c + dc;
                    if (nr < 0 || nr >= w || nk < 0 || nk >= k) continue;

                    if (pola[nr, nk]!.Odkryte)
                    {
                        SchowajPole(nr, nk);
                    }
                }
            }
        }
        private void KoniecGry(bool sukces, string komunikat)
        {
            panelGrid.Enabled = false;
            zegarGry.Stop();

            MessageBox.Show(komunikat, sukces ? "Wygrana" : "Przegrana", MessageBoxButtons.OK, sukces ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
