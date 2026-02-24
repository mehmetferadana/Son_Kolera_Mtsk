using Kolera.Baglanti;
using Kolera.Donem.Services;
using Kolera.Versiyon;
using Kolera_Mtsk.DAL;
using Kolera_Mtsk.Lisans;
using Kolera_Mtsk.Models;
using Kolera_Mtsk.Sayfalar;
using Kolera_Mtsk.Services;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Kolera_Mtsk
{
    public partial class Kolera_Login : Form
    {
        private ServerAyarModel _serverAyar;
        private KullaniciService _kullaniciService;
        private LisansModel _lisans;
        private IKursiyerPrintService _printService = new KursiyerPrintService();

        public Kolera_Login(ServerAyarModel serverAyar)
        {
            InitializeComponent();

            _serverAyar = serverAyar ?? throw new ArgumentNullException(nameof(serverAyar));
            _kullaniciService = new KullaniciService(_serverAyar.ConnectionString);

            this.Load += Kolera_Login_Load;

            Ana_Panel.Enabled = false;
            LoginPanel.BringToFront();
            LoginPanel.Visible = true;
            LoginPanel.Enabled = true;
            Menumain.Enabled = false;
            SideBar.Visible = false;
        }

        private async void Kolera_Login_Load(object sender, EventArgs e)
        {

            // 🔹 Lisans kontrolünü async olarak yap
            var lisService = new LisansService(_serverAyar.ConnectionString);
            try
            {
                _lisans = await lisService.GetLisansFromWebAsync();

                if (_lisans == null || string.IsNullOrWhiteSpace(_lisans.LisansNo))
                {
                    LisansDurum.Demo = true;
                    MessageBox.Show("Demo sürüm başlatıldı.", "Lisans", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    LisansDurum.Demo = _lisans.Durum != "Aktif";
                }
            }
            catch
            {
                LisansDurum.Demo = true;
                MessageBox.Show("Lisans alınamadı, demo sürüm başlatıldı.", "Lisans Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LisansDurumunuGoster();
            await KullaniciAdlariniYukle();
            VersionService.Save();
           

            if (_lisans != null)
            {
                if (!VersionService.VersionGecerliMi(_lisans.Versiyon))
                {
                    MessageBox.Show(
                        "Program güncel değil\n\n" +
                        "Gerekli sürüm: " + _lisans.Versiyon +
                        "\nSizin sürüm: " + VersionService.GetVersion(),
                        "Güncelleme Gerekli",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Application.Exit();
                    return;
                }
            }
        }

        private void LisansDurumunuGoster()
        {
            if (_lisans == null)
            {
                LblLisansDurum.Text = "Lisans alınamadı | DEMO";
                LblLisansDurum.ForeColor = Color.Red;
                LisansDurum.Demo = true;
                return;
            }

            if (_lisans.Durum == "Aktif")
            {
                LblLisansDurum.Text = $"Lisans No: {_lisans.LisansNo} | Bitiş: {_lisans.ValidUntil:dd.MM.yyyy} | Aktif";
                LblLisansDurum.ForeColor = Color.Green;
                LisansDurum.Demo = false;
            }
            else
            {
                LblLisansDurum.Text = $"Lisans süresi dolmuş | Bitiş: {_lisans.ValidUntil:dd.MM.yyyy}";
                LblLisansDurum.ForeColor = Color.Orange;
                LisansDurum.Demo = true;
            }
        }

        private async Task KullaniciAdlariniYukle()
        {
            try
            {
                ComboBox_KullaniciAdi.Items.Clear();
                var liste = await _kullaniciService.GetKullaniciAdlariAsync();
                foreach (string k in liste)
                    ComboBox_KullaniciAdi.Items.Add(k);

                if (ComboBox_KullaniciAdi.Items.Count > 0)
                    ComboBox_KullaniciAdi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcılar yüklenemedi:\n" + ex.Message, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = ComboBox_KullaniciAdi.SelectedItem?.ToString();
            string parola = Txt_Parola.Text;

            if (string.IsNullOrWhiteSpace(kullanici))
            {
                MessageBox.Show("Kullanıcı adı boş olamaz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(parola) && kullanici.ToUpper() != "ADMİN")
            {
                MessageBox.Show("Parola boş olamaz.");
                return;
            }

            bool ok = false;
            try
            {
                ok = await _kullaniciService.IsValidKullanici(kullanici, parola);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata oluştu:\n" + ex.Message, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ok)
            {
                MessageBox.Show("Hatalı kullanıcı adı veya parola.");
                return;
            }

            if (LisansDurum.Demo)
            {
                Mebbis_Button.Enabled = false;
            }

            LoginPanel.Visible = false;
            Ana_Panel.Enabled = true;
            Menumain.Enabled = true;

            PanelIcineFormAc(new Ana_Sayfam());
        }

        // Designer event fix
        private void button1_Click(object sender, EventArgs e) => Application.Exit();
        private void ComboBox_KullaniciAdi_SelectedIndexChanged(object sender, EventArgs e) { }

        private void Kursiyer_Ekle_Click(object sender, EventArgs e)
        {
            if (_serverAyar == null || string.IsNullOrWhiteSpace(_serverAyar.ConnectionString))
            {
                MessageBox.Show("Veritabanı bağlantısı yok!");
                return;
            }
            PanelIcineFormAc(new Kursiyer_Sayfam(_serverAyar.ConnectionString));
        }

        private void Mebbis_Button_Click(object sender, EventArgs e)
        {
            if (LisansDurum.Demo)
            {
                MessageBox.Show("Demo sürümde bu modül kapalıdır.");
                return;
            }

            PanelIcineFormAc(new Mebbis_Sayfam(_serverAyar.ConnectionString));
        }

        private void Arama_Button_Click(object sender, EventArgs e)
        {
            PanelIcineFormAc(new Arama_Sayfam(_serverAyar.ConnectionString, Ana_Panel));
        }

        private void Araclar_Button_Click(object sender, EventArgs e)
        {
            PanelIcineFormAc(new Araclar_Sayfam(_serverAyar.ConnectionString));
        }

        private void Donem_Grup_Click(object sender, EventArgs e)
        {
            PanelIcineFormAc(new Donem_Grup_Sayfam(_serverAyar.ConnectionString));
        }

        private void Peronsel_Button_Click(object sender, EventArgs e)
        {
            PanelIcineFormAc(new Personel_Sayfam(_serverAyar.ConnectionString));
        }

        private void DireksiyonSinavi_Click(object sender, EventArgs e)
        {
            PanelIcineFormAc(new Direksiyon_Sinav_Hazirla(_serverAyar.ConnectionString));
        }

        private void PanelIcineFormAc(Form frm)
        {
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            Ana_Panel.Controls.Clear();
            Ana_Panel.Controls.Add(frm);
            frm.Show();
        }

        private async void PictureBox3_Click(object sender, EventArgs e)
        {
            using (var frm = new DbSecimForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string xmlPath = Path.Combine(
                        Application.StartupPath,
                        frm.Secim == "LOCAL" ? "baglanti.xml" : "baglantisql.xml");

                    try
                    {
                        XmlBaglantiService xmlService = new XmlBaglantiService();
                        _serverAyar = xmlService.GetServerAyar(xmlPath);
                        _kullaniciService = new KullaniciService(_serverAyar.ConnectionString);

                        MessageBox.Show(
                            $"Seçilen DB: {frm.Secim}\nSunucu: {_serverAyar.Sunucu}\nDB: {_serverAyar.VeritabaniAdi}",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 🔹 Kullanıcıları otomatik yükle
                        await KullaniciAdlariniYukle();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("XML okunamadı veya bağlantı oluşturulamadı:\n" + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        }

    }

