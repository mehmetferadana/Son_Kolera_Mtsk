using Kolera.Direksiyonsinavi.Hazirla;
 
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using static Kolera_Mtsk.Sayfalar.Arama_Sayfam;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Direksiyon_Sinav_Hazirla : Form
    {
        private readonly DireksiyonSinavHazirlaService _service;
        private bool yukleniyor;
        private readonly string _connectionString;

        public Direksiyon_Sinav_Hazirla(string cs)
        {
            InitializeComponent();
            _connectionString = cs;
            _service = new DireksiyonSinavHazirlaService(cs);

            Load += Direksiyon_Sinav_Hazirla_Load;
        }

        private async void Direksiyon_Sinav_Hazirla_Load(object sender, EventArgs e)
        {
            GridAyarla();

            Combo_Sinavlar.DropDownStyle = ComboBoxStyle.DropDownList;
            Combo_Sinavlar.DisplayMember = "SINAV_TARIHI";
            Combo_Sinavlar.ValueMember = "ID";

            var dt = new DataTable();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT ID, SINAV_TARIHI \r\n      FROM SINAV_TARIHLERI \r\n      WHERE SINAV_DURUMU='HAZIR'\r\n      ORDER BY SINAV_TARIHI DESC", con))
            {
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            Combo_Sinavlar.DataSource = dt;
            Combo_Sinavlar.SelectedIndex = -1;
            Combo_Sinavlar.SelectedIndexChanged += Combo_Sinavlar_SelectedIndexChanged;

            Dgv_Listesi.CurrentCellDirtyStateChanged += (s, ev) =>
            {
                if (Dgv_Listesi.IsCurrentCellDirty)
                    Dgv_Listesi.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            Dgv_Listesi.CellValueChanged += Grid_CellValueChanged;
            Dgv_Listesi.DataError += (s, ev) => ev.ThrowException = false;
        }

        private async void Combo_Sinavlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Combo_Sinavlar.SelectedValue == null) return;

            yukleniyor = true;

            int sinavId = Convert.ToInt32(Combo_Sinavlar.SelectedValue);
            var liste = await _service.ListeAsync(sinavId);

            Dgv_Listesi.AutoGenerateColumns = true;
            Dgv_Listesi.Columns.Clear();
            Dgv_Listesi.DataSource = liste;

            KolonlariDuzenle();
            ComboKolonlariEkle();   // 🔥 ÖNEMLİ

            yukleniyor = false;
        }

        private void GridAyarla()
        {
            Dgv_Listesi.AllowUserToAddRows = false;
            Dgv_Listesi.RowHeadersVisible = false;
            Dgv_Listesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_Listesi.RowTemplate.Height = 32;

            Dgv_Listesi.EnableHeadersVisualStyles = false;
            Dgv_Listesi.ColumnHeadersDefaultCellStyle.BackColor = Color.DimGray;
            Dgv_Listesi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void KolonlariDuzenle()
        {
            foreach (DataGridViewColumn c in Dgv_Listesi.Columns)
                c.Visible = false;

            // SAAT kolonunu tamamen kaldır
            if (Dgv_Listesi.Columns.Contains("Saat"))
                Dgv_Listesi.Columns.Remove("Saat");

            Goster("TC", "TC");
            Goster("Adi", "Ad");
            Goster("Soyadi", "Soyad");
            Goster("Sinif", "Sınıf");
            Goster("Hak", "Hak");
        }

        // 🔥 COMBO KOLONLARI
        private void ComboKolonlariEkle()
        {
            Sil("PersonelId");
            Sil("AracId");
            Sil("Saat");

            // PERSONEL
            var personelKolon = new DataGridViewComboBoxColumn
            {
                Name = "PersonelId",
                HeaderText = "Personel",
                DataPropertyName = "PersonelId",
                DataSource = GetPersoneller(),
                DisplayMember = "PERSONEL",
                ValueMember = "ID",
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
            };
            personelKolon.FlatStyle = FlatStyle.Standard;
            Dgv_Listesi.Columns.Add(personelKolon);

            // ARAÇ
            var aracKolon = new DataGridViewComboBoxColumn
            {
                Name = "AracId",
                HeaderText = "Araç",
                DataPropertyName = "AracId",
                DataSource = GetAraclar(),
                DisplayMember = "ARAC_PLAKA",
                ValueMember = "ID",
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
            };
            aracKolon.FlatStyle = FlatStyle.Standard;
            Dgv_Listesi.Columns.Add(aracKolon);

            // SAAT  ← STABİL HALİ
            var saatKolon = new DataGridViewComboBoxColumn
            {
                Name = "Saat",
                HeaderText = "Saat",
                DataPropertyName = "Saat",
                DataSource = GetSaatler(),
                DisplayMember = "SAAT",
                ValueMember = "SAAT",
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
            };
            saatKolon.FlatStyle = FlatStyle.Standard;
            Dgv_Listesi.Columns.Add(saatKolon);
        }


        private async void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (yukleniyor || e.RowIndex < 0) return;

            var model = Dgv_Listesi.Rows[e.RowIndex].DataBoundItem as DireksiyonSinavModel;
            if (model == null) return;

            int sonuc = await _service.GuncelleAsync(model);

            if (sonuc == -1)
            {
                MessageBox.Show("Bu personel bu saatte başka bir adayda görevli!",
                    "Saat Çakışması",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Combo_Sinavlar_SelectedIndexChanged(null, null);
            }
            else if (sonuc == 0)
            {
                MessageBox.Show("Güncelleme yapılamadı.");
            }
            else
            {
                // başarıyla güncellendi → listeyi yenile
                Combo_Sinavlar_SelectedIndexChanged(null, null);
            }
        }






        private void Goster(string kolon, string baslik)
        {
            if (Dgv_Listesi.Columns.Contains(kolon))
            {
                Dgv_Listesi.Columns[kolon].Visible = true;
                Dgv_Listesi.Columns[kolon].HeaderText = baslik;
            }
        }

        private void Sil(string kolon)
        {
            if (Dgv_Listesi.Columns.Contains(kolon))
                Dgv_Listesi.Columns.Remove(kolon);
        }

        // ---------------- SQL DATA KAYNAKLARI ----------------

        private DataTable GetPersoneller()
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                @"SELECT 0 AS ID, '--- SEÇ ---' AS PERSONEL
                  UNION ALL
                  SELECT ID, ADI + ' ' + SOYADI
                  FROM PERSONEL
                  ORDER BY PERSONEL", con))
            {
                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                return dt;
            }
        }

        private DataTable GetAraclar()
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                @"SELECT 0 AS ID, '--- SEÇ ---' AS ARAC_PLAKA
                  UNION ALL
                  SELECT ID, ARAC_PLAKA
                  FROM PARAM_ARAC_TANIMLARI
                  WHERE AKT = 1
                  ORDER BY ARAC_PLAKA", con))
            {
                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                return dt;
            }
        }

        private DataTable GetSaatler()
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                @"SELECT '' AS SAAT
                  UNION ALL
                  SELECT SAAT
                  FROM PARAM_DIREKSIYON_SAAT
                  ORDER BY SAAT", con))
            {
                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                return dt;
            }
        }

        private void Btn_EKLE_Click(object sender, EventArgs e)
        {
            
            if (Combo_Sinavlar.SelectedValue == null) return;

            int sinavId = Convert.ToInt32(Combo_Sinavlar.SelectedValue);

            var arama = new Arama_Sayfam(_connectionString, null);
            arama.Mod = AramaModu.SecimYap;

            arama.KursiyerSecildi += async (kursiyerId) =>
            {
                await _service.EkleAsync(sinavId, kursiyerId);

                // listeyi yenile
                Combo_Sinavlar_SelectedIndexChanged(null, null);
            };

            arama.ShowDialog();
        }

        private async void Btn_ADAYSIL_Click(object sender, EventArgs e)
        {
            if (Dgv_Listesi.CurrentRow == null)
                return;

            var model = Dgv_Listesi.CurrentRow.DataBoundItem as DireksiyonSinavModel;
            if (model == null)
                return;

            var onay = MessageBox.Show(
                "Seçili adayı listeden silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            int sonuc = await _service.SilAsync(model.ID);

            if (sonuc > 0)
            {
                MessageBox.Show("Aday listeden silindi.");
                Combo_Sinavlar_SelectedIndexChanged(null, null);
            }
            else
            {
                MessageBox.Show("Silme işlemi başarısız.");
            }
        }




        private void BtnTarih_Kaydet_Click(object sender, EventArgs e)
        {

        }
    }
}

