using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000023 RID: 35
	public class noitru_phieudieutri
	{
		// Token: 0x06000286 RID: 646 RVA: 0x0002F754 File Offset: 0x0002D954
		public noitru_phieudieutri()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0002F76C File Offset: 0x0002D96C
		public ActionResult SaoChepDonThuocTheoPhieuDieuTriFullTransaction(KcbDonthuoc objDonthuoc, NoitruPhieudieutri objTreatment, KcbDonthuocChitiet[] arrChitietdonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objDonthuoc.IdPhieudieutri = new long?(objTreatment.IdPhieudieutri);
						objDonthuoc.IdDonthuocthaythe = new long?(-1L);
						objDonthuoc.IdKham = new long?(objTreatment.IdPhieudieutri);
						objDonthuoc.IdBacsiChidinh = objTreatment.IdBacsi;
						objDonthuoc.NgaySua = null;
						objDonthuoc.NguoiSua = null;
						objDonthuoc.NgayKedon = Convert.ToDateTime(objTreatment.NgayDieutri);
						objDonthuoc.Noitru = new byte?(1);
						NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(objTreatment.IdBuongGiuong);
						if (noitruPhanbuonggiuong != null)
						{
							objDonthuoc.IdKhoadieutri = new int?((int)Utility.Int16Dbnull(noitruPhanbuonggiuong.IdKhoanoitru));
							objDonthuoc.IdBuongNoitru = new short?(Utility.Int16Dbnull(noitruPhanbuonggiuong.IdBuong));
							objDonthuoc.IdGiuongNoitru = new short?(Utility.Int16Dbnull(noitruPhanbuonggiuong.IdGiuong));
						}
						objDonthuoc.NgayXacnhan = null;
						objDonthuoc.NgayCapphat = null;
						objDonthuoc.TrangThai = 0;
						objDonthuoc.TrangthaiThanhtoan = 0;
						objDonthuoc.KieuDonthuoc = new byte?(0);
						objDonthuoc.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
						objDonthuoc.MotaThem = "Sao chép";
						objDonthuoc.NguoiTao = globalVariables.UserName;
						objDonthuoc.NgayTao = globalVariables.SysDate;
						objDonthuoc.IpMaytao = globalVariables.gv_strIPAddress;
						objDonthuoc.TenMaytao = globalVariables.gv_strComputerName;
						objDonthuoc.IsNew = true;
						objDonthuoc.Save();
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrChitietdonthuoc)
						{
							KcbDonthuocChitiet kcbDonthuocChitiet2 = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbDonthuocChitiet.IdChitietdonthuoc);
							kcbDonthuocChitiet2.IdKham = new long?(objTreatment.IdPhieudieutri);
							kcbDonthuocChitiet2.SoluongHuy = new int?(0);
							kcbDonthuocChitiet2.NgayHuy = null;
							kcbDonthuocChitiet2.TrangthaiHuy = new byte?(0);
							kcbDonthuocChitiet2.NguoiHuy = null;
							kcbDonthuocChitiet2.TrangThai = new byte?(0);
							kcbDonthuocChitiet2.SluongLinh = new decimal?(0m);
							kcbDonthuocChitiet2.NgayXacnhan = null;
							kcbDonthuocChitiet2.IdThanhtoan = new int?(-1);
							kcbDonthuocChitiet2.TrangthaiThanhtoan = new byte?(0);
							kcbDonthuocChitiet2.TrangthaiTonghop = new byte?(0);
							kcbDonthuocChitiet2.NgayThanhtoan = null;
							kcbDonthuocChitiet2.TrangthaiChuyen = new byte?(0);
							kcbDonthuocChitiet2.NgaySua = null;
							kcbDonthuocChitiet2.NguoiSua = null;
							kcbDonthuocChitiet2.TileChietkhau = new decimal?(0m);
							kcbDonthuocChitiet2.TienChietkhau = new decimal?(0m);
							kcbDonthuocChitiet2.IdGoi = new int?(-1);
							kcbDonthuocChitiet2.TrongGoi = new byte?(0);
							kcbDonthuocChitiet2.IdDonthuoc = (long)Utility.Int32Dbnull(objDonthuoc.IdDonthuoc);
							kcbDonthuocChitiet2.NguoiTao = globalVariables.UserName;
							kcbDonthuocChitiet2.NgayTao = new DateTime?(globalVariables.SysDate);
							kcbDonthuocChitiet2.IpMaytao = globalVariables.gv_strIPAddress;
							kcbDonthuocChitiet2.TenMaytao = globalVariables.gv_strComputerName;
							kcbDonthuocChitiet2.IsNew = true;
							kcbDonthuocChitiet2.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0002FB54 File Offset: 0x0002DD54
		public ActionResult SaoChepDonThuocTheoPhieuDieuTri(KcbDonthuoc objDonthuoc, NoitruPhieudieutri objTreatment, KcbDonthuocChitiet[] arrChitietdonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					objDonthuoc.IdPhieudieutri = new long?(objTreatment.IdPhieudieutri);
					objDonthuoc.IdDonthuocthaythe = new long?(-1L);
					objDonthuoc.IdKham = new long?(-1L);
					objDonthuoc.IdBacsiChidinh = objTreatment.IdBacsi;
					objDonthuoc.NgaySua = null;
					objDonthuoc.NguoiSua = null;
					objDonthuoc.NgayKedon = Convert.ToDateTime(objTreatment.NgayDieutri);
					objDonthuoc.Noitru = new byte?(1);
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(objTreatment.IdBuongGiuong);
					if (noitruPhanbuonggiuong != null)
					{
						objDonthuoc.IdKhoadieutri = new int?((int)Utility.Int16Dbnull(noitruPhanbuonggiuong.IdKhoanoitru));
						objDonthuoc.IdBuongNoitru = new short?(Utility.Int16Dbnull(noitruPhanbuonggiuong.IdBuong));
						objDonthuoc.IdGiuongNoitru = new short?(Utility.Int16Dbnull(noitruPhanbuonggiuong.IdGiuong));
					}
					objDonthuoc.TenDonthuoc = THU_VIEN_CHUNG.TaoTenDonthuoc(objTreatment.MaLuotkham, Utility.Int32Dbnull(objTreatment.IdBenhnhan, -1));
					objDonthuoc.NgayXacnhan = null;
					objDonthuoc.NgayCapphat = null;
					objDonthuoc.TrangThai = 0;
					objDonthuoc.TrangthaiThanhtoan = 0;
					objDonthuoc.KieuDonthuoc = new byte?(0);
					objDonthuoc.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
					objDonthuoc.MotaThem = "Sao chép";
					objDonthuoc.NguoiTao = globalVariables.UserName;
					objDonthuoc.NgayTao = globalVariables.SysDate;
					objDonthuoc.IpMaytao = globalVariables.gv_strIPAddress;
					objDonthuoc.TenMaytao = globalVariables.gv_strComputerName;
					objDonthuoc.IsNew = true;
					objDonthuoc.Save();
					foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrChitietdonthuoc)
					{
						KcbDonthuocChitiet kcbDonthuocChitiet2 = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbDonthuocChitiet.IdChitietdonthuoc);
						kcbDonthuocChitiet2.IdKham = new long?(objTreatment.IdPhieudieutri);
						kcbDonthuocChitiet2.IdDonthuoc = (long)Utility.Int32Dbnull(objDonthuoc.IdDonthuoc);
						kcbDonthuocChitiet2.IdKham = new long?(-1L);
						kcbDonthuocChitiet2.TrangThai = new byte?(0);
						kcbDonthuocChitiet2.TrangthaiTonghop = new byte?(0);
						kcbDonthuocChitiet2.TrangthaiThanhtoan = new byte?(0);
						kcbDonthuocChitiet2.TrangthaiChuyen = new byte?(0);
						kcbDonthuocChitiet2.IdGoi = new int?(0);
						kcbDonthuocChitiet2.TrongGoi = new byte?(0);
						kcbDonthuocChitiet2.SoluongHuy = new int?(0);
						kcbDonthuocChitiet2.TrangthaiHuy = new byte?(0);
						kcbDonthuocChitiet2.NgayThanhtoan = null;
						kcbDonthuocChitiet2.NguonThanhtoan = new byte?(1);
						kcbDonthuocChitiet2.IdThanhtoan = new int?(-1);
						kcbDonthuocChitiet2.SoluongHuy = new int?(0);
						kcbDonthuocChitiet2.NgayHuy = null;
						kcbDonthuocChitiet2.TrangthaiHuy = new byte?(0);
						kcbDonthuocChitiet2.NguoiHuy = null;
						kcbDonthuocChitiet2.NgayXacnhan = null;
						kcbDonthuocChitiet2.SoLuong = ((Utility.Int32Dbnull(kcbDonthuocChitiet2.SluongMua, -1) <= 0) ? kcbDonthuocChitiet2.SoLuong : kcbDonthuocChitiet2.SluongMua.Value);
						kcbDonthuocChitiet2.SluongMua = new decimal?(0m);
						kcbDonthuocChitiet2.SluongLinh = new decimal?(0m);
						kcbDonthuocChitiet2.NgaySua = null;
						kcbDonthuocChitiet2.NguoiSua = null;
						kcbDonthuocChitiet2.NguoiTao = globalVariables.UserName;
						kcbDonthuocChitiet2.NgayTao = new DateTime?(globalVariables.SysDate);
						kcbDonthuocChitiet2.IpMaytao = globalVariables.gv_strIPAddress;
						kcbDonthuocChitiet2.TenMaytao = globalVariables.gv_strComputerName;
						kcbDonthuocChitiet2.IsNew = true;
						kcbDonthuocChitiet2.Save();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0002FF68 File Offset: 0x0002E168
		public ActionResult ThemPhieudieutri(NoitruPhieudieutri objTreatment)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objTreatment.IdPhieudieutri <= 0L)
						{
							objTreatment.NgaySua = null;
							objTreatment.NguoiSua = string.Empty;
							objTreatment.IsNew = true;
							objTreatment.Save();
						}
						else
						{
							objTreatment.MarkOld();
							objTreatment.IsNew = false;
							objTreatment.IsLoaded = true;
							objTreatment.Save();
							new Update(KcbChidinhcl.Schema).Set(KcbChidinhcl.Columns.NgayChidinh).EqualTo(objTreatment.NgayDieutri).Where(KcbChidinhcl.Columns.IdDieutri).IsEqualTo(objTreatment.IdPhieudieutri).Execute();
							new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayKedon).EqualTo(objTreatment.NgayDieutri).Where(KcbDonthuoc.Columns.IdPhieudieutri).IsEqualTo(objTreatment.IdPhieudieutri).Execute();
						}
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.TrangthaiNoitru).EqualTo(2).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objTreatment.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objTreatment.MaLuotkham).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh tao phieu dieu tri: {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00030164 File Offset: 0x0002E364
		public DataSet NoitruLaythongtinphieudieutriIn(string lstIdPhieudieutri)
		{
			return SPs.NoitruLaythongtinphieudieutriIn(lstIdPhieudieutri).GetDataSet();
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00030184 File Offset: 0x0002E384
		public DataTable NoitruLaydulieuClsThuocVtthSaochep(int IdPhieudieutri, int idbenhnhan, string maluotkham)
		{
			return SPs.NoitruLaydulieuclsThuocVtthSaochep(new int?(IdPhieudieutri), maluotkham, new int?(idbenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000301B8 File Offset: 0x0002E3B8
		public ActionResult ChuyentoanboVTTHvaogoi(long IdDonthuoc, int id_goi)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.IdGoi).EqualTo(id_goi).Set(KcbDonthuoc.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(IdDonthuoc).Execute();
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(id_goi).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(IdDonthuoc).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000302F0 File Offset: 0x0002E4F0
		public ActionResult ChuyenVTTHvaogoi(long IdDonthuoc, List<long> lstchitiet, int id_goi)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(IdDonthuoc);
						kcbDonthuoc.IsNew = true;
						kcbDonthuoc.IdGoi = new int?(id_goi);
						kcbDonthuoc.Noitru = new byte?(1);
						kcbDonthuoc.TrongGoi = new byte?(1);
						kcbDonthuoc.Save();
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(id_goi).Set(KcbDonthuocChitiet.Columns.IdDonthuoc).EqualTo(kcbDonthuoc.IdDonthuoc).Set(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).EqualTo(IdDonthuoc).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(lstchitiet).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00030440 File Offset: 0x0002E640
		public ActionResult ChuyenVTTHvaogoi(long IdDonthuoc_source, long IdDonthuoc_des, List<long> lstchitiet, int id_goi)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(id_goi).Set(KcbDonthuocChitiet.Columns.IdDonthuoc).EqualTo(IdDonthuoc_des).Set(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).EqualTo(IdDonthuoc_source).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(lstchitiet).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0003054C File Offset: 0x0002E74C
		public ActionResult ChuyenVTTH(List<long> lstchitiet, byte tronggoi)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(tronggoi).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(lstchitiet).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00030618 File Offset: 0x0002E818
		public ActionResult ChuyentoanboVTTHrakhoigoi(long IdDonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.IdGoi).EqualTo(-1).Set(KcbDonthuoc.Columns.TrongGoi).EqualTo(0).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(IdDonthuoc).Execute();
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(IdDonthuoc).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00030764 File Offset: 0x0002E964
		public ActionResult ChuyenVTTHrakhoigoi(long IdDonthuoc_source, List<long> lstId)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (long num in lstId)
						{
							KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
							if (kcbDonthuoc == null)
							{
								kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(IdDonthuoc_source);
								kcbDonthuoc.IdGoi = new int?(-1);
								kcbDonthuoc.TrongGoi = new byte?(0);
								kcbDonthuoc.IsNew = true;
								kcbDonthuoc.Save();
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.IdDonthuoc).EqualTo(kcbDonthuoc.IdDonthuoc).Set(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).IsEqualTo(num).Execute();
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.IdDonthuoc).EqualTo(kcbDonthuoc.IdDonthuoc).Set(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).EqualTo(-1).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdDonthuocChuyengoi).IsEqualTo(num).Execute();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000309C4 File Offset: 0x0002EBC4
		public ActionResult Xoaphieudieutri(List<int> lstIdPhieudieutri)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (int value in lstIdPhieudieutri)
						{
							SPs.NoitruXoaphieudieutri(new int?(value)).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("loi trong qua trinh xoa phieu dieu tri {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00030AB0 File Offset: 0x0002ECB0
		public ActionResult SaochepDonthuoc(int CurrentTreatID, KcbLuotkham objLuotkham, KcbDonthuocCollection lstPres, DateTime pres_date)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (KcbDonthuoc kcbDonthuoc in lstPres)
						{
							long idDonthuoc = kcbDonthuoc.IdDonthuoc;
							kcbDonthuoc.IdPhieudieutri = new long?((long)CurrentTreatID);
							kcbDonthuoc.NgayKedon = pres_date;
							kcbDonthuoc.NguoiTao = globalVariables.UserName;
							kcbDonthuoc.KieuDonthuoc = new byte?(0);
							kcbDonthuoc.Noitru = new byte?(1);
							kcbDonthuoc.IdKham = new long?(-1L);
							kcbDonthuoc.IdGoi = new int?(-1);
							kcbDonthuoc.TrongGoi = new byte?(0);
							kcbDonthuoc.TenDonthuoc = THU_VIEN_CHUNG.TaoTenDonthuoc(objLuotkham.MaLuotkham, Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1));
							kcbDonthuoc.TrangThai = 0;
							kcbDonthuoc.IdDonthuocthaythe = new long?(-1L);
							kcbDonthuoc.TrangthaiThanhtoan = 0;
							kcbDonthuoc.NgayThanhtoan = null;
							kcbDonthuoc.NgayCapphat = null;
							kcbDonthuoc.NgayXacnhan = null;
							kcbDonthuoc.NguoiSua = null;
							kcbDonthuoc.NgaySua = null;
							kcbDonthuoc.IsNew = true;
							kcbDonthuoc.Save();
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(idDonthuoc).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
							{
								kcbDonthuocChitiet.IdDonthuoc = kcbDonthuoc.IdDonthuoc;
								kcbDonthuocChitiet.IdKham = new long?(-1L);
								kcbDonthuocChitiet.TrangThai = new byte?(0);
								kcbDonthuocChitiet.TrangthaiTonghop = new byte?(0);
								kcbDonthuocChitiet.TrangthaiThanhtoan = new byte?(0);
								kcbDonthuocChitiet.IdGoi = new int?(0);
								kcbDonthuocChitiet.TrongGoi = new byte?(0);
								kcbDonthuocChitiet.SoluongHuy = new int?(0);
								kcbDonthuocChitiet.TrangthaiHuy = new byte?(0);
								kcbDonthuocChitiet.NgayThanhtoan = null;
								kcbDonthuocChitiet.NguonThanhtoan = new byte?(1);
								kcbDonthuocChitiet.IdThanhtoan = new int?(-1);
								kcbDonthuocChitiet.NguoiHuy = null;
								kcbDonthuocChitiet.NgayHuy = null;
								kcbDonthuocChitiet.SoluongHuy = new int?(0);
								kcbDonthuocChitiet.NgayXacnhan = null;
								kcbDonthuocChitiet.SoLuong = ((Utility.Int32Dbnull(kcbDonthuocChitiet.SluongMua, -1) <= 0) ? kcbDonthuocChitiet.SoLuong : kcbDonthuocChitiet.SluongMua.Value);
								kcbDonthuocChitiet.SluongMua = null;
								kcbDonthuocChitiet.SluongLinh = null;
								kcbDonthuocChitiet.IsNew = true;
								kcbDonthuocChitiet.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00031048 File Offset: 0x0002F248
		public ActionResult SaoChepPhieuDieuTri(NoitruPhieudieutri[] lstPhieudieutri, KcbLuotkham objLuotkham, KcbChidinhclsChitiet[] arrChidinhCLSChitiet, KcbDonthuocChitiet[] arrDonthuocChitiet)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (NoitruPhieudieutri noitruPhieudieutri in lstPhieudieutri)
						{
							noitruPhieudieutri.NguoiTao = globalVariables.UserName;
							noitruPhieudieutri.NgayTao = new DateTime?(DateTime.Now);
							noitruPhieudieutri.TthaiBosung = new byte?(0);
							noitruPhieudieutri.IdBacsi = new short?(globalVariables.gv_intIDNhanvien);
							noitruPhieudieutri.IdKhoanoitru = objLuotkham.IdKhoanoitru;
							noitruPhieudieutri.MaLuotkham = objLuotkham.MaLuotkham;
							noitruPhieudieutri.IdBenhnhan = noitruPhieudieutri.IdBenhnhan;
							noitruPhieudieutri.IdBuongGiuong = objLuotkham.IdRavien;
							noitruPhieudieutri.TrangThai = new byte?(0);
							noitruPhieudieutri.TthaiIn = new byte?(0);
							noitruPhieudieutri.IpMaytao = globalVariables.gv_strIPAddress;
							noitruPhieudieutri.TenMaytao = globalVariables.gv_strComputerName;
							noitruPhieudieutri.GioDieutri = Utility.GetFormatDateTime(globalVariables.SysDate, "hh:mm:ss");
							noitruPhieudieutri.IsNew = true;
							noitruPhieudieutri.Save();
							if (arrChidinhCLSChitiet.Length > 0)
							{
								KcbChidinhcl kcbChidinhcl = new KcbChidinhcl();
								kcbChidinhcl.IdDieutri = new long?(noitruPhieudieutri.IdPhieudieutri);
								kcbChidinhcl.IdBuongGiuong = noitruPhieudieutri.IdBuongGiuong;
								kcbChidinhcl.MaLuotkham = noitruPhieudieutri.MaLuotkham;
								kcbChidinhcl.IdBenhnhan = (long)Utility.Int32Dbnull(noitruPhieudieutri.IdBenhnhan);
								kcbChidinhcl.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
								kcbChidinhcl.Noitru = new byte?(1);
								KcbChidinhcl kcbChidinhcl2 = kcbChidinhcl;
								short? idKhoanoitru = noitruPhieudieutri.IdKhoanoitru;
								kcbChidinhcl2.IdKhoadieutri = ((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
								kcbChidinhcl.IdKhoaChidinh = noitruPhieudieutri.IdKhoanoitru;
								kcbChidinhcl.IdKham = new long?(-1L);
								kcbChidinhcl.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
								kcbChidinhcl.IdPhongChidinh = noitruPhieudieutri.IdKhoanoitru;
								kcbChidinhcl.Barcode = string.Empty;
								kcbChidinhcl.NgayChidinh = noitruPhieudieutri.NgayDieutri.Value;
								kcbChidinhcl.NguoiTao = globalVariables.UserName;
								kcbChidinhcl.NgayTao = new DateTime?(globalVariables.SysDate);
								kcbChidinhcl.IpMaytao = globalVariables.gv_strIPAddress;
								kcbChidinhcl.TenMaytao = globalVariables.gv_strComputerName;
								kcbChidinhcl.MaChidinh = THU_VIEN_CHUNG.SinhMaChidinhCLS();
								kcbChidinhcl.IsNew = true;
								kcbChidinhcl.Save();
								List<KcbChidinhclsChitiet> list = new List<KcbChidinhclsChitiet>();
								foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in arrChidinhCLSChitiet)
								{
									KcbChidinhclsChitiet kcbChidinhclsChitiet2 = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(kcbChidinhclsChitiet.IdChitietchidinh);
									if (kcbChidinhclsChitiet2 != null)
									{
										kcbChidinhclsChitiet2.IdChitietchidinh = -1L;
										kcbChidinhclsChitiet2.IdChidinh = kcbChidinhcl.IdChidinh;
										kcbChidinhclsChitiet2.IdKham = new long?(-1L);
										kcbChidinhclsChitiet2.TrangthaiThanhtoan = new byte?(0);
										kcbChidinhclsChitiet2.NgayThanhtoan = null;
										kcbChidinhclsChitiet2.TrangthaiHuy = new byte?(0);
										kcbChidinhclsChitiet2.ImgPath1 = string.Empty;
										kcbChidinhclsChitiet2.ImgPath2 = string.Empty;
										kcbChidinhclsChitiet2.ImgPath3 = string.Empty;
										kcbChidinhclsChitiet2.ImgPath4 = string.Empty;
										kcbChidinhclsChitiet2.TrangThai = new byte?(0);
										kcbChidinhclsChitiet2.TrangthaiBhyt = new byte?(0);
										kcbChidinhclsChitiet2.IdThanhtoan = new long?(-1L);
										kcbChidinhclsChitiet2.IdKhoaThuchien = new short?((short)kcbChidinhcl.IdKhoadieutri.Value);
										kcbChidinhclsChitiet2.IdPhongThuchien = kcbChidinhclsChitiet2.IdKhoaThuchien;
										kcbChidinhclsChitiet2.IdGoi = new int?(-1);
										kcbChidinhclsChitiet2.IdBacsiThuchien = new short?(-1);
										kcbChidinhclsChitiet2.NgayThuchien = null;
										kcbChidinhclsChitiet2.NguoiThuchien = null;
										kcbChidinhclsChitiet2.KetQua = null;
										kcbChidinhclsChitiet2.NguoiTao = globalVariables.UserName;
										kcbChidinhclsChitiet2.NgayTao = new DateTime?(globalVariables.SysDate);
										kcbChidinhclsChitiet2.IpMaytao = globalVariables.gv_strIPAddress;
										kcbChidinhclsChitiet2.TenMaytao = globalVariables.gv_strComputerName;
										kcbChidinhclsChitiet2.IsNew = true;
										list.Add(kcbChidinhclsChitiet2);
									}
									new KCB_CHIDINH_CANLAMSANG().InsertAssignDetail(kcbChidinhcl, objLuotkham, list.ToArray<KcbChidinhclsChitiet>());
								}
							}
							if (arrDonthuocChitiet.Length > 0)
							{
								IEnumerable<long> source = (from donthuoc in arrDonthuocChitiet.AsEnumerable<KcbDonthuocChitiet>()
								let y = donthuoc.IdDonthuoc
								select y).Distinct<long>();
								using (List<long>.Enumerator enumerator = source.ToList<long>().GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										long pres_id = enumerator.Current;
										KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(pres_id));
										if (kcbDonthuoc != null)
										{
											kcbDonthuoc.Noitru = new byte?(1);
											List<KcbDonthuocChitiet> source2 = (from donthuoc in arrDonthuocChitiet.AsEnumerable<KcbDonthuocChitiet>()
											where donthuoc.IdDonthuoc == pres_id
											select donthuoc).ToList<KcbDonthuocChitiet>();
											this.SaoChepDonThuocTheoPhieuDieuTri(kcbDonthuoc, noitruPhieudieutri, source2.ToArray<KcbDonthuocChitiet>());
										}
									}
								}
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000069 RID: 105
		private Logger log;
	}
}
