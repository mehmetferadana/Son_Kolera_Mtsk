using Kolera.Donem;
using Kolera_Kursiyer;
using Kolera_Kursiyer.Services;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Kursiyer_Sayfam : Form
    {
        private readonly KursiyerService _kursiyerServis;
        private readonly DonemService _donemServis;

        public Kursiyer_Sayfam(string connectionString)
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _kursiyerServis = new KursiyerService(connectionString);
            _donemServis = new DonemService(connectionString);

            // Checked kullanılmıyor
            Tnk_DOGUM_TARIHI.ShowCheckBox = false;
            Tnk_KAYIT_TARIHI.ShowCheckBox = false;

            // Varsayılan kayıt tarihi
            Tnk_KAYIT_TARIHI.Value = DateTime.Now;

            Load += Kursiyer_Sayfam_Load;
        }

        // ================= FORM LOAD =================
        private async void Kursiyer_Sayfam_Load(object sender, EventArgs e)
        {
            try
            {
                await SayfaYukleAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Yükleme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SayfaYukleAsync()
        {
            // DÖNEM
            var donemler = await _donemServis.GetDonemlerAsync();
            Cmb_DONEM.DataSource = donemler;
            Cmb_DONEM.DisplayMember = "DonemAdi";
            Cmb_DONEM.ValueMember = "ID";
            Cmb_DONEM.SelectedIndex = -1;

            // SINIF
            var siniflar = await _donemServis.GetSertifikaSiniflariAsync();
            Cmb_SINIFI.Items.Clear();
            foreach (var item in siniflar)
                Cmb_SINIFI.Items.Add(item);

            // ÖNCEKİ SINIF
            var oncekiler = await _donemServis.GetOncekiSertifikaSiniflariAsync();
            Cmb_ONCEKI_SINIFI.Items.Clear();
            Cmb_ONCEKI_SINIFI.Items.Add("");
            foreach (var item in oncekiler)
                Cmb_ONCEKI_SINIFI.Items.Add(item);
        }

        // ================= RESİM =================
        private void Btn_ResimYukle_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resimler|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        Tnk_RESIM_Kursiyer.Image = Image.FromStream(fs);
                    }
                }
            }
        }

        private byte[] ImageToBytes(Image img)
        {
            if (img == null) return null;

            using (var ms = new MemoryStream())
            using (var bmp = new Bitmap(img))
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        // ================= KAYDET (SADECE INSERT) =================
        private async void Btn_Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // ZORUNLU KONTROLLER
                if (string.IsNullOrWhiteSpace(Tnk_ADI.Text))
                {
                    MessageBox.Show("Ad zorunludur");
                    return;
                }

                if (Cmb_DONEM.SelectedValue == null)
                {
                    MessageBox.Show("Dönem seçiniz");
                    return;
                }

                if (Cmb_SINIFI.SelectedItem == null)
                {
                    MessageBox.Show("Sertifika sınıfı seçiniz");
                    return;
                }

                int donemId;
                if (!int.TryParse(Cmb_DONEM.SelectedValue.ToString(), out donemId))
                {
                    MessageBox.Show("Dönem bilgisi hatalı");
                    return;
                }

                int adayNo = 1;
                int.TryParse(Tnk_ADAY_NO.Text, out adayNo);
                if (adayNo <= 0) adayNo = 1;

                var model = new Kursiyer_Model
                {
                    // Kimlik
                    ADI = Tnk_ADI.Text.Trim(),
                    SOYADI = Tnk_SOYADI.Text.Trim(),
                    TC_NO = string.IsNullOrWhiteSpace(Tnk_TC_NO.Text) ? null : Tnk_TC_NO.Text.Trim(),
                    KIM_KAYIT_NO = string.IsNullOrWhiteSpace(Tnk_Kimlik_No.Text) ? null : Tnk_Kimlik_No.Text.Trim(),

                    // Eğitim
                    ID_GRUP_KARTI = donemId,
                    SERTIFIKA_SINIFI = Cmb_SINIFI.SelectedItem.ToString(),
                    ONCE_SERT_SINIFI = Cmb_ONCEKI_SINIFI.SelectedIndex <= 0
                        ? null
                        : Cmb_ONCEKI_SINIFI.SelectedItem.ToString(),
                    ONCE_SERT_BELGESAYI = string.IsNullOrWhiteSpace(Tnk_Ehliyet_No.Text)
                        ? null
                        : Tnk_Ehliyet_No.Text.Trim(),

                    // Durum
                    ADAY_NO = adayNo,
                    KURSIYER_DURUMU = 1,

                    // Tarihler
                    DOGUM_TARIHI = Tnk_DOGUM_TARIHI.Value,
                    KAYIT_TARIHI = Tnk_KAYIT_TARIHI.Value,

                    // Resim
                    RESIM = ImageToBytes(Tnk_RESIM_Kursiyer.Image)
                };

                // 🔥 SADECE YENİ KAYIT
                await _kursiyerServis.KursiyerEkleAsync(model);

                MessageBox.Show("Yeni kursiyer başarıyla eklendi",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(),
                    "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Tarama_Click(object sender, EventArgs e)
        {
            // ileride
        }

        private void Btn_Webresimekle_Click(object sender, EventArgs e)
        {

        }
    }
}
