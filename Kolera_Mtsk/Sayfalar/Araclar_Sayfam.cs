using Kolera.Araclar.Services;
using Kolera.Araclar.Services.Models;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Araclar_Sayfam : Form
    {
        private readonly AracService _aracService;
        private int _seciliID = 0;

        // Parametreli constructor
        public Araclar_Sayfam(string connectionString)
        {
            InitializeComponent();
            _aracService = new AracService(connectionString);

            Load += Araclar_Sayfam_Load;
            Btn_Yeniekle.Click += Btn_Yeniekle_Click;
            Btn_Save.Click += Btn_Save_Click;
            Btn_Sil.Click += Btn_Sil_Click;

            Dvg_Araclar.CellClick += Dvg_Araclar_CellClick;
            Dvg_Araclar.RowPrePaint += Dvg_Araclar_RowPrePaint;
            Dvg_Araclar.DataBindingComplete += Dvg_Araclar_DataBindingComplete;
        }

        #region LOAD
        private async void Araclar_Sayfam_Load(object sender, EventArgs e)
        {
            GridAyarla();
            ComboBoxlariDoldur();
            await AraclariYukle();
        }
        #endregion

        #region GRID
        private void GridAyarla()
        {
            Dvg_Araclar.AutoGenerateColumns = true;
            Dvg_Araclar.ReadOnly = true;
            Dvg_Araclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dvg_Araclar.MultiSelect = false;
            Dvg_Araclar.AllowUserToAddRows = false;
            Dvg_Araclar.AllowUserToDeleteRows = false;
            Dvg_Araclar.RowHeadersVisible = false;
            Dvg_Araclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            Dvg_Araclar.AllowUserToResizeColumns = false;
            Dvg_Araclar.ColumnHeadersHeight = 40;
            Dvg_Araclar.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            Dvg_Araclar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private async Task AraclariYukle()
        {
            DataTable dt = await _aracService.GetAraclarAsync();
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
                Dvg_Araclar.DataSource = dt;
                Dvg_Araclar.Rows[0].Cells[0].Value = "Araç bilgisi bulunamadı";
                Dvg_Araclar.Rows[0].DefaultCellStyle.ForeColor = Color.Red;
                return;
            }

            DataView dv = dt.DefaultView;
            dv.Sort = "AKT DESC";
            Dvg_Araclar.DataSource = dv.ToTable();
            Dvg_Araclar.ClearSelection();
        }

        private void Dvg_Araclar_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = Dvg_Araclar.Rows[e.RowIndex];
            if (!Dvg_Araclar.Columns.Contains("AKT")) return;
            if (row.Cells["AKT"].Value == DBNull.Value) return;

            int akt = Convert.ToInt32(row.Cells["AKT"].Value);
            row.DefaultCellStyle.BackColor = akt == 1 ? Color.LightGreen : Color.LightCoral;
        }

        private void Dvg_Araclar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!Dvg_Araclar.Columns.Contains("ID")) return;

            Dvg_Araclar.Columns["ID"].Visible = false;

            if (Dvg_Araclar.Columns.Contains("MUHAYENE_TAR"))
            {
                var col = Dvg_Araclar.Columns["MUHAYENE_TAR"];
                col.HeaderText = "Muayene";
                col.Width = 120;
                col.DefaultCellStyle.Format = "dd.MM.yyyy";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            foreach (DataGridViewColumn col in Dvg_Araclar.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void Dvg_Araclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = Dvg_Araclar.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == DBNull.Value) return;

            _seciliID = Convert.ToInt32(row.Cells["ID"].Value);
            Tnk_Plaka.Text = row.Cells["ARAC_PLAKA"].Value?.ToString();
            Txt_Model.Text = row.Cells["MODEL"].Value?.ToString();
            Tnk_Renk.Text = row.Cells["RENGI"].Value?.ToString();
            Cmb_Turu.Text = row.Cells["ARAC_TIPI"].Value?.ToString();
            Cmb_Vites.Text = row.Cells["VITES_TURU"].Value?.ToString();
            Cmb_Aracdurum.Text = row.Cells["DURUMU"].Value?.ToString();
            Tnk_Muayene.Text = row.Cells["MUHAYENE_TAR"].Value == DBNull.Value
                ? ""
                : Convert.ToDateTime(row.Cells["MUHAYENE_TAR"].Value).ToString("dd.MM.yyyy");
        }
        #endregion

        #region COMBO
        private void ComboBoxlariDoldur()
        {
            Cmb_Aracdurum.Items.Clear();
            Cmb_Turu.Items.Clear();
            Cmb_Vites.Items.Clear();
            Cmb_Aracdurum.Items.AddRange(new[] { "Aktif", "Pasif", "Bakımda" });
            Cmb_Turu.Items.AddRange(new[] { "Otomobil", "Kamyon", "Minibüs", "Motosiklet" });
            Cmb_Vites.Items.AddRange(new[] { "Manuel", "Otomatik", "Yarı Otomatik" });
        }
        #endregion

        #region BUTTONS
        private void Btn_Yeniekle_Click(object sender, EventArgs e) => Temizle();

        private async void Btn_Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Tnk_Plaka.Text))
            {
                MessageBox.Show("Plaka boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Arac_Model arac = new Arac_Model
            {
                ID = _seciliID,
                ARAC_PLAKA = Tnk_Plaka.Text.Trim(),
                ARAC_TIPI = Cmb_Turu.Text,
                MODEL = Txt_Model.Text,
                RENGI = Tnk_Renk.Text,
                VITES_TURU = Cmb_Vites.Text,
                DURUMU = Cmb_Aracdurum.Text,
                MUHAYENE_TAR = string.IsNullOrWhiteSpace(Tnk_Muayene.Text)
                    ? (DateTime?)null
                    : DateTime.ParseExact(Tnk_Muayene.Text, "dd.MM.yyyy", null),
                AKT = Cmb_Aracdurum.Text == "Pasif" ? 0 : 1
            };

            try
            {
                if (_seciliID == 0)
                    await _aracService.AddAracAsync(arac);
                else
                    await _aracService.UpdateAracAsync(arac);

                await AraclariYukle();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Btn_Sil_Click(object sender, EventArgs e)
        {
            if (_seciliID == 0) return;

            var onay = MessageBox.Show("Seçilen araç silinecek. Devam etmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                await _aracService.DeleteAracAsync(_seciliID);
                await AraclariYukle();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region HELPERS
        private void Temizle()
        {
            _seciliID = 0;
            Tnk_Plaka.Clear();
            Txt_Model.Clear();
            Tnk_Renk.Clear();
            Tnk_Muayene.Clear();
            Cmb_Turu.Text = "";
            Cmb_Vites.Text = "";
            Cmb_Aracdurum.Text = "";
        }
        #endregion
    }
}
