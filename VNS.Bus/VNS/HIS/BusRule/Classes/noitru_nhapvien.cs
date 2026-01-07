using System;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000024 RID: 36
	public class noitru_nhapvien
	{
		// Token: 0x06000297 RID: 663 RVA: 0x0003164C File Offset: 0x0002F84C
		public noitru_nhapvien()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00031664 File Offset: 0x0002F864
		public DataSet KcbLaythongtinthuocKetquaCls(string maluotkham, int? idbenhnhan)
		{
			return SPs.KcbLaythongtinthuocKetquacls(maluotkham, idbenhnhan).GetDataSet();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00031684 File Offset: 0x0002F884
		public DataTable NoitruKiemtraBuongGiuong(int idkhoanoitru, int idBuong, int idGiuong)
		{
			return SPs.NoitruKiemtraBuongGiuong(new int?(idkhoanoitru), new int?(idBuong), new int?(idGiuong)).GetDataSet().Tables[0];
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000316C0 File Offset: 0x0002F8C0
		public DataTable NoitruLaythongtinInphieunhapvien(string maluotkham, int? idbenhnhan)
		{
			return SPs.NoitruLaythongtinInphieunhapvien(maluotkham, idbenhnhan).GetDataSet().Tables[0];
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000316EC File Offset: 0x0002F8EC
		public static NoitruPhanbuonggiuong LaythongtinBuonggiuongHtai(KcbLuotkham objPatientExam)
		{
			return new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).And(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<NoitruPhanbuonggiuong>();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00031770 File Offset: 0x0002F970
		public static ActionResult CapnhatSoluong(long id, decimal soluongngay, byte cachtinhsoluong)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.SoLuong).EqualTo(soluongngay).Set(NoitruPhanbuonggiuong.Columns.CachtinhSoluong).EqualTo(cachtinhsoluong).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(id).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00031848 File Offset: 0x0002FA48
		public static ActionResult Capnhatgia(long id, decimal don_gia, byte cachtinh_gia)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.DonGia).EqualTo(don_gia).Set(NoitruPhanbuonggiuong.Columns.CachtinhGia).EqualTo(cachtinh_gia).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(id).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00031920 File Offset: 0x0002FB20
		public ActionResult HuyBenhNhanVaoBuongGuong(NoitruPhanbuonggiuong objPhanbuonggiuong, ref int IdChuyen)
		{
			IdChuyen = -1;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhanbuonggiuong != null)
						{
							NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
							if (noitruPhanbuonggiuongCollection.Count == 1)
							{
								objPhanbuonggiuong.MarkOld();
								objPhanbuonggiuong.IsLoaded = true;
								objPhanbuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
								objPhanbuonggiuong.NguoiSua = globalVariables.UserName;
								objPhanbuonggiuong.NgayPhangiuong = null;
								objPhanbuonggiuong.NguoiPhangiuong = "";
								objPhanbuonggiuong.IdNhanvienPhangiuong = new int?(-1);
								objPhanbuonggiuong.IdBuong = new short?(-1);
								objPhanbuonggiuong.IdGiuong = new short?(-1);
								objPhanbuonggiuong.DonGia = new decimal?(0m);
								objPhanbuonggiuong.GiaGoc = new decimal?(0m);
								objPhanbuonggiuong.BnhanChitra = new decimal?(0m);
								objPhanbuonggiuong.BhytChitra = new decimal?(0m);
								objPhanbuonggiuong.CachtinhGia = new byte?(0);
								objPhanbuonggiuong.CachtinhSoluong = new byte?(0);
								objPhanbuonggiuong.TrangthaiChuyen = new short?(0);
								objPhanbuonggiuong.TrangThai = 0;
								objPhanbuonggiuong.Save();
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
							}
							else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_XOAKHIHUYGIUONG", "0", true) == "1")
							{
								IdChuyen = Utility.Int32Dbnull(objPhanbuonggiuong.IdChuyen.Value, -1);
								NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(IdChuyen).ExecuteSingle<NoitruPhanbuonggiuong>();
								if (noitruPhanbuonggiuong != null)
								{
									new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(objPhanbuonggiuong.Id).Execute();
									new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.TrangThai).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.TrangthaiChuyen).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.SoLuong).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.SoluongGio).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.NgayKetthuc).EqualTo(null).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(noitruPhanbuonggiuong.Id).Execute();
									new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(noitruPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(noitruPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(noitruPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(noitruPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
								}
							}
							else
							{
								IdChuyen = Utility.Int32Dbnull(objPhanbuonggiuong.IdChuyen.Value, -1);
								objPhanbuonggiuong.MarkOld();
								objPhanbuonggiuong.IsLoaded = true;
								objPhanbuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
								objPhanbuonggiuong.NguoiSua = globalVariables.UserName;
								objPhanbuonggiuong.NgayPhangiuong = null;
								objPhanbuonggiuong.NguoiPhangiuong = "";
								objPhanbuonggiuong.IdNhanvienPhangiuong = new int?(-1);
								objPhanbuonggiuong.IdBuong = new short?(-1);
								objPhanbuonggiuong.IdGiuong = new short?(-1);
								objPhanbuonggiuong.DonGia = new decimal?(0m);
								objPhanbuonggiuong.GiaGoc = new decimal?(0m);
								objPhanbuonggiuong.BnhanChitra = new decimal?(0m);
								objPhanbuonggiuong.BhytChitra = new decimal?(0m);
								objPhanbuonggiuong.CachtinhGia = new byte?(0);
								objPhanbuonggiuong.CachtinhSoluong = new byte?(0);
								objPhanbuonggiuong.TrangthaiChuyen = new short?(0);
								objPhanbuonggiuong.TrangThai = 0;
								objPhanbuonggiuong.Save();
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0003201C File Offset: 0x0003021C
		public ActionResult HuyKhoanoitru(NoitruPhanbuonggiuong objPhanbuonggiuong, ref int IdChuyen)
		{
			IdChuyen = -1;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhanbuonggiuong != null)
						{
							NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
							if (noitruPhanbuonggiuongCollection.Count == 1 && !Utility.AcceptQuestion("Chú ý: Bệnh nhân mới nhập viện. Bạn có muốn hủy nhập viện cho bệnh nhân này hay không?", "Cảnh báo", true))
							{
								return ActionResult.Cancel;
							}
							IdChuyen = Utility.Int32Dbnull(objPhanbuonggiuong.IdChuyen.Value, -1);
							NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(IdChuyen).ExecuteSingle<NoitruPhanbuonggiuong>();
							if (noitruPhanbuonggiuong != null)
							{
								new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(objPhanbuonggiuong.Id).Execute();
								new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.TrangThai).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.TrangthaiChuyen).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.SoLuong).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.SoluongGio).EqualTo(0).Set(NoitruPhanbuonggiuong.Columns.NgayKetthuc).EqualTo(null).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(noitruPhanbuonggiuong.Id).Execute();
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(noitruPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(noitruPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(noitruPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(noitruPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
							}
							else
							{
								KcbLuotkham objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).ExecuteSingle<KcbLuotkham>();
								this.Huynhapvien(objLuotkham);
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000323A8 File Offset: 0x000305A8
		public ActionResult ChuyenKhoaDieuTri(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLuotkham objPatientExam, DateTime NgayChuyenKhoa, short IDKhoaChuyenDen, short IDPhong, short IDGiuong)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhanbuonggiuong != null)
						{
							if (Utility.Int32Dbnull(objPhanbuonggiuong.IdBuong, -1) == -1 && Utility.Int32Dbnull(objPhanbuonggiuong.IdGiuong, -1) == -1)
							{
								objPhanbuonggiuong.MarkOld();
								objPhanbuonggiuong.IsLoaded = true;
								objPhanbuonggiuong.SoLuong = new decimal?(0m);
								objPhanbuonggiuong.NgayVaokhoa = NgayChuyenKhoa;
								objPhanbuonggiuong.TrangthaiXacnhan = new int?((int)Utility.ByteDbnull(objPhanbuonggiuong.TrangthaiXacnhan));
								objPhanbuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
								objPhanbuonggiuong.NguoiSua = globalVariables.UserName;
								objPhanbuonggiuong.IdKhoanoitru = IDKhoaChuyenDen;
								objPhanbuonggiuong.Save();
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
							}
							else
							{
								objPhanbuonggiuong.MarkOld();
								objPhanbuonggiuong.IsLoaded = true;
								objPhanbuonggiuong.TrangthaiXacnhan = new int?((int)Utility.ByteDbnull(objPhanbuonggiuong.TrangthaiXacnhan));
								objPhanbuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
								objPhanbuonggiuong.NguoiSua = globalVariables.UserName;
								objPhanbuonggiuong.NgayKetthuc = new DateTime?(NgayChuyenKhoa);
								objPhanbuonggiuong.TrangthaiChuyen = new short?(1);
								objPhanbuonggiuong.TrangThai = 1;
								objPhanbuonggiuong.Save();
								objPhanbuonggiuong.IdChuyen = new int?((int)objPhanbuonggiuong.Id);
								objPhanbuonggiuong.IdKhoachuyen = new int?((int)objPhanbuonggiuong.IdKhoanoitru);
								objPhanbuonggiuong.Id = -1L;
								objPhanbuonggiuong.NgayVaokhoa = NgayChuyenKhoa.AddMinutes(1.0);
								objPhanbuonggiuong.NgayKetthuc = null;
								objPhanbuonggiuong.NoiTru = new int?(1);
								objPhanbuonggiuong.TrangThai = 0;
								objPhanbuonggiuong.TrangthaiChuyen = new short?(0);
								objPhanbuonggiuong.IdKhoanoitru = IDKhoaChuyenDen;
								objPhanbuonggiuong.SoLuong = new decimal?(0m);
								objPhanbuonggiuong.IdBuong = new short?(-1);
								objPhanbuonggiuong.IdGiuong = new short?(-1);
								objPhanbuonggiuong.NgayPhangiuong = null;
								objPhanbuonggiuong.NguoiPhangiuong = "";
								objPhanbuonggiuong.IdNhanvienPhangiuong = new int?(-1);
								if (IDPhong > 0)
								{
									objPhanbuonggiuong.IdBuong = new short?(IDPhong);
								}
								if (IDGiuong > 0)
								{
									objPhanbuonggiuong.IdGiuong = new short?(IDGiuong);
								}
								if (IDPhong > 0 || IDGiuong > 0)
								{
									objPhanbuonggiuong.NgayPhangiuong = new DateTime?(NgayChuyenKhoa);
									objPhanbuonggiuong.NguoiPhangiuong = globalVariables.UserName;
									objPhanbuonggiuong.IdNhanvienPhangiuong = new int?((int)globalVariables.gv_intIDNhanvien);
									noitru_nhapvien.LayThongTinGia(objPhanbuonggiuong, objPatientExam);
								}
								objPhanbuonggiuong.NguoiTao = globalVariables.UserName;
								objPhanbuonggiuong.NgayTao = globalVariables.SysDate;
								objPhanbuonggiuong.IsNew = true;
								objPhanbuonggiuong.Save();
								objPatientExam.IdRavien = new long?((long)Utility.Int32Dbnull(objPhanbuonggiuong.Id));
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000328D8 File Offset: 0x00030AD8
		public ActionResult ChuyenGiuongDieuTri(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLuotkham objPatientExam, DateTime NgayChuyenKhoa, short IDPhong, short IDGiuong, int IdGia, byte isGhepgiuong, decimal soluongghep)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhanbuonggiuong != null)
						{
							objPhanbuonggiuong.MarkOld();
							objPhanbuonggiuong.IsLoaded = true;
							objPhanbuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
							objPhanbuonggiuong.NguoiSua = globalVariables.UserName;
							objPhanbuonggiuong.NgayKetthuc = new DateTime?(NgayChuyenKhoa);
							objPhanbuonggiuong.TrangThai = 1;
							objPhanbuonggiuong.TrangthaiChuyen = new short?(1);
							objPhanbuonggiuong.Save();
							new Update(NoitruDmucGiuongbenh.Schema).Set(NoitruDmucGiuongbenh.Columns.DangSudung).EqualTo(0).Where(NoitruDmucGiuongbenh.Columns.IdGiuong).IsEqualTo(objPhanbuonggiuong.IdGiuong).Execute();
							objPhanbuonggiuong.IdChuyen = new int?((int)objPhanbuonggiuong.Id);
							objPhanbuonggiuong.IdKhoachuyen = new int?((int)objPhanbuonggiuong.IdKhoanoitru);
							objPhanbuonggiuong.Id = -1L;
							objPhanbuonggiuong.NgayVaokhoa = NgayChuyenKhoa.AddMinutes(1.0);
							objPhanbuonggiuong.NgayPhangiuong = new DateTime?(NgayChuyenKhoa.AddMinutes(1.0));
							objPhanbuonggiuong.NgayKetthuc = null;
							objPhanbuonggiuong.NoiTru = new int?(1);
							objPhanbuonggiuong.SoLuong = new decimal?(0m);
							objPhanbuonggiuong.TrangThai = 0;
							objPhanbuonggiuong.TrangthaiChuyen = new short?(0);
							objPhanbuonggiuong.IdBuong = new short?(IDPhong);
							objPhanbuonggiuong.IdGiuong = new short?(IDGiuong);
							objPhanbuonggiuong.NguoiPhangiuong = globalVariables.UserName;
							objPhanbuonggiuong.IdNhanvienPhangiuong = new int?((int)globalVariables.gv_intIDNhanvien);
							objPhanbuonggiuong.NguoiTao = globalVariables.UserName;
							objPhanbuonggiuong.NgayTao = globalVariables.SysDate;
							objPhanbuonggiuong.IdGia = new int?(IdGia);
							noitru_nhapvien.LayThongTinGia(objPhanbuonggiuong, objPatientExam);
							objPhanbuonggiuong.IsGhepGiuong = new byte?(isGhepgiuong);
							objPhanbuonggiuong.SoLuongGhep = new decimal?(soluongghep);
							objPhanbuonggiuong.IsNew = true;
							objPhanbuonggiuong.Save();
							new Update(NoitruDmucGiuongbenh.Schema).Set(NoitruDmucGiuongbenh.Columns.DangSudung).EqualTo(1).Where(NoitruDmucGiuongbenh.Columns.IdGiuong).IsEqualTo(IDGiuong).Execute();
							objPatientExam.IdRavien = new long?((long)Utility.Int32Dbnull(objPhanbuonggiuong.Id));
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00032C8C File Offset: 0x00030E8C
		public static ActionResult PhanGiuongDieuTriCapcuu(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLuotkham objPatientExam, DateTime NgayPhanGiuong, short IDPhong, short IDGiuong)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					if (objPhanbuonggiuong != null)
					{
						new Update(NoitruDmucGiuongbenh.Schema).Set(NoitruDmucGiuongbenh.Columns.DangSudung).EqualTo(1).Where(NoitruDmucGiuongbenh.Columns.IdGiuong).IsEqualTo(IDGiuong).Execute();
						objPhanbuonggiuong.IsNew = false;
						objPhanbuonggiuong.MarkOld();
						objPhanbuonggiuong.IsLoaded = true;
						objPhanbuonggiuong.NgayPhangiuong = new DateTime?(NgayPhanGiuong);
						objPhanbuonggiuong.IdBuong = new short?(IDPhong);
						objPhanbuonggiuong.IdGiuong = new short?(IDGiuong);
						objPhanbuonggiuong.IdNhanvienPhangiuong = new int?((int)globalVariables.gv_intIDNhanvien);
						objPhanbuonggiuong.NguoiPhangiuong = globalVariables.UserName;
						objPhanbuonggiuong.NguoiTao = globalVariables.UserName;
						objPhanbuonggiuong.NgayTao = globalVariables.SysDate;
						objPhanbuonggiuong.TrangThai = 0;
						noitru_nhapvien.LayThongTinGia(objPhanbuonggiuong, objPatientExam);
						objPhanbuonggiuong.Save();
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
						new Update(KcbLichsuDoituongKcb.Schema).Set(KcbLichsuDoituongKcb.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLichsuDoituongKcb.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLichsuDoituongKcb.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLichsuDoituongKcb.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLichsuDoituongKcb.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLichsuDoituongKcb.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00032F50 File Offset: 0x00031150
		public ActionResult PhanGiuongDieuTri(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLuotkham objPatientExam, DateTime NgayPhanGiuong, short IDPhong, short IDGiuong)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhanbuonggiuong != null)
						{
							new Update(NoitruDmucGiuongbenh.Schema).Set(NoitruDmucGiuongbenh.Columns.DangSudung).EqualTo(1).Where(NoitruDmucGiuongbenh.Columns.IdGiuong).IsEqualTo(IDGiuong).Execute();
							objPhanbuonggiuong.IsNew = false;
							objPhanbuonggiuong.MarkOld();
							objPhanbuonggiuong.IsLoaded = true;
							objPhanbuonggiuong.NgayPhangiuong = new DateTime?(NgayPhanGiuong);
							objPhanbuonggiuong.IdBuong = new short?(IDPhong);
							objPhanbuonggiuong.IdGiuong = new short?(IDGiuong);
							objPhanbuonggiuong.IdNhanvienPhangiuong = new int?((int)globalVariables.gv_intIDNhanvien);
							objPhanbuonggiuong.NguoiPhangiuong = globalVariables.UserName;
							objPhanbuonggiuong.NguoiTao = globalVariables.UserName;
							objPhanbuonggiuong.NgayTao = globalVariables.SysDate;
							objPhanbuonggiuong.TrangThai = 0;
							noitru_nhapvien.LayThongTinGia(objPhanbuonggiuong, objPatientExam);
							objPhanbuonggiuong.Save();
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objPhanbuonggiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdGiuong).EqualTo(objPhanbuonggiuong.IdGiuong).Set(KcbLuotkham.Columns.IdBuong).EqualTo(objPhanbuonggiuong.IdBuong).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objPhanbuonggiuong.Id).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhanbuonggiuong.IdBenhnhan).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000331A8 File Offset: 0x000313A8
		public static void LayThongTinGia(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLichsuDoituongKcb objLichsu)
		{
			objPhanbuonggiuong.TuTuc = new int?(0);
			NoitruGiabuonggiuong noitruGiabuonggiuong = ReadOnlyRecord<NoitruGiabuonggiuong>.FetchByID(objPhanbuonggiuong.IdGia);
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_APGIABUONGGIUONG_THEODANHMUCGIA", "0", true) == "0")
			{
				noitruGiabuonggiuong = null;
			}
			short? idGiuong = objPhanbuonggiuong.IdGiuong;
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
			if (noitruGiabuonggiuong != null)
			{
				objPhanbuonggiuong.DonGia = new decimal?((objLichsu.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaDichvu) : ((objLichsu.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaBhyt) : Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaKhac)));
				objPhanbuonggiuong.PhuThu = new decimal?((objLichsu.MaDoituongKcb == "BHYT") ? (Utility.Byte2Bool(objLichsu.DungTuyen) ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruGiabuonggiuong.PhuthuTraituyen)) : 0m);
				byte? tthaiTunguyen = noitruDmucGiuongbenh.TthaiTunguyen;
				objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
				objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				objPhanbuonggiuong.GiaGoc = objPhanbuonggiuong.DonGia;
				objPhanbuonggiuong.KieuThue = "GIUONG";
			}
			else if (noitruDmucGiuongbenh != null)
			{
				objPhanbuonggiuong.DonGia = new decimal?((objLichsu.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaDichvu) : ((objLichsu.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaBhyt) : Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaKhac)));
				objPhanbuonggiuong.PhuThu = new decimal?((objLichsu.MaDoituongKcb == "BHYT") ? (Utility.Byte2Bool(objLichsu.DungTuyen) ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruDmucGiuongbenh.PhuthuTraituyen)) : 0m);
				byte? tthaiTunguyen = noitruDmucGiuongbenh.TthaiTunguyen;
				objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
				objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				objPhanbuonggiuong.GiaGoc = objPhanbuonggiuong.DonGia;
				objPhanbuonggiuong.KieuThue = "GIUONG";
			}
			else
			{
				SqlQuery sqlQuery = new Select().From<NoitruQheDoituongBuonggiuong>().Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(objPhanbuonggiuong.IdGiuong).And(NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb).IsEqualTo(objLichsu.MaDoituongKcb);
				NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = sqlQuery.ExecuteSingle<NoitruQheDoituongBuonggiuong>();
				if (noitruQheDoituongBuonggiuong != null)
				{
					objPhanbuonggiuong.DonGia = new decimal?(Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.DonGia));
					objPhanbuonggiuong.PhuThu = new decimal?(Utility.Byte2Bool(objLichsu.DungTuyen) ? Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.PhuthuTraituyen));
					idGiuong = objPhanbuonggiuong.IdGiuong;
					NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
					byte? tthaiTunguyen = noitruDmucGiuongbenh2.TthaiTunguyen;
					objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
					objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh2.TenGiuong);
					objPhanbuonggiuong.GiaGoc = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
					objPhanbuonggiuong.KieuThue = "GIUONG";
				}
				else
				{
					idGiuong = objPhanbuonggiuong.IdGiuong;
					NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
					if (noitruDmucGiuongbenh2 != null)
					{
						objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh2.TenGiuong);
						objPhanbuonggiuong.DonGia = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
						objPhanbuonggiuong.PhuThu = new decimal?(Utility.DecimaltoDbnull(0));
						byte? tthaiTunguyen = noitruDmucGiuongbenh2.TthaiTunguyen;
						objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
						objPhanbuonggiuong.KieuThue = "GIUONG";
						objPhanbuonggiuong.GiaGoc = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
						if (!THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
						{
							objPhanbuonggiuong.TuTuc = new int?(0);
						}
					}
				}
			}
			if (!THU_VIEN_CHUNG.IsBaoHiem(objLichsu.IdLoaidoituongKcb))
			{
				objPhanbuonggiuong.TuTuc = new int?(0);
			}
			objPhanbuonggiuong.TrongGoi = new int?(0);
			if (objPhanbuonggiuong.IdGiuong > 0 || objPhanbuonggiuong.IdBuong > 0)
			{
				TinhToanPtramBHYT.TinhPhanTramBHYT(objPhanbuonggiuong, objLichsu, Utility.DecimaltoDbnull(objLichsu.PtramBhytGoc));
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00033764 File Offset: 0x00031964
		public static void LayThongTinGia(NoitruPhanbuonggiuong objPhanbuonggiuong, KcbLuotkham objPatientExam)
		{
			objPhanbuonggiuong.TuTuc = new int?(0);
			NoitruGiabuonggiuong noitruGiabuonggiuong = ReadOnlyRecord<NoitruGiabuonggiuong>.FetchByID(objPhanbuonggiuong.IdGia);
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_APGIABUONGGIUONG_THEODANHMUCGIA", "0", true) == "0")
			{
				noitruGiabuonggiuong = null;
			}
			short? idGiuong = objPhanbuonggiuong.IdGiuong;
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
			if (noitruGiabuonggiuong != null)
			{
				objPhanbuonggiuong.DonGia = new decimal?((objPatientExam.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaDichvu) : ((objPatientExam.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaBhyt) : Utility.DecimaltoDbnull(noitruGiabuonggiuong.GiaKhac)));
				objPhanbuonggiuong.PhuThu = new decimal?((objPatientExam.MaDoituongKcb == "BHYT") ? (Utility.Byte2Bool(objPatientExam.DungTuyen) ? Utility.DecimaltoDbnull(noitruGiabuonggiuong.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruGiabuonggiuong.PhuthuTraituyen)) : 0m);
				byte? tthaiTunguyen = noitruDmucGiuongbenh.TthaiTunguyen;
				objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
				objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				objPhanbuonggiuong.GiaGoc = objPhanbuonggiuong.DonGia;
				objPhanbuonggiuong.KieuThue = "GIUONG";
			}
			else if (noitruDmucGiuongbenh != null)
			{
				objPhanbuonggiuong.DonGia = new decimal?((objPatientExam.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaDichvu) : ((objPatientExam.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaBhyt) : Utility.DecimaltoDbnull(noitruDmucGiuongbenh.GiaKhac)));
				objPhanbuonggiuong.PhuThu = new decimal?((objPatientExam.MaDoituongKcb == "BHYT") ? (Utility.Byte2Bool(objPatientExam.DungTuyen) ? Utility.DecimaltoDbnull(noitruDmucGiuongbenh.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruDmucGiuongbenh.PhuthuTraituyen)) : 0m);
				byte? tthaiTunguyen = noitruDmucGiuongbenh.TthaiTunguyen;
				objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
				objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				objPhanbuonggiuong.GiaGoc = objPhanbuonggiuong.DonGia;
				objPhanbuonggiuong.KieuThue = "GIUONG";
			}
			else
			{
				SqlQuery sqlQuery = new Select().From<NoitruQheDoituongBuonggiuong>().Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(objPhanbuonggiuong.IdGiuong).And(NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb).IsEqualTo(objPatientExam.MaDoituongKcb);
				NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = sqlQuery.ExecuteSingle<NoitruQheDoituongBuonggiuong>();
				if (noitruQheDoituongBuonggiuong != null)
				{
					objPhanbuonggiuong.DonGia = new decimal?(Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.DonGia));
					objPhanbuonggiuong.PhuThu = new decimal?(Utility.Byte2Bool(objPatientExam.DungTuyen) ? Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.PhuthuDungtuyen) : Utility.DecimaltoDbnull(noitruQheDoituongBuonggiuong.PhuthuTraituyen));
					idGiuong = objPhanbuonggiuong.IdGiuong;
					NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
					byte? tthaiTunguyen = noitruDmucGiuongbenh2.TthaiTunguyen;
					objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
					objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh2.TenGiuong);
					objPhanbuonggiuong.GiaGoc = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
					objPhanbuonggiuong.KieuThue = "GIUONG";
				}
				else
				{
					idGiuong = objPhanbuonggiuong.IdGiuong;
					NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((idGiuong != null) ? new int?((int)idGiuong.GetValueOrDefault()) : null);
					if (noitruDmucGiuongbenh2 != null)
					{
						objPhanbuonggiuong.TenHienthi = Utility.sDbnull(noitruDmucGiuongbenh2.TenGiuong);
						objPhanbuonggiuong.DonGia = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
						objPhanbuonggiuong.PhuThu = new decimal?(Utility.DecimaltoDbnull(0));
						byte? tthaiTunguyen = noitruDmucGiuongbenh2.TthaiTunguyen;
						objPhanbuonggiuong.TuTuc = ((tthaiTunguyen != null) ? new int?((int)tthaiTunguyen.GetValueOrDefault()) : null);
						objPhanbuonggiuong.KieuThue = "GIUONG";
						objPhanbuonggiuong.GiaGoc = new decimal?(Utility.DecimaltoDbnull(noitruDmucGiuongbenh2.GiaDichvu));
						if (!THU_VIEN_CHUNG.IsBaoHiem(objPatientExam.IdLoaidoituongKcb))
						{
							objPhanbuonggiuong.TuTuc = new int?(0);
						}
					}
				}
			}
			if (!THU_VIEN_CHUNG.IsBaoHiem(objPatientExam.IdLoaidoituongKcb))
			{
				objPhanbuonggiuong.TuTuc = new int?(0);
			}
			objPhanbuonggiuong.TrongGoi = new int?(0);
			if (objPhanbuonggiuong.IdGiuong > 0 || objPhanbuonggiuong.IdBuong > 0)
			{
				TinhToanPtramBHYT.TinhPhanTramBHYT(objPhanbuonggiuong, objPatientExam, Utility.DecimaltoDbnull(objPatientExam.PtramBhytGoc));
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00033D20 File Offset: 0x00031F20
		public static ActionResult NhapvienCapcuu(NoitruPhanbuonggiuong objBuongGiuong, KcbLuotkham objLuotkham)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					if (objBuongGiuong != null)
					{
						NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
						if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count == 1)
						{
							if (Utility.Int32Dbnull(noitruPhanbuonggiuongCollection[0].IdBuong, -1) == -1)
							{
								new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.IdKhoanoitru).EqualTo(objBuongGiuong.IdKhoanoitru).Set(NoitruPhanbuonggiuong.Columns.NguoiSua).EqualTo(objBuongGiuong.NguoiSua).Set(NoitruPhanbuonggiuong.Columns.NgaySua).EqualTo(objBuongGiuong.NgaySua).Set(NoitruPhanbuonggiuong.Columns.NgayVaokhoa).EqualTo(objBuongGiuong.NgayVaokhoa).Set(NoitruPhanbuonggiuong.Columns.IdBacsiChidinh).EqualTo(objBuongGiuong.IdBacsiChidinh).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(noitruPhanbuonggiuongCollection[0].Id).Execute();
								objBuongGiuong.Id = noitruPhanbuonggiuongCollection[0].Id;
							}
						}
						else
						{
							if (objBuongGiuong.NgayVaokhoa <= Convert.ToDateTime("01/01/1900"))
							{
								objBuongGiuong.NgayVaokhoa = DateTime.Now;
							}
							if (objBuongGiuong.NgayTao <= Convert.ToDateTime("01/01/1900"))
							{
								objBuongGiuong.NgayTao = DateTime.Now;
							}
							if (objLuotkham.NgayNhapvien <= Convert.ToDateTime("01/01/1900"))
							{
								objLuotkham.NgayNhapvien = new DateTime?(DateTime.Now);
							}
							new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).AndExpression(NoitruPhanbuonggiuong.Columns.IdBuong).IsEqualTo(-1).Or(NoitruPhanbuonggiuong.Columns.IdBuong).IsNull().CloseExpression().Execute();
							objBuongGiuong.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
							objBuongGiuong.IdChuyen = new int?(-1);
							objBuongGiuong.SoLuong = new decimal?(1m);
							objBuongGiuong.TuTuc = new int?(0);
							objBuongGiuong.IdGoi = new int?(-1);
							objBuongGiuong.TrongGoi = new int?(-1);
							objBuongGiuong.IdNhanvienPhangiuong = new int?((int)((objBuongGiuong.IdBuong > 0) ? globalVariables.gv_intIDNhanvien : -1));
							objBuongGiuong.TrangthaiXacnhan = new int?(0);
							objBuongGiuong.TenHienthi = "Nhập viện nội trú";
							objBuongGiuong.NguoiTao = globalVariables.UserName;
							objBuongGiuong.NgayTao = globalVariables.SysDate;
							objBuongGiuong.NoiTru = new int?(1);
							objBuongGiuong.IsNew = true;
							objBuongGiuong.Save();
						}
						KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsNotEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.SoBenhAn).IsEqualTo(objLuotkham.SoBenhAn).ExecuteSingle<KcbLuotkham>();
						if (kcbLuotkham != null)
						{
							objLuotkham.SoBenhAn = THU_VIEN_CHUNG.LaySoBenhAn();
						}
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(objLuotkham.SoBenhAn).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objBuongGiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdNhapvien).EqualTo(objBuongGiuong.Id).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objBuongGiuong.Id).Set(KcbLuotkham.Columns.TrangthaiNoitru).EqualTo(1).Set(KcbLuotkham.Columns.NgayNhapvien).EqualTo(objBuongGiuong.NgayVaokhoa).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
						new Update(KcbLichsuDoituongKcb.Schema).Set(KcbLichsuDoituongKcb.Columns.IdKhoanoitru).EqualTo(objBuongGiuong.IdKhoanoitru).Set(KcbLichsuDoituongKcb.Columns.IdRavien).EqualTo(objBuongGiuong.Id).Set(KcbLichsuDoituongKcb.Columns.TrangthaiNoitru).EqualTo(1).Where(KcbLichsuDoituongKcb.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLichsuDoituongKcb.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
						transactionScope.Complete();
						result = ActionResult.Success;
					}
					else
					{
						result = ActionResult.Error;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000342DC File Offset: 0x000324DC
		public ActionResult Nhapvien(NoitruPhanbuonggiuong objBuongGiuong, KcbLuotkham objLuotkham, NoitruGoinhapvien objThongtinGoiDvu)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objBuongGiuong == null)
						{
							return ActionResult.Error;
						}
						NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
						if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count == 1)
						{
							if (Utility.Int32Dbnull(noitruPhanbuonggiuongCollection[0].IdBuong, -1) == -1)
							{
								new Update(NoitruPhanbuonggiuong.Schema).Set(NoitruPhanbuonggiuong.Columns.IdKhoanoitru).EqualTo(objBuongGiuong.IdKhoanoitru).Set(NoitruPhanbuonggiuong.Columns.NguoiSua).EqualTo(objBuongGiuong.NguoiSua).Set(NoitruPhanbuonggiuong.Columns.NgaySua).EqualTo(objBuongGiuong.NgaySua).Set(NoitruPhanbuonggiuong.Columns.NgayVaokhoa).EqualTo(objBuongGiuong.NgayVaokhoa).Set(NoitruPhanbuonggiuong.Columns.IdBacsiChidinh).EqualTo(objBuongGiuong.IdBacsiChidinh).Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(noitruPhanbuonggiuongCollection[0].Id).Execute();
								objBuongGiuong.Id = noitruPhanbuonggiuongCollection[0].Id;
							}
						}
						else
						{
							if (objBuongGiuong.NgayVaokhoa <= Convert.ToDateTime("01/01/1900"))
							{
								objBuongGiuong.NgayVaokhoa = DateTime.Now;
							}
							if (objBuongGiuong.NgayTao <= Convert.ToDateTime("01/01/1900"))
							{
								objBuongGiuong.NgayTao = DateTime.Now;
							}
							if (objLuotkham.NgayNhapvien <= Convert.ToDateTime("01/01/1900"))
							{
								objLuotkham.NgayNhapvien = new DateTime?(DateTime.Now);
							}
							new Delete().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).AndExpression(NoitruPhanbuonggiuong.Columns.IdBuong).IsEqualTo(-1).Or(NoitruPhanbuonggiuong.Columns.IdBuong).IsNull().CloseExpression().Execute();
							objBuongGiuong.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
							objBuongGiuong.IdBuong = new short?(-1);
							objBuongGiuong.IdGiuong = new short?(-1);
							objBuongGiuong.IdChuyen = new int?(-1);
							objBuongGiuong.SoLuong = new decimal?(1m);
							objBuongGiuong.TuTuc = new int?(0);
							objBuongGiuong.IdGoi = new int?(-1);
							objBuongGiuong.TrongGoi = new int?(-1);
							objBuongGiuong.IdNhanvienPhangiuong = new int?(-1);
							objBuongGiuong.TrangthaiXacnhan = new int?(0);
							objBuongGiuong.TenHienthi = "Nhập viện nội trú";
							objBuongGiuong.NguoiTao = globalVariables.UserName;
							objBuongGiuong.NgayTao = globalVariables.SysDate;
							objBuongGiuong.NoiTru = new int?(1);
							objBuongGiuong.IsNew = true;
							objBuongGiuong.Save();
						}
						KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsNotEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsNotEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.SoBenhAn).IsEqualTo(objLuotkham.SoBenhAn).ExecuteSingle<KcbLuotkham>();
						if (kcbLuotkham != null)
						{
							objLuotkham.SoBenhAn = THU_VIEN_CHUNG.LaySoBenhAn();
						}
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(objLuotkham.SoBenhAn).Set(KcbLuotkham.Columns.IdKhoanoitru).EqualTo(objBuongGiuong.IdKhoanoitru).Set(KcbLuotkham.Columns.IdNhapvien).EqualTo(objBuongGiuong.Id).Set(KcbLuotkham.Columns.IdRavien).EqualTo(objBuongGiuong.Id).Set(KcbLuotkham.Columns.TrangthaiNoitru).EqualTo(1).Set(KcbLuotkham.Columns.Noitru).EqualTo(1).Set(KcbLuotkham.Columns.NgayNhapvien).EqualTo(objBuongGiuong.NgayVaokhoa).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
						if (objThongtinGoiDvu != null)
						{
							if (Utility.Int32Dbnull(objThongtinGoiDvu.TrangthaiHuy, -1) <= 0)
							{
								objThongtinGoiDvu.TrangthaiHuy = new int?(0);
							}
							if (Utility.Int32Dbnull(objThongtinGoiDvu.TrangthaiDattruoc, -1) <= 0)
							{
								objThongtinGoiDvu.TrangthaiDattruoc = new int?(0);
							}
							if (objThongtinGoiDvu.NgayTao <= Convert.ToDateTime("01/01/1900"))
							{
								objThongtinGoiDvu.NgayTao = new DateTime?(globalVariables.SysDate);
							}
							SqlQuery sqlQuery = new Select().From(NoitruGoinhapvien.Schema).Where(NoitruGoinhapvien.Columns.MaLuotkham).IsEqualTo(objThongtinGoiDvu.MaLuotkham).And(NoitruGoinhapvien.Columns.IdBenhnhan).IsEqualTo(objThongtinGoiDvu.IdBenhnhan).And(NoitruGoinhapvien.Columns.NoiTru).IsEqualTo(objThongtinGoiDvu.NoiTru).And(NoitruGoinhapvien.Columns.TrangthaiThanhtoan).IsEqualTo(1);
							if (sqlQuery.GetRecordCount() > 0)
							{
								return ActionResult.ExistedRecord;
							}
							sqlQuery = new Select().From(NoitruGoinhapvien.Schema).Where(NoitruGoinhapvien.Columns.MaLuotkham).IsEqualTo(objThongtinGoiDvu.MaLuotkham).And(NoitruGoinhapvien.Columns.IdBenhnhan).IsEqualTo(objThongtinGoiDvu.IdBenhnhan).And(NoitruGoinhapvien.Columns.NoiTru).IsEqualTo(objThongtinGoiDvu.NoiTru);
							if (sqlQuery.GetRecordCount() <= 0)
							{
								objThongtinGoiDvu.IdNhanvien = new int?((int)globalVariables.gv_intIDNhanvien);
								objThongtinGoiDvu.IsNew = true;
								objThongtinGoiDvu.Save();
							}
							else
							{
								new Update(NoitruGoinhapvien.Schema).Set(NoitruGoinhapvien.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(NoitruGoinhapvien.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(NoitruGoinhapvien.Columns.NgaySua).EqualTo(DateTime.Now).Set(NoitruGoinhapvien.Columns.IdGoi).EqualTo(objThongtinGoiDvu.IdGoi).Set(NoitruGoinhapvien.Columns.SoTien).EqualTo(objThongtinGoiDvu.SoTien).Set(NoitruGoinhapvien.Columns.SoNgay).EqualTo(objThongtinGoiDvu.SoNgay).Where(NoitruGoinhapvien.Columns.MaLuotkham).IsEqualTo(objThongtinGoiDvu.MaLuotkham).And(NoitruGoinhapvien.Columns.IdBenhnhan).IsEqualTo(objThongtinGoiDvu.IdBenhnhan).And(NoitruGoinhapvien.Columns.NoiTru).IsEqualTo(objThongtinGoiDvu.NoiTru).Execute();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00034B08 File Offset: 0x00032D08
		public ActionResult Huynhapvien(KcbLuotkham objLuotkham)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objLuotkham != null)
						{
							StoredProcedure storedProcedure = SPs.NoitruHuynhapvien(objLuotkham.MaLuotkham, new int?((int)objLuotkham.IdBenhnhan));
							storedProcedure.Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0400006C RID: 108
		private Logger log;
	}
}
