using System;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x0200000C RID: 12
	public class TinhToanPtramBHYT
	{
		// Token: 0x060000BF RID: 191 RVA: 0x0000DD90 File Offset: 0x0000BF90
		public static void TinhPtramBHYT(KcbLuotkham objPatientExam)
		{
			TinhToanPtramBHYT.TinhPtramBHYTForKham(objPatientExam);
			TinhToanPtramBHYT.TinhPtramBHYTForCLS(objPatientExam);
			TinhToanPtramBHYT.TinhPtramBHYTForThuoc(objPatientExam);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
		public static void TinhPtramBHYTForKham(KcbLuotkham objPatientExam)
		{
			SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan);
			KcbDangkyKcbCollection kcbDangkyKcbCollection = sqlQuery.ExecuteAsCollection<KcbDangkyKcbCollection>();
			foreach (KcbDangkyKcb kcbDangkyKcb in kcbDangkyKcbCollection)
			{
				THU_VIEN_CHUNG.TinhToanKhamPtramBHYT(objPatientExam, kcbDangkyKcb);
				new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.BhytChitra).EqualTo(kcbDangkyKcb.BhytChitra).Set(KcbDangkyKcb.Columns.BnhanChitra).EqualTo(kcbDangkyKcb.BnhanChitra).Set(KcbDangkyKcb.Columns.PhuThu).EqualTo(kcbDangkyKcb.PhuThu).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham).Execute();
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000DEC8 File Offset: 0x0000C0C8
		public static void TinhPtramBHYTForCLS(KcbLuotkham objPatientExam)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000DECC File Offset: 0x0000C0CC
		public static void TinhPtramBHYTForThuoc(KcbLuotkham objPatientExam)
		{
			SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).In(new object[]
			{
				new Select(new string[]
				{
					KcbDonthuoc.Columns.IdDonthuoc
				}).From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbDonthuoc.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).And(KcbDonthuoc.Columns.Noitru).IsEqualTo(1)
			});
			KcbDonthuocChitietCollection kcbDonthuocChitietCollection = sqlQuery.ExecuteAsCollection<KcbDonthuocChitietCollection>();
			foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
			{
				decimal ptramBHYT = Utility.DecimaltoDbnull(objPatientExam.PtramBhyt, 0);
				TinhGiaThuoc.GB_TinhPhtramBHYT(kcbDonthuocChitiet, ptramBHYT);
				new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.DonGia).EqualTo(kcbDonthuocChitiet.DonGia).Set(KcbDonthuocChitiet.Columns.BnhanChitra).EqualTo(kcbDonthuocChitiet.BnhanChitra).Set(KcbDonthuocChitiet.Columns.BhytChitra).EqualTo(kcbDonthuocChitiet.BhytChitra).Set(KcbDonthuocChitiet.Columns.PhuThu).EqualTo(kcbDonthuocChitiet.PhuThu).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000E074 File Offset: 0x0000C274
		public static decimal Gia_BHYT(decimal PhanTramBHYT, decimal DON_GIA)
		{
			return PhanTramBHYT * DON_GIA / 100m;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000E09C File Offset: 0x0000C29C
		public static void TinhPhanTramBHYT(NoitruPhanbuonggiuong objNoitruPhanbuonggiuong, KcbLichsuDoituongKcb objLichsu, decimal PtramBHYT)
		{
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				if (Utility.Int32Dbnull(objNoitruPhanbuonggiuong.TrongGoi, 0) == 1)
				{
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(0m);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(0m);
				}
				else if (objNoitruPhanbuonggiuong.TuTuc == 1)
				{
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(0m);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0));
				}
				else
				{
					decimal num;
					if (objLichsu.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhytGoc, 0) / 100m);
					}
					else if (objLichsu.TrangthaiNoitru <= 0)
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(num);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) - num);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000E2FC File Offset: 0x0000C4FC
		public static void TinhPhanTramBHYT(NoitruPhanbuonggiuong objNoitruPhanbuonggiuong, KcbLuotkham objLuotkham, decimal PtramBHYT)
		{
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				if (Utility.Int32Dbnull(objNoitruPhanbuonggiuong.TrongGoi, 0) == 1)
				{
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(0m);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(0m);
				}
				else if (objNoitruPhanbuonggiuong.TuTuc == 1)
				{
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(0m);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0));
				}
				else
				{
					decimal num;
					if (objLuotkham.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m);
					}
					else if (objLuotkham.TrangthaiNoitru <= 0)
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					objNoitruPhanbuonggiuong.BhytChitra = new decimal?(num);
					objNoitruPhanbuonggiuong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objNoitruPhanbuonggiuong.DonGia, 0) - num);
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
