using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000008 RID: 8
	public class ChuyenDoituongKCB
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000075D4 File Offset: 0x000057D4
		public static ActionResult CapnhatLichsuDoituongKCB(List<KcbLichsuDoituongKcb> lstLichsu, List<long> lstDelete)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb = lstLichsu[0];
						List<long> lstID = new List<long>();
						KcbDangkyKcbCollection source = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(kcbLichsuDoituongKcb.IdBenhnhan).And(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(kcbLichsuDoituongKcb.MaLuotkham).ExecuteAsCollection<KcbDangkyKcbCollection>();
						NoitruPhanbuonggiuongCollection source2 = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(kcbLichsuDoituongKcb.IdBenhnhan).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(kcbLichsuDoituongKcb.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
						KcbDonthuocCollection source3 = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdBenhnhan).IsEqualTo(kcbLichsuDoituongKcb.IdBenhnhan).And(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(kcbLichsuDoituongKcb.MaLuotkham).ExecuteAsCollection<KcbDonthuocCollection>();
						lstID = (from c in source3
						select c.IdDonthuoc).ToList<long>();
						KcbDonthuocChitietCollection source4 = new KcbDonthuocChitietCollection();
						if (lstID.Count > 0)
						{
							source4 = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).In(lstID).ExecuteAsCollection<KcbDonthuocChitietCollection>();
						}
						KcbChidinhclCollection source5 = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(kcbLichsuDoituongKcb.IdBenhnhan).And(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(kcbLichsuDoituongKcb.MaLuotkham).ExecuteAsCollection<KcbChidinhclCollection>();
						lstID = (from c in source5
						select c.IdChidinh).ToList<long>();
						KcbChidinhclsChitietCollection source6 = new KcbChidinhclsChitietCollection();
						if (lstID.Count > 0)
						{
							source6 = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(lstID).ExecuteAsCollection<KcbChidinhclsChitietCollection>();
						}
						if (lstDelete.Count > 0)
						{
							new Delete().From(KcbLichsuDoituongKcb.Schema).Where(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb).In(lstDelete).Execute();
						}
						using (List<KcbLichsuDoituongKcb>.Enumerator enumerator = lstLichsu.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KcbLichsuDoituongKcb objLichsu = enumerator.Current;
								if (objLichsu.TrangthaiNoitru > 0)
								{
									IEnumerable<NoitruPhanbuonggiuong> source7 = from p in source2
									where Utility.Int32Dbnull(Utility.GetYYYYMMDD(p.NgayVaokhoa), 0) >= Utility.Int32Dbnull(Utility.GetYYYYMMDD(objLichsu.NgayHieuluc), 0)
									select p;
									if (source7.Any<NoitruPhanbuonggiuong>())
									{
										objLichsu.IdKhoanoitru = new short?(source7.FirstOrDefault<NoitruPhanbuonggiuong>().IdKhoanoitru);
										objLichsu.IdBuong = source7.FirstOrDefault<NoitruPhanbuonggiuong>().IdBuong;
										objLichsu.IdGiuong = source7.FirstOrDefault<NoitruPhanbuonggiuong>().IdGiuong;
										objLichsu.IdRavien = new long?((long)source7.FirstOrDefault<NoitruPhanbuonggiuong>().IdKhoanoitru);
									}
								}
								objLichsu.Save();
								ActionResult actionResult = ChuyenDoituongKCB.CapnhatChiphiKCB(objLichsu, source.ToList<KcbDangkyKcb>());
								if (actionResult == ActionResult.Cancel)
								{
									return actionResult;
								}
								List<KcbChidinhcl> list = (from p in source5
								where Utility.Int32Dbnull(Utility.GetYYYYMMDD(p.NgayChidinh), 0) >= Utility.Int32Dbnull(Utility.GetYYYYMMDD(objLichsu.NgayHieuluc), 0) && Utility.Int32Dbnull(Utility.GetYYYYMMDD(p.NgayChidinh), 0) <= Utility.Int32Dbnull(Utility.GetYYYYMMDD(objLichsu.NgayHethieuluc, new DateTime(2099, 1, 1)), 0)
								select p).ToList<KcbChidinhcl>();
								lstID = (from c in list
								select c.IdChidinh).ToList<long>();
								List<KcbChidinhclsChitiet> lstChitiet = (from p in source6
								where lstID.Contains(p.IdChidinh)
								select p).ToList<KcbChidinhclsChitiet>();
								actionResult = ChuyenDoituongKCB.CapnhatChiphiCLS(objLichsu, list, lstChitiet);
								if (actionResult == ActionResult.Cancel)
								{
									return actionResult;
								}
								List<KcbDonthuoc> list2 = (from p in source3
								where Utility.Int32Dbnull(Utility.GetYYYYMMDD(p.NgayKedon), 0) >= Utility.Int32Dbnull(Utility.GetYYYYMMDD(objLichsu.NgayHieuluc), 0) && Utility.Int32Dbnull(Utility.GetYYYYMMDD(p.NgayKedon), 0) <= Utility.Int32Dbnull(Utility.GetYYYYMMDD(objLichsu.NgayHethieuluc, new DateTime(2099, 1, 1)), 0)
								select p).ToList<KcbDonthuoc>();
								lstID = (from c in list2
								select c.IdDonthuoc).ToList<long>();
								List<KcbDonthuocChitiet> lstChitiet2 = (from p in source4
								where lstID.Contains(p.IdDonthuoc)
								select p).ToList<KcbDonthuocChitiet>();
								actionResult = ChuyenDoituongKCB.CapnhatChiphiThuoc(objLichsu, list2, lstChitiet2);
								if (actionResult == ActionResult.Cancel)
								{
									return actionResult;
								}
								List<NoitruPhanbuonggiuong> lstBuonggiuong = (from p in source2
								where p.NgayVaokhoa >= objLichsu.NgayHieuluc && p.NgayVaokhoa <= objLichsu.NgayHethieuluc
								select p).ToList<NoitruPhanbuonggiuong>();
								actionResult = ChuyenDoituongKCB.CapnhatBuonggiuong(objLichsu, lstBuonggiuong);
								if (actionResult == ActionResult.Cancel)
								{
									return actionResult;
								}
							}
						}
						DateTime maxDate = lstLichsu.Max((KcbLichsuDoituongKcb c) => c.NgayHieuluc);
						KcbLichsuDoituongKcb kcbLichsuDoituongKcb2 = (from c in lstLichsu
						where c.NgayHieuluc == maxDate
						select c).FirstOrDefault<KcbLichsuDoituongKcb>();
						if (kcbLichsuDoituongKcb2 != null)
						{
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.MatheBhyt).EqualTo(kcbLichsuDoituongKcb2.MatheBhyt).Set(KcbLuotkham.Columns.MaNoicapBhyt).EqualTo(kcbLichsuDoituongKcb2.MaNoicapBhyt).Set(KcbLuotkham.Columns.MaQuyenloi).EqualTo(kcbLichsuDoituongKcb2.MaQuyenloi).Set(KcbLuotkham.Columns.NgaybatdauBhyt).EqualTo(kcbLichsuDoituongKcb2.NgaybatdauBhyt).Set(KcbLuotkham.Columns.NgayketthucBhyt).EqualTo(kcbLichsuDoituongKcb2.NgayketthucBhyt).Set(KcbLuotkham.Columns.NoicapBhyt).EqualTo(kcbLichsuDoituongKcb2.NoicapBhyt).Set(KcbLuotkham.Columns.IdDoituongKcb).EqualTo(kcbLichsuDoituongKcb2.IdDoituongKcb).Set(KcbLuotkham.Columns.MaKcbbd).EqualTo(kcbLichsuDoituongKcb2.MaKcbbd).Set(KcbLuotkham.Columns.NoiDongtrusoKcbbd).EqualTo(kcbLichsuDoituongKcb2.NoiDongtrusoKcbbd).Set(KcbLuotkham.Columns.MaDoituongBhyt).EqualTo(kcbLichsuDoituongKcb2.MaDoituongBhyt).Set(KcbLuotkham.Columns.DungTuyen).EqualTo(kcbLichsuDoituongKcb2.DungTuyen).Set(KcbLuotkham.Columns.MaDoituongKcb).EqualTo(kcbLichsuDoituongKcb2.MaDoituongKcb).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.MadtuongSinhsong).EqualTo(kcbLichsuDoituongKcb2.MadtuongSinhsong).Set(KcbLuotkham.Columns.GiayBhyt).EqualTo(kcbLichsuDoituongKcb2.GiayBhyt).Set(KcbLuotkham.Columns.PtramBhyt).EqualTo(kcbLichsuDoituongKcb2.PtramBhyt).Set(KcbLuotkham.Columns.PtramBhytGoc).EqualTo(kcbLichsuDoituongKcb2.PtramBhytGoc).Set(KcbLuotkham.Columns.DiachiBhyt).EqualTo(kcbLichsuDoituongKcb2.DiachiBhyt).Set(KcbLuotkham.Columns.IdLichsuDoituongKcb).EqualTo(kcbLichsuDoituongKcb2.IdLichsuDoituongKcb).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(kcbLichsuDoituongKcb2.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(kcbLichsuDoituongKcb2.IdBenhnhan).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển đối tượng:\n" + ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00007E88 File Offset: 0x00006088
		public static ActionResult Chuyendoituong(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu, decimal PtramBHYTcu)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						long num = Utility.Int64Dbnull(objLuotkhamCu.IdLichsuDoituongKcb, -1);
						if (objLuotkham.MaDoituongKcb != objLuotkhamCu.MaDoituongKcb || THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
						{
							KcbLichsuDoituongKcb kcbLichsuDoituongKcb = ReadOnlyRecord<KcbLichsuDoituongKcb>.FetchByID(objLuotkham.IdLichsuDoituongKcb);
							if (kcbLichsuDoituongKcb != null)
							{
								kcbLichsuDoituongKcb.IsNew = false;
								kcbLichsuDoituongKcb.MarkOld();
								kcbLichsuDoituongKcb.IdBenhnhan = objLuotkham.IdBenhnhan;
								kcbLichsuDoituongKcb.MaLuotkham = objLuotkham.MaLuotkham;
								kcbLichsuDoituongKcb.NgayHieuluc = objLuotkham.NgayTiepdon;
								kcbLichsuDoituongKcb.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
								kcbLichsuDoituongKcb.MaDoituongKcb = objLuotkham.MaDoituongKcb;
								kcbLichsuDoituongKcb.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
								kcbLichsuDoituongKcb.MatheBhyt = objLuotkham.MatheBhyt;
								kcbLichsuDoituongKcb.PtramBhyt = objLuotkham.PtramBhyt;
								kcbLichsuDoituongKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
								kcbLichsuDoituongKcb.NgaybatdauBhyt = objLuotkham.NgaybatdauBhyt;
								kcbLichsuDoituongKcb.NgayketthucBhyt = objLuotkham.NgayketthucBhyt;
								kcbLichsuDoituongKcb.NoicapBhyt = objLuotkham.NoicapBhyt;
								kcbLichsuDoituongKcb.MaNoicapBhyt = objLuotkham.MaNoicapBhyt;
								kcbLichsuDoituongKcb.MaDoituongBhyt = objLuotkham.MaDoituongBhyt;
								kcbLichsuDoituongKcb.MaQuyenloi = objLuotkham.MaQuyenloi;
								kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = objLuotkham.NoiDongtrusoKcbbd;
								kcbLichsuDoituongKcb.MaKcbbd = objLuotkham.MaKcbbd;
								kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(objLuotkhamCu.TrangthaiNoitru);
								kcbLichsuDoituongKcb.DungTuyen = objLuotkham.DungTuyen;
								kcbLichsuDoituongKcb.Cmt = objLuotkham.Cmt;
								kcbLichsuDoituongKcb.IdRavien = objLuotkhamCu.IdRavien;
								kcbLichsuDoituongKcb.IdBuong = objLuotkhamCu.IdBuong;
								kcbLichsuDoituongKcb.IdGiuong = objLuotkhamCu.IdGiuong;
								kcbLichsuDoituongKcb.IdKhoanoitru = objLuotkhamCu.IdKhoanoitru;
								kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
								kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
								kcbLichsuDoituongKcb.IsNew = true;
								kcbLichsuDoituongKcb.Save();
								num = kcbLichsuDoituongKcb.IdLichsuDoituongKcb;
							}
						}
						objLuotkham.IdLichsuDoituongKcb = new long?(num);
						ActionResult actionResult = ChuyenDoituongKCB.CapnhatGiatheodoituong(objLuotkham, objLuotkhamCu);
						if (actionResult == ActionResult.Cancel)
						{
							return actionResult;
						}
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.LuongCoban).EqualTo(objLuotkham.LuongCoban).Set(KcbLuotkham.Columns.TthaiChuyendi).EqualTo(objLuotkham.TthaiChuyendi).Set(KcbLuotkham.Columns.MatheBhyt).EqualTo(objLuotkham.MatheBhyt).Set(KcbLuotkham.Columns.MaNoicapBhyt).EqualTo(objLuotkham.MaNoicapBhyt).Set(KcbLuotkham.Columns.MaQuyenloi).EqualTo(objLuotkham.MaQuyenloi).Set(KcbLuotkham.Columns.NgaybatdauBhyt).EqualTo(objLuotkham.NgaybatdauBhyt).Set(KcbLuotkham.Columns.NgayketthucBhyt).EqualTo(objLuotkham.NgayketthucBhyt).Set(KcbLuotkham.Columns.NoicapBhyt).EqualTo(objLuotkham.NoicapBhyt).Set(KcbLuotkham.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbLuotkham.Columns.MaKcbbd).EqualTo(objLuotkham.MaKcbbd).Set(KcbLuotkham.Columns.NoiDongtrusoKcbbd).EqualTo(objLuotkham.NoiDongtrusoKcbbd).Set(KcbLuotkham.Columns.MaDoituongBhyt).EqualTo(objLuotkham.MaDoituongBhyt).Set(KcbLuotkham.Columns.DungTuyen).EqualTo(objLuotkham.DungTuyen).Set(KcbLuotkham.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.MadtuongSinhsong).EqualTo(objLuotkham.MadtuongSinhsong).Set(KcbLuotkham.Columns.GiayBhyt).EqualTo(objLuotkham.GiayBhyt).Set(KcbLuotkham.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Set(KcbLuotkham.Columns.PtramBhytGoc).EqualTo(objLuotkham.PtramBhytGoc).Set(KcbLuotkham.Columns.DiachiBhyt).EqualTo(objLuotkham.DiachiBhyt).Set(KcbLuotkham.Columns.IdLoaidoituongKcb).EqualTo(objLuotkham.IdLoaidoituongKcb).Set(KcbLuotkham.Columns.IdLichsuDoituongKcb).EqualTo(num).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển đối tượng:\n" + ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000083D8 File Offset: 0x000065D8
		public static ActionResult CapnhatGiatheodoituong(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				ActionResult actionResult = ChuyenDoituongKCB.CapnhatChiphiKCB(objLuotkham, objLuotkhamCu);
				if (actionResult == ActionResult.Cancel)
				{
					result = actionResult;
				}
				else
				{
					actionResult = ChuyenDoituongKCB.CapnhatBuonggiuong(objLuotkham, objLuotkhamCu);
					if (actionResult == ActionResult.Cancel)
					{
						result = actionResult;
					}
					else
					{
						actionResult = ChuyenDoituongKCB.CapnhatChiphiCLS(objLuotkham, objLuotkhamCu);
						if (actionResult == ActionResult.Cancel)
						{
							result = actionResult;
						}
						else
						{
							actionResult = ChuyenDoituongKCB.CapnhatChiphiThuoc(objLuotkham, objLuotkhamCu);
							if (actionResult == ActionResult.Cancel)
							{
								result = actionResult;
							}
							else
							{
								transactionScope.Complete();
								result = ActionResult.Success;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000084E0 File Offset: 0x000066E0
		private static ActionResult CapnhatChiphiThuoc(KcbLichsuDoituongKcb objLichsu, List<KcbDonthuoc> lstDonthuoc, List<KcbDonthuocChitiet> lstChitiet)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_GIATHEO_KHOAKCB", "0", true) == "1");
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true) == "1";
				DmucDoituongkcb dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(objLichsu.MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				if (dmucDoituongkcb == null)
				{
					result = ActionResult.Success;
				}
				else
				{
					bool flag2;
					if (Utility.ByteDbnull(objLichsu.TrangthaiNoitru, 0) <= 0)
					{
						flag2 = !(from c in lstChitiet
						where c.TrangthaiThanhtoan > 0
						select c).Any<KcbDonthuocChitiet>();
					}
					else
					{
						flag2 = true;
					}
					if (!flag2)
					{
						transactionScope.Complete();
						result = ActionResult.Cancel;
					}
					else
					{
						bool flag3 = false;
						using (List<KcbDonthuoc>.Enumerator enumerator = lstDonthuoc.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KcbDonthuoc objKcbDonthuoc = enumerator.Current;
								objKcbDonthuoc.IdLichsuDoituongKcb = new long?(objLichsu.IdLichsuDoituongKcb);
								objKcbDonthuoc.MatheBhyt = objLichsu.MatheBhyt;
								objKcbDonthuoc.MaDoituongKcb = objLichsu.MaDoituongKcb;
								string text = globalVariables.MA_KHOA_THIEN;
								if (Utility.Int32Dbnull(objKcbDonthuoc.Noitru, 0) <= 0)
								{
									text = objKcbDonthuoc.MaKhoaThuchien;
								}
								else
								{
									text = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_GIACLS", false) ?? text);
								}
								foreach (KcbDonthuocChitiet kcbDonthuocChitiet in from c in lstChitiet
								where c.IdDonthuoc.Equals(objKcbDonthuoc.IdDonthuoc)
								select c)
								{
									if (Utility.Int32Dbnull(objKcbDonthuoc.IdGoi, -1) > 0)
									{
										kcbDonthuocChitiet.MaDoituongKcb = objLichsu.MaDoituongKcb;
										if (Utility.Int16Dbnull(kcbDonthuocChitiet.TrangthaiThanhtoan, 0) == 0)
										{
											flag3 = true;
											kcbDonthuocChitiet.MadoituongGia = objLichsu.MaDoituongKcb;
											kcbDonthuocChitiet.PtramBhyt = objLichsu.PtramBhyt;
											kcbDonthuocChitiet.PtramBhytGoc = objLichsu.PtramBhytGoc;
											DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(kcbDonthuocChitiet.IdThuoc);
											if (flag || Utility.Byte2Bool(dmucDoituongkcb.GiathuocQuanhe.Value))
											{
												QheDoituongThuoc qheDoituongThuoc = THU_VIEN_CHUNG.LayQheDoituongThuoc(objLichsu.MaDoituongKcb, kcbDonthuocChitiet.IdThuoc, text, ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB);
												if (qheDoituongThuoc != null)
												{
													kcbDonthuocChitiet.DonGia = Utility.DecimaltoDbnull(qheDoituongThuoc.DonGia);
													kcbDonthuocChitiet.PhuThu = new decimal?(Utility.isTrue(objLichsu.DungTuyen.Value) ? Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuTraituyen));
													kcbDonthuocChitiet.TuTuc = new byte?(0);
												}
												else
												{
													qheDoituongThuoc = THU_VIEN_CHUNG.LayQheDoituongThuoc("DV", kcbDonthuocChitiet.IdThuoc, text, ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB);
													if (qheDoituongThuoc != null)
													{
														kcbDonthuocChitiet.MadoituongGia = "DV";
														kcbDonthuocChitiet.DonGia = Utility.DecimaltoDbnull(qheDoituongThuoc.DonGia);
														kcbDonthuocChitiet.PhuThu = new decimal?(Utility.isTrue(objLichsu.DungTuyen.Value) ? Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuTraituyen));
														kcbDonthuocChitiet.TuTuc = new byte?(1);
														kcbDonthuocChitiet.PtramBhyt = new decimal?(0m);
													}
												}
											}
											else
											{
												TThuockho tthuockho = ReadOnlyRecord<TThuockho>.FetchByID(kcbDonthuocChitiet.IdThuockho);
												if (tthuockho != null)
												{
													kcbDonthuocChitiet.DonGia = (THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb) ? Utility.DecimaltoDbnull(tthuockho.GiaBhyt.Value, kcbDonthuocChitiet.DonGia) : tthuockho.GiaBan);
													kcbDonthuocChitiet.PhuThu = new decimal?(Utility.Byte2Bool(objLichsu.DungTuyen) ? Utility.DecimaltoDbnull(tthuockho.PhuthuDungtuyen) : Utility.DecimaltoDbnull(tthuockho.PhuthuTraituyen));
													if (!THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
													{
														kcbDonthuocChitiet.PhuThu = new decimal?(0m);
													}
												}
											}
											if (dmucThuoc != null && Utility.Int32Dbnull(dmucThuoc.TuTuc, 0) == 1)
											{
												kcbDonthuocChitiet.TuTuc = new byte?(1);
											}
											if (objLichsu.IdLoaidoituongKcb == 1)
											{
												kcbDonthuocChitiet.TuTuc = new byte?(0);
											}
											if (!Utility.Byte2Bool(kcbDonthuocChitiet.TuTuc))
											{
												decimal num;
												if (objLichsu.DungTuyen == 1)
												{
													num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhyt, 0) / 100m);
												}
												else if (objLichsu.TrangthaiNoitru <= 0 || !Utility.Byte2Bool(objKcbDonthuoc.Noitru))
												{
													num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhyt, 0) / 100m);
												}
												else
												{
													num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLichsu.PtramBhytGoc, 0) / 100m) * (d / 100m);
												}
												decimal value = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) - num;
												kcbDonthuocChitiet.BhytChitra = new decimal?(num);
												kcbDonthuocChitiet.BnhanChitra = new decimal?(value);
											}
											else
											{
												kcbDonthuocChitiet.PtramBhyt = new decimal?(0m);
												kcbDonthuocChitiet.BhytChitra = new decimal?(0m);
												kcbDonthuocChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0));
											}
										}
										else
										{
											if (Utility.ByteDbnull(objLichsu.TrangthaiNoitru, 0) <= 0)
											{
												continue;
											}
											flag3 = true;
											if (THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
											{
												if (kcbDonthuocChitiet.MadoituongGia == "DV")
												{
													kcbDonthuocChitiet.TuTuc = new byte?(1);
												}
											}
											else if (objLichsu.MaDoituongKcb != objLichsu.MaDoituongKcb)
											{
												kcbDonthuocChitiet.TuTuc = new byte?(0);
											}
										}
										if (objLichsu.IdLoaidoituongKcb == 1)
										{
											kcbDonthuocChitiet.TuTuc = new byte?(0);
											kcbDonthuocChitiet.PhuThu = new decimal?(0m);
										}
										kcbDonthuocChitiet.Save();
									}
								}
								if (flag3)
								{
									objKcbDonthuoc.Save();
									flag3 = false;
								}
							}
						}
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			return result;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00008E60 File Offset: 0x00007060
		private static ActionResult CapnhatChiphiThuoc(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_GIATHEO_KHOAKCB", "0", true) == "1");
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDonthuoc.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteAsCollection<KcbDonthuocCollection>();
				List<long> list = (from c in kcbDonthuocCollection
				select c.IdDonthuoc).Distinct<long>().ToList<long>();
				if (list.Count <= 0)
				{
					transactionScope.Complete();
					result = ActionResult.Success;
				}
				else
				{
					KcbDonthuocChitietCollection source = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).In(list).ExecuteAsCollection<KcbDonthuocChitietCollection>();
					bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true) == "1";
					DmucDoituongkcb dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(objLuotkham.MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					if (dmucDoituongkcb == null)
					{
						result = ActionResult.Success;
					}
					else
					{
						bool flag2;
						if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
						{
							flag2 = !(from c in source
							where c.TrangthaiThanhtoan > 0
							select c).Any<KcbDonthuocChitiet>();
						}
						else
						{
							flag2 = true;
						}
						if (!flag2)
						{
							transactionScope.Complete();
							result = ActionResult.Cancel;
						}
						else
						{
							bool flag3 = false;
							using (IEnumerator<KcbDonthuoc> enumerator = kcbDonthuocCollection.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									KcbDonthuoc objKcbDonthuoc = enumerator.Current;
									objKcbDonthuoc.IdLichsuDoituongKcb = objLuotkham.IdLichsuDoituongKcb;
									objKcbDonthuoc.MatheBhyt = objLuotkham.MatheBhyt;
									objKcbDonthuoc.MaDoituongKcb = objLuotkham.MaDoituongKcb;
									foreach (KcbDonthuocChitiet kcbDonthuocChitiet in from c in source
									where c.IdDonthuoc.Equals(objKcbDonthuoc.IdDonthuoc)
									select c)
									{
										if (Utility.Int32Dbnull(kcbDonthuocChitiet.IdGoi, -1) > 0)
										{
											kcbDonthuocChitiet.MaDoituongKcb = objLuotkham.MaDoituongKcb;
											if (Utility.Int16Dbnull(kcbDonthuocChitiet.TrangthaiThanhtoan, 0) == 0)
											{
												flag3 = true;
												kcbDonthuocChitiet.MadoituongGia = objLuotkham.MaDoituongKcb;
												kcbDonthuocChitiet.PtramBhyt = objLuotkham.PtramBhyt;
												kcbDonthuocChitiet.PtramBhytGoc = objLuotkham.PtramBhytGoc;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(kcbDonthuocChitiet.IdThuoc);
												if (flag || Utility.Byte2Bool(dmucDoituongkcb.GiathuocQuanhe.Value))
												{
													QheDoituongThuoc qheDoituongThuoc = THU_VIEN_CHUNG.LayQheDoituongThuoc(objLuotkham.MaDoituongKcb, kcbDonthuocChitiet.IdThuoc, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB);
													if (qheDoituongThuoc != null)
													{
														kcbDonthuocChitiet.DonGia = Utility.DecimaltoDbnull(qheDoituongThuoc.DonGia);
														kcbDonthuocChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen.Value) ? Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuTraituyen));
														kcbDonthuocChitiet.TuTuc = new byte?(0);
													}
													else
													{
														qheDoituongThuoc = THU_VIEN_CHUNG.LayQheDoituongThuoc("DV", kcbDonthuocChitiet.IdThuoc, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.THUOC_GIATHEO_KHOAKCB);
														if (qheDoituongThuoc != null)
														{
															kcbDonthuocChitiet.MadoituongGia = "DV";
															kcbDonthuocChitiet.DonGia = Utility.DecimaltoDbnull(qheDoituongThuoc.DonGia);
															kcbDonthuocChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen.Value) ? Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuTraituyen));
															kcbDonthuocChitiet.TuTuc = new byte?(1);
															kcbDonthuocChitiet.PtramBhyt = new decimal?(0m);
														}
													}
												}
												else
												{
													TThuockho tthuockho = ReadOnlyRecord<TThuockho>.FetchByID(kcbDonthuocChitiet.IdThuockho);
													if (tthuockho != null)
													{
														kcbDonthuocChitiet.DonGia = (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb) ? Utility.DecimaltoDbnull(tthuockho.GiaBhyt.Value, kcbDonthuocChitiet.DonGia) : tthuockho.GiaBan);
														kcbDonthuocChitiet.PhuThu = new decimal?(Utility.Byte2Bool(objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(tthuockho.PhuthuDungtuyen) : Utility.DecimaltoDbnull(tthuockho.PhuthuTraituyen));
														if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
														{
															kcbDonthuocChitiet.PhuThu = new decimal?(0m);
														}
													}
												}
												if (dmucThuoc != null && Utility.Int32Dbnull(dmucThuoc.TuTuc, 0) == 1)
												{
													kcbDonthuocChitiet.TuTuc = new byte?(1);
												}
												if (objLuotkham.IdLoaidoituongKcb == 1)
												{
													kcbDonthuocChitiet.TuTuc = new byte?(0);
													kcbDonthuocChitiet.PhuThu = new decimal?(0m);
												}
												if (!Utility.Byte2Bool(kcbDonthuocChitiet.TuTuc))
												{
													decimal num;
													if (objLuotkham.DungTuyen == 1)
													{
														num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
													}
													else if (objLuotkham.TrangthaiNoitru <= 0 || !Utility.Byte2Bool(objKcbDonthuoc.Noitru))
													{
														num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
													}
													else
													{
														num = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
													}
													decimal value = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) - num;
													kcbDonthuocChitiet.BhytChitra = new decimal?(num);
													kcbDonthuocChitiet.BnhanChitra = new decimal?(value);
												}
												else
												{
													kcbDonthuocChitiet.PtramBhyt = new decimal?(0m);
													kcbDonthuocChitiet.BhytChitra = new decimal?(0m);
													kcbDonthuocChitiet.PhuThu = new decimal?(0m);
													kcbDonthuocChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0));
												}
											}
											else
											{
												if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
												{
													continue;
												}
												flag3 = true;
												if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
												{
													if (kcbDonthuocChitiet.MadoituongGia == "DV")
													{
														kcbDonthuocChitiet.TuTuc = new byte?(1);
													}
												}
												else if (objLuotkham.MaDoituongKcb != objLuotkhamCu.MaDoituongKcb)
												{
													kcbDonthuocChitiet.TuTuc = new byte?(0);
												}
											}
											kcbDonthuocChitiet.Save();
										}
									}
									if (flag3)
									{
										objKcbDonthuoc.Save();
										flag3 = false;
									}
								}
							}
							transactionScope.Complete();
							result = ActionResult.Success;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000979C File Offset: 0x0000799C
		private static ActionResult CapnhatChiphiCLS_old(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_GIATHEO_KHOAKCB", "0", true) == "1");
				SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(new object[]
				{
					new Select(new string[]
					{
						KcbChidinhcl.Columns.IdChidinh
					}).From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan)
				});
				KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = sqlQuery.ExecuteAsCollection<KcbChidinhclsChitietCollection>();
				foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in kcbChidinhclsChitietCollection)
				{
					if (!(kcbChidinhclsChitiet.TrangthaiThanhtoan == 0))
					{
						return ActionResult.Cancel;
					}
					QheDoituongDichvucl qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS(objLuotkham.MaDoituongKcb, kcbChidinhclsChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
					if (qheDoituongDichvucl != null)
					{
						kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
						kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
						kcbChidinhclsChitiet.TuTuc = new byte?(0);
						kcbChidinhclsChitiet.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
						kcbChidinhclsChitiet.PtramBhyt = objLuotkham.PtramBhyt;
					}
					else
					{
						qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS("DV", kcbChidinhclsChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
						if (qheDoituongDichvucl != null)
						{
							kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
							kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
							kcbChidinhclsChitiet.TuTuc = new byte?(1);
							kcbChidinhclsChitiet.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
							kcbChidinhclsChitiet.PtramBhyt = new decimal?(0m);
						}
					}
					DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(kcbChidinhclsChitiet.IdChitietdichvu);
					if (dmucDichvuclsChitiet != null && Utility.Int32Dbnull(dmucDichvuclsChitiet.TuTuc, 0) == 1)
					{
						kcbChidinhclsChitiet.TuTuc = new byte?(1);
					}
					if (objLuotkham.IdLoaidoituongKcb == 1)
					{
						kcbChidinhclsChitiet.TuTuc = new byte?(0);
						kcbChidinhclsChitiet.PhuThu = new decimal?(0m);
					}
					kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
					kcbChidinhclsChitiet.NgaySua = new DateTime?(DateTime.Now);
					decimal ptramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
					TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, objLuotkham, false, ptramBHYT);
				}
				kcbChidinhclsChitietCollection.SaveAll();
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00009BC4 File Offset: 0x00007DC4
		private static ActionResult CapnhatChiphiCLS(KcbLichsuDoituongKcb _item, List<KcbChidinhcl> lstChidinh, List<KcbChidinhclsChitiet> lstChitiet)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				if (lstChitiet.Count > 0)
				{
					bool flag;
					if (Utility.ByteDbnull(_item.TrangthaiNoitru, 0) <= 0)
					{
						flag = !(from c in lstChitiet
						where c.TrangthaiThanhtoan > 0
						select c).Any<KcbChidinhclsChitiet>();
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						transactionScope.Complete();
						return ActionResult.Cancel;
					}
					bool flag2 = false;
					using (List<KcbChidinhcl>.Enumerator enumerator = lstChidinh.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KcbChidinhcl objChidinh = enumerator.Current;
							string text = globalVariables.MA_KHOA_THIEN;
							if (Utility.Int32Dbnull(objChidinh.Noitru, 0) <= 0)
							{
								text = objChidinh.MaKhoaChidinh;
							}
							else
							{
								text = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_GIACLS", false) ?? text);
							}
							DataTable dataTable = new KCB_CHIDINH_CANLAMSANG().LaydanhsachCLS_chidinh(_item.MaDoituongKcb, Utility.ByteDbnull(_item.TrangthaiNoitru, 0), Utility.ByteDbnull(_item.GiayBhyt, 0), -1, Utility.Int32Dbnull(_item.DungTuyen.Value, 0), text, "-GOI,-TIEN");
							objChidinh.IdLichsuDoituongKcb = new long?(_item.IdLichsuDoituongKcb);
							objChidinh.MatheBhyt = _item.MatheBhyt;
							objChidinh.MaDoituongKcb = _item.MaDoituongKcb;
							objChidinh.IdLoaidoituongKcb = _item.IdLoaidoituongKcb;
							objChidinh.IdDoituongKcb = _item.IdDoituongKcb;
							foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in from c in lstChitiet
							where c.IdChidinh.Equals(objChidinh.IdChidinh)
							select c)
							{
								if (Utility.Int32Dbnull(kcbChidinhclsChitiet.IdGoi, -1) <= 0)
								{
									kcbChidinhclsChitiet.IdDoituongKcb = _item.IdDoituongKcb;
									if (kcbChidinhclsChitiet.TrangthaiThanhtoan == 0)
									{
										flag2 = true;
										kcbChidinhclsChitiet.MadoituongGia = _item.MaDoituongKcb;
										kcbChidinhclsChitiet.PtramBhyt = _item.PtramBhyt;
										kcbChidinhclsChitiet.PtramBhytGoc = _item.PtramBhytGoc;
										DataRow[] array = dataTable.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.Int32Dbnull(kcbChidinhclsChitiet.IdChitietdichvu, -1));
										if (array.Length > 0)
										{
											kcbChidinhclsChitiet.PtramBhyt = _item.PtramBhyt;
											kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.DonGia], 0));
											kcbChidinhclsChitiet.GiaDanhmuc = Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.DonGia], 0);
											kcbChidinhclsChitiet.TuTuc = new byte?(Utility.ByteDbnull(array[0][KcbChidinhclsChitiet.Columns.TuTuc], 0));
											kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.PhuThu], 0));
											kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
											kcbChidinhclsChitiet.NgaySua = new DateTime?(DateTime.Now);
											TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, _item, Utility.Byte2Bool(objChidinh.Noitru), Utility.DecimaltoDbnull(_item.PtramBhyt));
										}
										else
										{
											ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_GIATHEO_KHOAKCB", "0", true) == "1");
											QheDoituongDichvucl qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS(_item.MaDoituongKcb, kcbChidinhclsChitiet.IdChitietdichvu, text, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
											if (qheDoituongDichvucl != null)
											{
												kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
												kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(_item.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
												kcbChidinhclsChitiet.TuTuc = new byte?(0);
												kcbChidinhclsChitiet.IdDoituongKcb = _item.IdDoituongKcb;
												kcbChidinhclsChitiet.PtramBhyt = _item.PtramBhyt;
											}
											else
											{
												qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS("DV", kcbChidinhclsChitiet.IdChitietdichvu, text, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
												if (qheDoituongDichvucl != null)
												{
													kcbChidinhclsChitiet.MadoituongGia = "DV";
													kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
													kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(_item.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
													kcbChidinhclsChitiet.TuTuc = new byte?(1);
													kcbChidinhclsChitiet.IdDoituongKcb = _item.IdDoituongKcb;
													kcbChidinhclsChitiet.PtramBhyt = new decimal?(0m);
												}
											}
											DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(kcbChidinhclsChitiet.IdChitietdichvu);
											if (dmucDichvuclsChitiet != null && Utility.Int32Dbnull(dmucDichvuclsChitiet.TuTuc, 0) == 1)
											{
												kcbChidinhclsChitiet.TuTuc = new byte?(1);
											}
											if (_item.IdLoaidoituongKcb == 1)
											{
												kcbChidinhclsChitiet.TuTuc = new byte?(0);
												kcbChidinhclsChitiet.PhuThu = new decimal?(0m);
											}
											kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
											kcbChidinhclsChitiet.NgaySua = new DateTime?(DateTime.Now);
											decimal ptramBHYT = Utility.DecimaltoDbnull(_item.PtramBhyt);
											TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, _item, Utility.Byte2Bool(objChidinh.Noitru), ptramBHYT);
										}
									}
									else
									{
										if (Utility.ByteDbnull(_item.TrangthaiNoitru, 0) <= 0)
										{
											continue;
										}
										flag2 = true;
										if (THU_VIEN_CHUNG.IsBaoHiem(_item.IdLoaidoituongKcb))
										{
											if (kcbChidinhclsChitiet.MadoituongGia == "DV")
											{
												kcbChidinhclsChitiet.TuTuc = new byte?(1);
											}
										}
										else if (_item.MaDoituongKcb != _item.MaDoituongKcb)
										{
											kcbChidinhclsChitiet.TuTuc = new byte?(0);
										}
									}
									if (_item.IdLoaidoituongKcb == 1)
									{
										kcbChidinhclsChitiet.TuTuc = new byte?(0);
										kcbChidinhclsChitiet.PhuThu = new decimal?(0m);
									}
									kcbChidinhclsChitiet.Save();
									flag2 = true;
								}
							}
							if (flag2)
							{
								objChidinh.Save();
								flag2 = false;
							}
						}
					}
				}
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A43C File Offset: 0x0000863C
		private static ActionResult CapnhatChiphiCLS(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				DataTable dataTable = new KCB_CHIDINH_CANLAMSANG().LaydanhsachCLS_chidinh(objLuotkham.MaDoituongKcb, objLuotkham.TrangthaiNoitru, Utility.ByteDbnull(objLuotkham.GiayBhyt, 0), -1, Utility.Int32Dbnull(objLuotkham.DungTuyen.Value, 0), objLuotkham.MaKhoaThuchien, "-GOI,-TIEN");
				KcbChidinhclCollection kcbChidinhclCollection = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteAsCollection<KcbChidinhclCollection>();
				List<long> list = (from c in kcbChidinhclCollection
				select c.IdChidinh).Distinct<long>().ToList<long>();
				if (list.Count <= 0)
				{
					transactionScope.Complete();
					result = ActionResult.Success;
				}
				else
				{
					KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(list).ExecuteAsCollection<KcbChidinhclsChitietCollection>();
					if (kcbChidinhclsChitietCollection.Count > 0)
					{
						bool flag;
						if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
						{
							flag = !(from c in kcbChidinhclsChitietCollection
							where c.TrangthaiThanhtoan > 0
							select c).Any<KcbChidinhclsChitiet>();
						}
						else
						{
							flag = true;
						}
						if (!flag)
						{
							transactionScope.Complete();
							return ActionResult.Cancel;
						}
						bool flag2 = false;
						using (IEnumerator<KcbChidinhcl> enumerator = kcbChidinhclCollection.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KcbChidinhcl objChidinh = enumerator.Current;
								objChidinh.IdLichsuDoituongKcb = objLuotkham.IdLichsuDoituongKcb;
								objChidinh.MatheBhyt = objLuotkham.MatheBhyt;
								objChidinh.MaDoituongKcb = objLuotkham.MaDoituongKcb;
								objChidinh.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
								objChidinh.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
								foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in from c in kcbChidinhclsChitietCollection
								where c.IdChidinh.Equals(objChidinh.IdChidinh)
								select c)
								{
									if (Utility.Int32Dbnull(kcbChidinhclsChitiet.IdGoi, -1) <= 0)
									{
										kcbChidinhclsChitiet.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
										if (kcbChidinhclsChitiet.TrangthaiThanhtoan == 0)
										{
											flag2 = true;
											kcbChidinhclsChitiet.MadoituongGia = objLuotkham.MaDoituongKcb;
											kcbChidinhclsChitiet.PtramBhyt = objLuotkham.PtramBhyt;
											kcbChidinhclsChitiet.PtramBhytGoc = objLuotkham.PtramBhytGoc;
											DataRow[] array = dataTable.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.Int32Dbnull(kcbChidinhclsChitiet.IdChitietdichvu, -1));
											if (array.Length > 0)
											{
												kcbChidinhclsChitiet.PtramBhyt = objLuotkham.PtramBhyt;
												kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.DonGia], 0));
												kcbChidinhclsChitiet.GiaDanhmuc = Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.DonGia], 0);
												kcbChidinhclsChitiet.TuTuc = new byte?(Utility.ByteDbnull(array[0][KcbChidinhclsChitiet.Columns.TuTuc], 0));
												kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.DecimaltoDbnull(array[0][KcbChidinhclsChitiet.Columns.PhuThu], 0));
												kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
												kcbChidinhclsChitiet.NgaySua = new DateTime?(DateTime.Now);
												TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, objLuotkham, Utility.Byte2Bool(objChidinh.Noitru), Utility.DecimaltoDbnull(objLuotkham.PtramBhyt));
											}
											else
											{
												ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_GIATHEO_KHOAKCB", "0", true) == "1");
												QheDoituongDichvucl qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS(objLuotkham.MaDoituongKcb, kcbChidinhclsChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
												if (qheDoituongDichvucl != null)
												{
													kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
													kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
													kcbChidinhclsChitiet.TuTuc = new byte?(0);
													kcbChidinhclsChitiet.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
													kcbChidinhclsChitiet.PtramBhyt = objLuotkham.PtramBhyt;
												}
												else
												{
													qheDoituongDichvucl = THU_VIEN_CHUNG.LayQheDoituongCLS("DV", kcbChidinhclsChitiet.IdChitietdichvu, objLuotkham.MaKhoaThuchien, ChuyenDoituongKCB.CLS_GIATHEO_KHOAKCB);
													if (qheDoituongDichvucl != null)
													{
														kcbChidinhclsChitiet.MadoituongGia = "DV";
														kcbChidinhclsChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia));
														kcbChidinhclsChitiet.PhuThu = new decimal?(Utility.isTrue(objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuDungtuyen) : Utility.DecimaltoDbnull(qheDoituongDichvucl.PhuthuTraituyen));
														kcbChidinhclsChitiet.TuTuc = new byte?(1);
														kcbChidinhclsChitiet.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
														kcbChidinhclsChitiet.PtramBhyt = new decimal?(0m);
													}
												}
												DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(kcbChidinhclsChitiet.IdChitietdichvu);
												if (dmucDichvuclsChitiet != null && Utility.Int32Dbnull(dmucDichvuclsChitiet.TuTuc, 0) == 1)
												{
													kcbChidinhclsChitiet.TuTuc = new byte?(1);
												}
												if (objLuotkham.IdLoaidoituongKcb == 1)
												{
													kcbChidinhclsChitiet.TuTuc = new byte?(0);
													kcbChidinhclsChitiet.PhuThu = new decimal?(0m);
												}
												kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
												kcbChidinhclsChitiet.NgaySua = new DateTime?(DateTime.Now);
												decimal ptramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt);
												TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, objLuotkham, Utility.Byte2Bool(objChidinh.Noitru), ptramBHYT);
											}
										}
										else
										{
											if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
											{
												continue;
											}
											flag2 = true;
											if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
											{
												if (kcbChidinhclsChitiet.MadoituongGia == "DV")
												{
													kcbChidinhclsChitiet.TuTuc = new byte?(1);
												}
											}
											else if (objLuotkham.MaDoituongKcb != objLuotkhamCu.MaDoituongKcb)
											{
												kcbChidinhclsChitiet.TuTuc = new byte?(0);
											}
										}
										kcbChidinhclsChitiet.Save();
										flag2 = true;
									}
								}
								if (flag2)
								{
									objChidinh.Save();
									flag2 = false;
								}
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000ACA4 File Offset: 0x00008EA4
		private static ActionResult CapnhatBuonggiuong(KcbLichsuDoituongKcb objLichsu, List<NoitruPhanbuonggiuong> lstBuonggiuong)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				if (lstBuonggiuong.Count > 0)
				{
					bool flag;
					if (Utility.ByteDbnull(objLichsu.TrangthaiNoitru, 0) <= 0)
					{
						flag = !(from c in lstBuonggiuong
						where c.TrangthaiThanhtoan > 0
						select c).Any<NoitruPhanbuonggiuong>();
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						transactionScope.Complete();
						return ActionResult.Cancel;
					}
					foreach (NoitruPhanbuonggiuong noitruPhanbuonggiuong in lstBuonggiuong)
					{
						if (Utility.Int32Dbnull(noitruPhanbuonggiuong.IdGoi, -1) <= 0)
						{
							noitruPhanbuonggiuong.IdLichsuDoituongKcb = new long?(objLichsu.IdLichsuDoituongKcb);
							noitru_nhapvien.LayThongTinGia(noitruPhanbuonggiuong, objLichsu);
							noitruPhanbuonggiuong.Save();
						}
					}
				}
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000AE08 File Offset: 0x00009008
		private static ActionResult CapnhatBuonggiuong(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
				if (noitruPhanbuonggiuongCollection.Count > 0)
				{
					bool flag;
					if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
					{
						flag = !(from c in noitruPhanbuonggiuongCollection
						where c.TrangthaiThanhtoan > 0
						select c).Any<NoitruPhanbuonggiuong>();
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						transactionScope.Complete();
						return ActionResult.Cancel;
					}
					foreach (NoitruPhanbuonggiuong noitruPhanbuonggiuong in noitruPhanbuonggiuongCollection)
					{
						if (Utility.Int32Dbnull(noitruPhanbuonggiuong.IdGoi, -1) <= 0)
						{
							noitruPhanbuonggiuong.IdLichsuDoituongKcb = objLuotkham.IdLichsuDoituongKcb;
							noitru_nhapvien.LayThongTinGia(noitruPhanbuonggiuong, objLuotkham);
							noitruPhanbuonggiuong.Save();
						}
					}
				}
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000AFC0 File Offset: 0x000091C0
		private static ActionResult CapnhatChiphiKCB(KcbLichsuDoituongKcb objLichsu, List<KcbDangkyKcb> lstChiphiKCB)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				if (lstChiphiKCB.Count > 0)
				{
					bool flag;
					if (Utility.ByteDbnull(objLichsu.TrangthaiNoitru, 0) <= 0)
					{
						flag = !(from c in lstChiphiKCB
						where c.TrangthaiThanhtoan > 0
						select c).Any<KcbDangkyKcb>();
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						transactionScope.Complete();
						return ActionResult.Cancel;
					}
					foreach (KcbDangkyKcb kcbDangkyKcb in lstChiphiKCB)
					{
						if (Utility.Int32Dbnull(kcbDangkyKcb.IdGoi, -1) <= 0)
						{
							kcbDangkyKcb.MaDoituongkcb = objLichsu.MaDoituongKcb;
							kcbDangkyKcb.IdDoituongkcb = objLichsu.IdDoituongKcb;
							kcbDangkyKcb.IdLoaidoituongkcb = objLichsu.IdLoaidoituongKcb;
							kcbDangkyKcb.IdLichsuDoituongKcb = new long?(objLichsu.IdLichsuDoituongKcb);
							kcbDangkyKcb.MatheBhyt = objLichsu.MatheBhyt;
							if (kcbDangkyKcb.TrangthaiThanhtoan == 0)
							{
								short? idDichvuKcb = kcbDangkyKcb.IdDichvuKcb;
								DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID((idDichvuKcb != null) ? new int?((int)idDichvuKcb.GetValueOrDefault()) : null);
								DmucDichvukcb dmucDichvukcb2 = new Select().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.IdKhoaphong).IsEqualTo(dmucDichvukcb.IdKhoaphong).And(DmucDichvukcb.Columns.IdPhongkham).IsEqualTo(dmucDichvukcb.IdPhongkham).And(DmucDichvukcb.Columns.IdKieukham).IsEqualTo(dmucDichvukcb.IdKieukham).AndExpression(DmucDichvukcb.Columns.MaDoituongKcb).IsEqualTo(objLichsu.MaDoituongKcb).Or(DmucDichvukcb.Columns.MaDoituongKcb).IsEqualTo("ALL").CloseExpression().ExecuteSingle<DmucDichvukcb>();
								if (dmucDichvukcb2 != null)
								{
									kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb2.IdDichvukcb, -1));
									if (Utility.Int32Dbnull(dmucDichvukcb2.TuTuc, 0) == 1)
									{
										kcbDangkyKcb.TuTuc = new byte?(1);
									}
									if (objLichsu.IdLoaidoituongKcb == 1)
									{
										kcbDangkyKcb.TuTuc = new byte?(0);
									}
									kcbDangkyKcb.TenDichvuKcb = dmucDichvukcb2.TenDichvukcb;
									kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb2.DonGia);
									kcbDangkyKcb.PhuThu = new decimal?((!Utility.Byte2Bool(objLichsu.DungTuyen)) ? Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuTraituyen));
									if (!THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
									{
										kcbDangkyKcb.PhuThu = new decimal?(0m);
									}
									kcbDangkyKcb.PtramBhyt = objLichsu.PtramBhyt;
									kcbDangkyKcb.PtramBhytGoc = objLichsu.PtramBhytGoc;
									if (Utility.Byte2Bool(kcbDangkyKcb.KhamNgoaigio))
									{
										kcbDangkyKcb.KhamNgoaigio = new byte?(1);
										kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb2.DongiaNgoaigio, 0);
										kcbDangkyKcb.PhuThu = new decimal?((!Utility.Byte2Bool(objLichsu.DungTuyen)) ? Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuDungtuyen));
									}
									if (Utility.Int32Dbnull(kcbDangkyKcb.TuTuc, 0) == 0)
									{
										kcbDangkyKcb.BhytChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia) * Utility.DecimaltoDbnull(objLichsu.PtramBhyt) / 100m);
										kcbDangkyKcb.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia, 0) - Utility.DecimaltoDbnull(kcbDangkyKcb.BhytChitra, 0));
									}
									else
									{
										kcbDangkyKcb.BhytChitra = new decimal?(0m);
										kcbDangkyKcb.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia, 0));
									}
								}
							}
							else
							{
								if (Utility.ByteDbnull(objLichsu.TrangthaiNoitru, 0) <= 0)
								{
									continue;
								}
								if (THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
								{
									if (kcbDangkyKcb.MadoituongGia == "DV")
									{
										kcbDangkyKcb.TuTuc = new byte?(1);
									}
								}
								else if (objLichsu.MaDoituongKcb != objLichsu.MaDoituongKcb)
								{
									kcbDangkyKcb.TuTuc = new byte?(0);
								}
							}
							if (objLichsu.IdLoaidoituongKcb == 1)
							{
								kcbDangkyKcb.TuTuc = new byte?(0);
								kcbDangkyKcb.PhuThu = new decimal?(0m);
							}
							kcbDangkyKcb.Save();
						}
					}
				}
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000B5A8 File Offset: 0x000097A8
		private static ActionResult CapnhatChiphiKCB(KcbLuotkham objLuotkham, KcbLuotkham objLuotkhamCu)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				KcbDangkyKcbCollection kcbDangkyKcbCollection = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsEqualTo(0).ExecuteAsCollection<KcbDangkyKcbCollection>();
				if (kcbDangkyKcbCollection.Count > 0)
				{
					bool flag;
					if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, -1) <= 0)
					{
						flag = !(from c in kcbDangkyKcbCollection
						where c.TrangthaiThanhtoan > 0
						select c).Any<KcbDangkyKcb>();
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						transactionScope.Complete();
						return ActionResult.Cancel;
					}
					foreach (KcbDangkyKcb kcbDangkyKcb in kcbDangkyKcbCollection)
					{
						if (Utility.Int32Dbnull(kcbDangkyKcb.IdGoi, -1) <= 0)
						{
							kcbDangkyKcb.MaDoituongkcb = objLuotkham.MaDoituongKcb;
							kcbDangkyKcb.IdDoituongkcb = new short?(objLuotkham.IdDoituongKcb);
							kcbDangkyKcb.IdLoaidoituongkcb = objLuotkham.IdLoaidoituongKcb;
							kcbDangkyKcb.IdLichsuDoituongKcb = objLuotkham.IdLichsuDoituongKcb;
							kcbDangkyKcb.MatheBhyt = objLuotkham.MatheBhyt;
							if (kcbDangkyKcb.TrangthaiThanhtoan == 0)
							{
								short? idDichvuKcb = kcbDangkyKcb.IdDichvuKcb;
								DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID((idDichvuKcb != null) ? new int?((int)idDichvuKcb.GetValueOrDefault()) : null);
								DmucDichvukcb dmucDichvukcb2 = new Select().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.IdKhoaphong).IsEqualTo(dmucDichvukcb.IdKhoaphong).And(DmucDichvukcb.Columns.IdPhongkham).IsEqualTo(dmucDichvukcb.IdPhongkham).And(DmucDichvukcb.Columns.IdKieukham).IsEqualTo(dmucDichvukcb.IdKieukham).AndExpression(DmucDichvukcb.Columns.MaDoituongKcb).IsEqualTo(objLuotkham.MaDoituongKcb).Or(DmucDichvukcb.Columns.MaDoituongKcb).IsEqualTo("ALL").CloseExpression().ExecuteSingle<DmucDichvukcb>();
								if (dmucDichvukcb2 != null)
								{
									kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb2.IdDichvukcb, -1));
									if (Utility.Int32Dbnull(dmucDichvukcb2.TuTuc, 0) == 1)
									{
										kcbDangkyKcb.TuTuc = new byte?(1);
									}
									if (objLuotkham.IdLoaidoituongKcb == 1)
									{
										kcbDangkyKcb.TuTuc = new byte?(0);
										kcbDangkyKcb.PhuThu = new decimal?(0m);
									}
									kcbDangkyKcb.TenDichvuKcb = dmucDichvukcb2.TenDichvukcb;
									kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb2.DonGia);
									kcbDangkyKcb.PhuThu = new decimal?((!Utility.Byte2Bool(objLuotkham.DungTuyen)) ? Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuTraituyen));
									if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
									{
										kcbDangkyKcb.PhuThu = new decimal?(0m);
									}
									kcbDangkyKcb.PtramBhyt = objLuotkham.PtramBhyt;
									kcbDangkyKcb.PtramBhytGoc = objLuotkham.PtramBhytGoc;
									if (Utility.Byte2Bool(kcbDangkyKcb.KhamNgoaigio))
									{
										kcbDangkyKcb.KhamNgoaigio = new byte?(1);
										kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb2.DongiaNgoaigio, 0);
										kcbDangkyKcb.PhuThu = new decimal?((!Utility.Byte2Bool(objLuotkham.DungTuyen)) ? Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb2.PhuthuDungtuyen));
									}
									if (Utility.Int32Dbnull(kcbDangkyKcb.TuTuc, 0) == 0)
									{
										kcbDangkyKcb.BhytChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia) * Utility.DecimaltoDbnull(objLuotkham.PtramBhyt) / 100m);
										kcbDangkyKcb.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia, 0) - Utility.DecimaltoDbnull(kcbDangkyKcb.BhytChitra, 0));
									}
									else
									{
										kcbDangkyKcb.BhytChitra = new decimal?(0m);
										kcbDangkyKcb.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDangkyKcb.DonGia, 0));
									}
								}
							}
							else
							{
								if (Utility.ByteDbnull(objLuotkham.TrangthaiNoitru, 0) <= 0)
								{
									continue;
								}
								if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
								{
									if (kcbDangkyKcb.MadoituongGia == "DV")
									{
										kcbDangkyKcb.TuTuc = new byte?(1);
									}
								}
								else if (objLuotkham.MaDoituongKcb != objLuotkhamCu.MaDoituongKcb)
								{
									kcbDangkyKcb.TuTuc = new byte?(0);
								}
							}
							kcbDangkyKcb.Save();
						}
					}
				}
				transactionScope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x04000016 RID: 22
		private static bool CLS_GIATHEO_KHOAKCB = false;

		// Token: 0x04000017 RID: 23
		private static bool THUOC_GIATHEO_KHOAKCB = false;
	}
}
