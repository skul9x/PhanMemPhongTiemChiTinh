using System;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x0200000B RID: 11
	public class TinhGiaThuoc
	{
		// Token: 0x060000BC RID: 188 RVA: 0x0000DC45 File Offset: 0x0000BE45
		public static void TinhGiaChiDinhThuoc(KcbLuotkham objPatientExam, KcbDonthuocChitiet objPresDetail)
		{
			TinhGiaThuoc.GB_TinhPhtramBHYT(objPresDetail, Utility.DecimaltoDbnull(objPatientExam.PtramBhyt, 0));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000DC68 File Offset: 0x0000BE68
		public static void GB_TinhPhtramBHYT(KcbDonthuocChitiet objPresDetail, decimal PTramBHYT)
		{
			objPresDetail.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(PTramBHYT));
			if (Utility.Int32Dbnull(objPresDetail.TuTuc, 0) == 1)
			{
				objPresDetail.BhytChitra = new decimal?(0m);
				objPresDetail.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objPresDetail.DonGia, 0));
				objPresDetail.PtramBhyt = new decimal?(0m);
			}
			else
			{
				objPresDetail.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objPresDetail.DonGia) * Utility.DecimaltoDbnull(PTramBHYT) / 100m);
				objPresDetail.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objPresDetail.DonGia, 0) - Utility.DecimaltoDbnull(objPresDetail.BhytChitra, 0));
				objPresDetail.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(PTramBHYT));
			}
		}
	}
}
