using Kolera.Donem.Services;
using Kolera.Donemler;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Donem_Grup_Sayfam : Form
    {
        private readonly IDonemGrupService _service;
        private readonly string _connectionString;
        private int _seciliID = 0;

        public Donem_Grup_Sayfam(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _service = new DonemGrupService(connectionString);
             
            Load += Donem_Grup_Sayfam_Load;
            Dtg_goster.SelectionChanged += Dtg_goster_SelectionChanged;

            Btn_Ekle.Click += Btn_Ekle_Click;
            Btn_Guncelle.Click += Btn_Guncelle_Click;
            Btn_Sil.Click += Btn_Sil_Click;
        }
        private async void Donem_Grup_Sayfam_Load(object sender, EventArgs e)
        {
            ComboboxlariDoldur();      // Yıl + Ay
            await SubeVeGrupDoldur();  // Veritabanından

            await ListeleAsync();
            Btn_Guncelle.Enabled = false;
            Btn_Sil.Enabled = false;
            await ListeleAsync();
        }

        private void ComboboxlariDoldur()
        {
            // Yıl
            Cmb_Donemyili.Items.Clear();
            for (int yil = DateTime.Now.Year - 5; yil <= DateTime.Now.Year + 1; yil++)
                Cmb_Donemyili.Items.Add(yil.ToString());

            // Ay
            Cmb_Donemay.Items.Clear();
            for (int ay = 1; ay <= 12; ay++)
                Cmb_Donemay.Items.Add(AyToString(ay));

            // Varsayılan seçim
            if (Cmb_Donemyili.Items.Count > 0)
                Cmb_Donemyili.SelectedItem = DateTime.Now.Year.ToString();

            if (Cmb_Donemay.Items.Count > 0)
                Cmb_Donemay.SelectedItem = AyToString(DateTime.Now.Month);
        }

        private string AyToString(int ay)
        {
            switch (ay)
            {
                case 1: return "OCAK";
                case 2: return "ŞUBAT";
                case 3: return "MART";
                case 4: return "NİSAN";
                case 5: return "MAYIS";
                case 6: return "HAZİRAN";
                case 7: return "TEMMUZ";
                case 8: return "AĞUSTOS";
                case 9: return "EYLÜL";
                case 10: return "EKİM";
                case 11: return "KASIM";
                case 12: return "ARALIK";
                default: return ay.ToString();
            }
        }

        private DonemGrupModel FormdanModelAl()
        {
            int yil = 0;
            int.TryParse(Cmb_Donemyili.Text, out yil);

            return new DonemGrupModel
            {
                DonemYili = yil,
                DonemAyi = Cmb_Donemay.Text,
                DonemSubesi = Cmb_Subesi.Text,
                DonemAdi = Text_DonemAdi.Text,
                DonemGrubu = Cmb_Grubu.Text,
                BasTar = Data_Baslama.Value,
                BitTar = Date_Bitis.Value
            };
        }
        private async Task SubeVeGrupDoldur()
        {
            var liste = await _service.ListeAsync();

            var subeler = liste
                .Where(x => !string.IsNullOrEmpty(x.DonemSubesi))
                .Select(x => x.DonemSubesi)
                .Distinct()
                .ToList();

            var gruplar = liste
                .Where(x => !string.IsNullOrEmpty(x.DonemGrubu))
                .Select(x => x.DonemGrubu)
                .Distinct()
                .ToList();

            Cmb_Subesi.Items.Clear();
            Cmb_Grubu.Items.Clear();

            foreach (var s in subeler)
                Cmb_Subesi.Items.Add(s);

            foreach (var g in gruplar)
                Cmb_Grubu.Items.Add(g);

            if (Cmb_Subesi.Items.Count > 0)
                Cmb_Subesi.SelectedIndex = 0;

            if (Cmb_Grubu.Items.Count > 0)
                Cmb_Grubu.SelectedIndex = 0;
        }

       
        private async Task ListeleAsync()
        {
            var liste = await _service.ListeAsync();
            Dtg_goster.DataSource = liste;

            if (Dtg_goster.Columns.Contains("ID"))
                Dtg_goster.Columns["ID"].Visible = false;

            Dtg_goster.ReadOnly = true;
            Dtg_goster.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dtg_goster.ClearSelection();
        }

        private void Dtg_goster_SelectionChanged(object sender, EventArgs e)
        {
            bool secili = Dtg_goster.SelectedRows.Count > 0;
            Btn_Guncelle.Enabled = secili;
            Btn_Sil.Enabled = secili;

            if (!secili)
            {
                _seciliID = 0;
                return;
            }

            var row = Dtg_goster.SelectedRows[0];

            _seciliID = Convert.ToInt32(row.Cells["ID"].Value);

            // Formu doldur
            Cmb_Donemyili.Text = row.Cells["DonemYili"].Value?.ToString();
            Cmb_Donemay.Text = row.Cells["DonemAyi"].Value?.ToString();
            Cmb_Subesi.Text = row.Cells["DonemSubesi"].Value?.ToString();
            Cmb_Grubu.Text = row.Cells["DonemGrubu"].Value?.ToString();

            Text_DonemAdi.Text = row.Cells["DonemAdi"].Value?.ToString();

            if (row.Cells["BasTar"].Value != null)
                Data_Baslama.Value = Convert.ToDateTime(row.Cells["BasTar"].Value);

            if (row.Cells["BitTar"].Value != null)
                Date_Bitis.Value = Convert.ToDateTime(row.Cells["BitTar"].Value);
        }


        private async void Btn_Ekle_Click(object sender, EventArgs e)
        {
            var model = FormdanModelAl();
            await _service.EkleAsync(model);
            await ListeleAsync();
            Temizle();
        }

        private async void Btn_Guncelle_Click(object sender, EventArgs e)
        {
            if (_seciliID == 0) return;

            var model = FormdanModelAl();
            model.ID = _seciliID;

            int etkilenen = await _service.GuncelleAsync(model);

            if (etkilenen > 0)
                MessageBox.Show("Güncelleme başarılı");
            else
                MessageBox.Show("Güncellenecek kayıt bulunamadı");

            await ListeleAsync();
            Temizle();
        }


        private async void Btn_Sil_Click(object sender, EventArgs e)
        {
            if (_seciliID == 0) return;

            if (MessageBox.Show("Seçili dönem silinecek. Emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                await _service.SilAsync(_seciliID);
                await ListeleAsync();
                Temizle();
            }
        }

      

        private void Temizle()
        {
            _seciliID = 0;
             Cmb_Donemyili.SelectedIndex = -1;
            Text_DonemAdi.Clear();
            Cmb_Grubu.SelectedIndex = -1;
            Cmb_Donemay.SelectedIndex = -1;
            Cmb_Subesi.SelectedIndex = -1;
            Data_Baslama.Value = DateTime.Now;
            Date_Bitis.Value = DateTime.Now;
            Dtg_goster.ClearSelection();
        }

        private void Btn_Guncelle_Click_1(object sender, EventArgs e)
        {

        }
    }
}




