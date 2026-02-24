using System;
using System.Data;

namespace Kolera.Arama
{
    public static class AramaMapper
    {
        public static Arama_Model Map(DataRow r)
        {
            if (r == null)
                return null;

            return new Arama_Model
            {
                ID = r.Field<int>("ID"),
                ADI = r.Field<string>("ADI"),
                SOYADI = r.Field<string>("SOYADI"),
                TC_NO = r.Field<string>("TC_NO"),
                GSM_1 = r.Field<string>("GSM_1"),
                GSM_2 = r.Field<string>("GSM_2"),
                KIM_BABA_ADI = r.Field<string>("KIM_BABA_ADI"),
                KIM_ANA_ADI = r.Field<string>("KIM_ANA_ADI"),
                KIM_DOGUM_YERI = r.Field<string>("KIM_DOGUM_YERI"),
                EV_ADRESI = r.Field<string>("EV_ADRESI"),
                ADAY_NO = r.Field<int?>("ADAY_NO") ?? 0,
                SARI_NOTLAR = r.Field<string>("SARI_NOTLAR"),
                DOGUM_TARIHI = r.Field<DateTime?>("DOGUM_TARIHI"),
                KAYIT_TARIHI = r.Field<DateTime?>("KAYIT_TARIHI"),
                RESIM = r.Field<byte[]>("RESIM"),
                ID_GRUP_KARTI = r.Field<int?>("ID_GRUP_KARTI") ?? 0,
                SERTIFIKA_SINIFI = r.Field<string>("SERTIFIKA_SINIFI"),
                ONCE_SERT_SINIFI = r.Field<string>("ONCE_SERT_SINIFI"),
                ONCE_SERT_BELGESAYI = r.Field<string>("ONCE_SERT_BELGESAYI"),
                KIM_KAYIT_NO = r.Field<string>("KIM_KAYIT_NO"),
                KURSIYER_DURUMU = r.Field<int?>("KURSIYER_DURUMU") ?? 1
            };
        }
    }
}
