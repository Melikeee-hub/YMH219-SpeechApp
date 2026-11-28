using System;
using System.Drawing;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer _okuyucu = new SpeechSynthesizer();

        private RichTextBox rtbMetin;
        private Label lblDurum;
        private Button btnOku;
        private Button btnDuraklat;
        private Button btnTemizle;

        // Modern Lacivert & Buz Mavisi renk paleti
        private readonly Color LacivertAna = Color.FromArgb(20, 40, 80);
        private readonly Color LacivertVurgu = Color.FromArgb(30, 64, 124);
        private readonly Color BuzMavisiZemin = Color.FromArgb(236, 244, 252);
        private readonly Color BuzMavisiSecili = Color.FromArgb(208, 226, 246);
        private readonly Color KartBeyazMavi = Color.FromArgb(250, 253, 255);
        private readonly Color KenarlikMavi = Color.FromArgb(145, 178, 214);
        private readonly Color KoyuMetin = Color.FromArgb(18, 30, 54);

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            TemayiUygula();

            _okuyucu.SetOutputToDefaultAudioDevice();
            _okuyucu.SpeakCompleted += Okuyucu_SpeakCompleted;
            DurumuGuncelle("Hazır");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void ArayuzuOlustur()
        {
            this.Text = "YMH219 - Sesli Okuma ve Konuşma Tanıma";
            this.ClientSize = new Size(640, 410);
            this.StartPosition = FormStartPosition.CenterScreen;

            rtbMetin = new RichTextBox
            {
                Location = new Point(20, 20),
                Size = new Size(600, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            btnOku = new Button
            {
                Name = "btnOku",
                Text = "Sesli Oku",
                Location = new Point(20, 288),
                Size = new Size(120, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnOku.Click += btnOku_Click;

            btnDuraklat = new Button
            {
                Name = "btnDuraklat",
                Text = "Duraklat / Devam",
                Location = new Point(150, 288),
                Size = new Size(150, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnDuraklat.Click += btnDuraklat_Click;

            btnTemizle = new Button
            {
                Name = "btnTemizle",
                Text = "Temizle",
                Location = new Point(310, 288),
                Size = new Size(110, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnTemizle.Click += btnTemizle_Click;

            lblDurum = new Label
            {
                Name = "lblDurum",
                Text = "Durum: Hazır",
                Location = new Point(20, 354),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            this.Controls.Add(rtbMetin);
            this.Controls.Add(btnOku);
            this.Controls.Add(btnDuraklat);
            this.Controls.Add(btnTemizle);
            this.Controls.Add(lblDurum);
        }

        private void TemayiUygula()
        {
            this.BackColor = BuzMavisiZemin;
            this.ForeColor = KoyuMetin;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            rtbMetin.BackColor = KartBeyazMavi;
            rtbMetin.ForeColor = KoyuMetin;
            rtbMetin.BorderStyle = BorderStyle.FixedSingle;

            lblDurum.ForeColor = LacivertAna;
            lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            ButonGrubunuStillendir();
        }

        private void ButonGrubunuStillendir()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    bool anaAksiyon = btn.Name.StartsWith("btnOku") || btn.Name.StartsWith("btnDinle");
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = anaAksiyon ? LacivertAna : LacivertVurgu;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.FlatAppearance.BorderColor = KenarlikMavi;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = BuzMavisiSecili;
                    btn.FlatAppearance.MouseDownBackColor = LacivertAna;
                }
            }
        }

        private void btnOku_Click(object sender, EventArgs e)
        {
            string metin = rtbMetin.Text.Trim();
            if (string.IsNullOrWhiteSpace(metin))
            {
                MessageBox.Show("Lütfen sesli okunacak bir metin girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_okuyucu.State == SynthesizerState.Paused)
                {
                    _okuyucu.Resume();
                }
                else
                {
                    _okuyucu.SpeakAsyncCancelAll();
                    _okuyucu.SpeakAsync(metin);
                }

                DurumuGuncelle("Sesli okuma aktif");
            }
            catch (Exception ex)
            {
                DurumuGuncelle("Sesli okuma hatası");
                MessageBox.Show($"Sesli okuma başlatılamadı:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            try
            {
                if (_okuyucu.State == SynthesizerState.Speaking)
                {
                    _okuyucu.Pause();
                    DurumuGuncelle("Sesli okuma duraklatıldı");
                }
                else if (_okuyucu.State == SynthesizerState.Paused)
                {
                    _okuyucu.Resume();
                    DurumuGuncelle("Sesli okuma devam ediyor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem sırasında hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _okuyucu.SpeakAsyncCancelAll();
            rtbMetin.Clear();
            DurumuGuncelle("Metin temizlendi");
        }

        private void DurumuGuncelle(string durumMesaji)
        {
            lblDurum.Text = $"Durum: {durumMesaji}";
        }

        private void Okuyucu_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => DurumuGuncelle("Hazır")));
            }
            else
            {
                DurumuGuncelle("Hazır");
            }
        }
    }
}