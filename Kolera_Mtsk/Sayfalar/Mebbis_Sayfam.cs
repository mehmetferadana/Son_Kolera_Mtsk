using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mebbis_Aktar;
using Mebbis_Aktar.Services;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Mebbis_Sayfam : Form
    {
        private readonly MebbisService _mebbisService;
        private readonly string _connectionString;
        private MebbisModel _seciliKursiyer;

        public Mebbis_Sayfam(string connectionString)
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _connectionString = connectionString;
            _mebbisService = new MebbisService(connectionString);

            Load += Mebbis_Sayfam_Load;
        }

        // ================= FORM LOAD =================
        private void Mebbis_Sayfam_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            DataGridStyle(Dtg_Donemlerlistele);
            LoadDonemler();
        }


        // ================= GRID AYAR =================
        private void ConfigureGrid()
        {
            Dtg_Donemlerlistele.ReadOnly = true;
            Dtg_Donemlerlistele.AllowUserToAddRows = false;
            Dtg_Donemlerlistele.AllowUserToDeleteRows = false;
            Dtg_Donemlerlistele.RowHeadersVisible = false;
            Dtg_Donemlerlistele.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dtg_Donemlerlistele.MultiSelect = false;
            Dtg_Donemlerlistele.SelectionChanged += Dtg_Donemlerlistele_SelectionChanged;
        }

        // ================= DÖNEM YÜKLE =================

        private void LoadDonemler()
        {
            DataTable dt = _mebbisService.GetDonemler();

            DataRow dr = dt.NewRow();
            dr["ID"] = -1;
            dr["DONEM_ADI"] = "BEKLEYEN DÖNEM";
            dt.Rows.InsertAt(dr, 0);

            Combo_Donemler.DisplayMember = "DONEM_ADI";
            Combo_Donemler.ValueMember = "ID";
            Combo_Donemler.DataSource = dt;

            Combo_Donemler.SelectedIndexChanged += Combo_Donemler_SelectedIndexChanged;
        }

        // ================= DÖNEM DEĞİŞTİ =================
        private void Combo_Donemler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Combo_Donemler.SelectedValue == null) return;

            int donemId = Convert.ToInt32(Combo_Donemler.SelectedValue);

            DataTable dt = _mebbisService.GetKursiyerByDonemId(donemId);

            Dtg_Donemlerlistele.DataSource = dt;

            if (Dtg_Donemlerlistele.Columns.Contains("ID_KURSIYER"))
                Dtg_Donemlerlistele.Columns["ID_KURSIYER"].Visible = false;
        }

        // ================= SATIR SEÇİLDİ =================
        private async void Dtg_Donemlerlistele_SelectionChanged(object sender, EventArgs e)
        {
            if (Dtg_Donemlerlistele.SelectedRows.Count == 0) return;

            DataGridViewRow row = Dtg_Donemlerlistele.SelectedRows[0];

            if (row.Cells["ID_KURSIYER"].Value == null) return;

            int idKursiyer = Convert.ToInt32(row.Cells["ID_KURSIYER"].Value);

            _seciliKursiyer = _mebbisService.GetKursiyer(idKursiyer);

            if (_seciliKursiyer == null) return;
            Tnk_TC_NO.Text = _seciliKursiyer.TC_NO;
            Tnk_ADI.Text = _seciliKursiyer.ADI;
            Tnk_SOYADI.Text = _seciliKursiyer.SOYADI;
            Tnk_ADAY_NO.Text = _seciliKursiyer.ADAY_NO;
            Cmb_SINIFI.Text = _seciliKursiyer.SERTIFIKA_SINIFI;
            Tnk_GSM_1.Text = _seciliKursiyer.GSM_1;

            if (_seciliKursiyer.Foto != null)
            {
                Tnk_RESIM_Kursiyer.Image?.Dispose();

                using (MemoryStream ms = new MemoryStream(_seciliKursiyer.Foto))
                {
                    Image img = Image.FromStream(ms);
                    Tnk_RESIM_Kursiyer.Image = new Bitmap(img);
                }
            }
            else
            {
                Tnk_RESIM_Kursiyer.Image = null;
            }
        }

        // ================= AKTAR =================
        private void Btn_Aktar_Click(object sender, EventArgs e)
        {
            if (_seciliKursiyer == null)
            {
                MessageBox.Show("Önce bir kursiyer seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowMebbisForm();
        }

        // ================= GRID STYLE =================
        private void DataGridStyle(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgv.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 35;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================= ALT FORM =================
        private void ShowMebbisForm()
        {
            MessageBox.Show("Aktarım ekranı burada açılacak.");
        }
    }
}
