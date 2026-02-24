using Kolera.Baglanti;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
 
using System.Xml.Serialization;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class DbSecimForm : Form
    {
        public string Secim { get; private set; }
        private bool testBasarili = false;

        public DbSecimForm()
        {
            InitializeComponent();

            RdbLocal.Checked = true;

            this.Load += DbSecimForm_Load;

            RdbLocal.CheckedChanged += RdbLocal_CheckedChanged;
            RdbSql.CheckedChanged += RdbSql_CheckedChanged;
            Bos_Veri_Tabani.Click += BtnDbOlustur_Click;
            Btn_Devam.Click += BtnDevam_Click;
            Btn_testConnection.Click += BtnTest_Click;
            Cmb_Datalistele.SelectedIndexChanged += Cmb_Datalistele_SelectedIndexChanged;
            this.Load += DbSecimForm_Load;
        }

        // 🔹 FORM AÇILINCA XML OKU
        private void DbSecimForm_Load(object sender, EventArgs e)
        {
            try
            {
                string xmlPath = Path.Combine(
                    Application.StartupPath,
                    "baglanti.xml"); // default LOCAL

                XmlBaglantiService xmlService = new XmlBaglantiService();
                var ayar = xmlService.GetServerAyar(xmlPath);

                KSunucuAdresiBox.Text = ayar.Sunucu;
                KKullaniciAdiBox.Text = ayar.KullaniciAdi;
                KParolaBox.Text = ayar.Parola;
                Txt_datam1.Text = ayar.VeritabaniAdi;
                XmlOku("baglanti.xml");
            }
            catch
            {
                Listele.Items.Add("XML okunamadı");
            }
        }
        private void XmlOku(string xmlDosya)
        {
            try
            {
                string xmlPath = Path.Combine(Application.StartupPath, xmlDosya);

                if (!File.Exists(xmlPath))
                    return;

                XmlSerializer xs = new XmlSerializer(typeof(ServerAyarModel));

                using (FileStream fs = new FileStream(xmlPath, FileMode.Open))
                {
                    ServerAyarModel model = (ServerAyarModel)xs.Deserialize(fs);

                    KSunucuAdresiBox.Text = model.Sunucu;
                    KKullaniciAdiBox.Text = model.KullaniciAdi;
                    KParolaBox.Text = model.Parola;
                    Txt_datam1.Text = model.VeritabaniAdi;
                }
            }
            catch
            {
                MessageBox.Show("XML okunamadı");
            }
        }
        // 🔹 DEVAM
        private void BtnDevam_Click(object sender, EventArgs e)
        {
            if (!testBasarili)
            {
                MessageBox.Show("Önce bağlantıyı test edin");
                return;
            }

            Secim = RdbLocal.Checked ? "LOCAL" : "SQL";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // 🔹 TEST
        private void BtnTest_Click(object sender, EventArgs e)
        {
            try
            {
                Listele.Items.Add("Bağlantı kuruluyor...");

                string connStr;

                if (RdbLocal.Checked)
                {
                    string mdfPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        Txt_datam1.Text);

                    connStr =
                        $"Data Source={KSunucuAdresiBox.Text};" +
                        $"AttachDbFilename={mdfPath};" +
                        $"Integrated Security=True;";
                }
                else
                {
                    connStr =
                        $"Server={KSunucuAdresiBox.Text};" +
                        $"Initial Catalog=master;" +
                        $"User Id={KKullaniciAdiBox.Text};" +
                        $"Password={KParolaBox.Text};" +
                        $"TrustServerCertificate=True;";
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT name FROM sys.databases ORDER BY name", con))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        Cmb_Datalistele.Items.Clear();

                        while (dr.Read())
                            Cmb_Datalistele.Items.Add(dr.GetString(0));
                    }
                }

                if (Cmb_Datalistele.Items.Count > 0)
                {
                    Cmb_Datalistele.SelectedIndex = 0;
                    Txt_datam1.Text =
                        Cmb_Datalistele.SelectedItem.ToString();
                }

                Listele.Items.Add("Bağlantı başarılı");

                baglantiDurumu.Text = "AKTİF";
                baglantiDurumu.ForeColor = Color.Green;

                testBasarili = true;
            }
            catch (Exception ex)
            {
                testBasarili = false;

                Listele.Items.Add("Bağlantı başarısız");

                baglantiDurumu.Text = "BAŞARISIZ";
                baglantiDurumu.ForeColor = Color.Red;

                MessageBox.Show(ex.Message);
            }
        }

        // 🔹 COMBO → TEXT
        private void Cmb_Datalistele_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Cmb_Datalistele.SelectedItem != null)
                Txt_datam1.Text =
                    Cmb_Datalistele.SelectedItem.ToString();
        }

        private void Baglanti_Kur_Click(object sender, EventArgs e)
        {
            try
            {
                Listele.Items.Add("Bağlantı kuruluyor...");

                string connStr =
                    "Server=" + KSunucuAdresiBox.Text +
                    ";User Id=" + KKullaniciAdiBox.Text +
                    ";Password=" + KParolaBox.Text +
                    ";Connection Timeout=30;";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT name FROM sys.databases ORDER BY name", con))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        Cmb_Datalistele.Items.Clear();

                        while (dr.Read())
                            Cmb_Datalistele.Items.Add(dr.GetString(0));
                    }
                }

                // OTOMATİK İLK DB SEÇ
                if (Cmb_Datalistele.Items.Count > 0)
                {
                    Cmb_Datalistele.SelectedIndex = 0;
                    Txt_datam1.Text = Cmb_Datalistele.SelectedItem.ToString();
                }

                Listele.Items.Add("Bağlantı işlemi başarılı.");

                baglantiDurumu.Text = "AKTİF";
                baglantiDurumu.ForeColor = Color.Green;

                testBasarili = true;
            }
            catch (Exception ex)
            {
                testBasarili = false;

                Listele.Items.Add("Bağlantı işlemi başarısız.");

                MessageBox.Show(
                    "Hata:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                baglantiDurumu.Text = "BAŞARISIZ";
                baglantiDurumu.ForeColor = Color.Red;
            }
        }
        private void RdbLocal_CheckedChanged(object sender, EventArgs e)
        {
            if (RdbLocal.Checked)
                XmlOku("baglanti.xml");
        }

        private void RdbSql_CheckedChanged(object sender, EventArgs e)
        {
            if (RdbSql.Checked)
                XmlOku("baglantisql.xml");
        }

        private void Btn_save_Click(object sender, EventArgs e)
        {

            if (!testBasarili)
            {
                MessageBox.Show("Önce bağlantıyı test edin");
                return;
            }

            Secim = RdbLocal.Checked ? "LOCAL" : "SQL";

            var model = new ServerAyarModel();

            model.Sunucu = KSunucuAdresiBox.Text;
            model.KullaniciAdi = KKullaniciAdiBox.Text;
            model.Parola = KParolaBox.Text;
            model.VeritabaniAdi = Txt_datam1.Text;
            File.WriteAllText(
    Path.Combine(
        Application.StartupPath,
        "Aktifdb.txt"),

    RdbLocal.Checked ? "LOCAL" : "SQL");
            if (RdbLocal.Checked)
                model.BaglantiTuru = "AttachDbFilename";
            else
                model.BaglantiTuru = "SqlServer";

            var service = new XmlBaglantiService();

            string xmlYolu = RdbLocal.Checked
                ? "baglanti.xml"
                : "baglantisql.xml";

            service.SaveServerAyar(xmlYolu, model);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void Btn_Devam_Click(object sender, EventArgs e)
        {

        }

        private void Btn_testConnection_Click(object sender, EventArgs e)
        {
            try
            {
                Listele.Items.Add("Bağlantı kuruluyor...");

                string connStr;

                if (RdbLocal.Checked)
                {
                    string mdfPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        Txt_datam1.Text);

                    connStr =
                        $"Data Source={KSunucuAdresiBox.Text};" +
                        $"AttachDbFilename={mdfPath};" +
                        $"Integrated Security=True;";
                }
                else
                {
                    connStr =
                        $"Server={KSunucuAdresiBox.Text};" +
                        $"Initial Catalog={Txt_datam1.Text};" +
                        $"User Id={KKullaniciAdiBox.Text};" +
                        $"Password={KParolaBox.Text};" +
                        $"TrustServerCertificate=True;";
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                }

                Listele.Items.Add("Bağlantı başarılı.");

                baglantiDurumu.Text = "AKTİF";
                baglantiDurumu.ForeColor = Color.Green;

                testBasarili = true;

                // 🔴 XML KAYDETME
                var service = new Kolera.Baglanti.XmlBaglantiService();

                var model = new Kolera.Baglanti.ServerAyarModel()
                {
                    Sunucu = KSunucuAdresiBox.Text,
                    BaglantiTuru = RdbLocal.Checked ? "AttachDbFilename" : "SqlServer",
                    KullaniciAdi = KKullaniciAdiBox.Text,
                    Parola = KParolaBox.Text,
                    VeritabaniAdi = Txt_datam1.Text
                };

                string xmlPath;

                if (RdbLocal.Checked)
                    xmlPath = Path.Combine(
                        Application.StartupPath,
                        "baglanti.xml");
                else
                    xmlPath = Path.Combine(
                        Application.StartupPath,
                        "baglantisql.xml");

                service.SaveServerAyar(xmlPath, model);

                Listele.Items.Add("XML ayarları kaydedildi.");
            }
            catch (Exception ex)
            {
                testBasarili = false;

                Listele.Items.Add("Bağlantı başarısız.");

                baglantiDurumu.Text = "BAŞARISIZ";
                baglantiDurumu.ForeColor = Color.Red;

                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDbOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(KSunucuAdresiBox.Text))
                {
                    MessageBox.Show("Sunucu adresi boş.");
                    return;
                }

                string yeniDbAdi = Txt_datam1.Text.Trim();

                if (string.IsNullOrWhiteSpace(yeniDbAdi))
                {
                    MessageBox.Show("Veritabanı adı giriniz.");
                    return;
                }

                string connStr =
                    $"Server={KSunucuAdresiBox.Text};" +
                    $"User Id={KKullaniciAdiBox.Text};" +
                    $"Password={KParolaBox.Text};" +
                    $"Initial Catalog=master;" +
                    $"TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    string sql =
                        $"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name='{yeniDbAdi}') " +
                        $"CREATE DATABASE [{yeniDbAdi}]";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                }

                Listele.Items.Add("Veritabanı oluşturuldu.");

                MessageBox.Show(
                    "Veritabanı başarıyla oluşturuldu.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ComboBox'a ekle
                Cmb_Datalistele.Items.Add(yeniDbAdi);
                Cmb_Datalistele.SelectedItem = yeniDbAdi;

                Txt_datam1.Text = yeniDbAdi;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "DB oluşturulamadı:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Bos_Veri_Tabani_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(DataAdi.Text))
                {
                    MessageBox.Show("Veritabanı adı giriniz.");
                    return;
                }

                string dbAdi = DataAdi.Text.Trim();

                string connStr =
                    $"Server={KSunucuAdresiBox.Text};" +
                    $"User Id={KKullaniciAdiBox.Text};" +
                    $"Password={KParolaBox.Text};" +
                    $"Initial Catalog=master;" +
                    $"TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    string sql =
                        $"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{dbAdi}') " +
                        $"CREATE DATABASE [{dbAdi}]";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Veritabanı oluşturuldu:\n" + dbAdi,
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Otomatik seçsin
                Txt_datam1.Text = dbAdi;

                // DB listesini yenile
                BtnTest_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "DB oluşturma hatası:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}