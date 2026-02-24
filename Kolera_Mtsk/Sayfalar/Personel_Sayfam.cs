using Kolera.Personel.Models;
using Kolera.Personel.Services;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Personel_Sayfam : Form
    {
        private readonly PersonelService _personelService;
        private int _seciliID = 0;

        // Parametreli constructor
        public Personel_Sayfam(string connectionString)
        {
            InitializeComponent();
            _personelService = new PersonelService(connectionString);

            Btn_Yeniekle.Click += Btn_Yeniekle_Click;
            Btn_Kaydet.Click += Btn_Kaydet_Click;
            Btn_Sil.Click += Btn_Sil_Click;
            Btn_Resim_Ekle.Click += Btn_Resim_Ekle_Click;
            Dvg_Personel.CellClick += Dvg_Personel_CellClick;

            DateTimePickerHazirla();
            Load += Personel_Sayfam_Load;
        }

        private async void Personel_Sayfam_Load(object sender, EventArgs e)
        {
            GridAyarla();
            ComboBoxDoldur();
            await PersonelleriYukle();

            Dvg_Personel.RowPrePaint += Dvg_Personel_RowPrePaint;
            Dvg_Personel.DataBindingComplete += Dvg_Personel_DataBindingComplete;
        }

        #region GRID
        private void GridAyarla()
        {
            Dvg_Personel.AutoGenerateColumns = true;
            Dvg_Personel.ReadOnly = true;
            Dvg_Personel.MultiSelect = false;
            Dvg_Personel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Dvg_Personel.AllowUserToAddRows = false;
            Dvg_Personel.AllowUserToDeleteRows = false;
            Dvg_Personel.AllowUserToResizeColumns = false;
            Dvg_Personel.AllowUserToResizeRows = false;

            Dvg_Personel.RowHeadersVisible = false;
            Dvg_Personel.RowTemplate.Height = 65;

            Dvg_Personel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            Dvg_Personel.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            Dvg_Personel.EnableHeadersVisualStyles = false;
            Dvg_Personel.ColumnHeadersHeight = 40;
            Dvg_Personel.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
            Dvg_Personel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Dvg_Personel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Dvg_Personel.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            Dvg_Personel.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            Dvg_Personel.DefaultCellStyle.SelectionForeColor = Color.White;

            Dvg_Personel.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            Dvg_Personel.BackgroundColor = Color.White;
            Dvg_Personel.GridColor = Color.Gainsboro;
            Dvg_Personel.BorderStyle = BorderStyle.None;
            Dvg_Personel.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }
        #endregion

        #region DATE
        private void DateTimePickerHazirla()
        {
            HazirlaDtp(Tnk_DOGUM_TARIHI);
            HazirlaDtp(Date_Sozlesme);
        }

        private void HazirlaDtp(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = " ";
            dtp.ValueChanged += (s, e) => dtp.Format = DateTimePickerFormat.Short;
        }

        private void TarihAyarla(DateTimePicker dtp, object value)
        {
            if (value != null && value != DBNull.Value)
            {
                dtp.Format = DateTimePickerFormat.Short;
                dtp.Value = Convert.ToDateTime(value);
            }
            else
            {
                dtp.Format = DateTimePickerFormat.Custom;
                dtp.CustomFormat = " ";
            }
        }

        private DateTime? TarihOku(DateTimePicker dtp)
        {
            return dtp.Format == DateTimePickerFormat.Custom ? (DateTime?)null : dtp.Value;
        }
        #endregion

        #region DATA
        private async Task PersonelleriYukle()
        {
            try
            {
                var dt = await _personelService.GetPersonellerAsync();
                DataView dv = dt.DefaultView;
                dv.Sort = "PERSONEL_DURUMU ASC, ADI ASC";
                Dvg_Personel.DataSource = dv.ToTable();
                Dvg_Personel.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personeller yüklenirken hata: " + ex.Message);
            }
        }

        private void ComboBoxDoldur()
        {
            Cmb_durumu.Items.AddRange(new[] { "DEVAM EDİYOR", "AYRILDI" });
            Cmb_SINIFI.Items.AddRange(new[] { "B", "C", "D", "E" });
            Cmd_ikinci.Items.AddRange(new[] { "B", "C", "D", "E" });
            Cmb_Cinsiyet.Items.AddRange(new[] { "ERKEK", "KADIN" });
            Cmb_Medeni.Items.AddRange(new[] { "Bekar", "Evli" });
            Cmb_Yonetici.Items.AddRange(new[] { "Yönetici", "Personel" });
            Cmb_Gorev1.Items.AddRange(new[] { "Sürücü", "Öğretmen", "İdari" });
        }
        #endregion

        #region GRID EVENTS
        private void Dvg_Personel_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = Dvg_Personel.Rows[e.RowIndex];
            if (row.Cells["PERSONEL_DURUMU"].Value == null) return;

            string durum = row.Cells["PERSONEL_DURUMU"].Value.ToString().Trim().ToUpper(new CultureInfo("tr-TR"));
            row.DefaultCellStyle.BackColor = durum == "AYRILDI" ? Color.LightCoral : Color.White;
        }

        private void Dvg_Personel_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (Dvg_Personel.Columns.Contains("ID"))
                Dvg_Personel.Columns["ID"].Visible = false;

            foreach (DataGridViewColumn col in Dvg_Personel.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            Dvg_Personel.ClearSelection();
        }

        private void Dvg_Personel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = Dvg_Personel.Rows[e.RowIndex];

            _seciliID = Convert.ToInt32(row.Cells["ID"].Value);
            Tnk_TC_NO.Text = row.Cells["TC_NO"].Value?.ToString();
            Tnk_ADI.Text = row.Cells["ADI"].Value?.ToString();
            Tnk_SOYADI.Text = row.Cells["SOYADI"].Value?.ToString();

            TarihAyarla(Tnk_DOGUM_TARIHI, row.Cells["DOGUM_TARIHI"].Value);
            TarihAyarla(Date_Sozlesme, row.Cells["SOZ_BASLAMA_TAR"].Value);
            ResimYukle(row.Cells["RESIM"].Value);
        }
        #endregion

        #region RESIM
        private void ResimYukle(object value)
        {
            Tnk_RESIM_Personel.Image = null;
            if (value == null || value == DBNull.Value) return;

            using (var ms = new MemoryStream((byte[])value))
                Tnk_RESIM_Personel.Image = Image.FromStream(ms);
        }

        private byte[] ImageToByte(Image img)
        {
            using (var bmp = new Bitmap(img))
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
        #endregion

        #region BUTTONS
        private void Btn_Yeniekle_Click(object sender, EventArgs e) => Temizle();

        private async void Btn_Kaydet_Click(object sender, EventArgs e)
        {
            Personel_Model model = new Personel_Model
            {
                ID = _seciliID,
                TC_NO = Tnk_TC_NO.Text,
                ADI = Tnk_ADI.Text,
                SOYADI = Tnk_SOYADI.Text,
                PERSONEL_DURUMU = Cmb_durumu.Text,
                DOGUM_TARIHI = TarihOku(Tnk_DOGUM_TARIHI),
                SOZ_BASLAMA_TAR = TarihOku(Date_Sozlesme),
                RESIM = Tnk_RESIM_Personel.Image != null ? ImageToByte(Tnk_RESIM_Personel.Image) : null
            };

            if (_seciliID == 0)
                await _personelService.AddPersonelAsync(model);
            else
                await _personelService.UpdatePersonelAsync(model);

            await PersonelleriYukle();
            Temizle();
        }

        private async void Btn_Sil_Click(object sender, EventArgs e)
        {
            if (_seciliID == 0) return;

            var sonuc = MessageBox.Show(
                "Personeli silmek istediğinize emin misiniz?\n" +
                "Bağlı kayıt varsa personel pasif yapılacaktır.",
                "Personel Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
                return;

            await _personelService.DeletePersonelAsync(_seciliID);

            MessageBox.Show(
                "Personel silindi veya pasif yapıldı.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            await PersonelleriYukle();
            Temizle();
        }

        private void Btn_Resim_Ekle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Resimler|*.jpg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    using (var img = Image.FromFile(dlg.FileName))
                    {
                        Tnk_RESIM_Personel.Image = new Bitmap(img);
                    }
                }
            }
        }

        private void Temizle()
        {
            _seciliID = 0;
            Tnk_TC_NO.Clear();
            Tnk_ADI.Clear();
            Tnk_SOYADI.Clear();
            Tnk_RESIM_Personel.Image = null;
            TarihAyarla(Tnk_DOGUM_TARIHI, null);
            TarihAyarla(Date_Sozlesme, null);
        }
        #endregion
    }
}
