using System;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x0200000A RID: 10
	public class TinhCLS
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000BCAC File Offset: 0x00009EAC
		public static void GB_TinhPhtramBHYT(KcbChidinhclsChitiet objChidinhChitiet, KcbLichsuDoituongKcb objLichsu, bool noitru, decimal PTramBHYT)
		{
			decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			bool flag = false;
			byte value;
			if (!THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb.Value))
			{
				value = 0;
				objChidinhChitiet.TuTuc = new byte?(0);
			}
			else
			{
				value = (globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1);
			}
			if (Utility.Int32Dbnull(objChidinhChitiet.TrangthaiHuy, -1) == -1)
			{
				objChidinhChitiet.TrangthaiHuy = new byte?(0);
			}
			DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(objChidinhChitiet.IdChitietdichvu));
			if (dmucDichvuclsChitiet != null)
			{
				objChidinhChitiet.GiaDanhmuc = Utility.DecimaltoDbnull(dmucDichvuclsChitiet.DonGia);
			}
			objChidinhChitiet.PtramBhyt = new decimal?(PTramBHYT);
			objChidinhChitiet.PtramBhytGoc = objLichsu.PtramBhytGoc;
			objChidinhChitiet.LoaiChietkhau = new byte?(0);
			objChidinhChitiet.TrangthaiBhyt = new byte?(value);
			objChidinhChitiet.IdLoaichidinh = new byte?(0);
			if (Utility.Int32Dbnull(objChidinhChitiet.TuTuc, 0) == 1)
			{
				objChidinhChitiet.BhytChitra = new decimal?(0m);
				objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0));
				objChidinhChitiet.PtramBhyt = new decimal?(0m);
			}
			else
			{
				TinhCLS.PtramBhytDacBiet(objChidinhChitiet, objLichsu, 2, ref flag);
				if (flag)
				{
					objChidinhChitiet.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia) * Utility.DecimaltoDbnull(objChidinhChitiet.PtramBhyt) / 100m);
					objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) - Utility.DecimaltoDbnull(objChidinhChitiet.BhytChitra));
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLichsu.PtramBhyt);
					decimal num;
					if (objLichsu.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhyt, 0) / 100m);
					}
					else if (objLichsu.TrangthaiNoitru <= 0 || !noitru)
					{
						num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia.Value, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal value2 = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) - num;
					objChidinhChitiet.BhytChitra = new decimal?(num);
					objChidinhChitiet.BnhanChitra = new decimal?(value2);
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C050 File Offset: 0x0000A250
		public static void GB_TinhPhtramBHYT(KcbChidinhclsChitiet objChidinhChitiet, KcbLuotkham objLuotkham, bool noitru, decimal PTramBHYT)
		{
			decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			bool flag = false;
			byte? idLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
			int? num = (idLoaidoituongKcb != null) ? new int?((int)idLoaidoituongKcb.GetValueOrDefault()) : null;
			byte value;
			if (num != null && !THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
			{
				value = 0;
				objChidinhChitiet.TuTuc = new byte?(0);
			}
			else
			{
				value = (globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1);
			}
			if (Utility.Int32Dbnull(objChidinhChitiet.TrangthaiHuy, -1) == -1)
			{
				objChidinhChitiet.TrangthaiHuy = new byte?(0);
			}
			objChidinhChitiet.GiaDanhmuc = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0);
			objChidinhChitiet.PtramBhyt = new decimal?(PTramBHYT);
			objChidinhChitiet.PtramBhytGoc = objLuotkham.PtramBhytGoc;
			objChidinhChitiet.LoaiChietkhau = new byte?(0);
			objChidinhChitiet.TrangthaiBhyt = new byte?(value);
			objChidinhChitiet.IdLoaichidinh = new byte?(0);
			if (Utility.Int32Dbnull(objChidinhChitiet.TuTuc, 0) == 1)
			{
				objChidinhChitiet.BhytChitra = new decimal?(0m);
				objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m);
				objChidinhChitiet.PtramBhyt = new decimal?(0m);
			}
			else
			{
				TinhCLS.PtramBhytDacBiet(objChidinhChitiet, objLuotkham, 2, ref flag);
				if (flag)
				{
					objChidinhChitiet.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m * Utility.DecimaltoDbnull(objChidinhChitiet.PtramBhyt) / 100m);
					objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m * -Utility.DecimaltoDbnull(objChidinhChitiet.BhytChitra));
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					decimal num2 = 0m;
					if (objLuotkham.DungTuyen == 1)
					{
						num2 = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m;
					}
					else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
					{
						num2 = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m;
					}
					else if (objChidinhChitiet.DonGia != null)
					{
						num2 = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia.Value, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal value2 = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 0) / 100m - num2;
					objChidinhChitiet.BhytChitra = new decimal?(num2);
					objChidinhChitiet.BnhanChitra = new decimal?(value2);
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C52C File Offset: 0x0000A72C
		public static QheDoituongDichvucl LayGiaTheoDoiTuong(string madoituong, int id_chitiet_dichvu, string makhoathuchien)
		{
			return new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.MaDoituongKcb).IsEqualTo(madoituong).And(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(id_chitiet_dichvu).And(QheDoituongDichvucl.Columns.MaKhoaThuchien).IsEqualTo(makhoathuchien).ExecuteSingle<QheDoituongDichvucl>();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C58C File Offset: 0x0000A78C
		public static bool CapnhatTrangthaiTutuc(KcbChidinhclsChitiet objChidinhChitiet, KcbLuotkham objLuotkham, bool noitru, byte tu_tuc, decimal PTramBHYT)
		{
			bool result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				bool flag = false;
				objChidinhChitiet.TuTuc = new byte?(tu_tuc);
				if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
				{
					objChidinhChitiet.TuTuc = new byte?(0);
				}
				else
				{
					byte b = globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1;
				}
				if (Utility.Int32Dbnull(objChidinhChitiet.TrangthaiHuy, -1) == -1)
				{
					objChidinhChitiet.TrangthaiHuy = new byte?(0);
				}
				DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(objChidinhChitiet.IdChitietdichvu));
				QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
				if (dmucDichvuclsChitiet != null)
				{
					if (Utility.Int32Dbnull(objChidinhChitiet.TuTuc, 0) == 1)
					{
						qheDoituongDichvucl = TinhCLS.LayGiaTheoDoiTuong("DV", objChidinhChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien);
					}
					else
					{
						qheDoituongDichvucl = TinhCLS.LayGiaTheoDoiTuong(objLuotkham.MaDoituongKcb, objChidinhChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien);
					}
					if (qheDoituongDichvucl != null)
					{
						objChidinhChitiet.GiaDanhmuc = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
						objChidinhChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0));
						objChidinhChitiet.MadoituongGia = Utility.sDbnull(qheDoituongDichvucl.MaDoituongKcb);
					}
				}
				objChidinhChitiet.PtramBhyt = new decimal?(PTramBHYT);
				objChidinhChitiet.PtramBhytGoc = objLuotkham.PtramBhytGoc;
				if (Utility.Int32Dbnull(objChidinhChitiet.TuTuc, 0) == 1)
				{
					objChidinhChitiet.BhytChitra = new decimal?(0m);
					if (qheDoituongDichvucl != null)
					{
						objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0) * Utility.DecimaltoDbnull(qheDoituongDichvucl.TyleTt, 100) / 100m);
					}
					objChidinhChitiet.PtramBhyt = new decimal?(0m);
				}
				else
				{
					TinhCLS.PtramBhytDacBiet(objChidinhChitiet, objLuotkham, 2, ref flag);
					if (flag)
					{
						objChidinhChitiet.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m * Utility.DecimaltoDbnull(objChidinhChitiet.PtramBhyt) / 100m);
						objChidinhChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m - Utility.DecimaltoDbnull(objChidinhChitiet.BhytChitra));
					}
					else
					{
						PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
						decimal num = 0m;
						if (objLuotkham.DungTuyen == 1)
						{
							num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
						{
							num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (objChidinhChitiet.DonGia != null)
						{
							num = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia.Value, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
						}
						decimal value = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) * Utility.DecimaltoDbnull(objChidinhChitiet.TyleTt, 100) / 100m - num;
						objChidinhChitiet.BhytChitra = new decimal?(num);
						objChidinhChitiet.BnhanChitra = new decimal?(value);
					}
				}
				objChidinhChitiet.MarkOld();
				objChidinhChitiet.IsNew = false;
				objChidinhChitiet.Save();
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public static bool CapnhatTrangthaiTutuc(NoitruPhanbuonggiuong objDoituong, KcbLuotkham objLuotkham, bool noitru, byte tu_tuc, decimal PTramBHYT)
		{
			bool result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				bool flag = false;
				objDoituong.TuTuc = new int?((int)tu_tuc);
				if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
				{
					objDoituong.TuTuc = new int?(0);
				}
				else
				{
					byte b = globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1;
				}
				if (Utility.Int32Dbnull(objDoituong.TrangthaiHuy, -1) == -1)
				{
					objDoituong.TrangthaiHuy = new int?(0);
				}
				if (Utility.Int32Dbnull(objDoituong.TuTuc, 0) == 1)
				{
					objDoituong.BhytChitra = new decimal?(0m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0));
				}
				else if (flag)
				{
					objDoituong.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia) * Utility.DecimaltoDbnull(objLuotkham.PtramBhyt) / 100m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - Utility.DecimaltoDbnull(objDoituong.BhytChitra));
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					decimal num;
					if (objLuotkham.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal value = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - num;
					objDoituong.BhytChitra = new decimal?(num);
					objDoituong.BnhanChitra = new decimal?(value);
				}
				objDoituong.MarkOld();
				objDoituong.IsNew = false;
				objDoituong.Save();
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000CE88 File Offset: 0x0000B088
		public static bool CapnhatTrangthaiTutuc(KcbDangkySokham objDoituong, KcbLuotkham objLuotkham, bool noitru, byte tu_tuc, decimal PTramBHYT)
		{
			bool result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				bool flag = false;
				objDoituong.TuTuc = tu_tuc;
				if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
				{
					objDoituong.TuTuc = 0;
				}
				else
				{
					byte b = globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1;
				}
				objDoituong.PtramBhyt = PTramBHYT;
				objDoituong.PtramBhytGoc = Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, PTramBHYT);
				if (Utility.Int32Dbnull(objDoituong.TuTuc, 0) == 1)
				{
					objDoituong.BhytChitra = 0m;
					objDoituong.BnhanChitra = Utility.DecimaltoDbnull(objDoituong.DonGia, 0);
					objDoituong.PtramBhyt = 0m;
				}
				else if (flag)
				{
					objDoituong.BhytChitra = Utility.DecimaltoDbnull(objDoituong.DonGia) * Utility.DecimaltoDbnull(objDoituong.PtramBhyt) / 100m;
					objDoituong.BnhanChitra = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - Utility.DecimaltoDbnull(objDoituong.BhytChitra);
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					decimal num;
					if (objLuotkham.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal bnhanChitra = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - num;
					objDoituong.BhytChitra = num;
					objDoituong.BnhanChitra = bnhanChitra;
				}
				objDoituong.MarkOld();
				objDoituong.IsNew = false;
				objDoituong.Save();
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		public static bool CapnhatTrangthaiTutuc(KcbDonthuocChitiet objDoituong, KcbLuotkham objLuotkham, bool noitru, byte tu_tuc, decimal PTramBHYT)
		{
			bool result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				bool flag = false;
				objDoituong.TuTuc = new byte?(tu_tuc);
				if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
				{
					objDoituong.TuTuc = new byte?(0);
				}
				else
				{
					byte b = globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1;
				}
				if (Utility.Int32Dbnull(objDoituong.TrangthaiHuy, -1) == -1)
				{
					objDoituong.TrangthaiHuy = new byte?(0);
				}
				objDoituong.PtramBhyt = new decimal?(PTramBHYT);
				objDoituong.PtramBhytGoc = objLuotkham.PtramBhytGoc;
				if (Utility.Int32Dbnull(objDoituong.TuTuc, 0) == 1)
				{
					objDoituong.BhytChitra = new decimal?(0m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0));
					objDoituong.PtramBhyt = new decimal?(0m);
				}
				else if (flag)
				{
					objDoituong.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia) * Utility.DecimaltoDbnull(objDoituong.PtramBhyt) / 100m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - Utility.DecimaltoDbnull(objDoituong.BhytChitra));
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					decimal num;
					if (objLuotkham.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal value = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - num;
					objDoituong.BhytChitra = new decimal?(num);
					objDoituong.BnhanChitra = new decimal?(value);
				}
				objDoituong.MarkOld();
				objDoituong.IsNew = false;
				objDoituong.Save();
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000D510 File Offset: 0x0000B710
		public static bool CapnhatTrangthaiTutuc(KcbDangkyKcb objDoituong, KcbLuotkham objLuotkham, bool noitru, byte tu_tuc, decimal PTramBHYT)
		{
			bool result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				bool flag = false;
				objDoituong.TuTuc = new byte?(tu_tuc);
				if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
				{
					objDoituong.TuTuc = new byte?(0);
				}
				else
				{
					byte b = globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1;
				}
				if (Utility.Int32Dbnull(objDoituong.TrangthaiHuy, -1) == -1)
				{
					objDoituong.TrangthaiHuy = new byte?(0);
				}
				objDoituong.PtramBhyt = new decimal?(PTramBHYT);
				objDoituong.PtramBhytGoc = objLuotkham.PtramBhytGoc;
				if (Utility.Int32Dbnull(objDoituong.TuTuc, 0) == 1)
				{
					objDoituong.BhytChitra = new decimal?(0m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0));
					objDoituong.PtramBhyt = new decimal?(0m);
				}
				else if (flag)
				{
					objDoituong.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia) * Utility.DecimaltoDbnull(objDoituong.PtramBhyt) / 100m);
					objDoituong.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - Utility.DecimaltoDbnull(objDoituong.BhytChitra));
				}
				else
				{
					PTramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					decimal num;
					if (objLuotkham.DungTuyen == 1)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else if (objLuotkham.TrangthaiNoitru <= 0 || !noitru)
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal value = Utility.DecimaltoDbnull(objDoituong.DonGia, 0) - num;
					objDoituong.BhytChitra = new decimal?(num);
					objDoituong.BnhanChitra = new decimal?(value);
				}
				objDoituong.MarkOld();
				objDoituong.IsNew = false;
				objDoituong.Save();
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000D87C File Offset: 0x0000BA7C
		public static void PtramBhytDacBiet(KcbChidinhclsChitiet objChidinhChitiet, KcbLichsuDoituongKcb objLichsu, int paymentTypeId, ref bool bExist)
		{
			bExist = false;
			string val = "DT";
			short? idDoituongKcb = objLichsu.IdDoituongKcb;
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((idDoituongKcb != null) ? new int?((int)idDoituongKcb.GetValueOrDefault()) : null);
			if (dmucDoituongkcb != null)
			{
				string maDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
				if (maDoituongKcb != null)
				{
					if (maDoituongKcb == "BHYT")
					{
						if (Utility.Int32Dbnull(objLichsu.DungTuyen, "0") == 1)
						{
							val = "DT";
						}
						else
						{
							val = "TT";
						}
						goto IL_9C;
					}
				}
				val = "KHAC";
				IL_9C:;
			}
			SqlQuery sqlQuery = new Select().From(DmucBhytChitraDacbiet.Schema).Where(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet).IsEqualTo(objChidinhChitiet.IdChitietchidinh).And(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan).IsEqualTo(paymentTypeId).And(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen).IsEqualTo(val).And(DmucBhytChitraDacbiet.Columns.MaDoituongKcb).IsEqualTo(objLichsu.MaDoituongKcb);
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = sqlQuery.ExecuteSingle<DmucBhytChitraDacbiet>();
			if (dmucBhytChitraDacbiet != null)
			{
				objChidinhChitiet.IdLoaichidinh = new byte?(1);
				objChidinhChitiet.BhytChitra = new decimal?(TinhCLS.Gia_BHYT(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0)));
				objChidinhChitiet.BnhanChitra = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) - objChidinhChitiet.BhytChitra;
				objChidinhChitiet.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(dmucBhytChitraDacbiet.TileGiam, 0));
				objChidinhChitiet.LoaiChietkhau = new byte?(1);
				bExist = true;
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000DA5C File Offset: 0x0000BC5C
		public static void PtramBhytDacBiet(KcbChidinhclsChitiet objChidinhChitiet, KcbLuotkham objLuotkham, int paymentTypeId, ref bool bExist)
		{
			bExist = false;
			string val = "DT";
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)objLuotkham.IdDoituongKcb);
			if (dmucDoituongkcb != null)
			{
				string maDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
				if (maDoituongKcb != null)
				{
					if (maDoituongKcb == "BHYT")
					{
						if (Utility.Int32Dbnull(objLuotkham.DungTuyen, "0") == 1)
						{
							val = "DT";
						}
						else
						{
							val = "TT";
						}
						goto IL_78;
					}
				}
				val = "KHAC";
				IL_78:;
			}
			SqlQuery sqlQuery = new Select().From(DmucBhytChitraDacbiet.Schema).Where(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet).IsEqualTo(objChidinhChitiet.IdChitietchidinh).And(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan).IsEqualTo(paymentTypeId).And(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen).IsEqualTo(val).And(DmucBhytChitraDacbiet.Columns.MaDoituongKcb).IsEqualTo(objLuotkham.MaDoituongKcb);
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = sqlQuery.ExecuteSingle<DmucBhytChitraDacbiet>();
			if (dmucBhytChitraDacbiet != null)
			{
				objChidinhChitiet.IdLoaichidinh = new byte?(1);
				objChidinhChitiet.BhytChitra = new decimal?(TinhCLS.Gia_BHYT(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0)));
				objChidinhChitiet.BnhanChitra = Utility.DecimaltoDbnull(objChidinhChitiet.DonGia, 0) - objChidinhChitiet.BhytChitra;
				objChidinhChitiet.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(dmucBhytChitraDacbiet.TileGiam, 0));
				objChidinhChitiet.LoaiChietkhau = new byte?(1);
				bExist = true;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000DC18 File Offset: 0x0000BE18
		private static decimal Gia_BHYT(decimal PhanTramBHYT, decimal DON_GIA)
		{
			return PhanTramBHYT * DON_GIA / 100m;
		}
	}
}
