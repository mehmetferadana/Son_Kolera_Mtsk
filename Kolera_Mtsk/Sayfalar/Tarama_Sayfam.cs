using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using WIA;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Tarama_Sayfam : Form
    {
        private byte[] _mevcutResim;
        private TaramaTipi _taramaTipi = TaramaTipi.KursiyerResmi;

        // 🔹 Ana forma taranan resmi göndermek için event
        public event Action<byte[]> TaramaTamamlandi;

        

        public Tarama_Sayfam(byte[] mevcutResim = null, TaramaTipi tip = TaramaTipi.KursiyerResmi)
        {
            InitializeComponent();
            _mevcutResim = mevcutResim;
            _taramaTipi = tip;

            
            Btn_Tara.Click += Btn_Tara_Click;
            Btn_Dosya.Click += Btn_Dosya_Click;
            Btn_Save.Click += Btn_Save_Click;
            Btn_Sol.Click += Btn_Sol_Click;
            Bnt_Sag.Click += Bnt_Sag_Click;
            TrackBarBrightness.Scroll += TrackBarBrightness_Scroll;
        }

        public enum TaramaTipi
        {
            KursiyerResmi,
            Evrak
        }

        // 🔹 Tarama işlemi (WIA)
        private void Btn_Tara_Click(object sender, EventArgs e)
        {
            try
            {
                WIA.CommonDialog dialog = new WIA.CommonDialog();
                ImageFile image = dialog.ShowAcquireImage(
                    WiaDeviceType.ScannerDeviceType,
                    WiaImageIntent.ColorIntent,
                    WiaImageBias.MaximizeQuality,
                    FormatID.wiaFormatJPEG,
                    false,
                    true,
                    false
                );

                if (image != null)
                {
                    string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".jpg");
                    image.SaveFile(tempFile);

                    byte[] tarananResim = File.ReadAllBytes(tempFile);
                    DisplayImage(tarananResim);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tarama sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Dosyadan açma
        private void Btn_Dosya_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JPEG Dosyaları|*.jpg;*.jpeg|PNG Dosyaları|*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    byte[] tarananResim = File.ReadAllBytes(ofd.FileName);
                    DisplayImage(tarananResim);
                }
            }
        }

        // 🔹 Kaydet (ana forma gönderme, dosya dialogu yok)
        private void Btn_Save_Click(object sender, EventArgs e)
        {
            {
                if (RESIM_TARAMA.Image == null)
                {
                    MessageBox.Show("Kaydedilecek resim yok!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (Bitmap bmp = new Bitmap(RESIM_TARAMA.Image))
                    using (var ms = new MemoryStream())
                    {
                        bmp.Save(ms, ImageFormat.Jpeg);
                        byte[] data = ms.ToArray();

                        // Tarama tipine göre boyutlandır
                        if (_taramaTipi == TaramaTipi.KursiyerResmi)
                            data = ResizeImage(data, 394, 512);
                        else
                            data = ResizeImage(data, 1240, 1754);

                        _mevcutResim = data;
                    }

                    TaramaTamamlandi?.Invoke(_mevcutResim);

                    MessageBox.Show("Resim kaydedildi.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim kaydedilemedi: " + ex.Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private byte[] ResizeImage(byte[] data, int width, int height)
        {
            try
            {
                using (var ms = new MemoryStream(data))
                using (var original = new Bitmap(ms))
                {
                    Bitmap yeni = new Bitmap(width, height);

                    using (Graphics g = Graphics.FromImage(yeni))
                    {
                        g.Clear(Color.White);
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(original, 0, 0, width, height);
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

        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                    return codec;
            }
            return null;
        }


        // 🔹 Resmi PictureBox'ta göster ve _mevcutResim'i güncelle
        private void DisplayImage(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var img = Image.FromStream(ms))
            {
                if (RESIM_TARAMA.Image != null)
                    RESIM_TARAMA.Image.Dispose();

                RESIM_TARAMA.Image = new Bitmap(img);
            }

            RESIM_TARAMA.SizeMode = PictureBoxSizeMode.Zoom;

            _mevcutResim = data;
            TaramaTamamlandi?.Invoke(_mevcutResim);
        }



        // 🔹 Döndürme
        private void Btn_Sol_Click(object sender, EventArgs e)
        {
            if (RESIM_TARAMA.Image == null) return;
            RESIM_TARAMA.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
            RESIM_TARAMA.Refresh();
        }

        private void Bnt_Sag_Click(object sender, EventArgs e)
        {
            if (RESIM_TARAMA.Image == null) return;
            RESIM_TARAMA.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            RESIM_TARAMA.Refresh();
        }

        // 🔹 Parlaklık
        private void ApplyBrightness(float brightness)
        {
            if (_mevcutResim == null || _mevcutResim.Length == 0) return;

            using (var ms = new MemoryStream(_mevcutResim))
            using (Bitmap original = new Bitmap(ms))
            {
                Bitmap temp = new Bitmap(original.Width, original.Height);

                float b = brightness;
                ColorMatrix cm = new ColorMatrix(new float[][]
                {
            new float[]{1,0,0,0,0},
            new float[]{0,1,0,0,0},
            new float[]{0,0,1,0,0},
            new float[]{0,0,0,1,0},
            new float[]{b,b,b,0,1}
                });

                using (Graphics g = Graphics.FromImage(temp))
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm);
                    g.DrawImage(original,
                        new Rectangle(0, 0, temp.Width, temp.Height),
                        0, 0, original.Width, original.Height,
                        GraphicsUnit.Pixel, ia);
                }

                if (RESIM_TARAMA.Image != null)
                    RESIM_TARAMA.Image.Dispose();

                RESIM_TARAMA.Image = temp;
            }
        }

        private void TrackBarBrightness_Scroll(object sender, EventArgs e)
        {
            float value = TrackBarBrightness.Value / 100f; // 0..1
            ApplyBrightness(value);
        }
    }
}
