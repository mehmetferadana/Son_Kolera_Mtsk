using Kolera.Arama;
using Kolera.Arama.Services;
using Kolera.Donem;
using Kolera.Evrak.Services;
using Kolera.SINAVLAR.Services;
using Kolera_Kursiyer;
 

using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Kolera_Mtsk.Sayfalar.Tarama_Sayfam;
using Kolera_Mtsk.Models;
 


namespace Kolera_Mtsk.Sayfalar
{
    public partial class KursiyerDetay_Sayfam : Form
    {
        private readonly AramaService _aramaService;
        private readonly DonemService _donemService;
        private readonly DireksiyonSinavService _direksiyonService;
        private readonly ESinavService _eSinavService;
        private readonly int _kursiyerId;
        private readonly string _cs;
        private IKursiyerPrintService _printService = new KursiyerPrintService();

        private Arama_Model _model;
        public KursiyerDetay_Sayfam(string cs, int kursiyerId)
        {
            InitializeComponent();

            _cs = cs;
            _kursiyerId = kursiyerId;

            _aramaService = new AramaService(cs);
            _donemService = new DonemService(cs);
            _direksiyonService = new DireksiyonSinavService(cs);
            _eSinavService = new ESinavService(cs);

            Load += KursiyerDetay_Sayfam_Load;
            Btn_Yazdir.Click += Btn_Yazdir_Click;
            Btn_Kaydet.Click += Btn_Kaydet_Click;
            Btn_Sil.Click += Btn_Sil_Click;
            Btn_EkleResim.Click += Btn_EkleResim_Click;
            Btn_Tarama.Click += Btn_Tarama_Click;

            Dgv_Direksiyon_Liste.RowPrePaint += Dgv_Direksiyon_Liste_RowPrePaint;
        }

        private async void KursiyerDetay_Sayfam_Load(object sender, EventArgs e)
        {
            await ComboboxYukle();

            if (_kursiyerId > 0)
                await KursiyerYukle();
            else
                _model = new Arama_Model();

            await DireksiyonSinavlariYukle();
            await ESinavlariYukle();

            if (_model != null && _model.RESIM != null && _model.RESIM.Length > 0)
                ResmiGoster(_model.RESIM);
        }

        // ------------------ COMBOBOX ------------------
        private async Task ComboboxYukle()
        {
            Cmb_SINIFI.Items.AddRange(new object[] { "A", "A1", "A2", "B", "B1", "C", "D", "E", "F", "G" });
            Cmb_ONCEKI_SINIFI.Items.AddRange(new object[] { "", "A", "A1", "A2", "B", "B1", "C", "D", "E", "F", "G" });

            Cmb_DURUM.DisplayMember = "Text";
            Cmb_DURUM.ValueMember = "Value";
            Cmb_DURUM.Items.Add(new { Text = "Aktif", Value = 1 });
            Cmb_DURUM.Items.Add(new { Text = "Pasif", Value = 0 });
            Cmb_DURUM.SelectedIndex = 0;

            var donemler = await _donemService.GetDonemlerAsync();
            Cmb_DONEM.DisplayMember = "DonemAdi";
            Cmb_DONEM.ValueMember = "ID";
            Cmb_DONEM.DataSource = donemler;
        }

        // ------------------ KURSIYER YÜKLE ------------------
        private async Task KursiyerYukle()
        {
            _model = await _aramaService.GetKursiyerByIdAsync(_kursiyerId);
            if (_model == null) return;

            Tnk_ADI.Text = _model.ADI ?? "";
            Tnk_SOYADI.Text = _model.SOYADI ?? "";
            Tnk_TC_NO.Text = _model.TC_NO ?? "";
            Tnk_KIM_KAYIT_NO.Text = _model.KIM_KAYIT_NO ?? "";
            Tnk_GSM_1.Text = _model.GSM_1 ?? "";
            Tnk_GSM_2.Text = _model.GSM_2 ?? "";
            Tnk_EV_TELEFON.Text = _model.EV_TELEFON ?? "";
            Tnk_KIM_BABA_ADI.Text = _model.KIM_BABA_ADI ?? "";
            Tnk_KIM_ANA_ADI.Text = _model.KIM_ANA_ADI ?? "";
            Tnk_KIM_DOGUM_YERI.Text = _model.KIM_DOGUM_YERI ?? "";
            Tnk_EV_ADRESI.Text = _model.EV_ADRESI ?? "";
            Tnk_ADAY_NO.Text = _model.ADAY_NO.ToString();
            Tnk_ONCEKI_BELGE.Text = _model.ONCE_SERT_BELGESAYI ?? "";
            Tnk_Referans.Text = _model.SARI_NOTLAR ?? "";

            if (_model.DOGUM_TARIHI.HasValue)
                Dtp_DOGUM_TARIHI.Value = _model.DOGUM_TARIHI.Value;

            if (_model.KAYIT_TARIHI.HasValue)
                Dtp_KAYIT_TARIHI.Value = _model.KAYIT_TARIHI.Value;

            Cmb_SINIFI.SelectedItem = _model.SERTIFIKA_SINIFI;
            Cmb_ONCEKI_SINIFI.SelectedItem = _model.ONCE_SERT_SINIFI;
            Cmb_DURUM.SelectedValue = _model.KURSIYER_DURUMU;

            if (_model.ID_GRUP_KARTI > 0)
                Cmb_DONEM.SelectedValue = _model.ID_GRUP_KARTI;

            if (_model.RESIM != null && _model.RESIM.Length > 0)
                ResmiGoster(_model.RESIM);
        }

        // ------------------ KAYDET ------------------
        private async void Btn_Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_model == null)
                    _model = new Arama_Model();

                _model.ADI = Tnk_ADI.Text;
                _model.SOYADI = Tnk_SOYADI.Text;
                _model.TC_NO = Tnk_TC_NO.Text;
                _model.KIM_KAYIT_NO = Tnk_KIM_KAYIT_NO.Text;
                _model.GSM_1 = Tnk_GSM_1.Text;
                _model.GSM_2 = Tnk_GSM_2.Text;
                _model.EV_TELEFON = Tnk_EV_TELEFON.Text;
                _model.KIM_BABA_ADI = Tnk_KIM_BABA_ADI.Text;
                _model.KIM_ANA_ADI = Tnk_KIM_ANA_ADI.Text;
                _model.KIM_DOGUM_YERI = Tnk_KIM_DOGUM_YERI.Text;
                _model.EV_ADRESI = Tnk_EV_ADRESI.Text;
                _model.ADAY_NO = string.IsNullOrWhiteSpace(Tnk_ADAY_NO.Text) ? 0 : Convert.ToInt32(Tnk_ADAY_NO.Text);
                _model.SARI_NOTLAR = Tnk_Referans.Text;
                _model.DOGUM_TARIHI = Dtp_DOGUM_TARIHI.Value;
                _model.KAYIT_TARIHI = Dtp_KAYIT_TARIHI.Value;
                _model.ID_GRUP_KARTI = Convert.ToInt32(Cmb_DONEM.SelectedValue);
                _model.SERTIFIKA_SINIFI = Cmb_SINIFI.SelectedItem != null ? Cmb_SINIFI.SelectedItem.ToString() : null;
                _model.ONCE_SERT_SINIFI = Cmb_ONCEKI_SINIFI.SelectedItem != null ? Cmb_ONCEKI_SINIFI.SelectedItem.ToString() : null;
                _model.ONCE_SERT_BELGESAYI = Tnk_ONCEKI_BELGE.Text;
                _model.KURSIYER_DURUMU = Convert.ToInt32(Cmb_DURUM.SelectedValue);

                if (Tnk_RESIM_Kursiyer.Image != null)
                {
                    using (var ms = new MemoryStream())
                    using (var bmp = new Bitmap(Tnk_RESIM_Kursiyer.Image))
                    {
                        bmp.Save(ms, ImageFormat.Jpeg);
                        byte[] data = ResmiStandartBoyutaGetir(ms.ToArray());
                        if (data != null)
                            _model.RESIM = data;
                    }
                }

                char islem = _model.ID == 0 ? 'I' : 'U';
                bool sonuc = await _aramaService.SaveKursiyerAsync(_model, islem);

                MessageBox.Show(
                    sonuc ? "Kayıt başarılı" : "Kayıt başarısız",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    sonuc ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        // ------------------ RESİM ------------------
        private void Btn_EkleResim_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            byte[] data = File.ReadAllBytes(ofd.FileName);
            data = ResmiStandartBoyutaGetir(data);

            if (data == null)
                return;

            _model.RESIM = data;
            ResmiGoster(data);
        }
        private async Task DireksiyonSinavlariYukle()
        {
            try
            {
                var dt = await _direksiyonService.GetDireksiyonSinavAsync(_kursiyerId);
                Dgv_Direksiyon_Liste.DataSource = dt;
                HazirlaDireksiyonGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Direksiyon sınavları yüklenemedi:\n" + ex.Message);
            }
        }
        private async Task ESinavlariYukle()
        {
           
            try
            {
                var dt = await _eSinavService.GetESinavAsync(_kursiyerId);
                Dgv_esinav_Liste.DataSource = dt;
                HazirlaESinavGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("E-Sınavlar yüklenemedi:\n" + ex.Message);
            }
        }


        private void HazirlaESinavGrid()
        {
            Dgv_esinav_Liste.AutoGenerateColumns = false;
            Dgv_esinav_Liste.Columns.Clear();

            Dgv_esinav_Liste.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ESINAV_TARIHI",
                HeaderText = "E-Sınav Tarihi",
                Width = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            Dgv_esinav_Liste.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TEO_NOT",
                HeaderText = "Teo Not",
                Width = 50,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            Dgv_esinav_Liste.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TEO_HAK",
                HeaderText = "Teo Hak",
                Width = 50,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            Dgv_esinav_Liste.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TEO_DURUM",
                HeaderText = "Teo Durum",
                Width = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            Dgv_esinav_Liste.ReadOnly = true;
            Dgv_esinav_Liste.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }


        private async void Btn_Sil_Click(object sender, EventArgs e)
        {
            if (_model == null || _model.ID == 0)
                return;

            if (MessageBox.Show("Silmek istiyor musunuz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool sonuc = await _aramaService.SaveKursiyerAsync(_model, 'D');

            if (sonuc)
            {
                MessageBox.Show("Kayıt silindi", "Bilgi");
                Close();
            }
            else
            {
                MessageBox.Show("Silme işlemi başarısız", "Hata");
            }
        }

        private void Btn_Tarama_Click(object sender, EventArgs e)
        {
            var taramaForm = new Tarama_Sayfam(
     _model != null ? _model.RESIM : null,
     TaramaTipi.KursiyerResmi);

            taramaForm.TaramaTamamlandi += delegate (byte[] data)
            {
                data = ResmiStandartBoyutaGetir(data);
                if (data == null)
                    return;

                _model.RESIM = data;
                ResmiGoster(data);
            };

            taramaForm.ShowDialog();
        }

        private void ResmiGoster(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var img = Image.FromStream(ms))
            {
                Tnk_RESIM_Kursiyer.Image = new Bitmap(img);
            }

            Tnk_RESIM_Kursiyer.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private void HazirlaDireksiyonGrid()
        {
            if (Dgv_Direksiyon_Liste.Columns.Count == 0) return;
            foreach (DataGridViewColumn col in Dgv_Direksiyon_Liste.Columns)
                col.Visible = false;

            AcDireksiyonKolon("SINAV_TARIHI", "Sınav Tarihi");
            AcDireksiyonKolon("DIR_HAK", "Hak");
            AcDireksiyonKolon("DIR_DURUM", "Durum");

            Dgv_Direksiyon_Liste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_Direksiyon_Liste.ReadOnly = true;
            Dgv_Direksiyon_Liste.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void AcDireksiyonKolon(string kolonAdi, string baslik)
        {
            if (!Dgv_Direksiyon_Liste.Columns.Contains(kolonAdi)) return;
            var col = Dgv_Direksiyon_Liste.Columns[kolonAdi];
            col.Visible = true;
            col.HeaderText = baslik;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        private void Dgv_Direksiyon_Liste_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = Dgv_Direksiyon_Liste.Rows[e.RowIndex];
            if (row.Cells["DIR_DURUM"].Value == null) return;

            string durum = row.Cells["DIR_DURUM"].Value.ToString().ToUpperInvariant();
            if (durum.Contains("GEÇ"))
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            else if (durum.Contains("KAL"))
                row.DefaultCellStyle.BackColor = Color.LightCoral;
            else if (durum.Contains("GİR") || durum.Contains("GIR"))
                row.DefaultCellStyle.BackColor = Color.Khaki;
            else
                row.DefaultCellStyle.BackColor = Color.White;
        }
        private byte[] ResmiStandartBoyutaGetir(byte[] data)
        {
            try
            {
                using (var ms = new MemoryStream(data))
                using (var original = new Bitmap(ms))
                {
                    Bitmap yeni = new Bitmap(394, 512);

                    using (Graphics g = Graphics.FromImage(yeni))
                    {
                        g.Clear(Color.White);
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(original, 0, 0, 394, 512);
                    }

                    using (var msOut = new MemoryStream())
                    {
                        yeni.Save(msOut, ImageFormat.Jpeg);
                        return msOut.ToArray();
                    }
                }
            }
            catch
            {
                MessageBox.Show("Resim işlenemedi.", "Hata");
                return null;
            }
        }

        private void Btn_Evrak_Click(object sender, EventArgs e)
        {

            if (_model == null || _model.ID == 0)
            {
                MessageBox.Show("Kursiyer bilgisi alınamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Arama_Model -> Kursiyer_Model dönüşümü
            var kursiyerModel = new Kursiyer_Model
            {
                ID = _model.ID,
                ADI = _model.ADI,
                SOYADI = _model.SOYADI,
                RESIM = _model.RESIM,
                TC_NO = _model.TC_NO,
                KIM_KAYIT_NO = _model.KIM_KAYIT_NO
                // Diğer alanlar gerekirse eklenebilir
            };

            // KursiyerEvrakService oluştur
            var evrakService = new KursiyerEvrakService(_cs);

            // Evraklar_Sayfam formunu aç
            using (var evrakForm = new Evraklar_Sayfam(kursiyerModel, evrakService))
            {
                evrakForm.ShowDialog();
            }


        }

        private void Btn_Yazdir_Click(object sender, EventArgs e)
        {
            if (_model == null)
            {
                MessageBox.Show("Yazdırılacak kayıt yok!");
                return;
            }

            var printModel = new KursiyerPrintModel
            {
                Adi = _model.ADI,
                Soyadi = _model.SOYADI,
                TcNo = _model.TC_NO,
                Telefon = _model.GSM_1,
                DogumTarihi = _model.DOGUM_TARIHI,
                Sinif = _model.SERTIFIKA_SINIFI,
                Resim = _model.RESIM
            };

            _printService.Preview(printModel, "Muracaat_Formu.frx");
        }
    }


}