using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x0200001A RID: 26
	public class KCB_CHIDINH_CANLAMSANG
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00017C97 File Offset: 0x00015E97
		public KCB_CHIDINH_CANLAMSANG()
		{
			this.log = LogManager.GetLogger("KCB_CHIDINHCLS");
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00017CB4 File Offset: 0x00015EB4
		public decimal LayThanhTienChuaThanhToan(string ma_luotkham, long id_benhnhan, int hos_status)
		{
			DataTable dataTable = SPs.KcbThanhtoanLayTongTienChuathanhtoan(ma_luotkham, new int?(Utility.Int32Dbnull(id_benhnhan)), new int?(hos_status)).GetDataSet().Tables[0];
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(bnhan_chitra)", ""), 0);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00017D18 File Offset: 0x00015F18
		public decimal LayTongSoTienChuaThanhToan(string ma_luotkham, long id_benhnhan, int hos_status)
		{
			DataTable dataTable = SPs.KcbThanhtoanLayTongTienChuathanhtoan(ma_luotkham, new int?(Utility.Int32Dbnull(id_benhnhan)), new int?(hos_status)).GetDataSet().Tables[0];
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(bnhan_chitra)", ""), 0);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00017D7B File Offset: 0x00015F7B
		public void XoaChiDinhCLSChitiet(long IdChitietchidinh)
		{
			SPs.ChidinhclsXoaChitiet(new long?(IdChitietchidinh)).Execute();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00017D8F File Offset: 0x00015F8F
		public void KiemnghiemXoaChiDinhCLSChitiet(long IdChitietchidinh)
		{
			SPs.ChidinhclsXoaChitiet(new long?(IdChitietchidinh)).Execute();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00017DA3 File Offset: 0x00015FA3
		public void MaukiemnghiemCapnhattrangthai(string IdChitietchidinh, byte trangthaicu, byte trangthaimoi)
		{
			SPs.SpMaukiemnghiemCapnhattrangthai(IdChitietchidinh, new byte?(trangthaicu), new byte?(trangthaimoi)).Execute();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00017DC0 File Offset: 0x00015FC0
		public DataTable DmucTimkiemNhomchidinhCls(int? IdNhom, string Manhom, string TenNhom, string MaLoainhom, byte Loainhom, int? IdDichvuChitiet, string username)
		{
			return SPs.DmucTimkiemNhomchidinhCls(IdNhom, Manhom, TenNhom, MaLoainhom, new byte?(Loainhom), IdDichvuChitiet, username).GetDataSet().Tables[0];
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00017DF8 File Offset: 0x00015FF8
		public ActionResult Xoanhom(int IdNhom)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(DmucNhomcanlamsang.Schema).Where(DmucNhomcanlamsang.Columns.Id).IsEqualTo(IdNhom).Execute();
						new Delete().From(DmucNhomcanlamsangChitiet.Schema).Where(DmucNhomcanlamsangChitiet.Columns.IdNhom).IsEqualTo(IdNhom).Execute();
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

		// Token: 0x0600018D RID: 397 RVA: 0x00017ECC File Offset: 0x000160CC
		public void XoaCLSChitietKhoinhom(long IdChitiet)
		{
			new Delete().From(DmucNhomcanlamsangChitiet.Schema).Where(DmucNhomcanlamsangChitiet.Columns.IdChitiet).IsEqualTo(IdChitiet).Execute();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00017EF9 File Offset: 0x000160F9
		public void GoidichvuXoachitiet(long IdChitietchidinh)
		{
			SPs.KcbGoidichvuXoachitiet(new long?(IdChitietchidinh)).Execute();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00017F10 File Offset: 0x00016110
		public DataTable DmucLaychitietNhomchidinhCls(int ID)
		{
			return SPs.DmucLaychitietNhomchidinhCls(new int?(ID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00017F40 File Offset: 0x00016140
		public DataTable DmucLaychitietCLSTheonhomchidinhCls(int ID)
		{
			return SPs.DmucLaychitietCLSTheonhomchidinhCls(new int?(ID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00017F70 File Offset: 0x00016170
		public DataTable LaythongtinCLS_Thuoc(int ID, string KieuMau)
		{
			return SPs.ChidinhclsLaythongtinChidinhclsTheoid(new int?(ID), KieuMau).GetDataSet().Tables[0];
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00017FA0 File Offset: 0x000161A0
		public DataTable KiemNghiemLaythongtinCls(int ID)
		{
			return SPs.KnLaythongtinChidinhclsTheoid(new int?(ID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00017FD0 File Offset: 0x000161D0
		public DataTable MaukiemnghiemLayChitietDangkyKiemnghiem(string FromDate, string ToDate, string PatientName, int? PatientID, string PatientCode, int? idDichvu, int? idDichvuChitiet, byte? trangthai)
		{
			return SPs.SpMaukiemnghiemLayChitietDangkyKiemnghiem(FromDate, ToDate, PatientName, PatientID, PatientCode, idDichvu, idDichvuChitiet, trangthai).GetDataSet().Tables[0];
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00018004 File Offset: 0x00016204
		public DataTable LaythongtininphieuchidinhCLS(string MaChidinh, string PatientCode, int PatientID)
		{
			return SPs.KcbThamkhamLaythongtinclsInphieuTach(MaChidinh, PatientCode, new int?(PatientID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00018034 File Offset: 0x00016234
		public DataTable LaythongtininphieuchidinhCLS(KcbChidinhcl objChidinh)
		{
			return SPs.KcbThamkhamLaythongtinclsInphieuTach(objChidinh.MaChidinh, objChidinh.MaLuotkham, new int?(Utility.Int32Dbnull(objChidinh.IdBenhnhan))).GetDataSet().Tables[0];
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0001807C File Offset: 0x0001627C
		public ActionResult ThemnhomChidinhCLS(DmucNhomcanlamsang objNhom, List<DmucNhomcanlamsangChitiet> lstChitiet)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objNhom != null)
						{
							objNhom.IsNew = true;
							objNhom.Save();
							foreach (DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet in lstChitiet)
							{
								dmucNhomcanlamsangChitiet.IdNhom = objNhom.Id;
								if (Utility.Int32Dbnull(dmucNhomcanlamsangChitiet.SoLuong) <= 0)
								{
									dmucNhomcanlamsangChitiet.SoLuong = 1;
								}
								if (dmucNhomcanlamsangChitiet.IdChitiet <= 0)
								{
									dmucNhomcanlamsangChitiet.IsNew = true;
									dmucNhomcanlamsangChitiet.Save();
								}
								else
								{
									dmucNhomcanlamsangChitiet.MarkOld();
									dmucNhomcanlamsangChitiet.IsNew = false;
									dmucNhomcanlamsangChitiet.Save();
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

		// Token: 0x06000197 RID: 407 RVA: 0x000181C8 File Offset: 0x000163C8
		public ActionResult InsertDataChiDinhKn(KnChidinhXn objChidinh, KnDangkyXn objLuotkham, KnChidinhChitiet[] arrAssignDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objChidinh != null)
						{
							this.log.Trace("BEGIN INSERTING..........................................................");
							if (objLuotkham == null)
							{
								this.log.Trace("Lieu co the vao day duoc khong..........................................................");
								objLuotkham = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.MaDangky).IsEqualTo(objChidinh.MaDangky).And(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(objChidinh.IdKhachhang)).ExecuteSingle<KnDangkyXn>();
							}
							if (objLuotkham == null)
							{
								return ActionResult.Error;
							}
							this.log.Trace("0.1. Bat dau sinh code");
							objChidinh.MaChidinh = THU_VIEN_CHUNG.SinhMaChidinhKiemNghiem();
							this.log.Trace("0.2. Bat dau them moi chi dinh CLS");
							objChidinh.NgayTao = new DateTime?(globalVariables.SysDate);
							objChidinh.NguoiTao = globalVariables.UserName;
							objChidinh.IsNew = true;
							objChidinh.Save();
							this.log.Trace("0.3 Da thuc hien xong cau SP");
							this.log.Trace("1. Da them moi chi dinh CLS");
							foreach (KnChidinhChitiet knChidinhChitiet in arrAssignDetails)
							{
								if (knChidinhChitiet.IdChidinhChitiet <= 0L)
								{
									this.log.Info(string.Concat(new object[]
									{
										"1.2 Bat dau them moi Id_chidinh=",
										objChidinh.IdChidinh,
										"timeprocess in : ",
										globalVariables.SysDate
									}));
									StoredProcedure storedProcedure = SPs.KnThemmoiChitietChidinh(new long?(knChidinhChitiet.IdChidinhChitiet), new long?(objChidinh.IdChidinh), objChidinh.MaChidinh, new short?(knChidinhChitiet.IdDichvu), new int?(knChidinhChitiet.IdChitietdichvu), knChidinhChitiet.DonGia, knChidinhChitiet.PhuThu, knChidinhChitiet.SoLuong, knChidinhChitiet.Donvi, knChidinhChitiet.PpKiemnghiem, knChidinhChitiet.Qcvn, knChidinhChitiet.ThanhTien, knChidinhChitiet.NgayNhapmau, knChidinhChitiet.Ketqua, knChidinhChitiet.NgaynhapKetqua, knChidinhChitiet.NguoinhapKq, knChidinhChitiet.TrangthaiThanhtoan, new byte?(Utility.ByteDbnull(knChidinhChitiet.TrangThai)), knChidinhChitiet.ChitieuPhantich, knChidinhChitiet.MahoaMau, knChidinhChitiet.NguoiTao, knChidinhChitiet.NgayTao, knChidinhChitiet.NguoiSua, knChidinhChitiet.NgaySua, knChidinhChitiet.IpMaytao, knChidinhChitiet.IpMaysua);
									storedProcedure.Execute();
									knChidinhChitiet.IdChidinhChitiet = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
									knChidinhChitiet.MahoaMau = Utility.sDbnull(storedProcedure.OutputValues[1]);
									this.log.Info(string.Concat(new object[]
									{
										"1.3 ket thuc them moi Id_chidinh=",
										objChidinh.IdChidinh,
										"timeprocess out: ",
										globalVariables.SysDate
									}));
								}
							}
							this.log.Trace("2. Da them moi chi tiet chi dinh CLS");
						}
					}
					transactionScope.Complete();
					this.log.Trace("FINISH INSERTING..........................................................");
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error(string.Format("Loi khi them moi chi dinh dich vu CLS {0}", ex.Message));
				result = ActionResult.Error;
			}
			finally
			{
				GC.Collect();
			}
			return result;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000185C4 File Offset: 0x000167C4
		public ActionResult InsertDataChiDinhCls(KcbChidinhcl objChidinh, KcbLuotkham objLuotkham, KcbChidinhclsChitiet[] arrAssignDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objChidinh != null)
						{
							this.log.Trace("BEGIN INSERTING..........................................................");
							if (objLuotkham == null)
							{
								this.log.Trace("Lieu co the vao day duoc khong..........................................................");
								objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objChidinh.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(objChidinh.IdBenhnhan)).ExecuteSingle<KcbLuotkham>();
							}
							if (objLuotkham == null)
							{
								return ActionResult.Error;
							}
							this.log.Trace("0.1. Bat dau sinh code");
							objChidinh.MaChidinh = THU_VIEN_CHUNG.SinhMaChidinhCLS();
							objChidinh.MaDoituongKcb = objLuotkham.MaDoituongKcb;
							objChidinh.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
							objChidinh.IdDoituongKcb = new short?(objLuotkham.IdDoituongKcb);
							objChidinh.MaKhoaChidinh = globalVariables.MA_KHOA_THIEN;
							this.log.Trace("0.2. Bat dau them moi chi dinh CLS");
							StoredProcedure storedProcedure = SPs.SpKcbThemmoiChidinh(new long?(objChidinh.IdChidinh), objChidinh.IdKham, objChidinh.IdBuongGiuong, objChidinh.IdDieutri, objChidinh.IdKhoadieutri, objChidinh.MaLuotkham, new long?(objChidinh.IdBenhnhan), new DateTime?(objChidinh.NgayChidinh), objChidinh.IdBacsiChidinh, objChidinh.IdPhongChidinh, objChidinh.NgayThanhtoan, new byte?(objChidinh.TrangthaiThanhtoan), new byte?(Utility.ByteDbnull(objChidinh.TrangThai, 0)), objChidinh.NguoiTao, objChidinh.NgayTao, objChidinh.TinhtrangIn, objChidinh.Barcode, objChidinh.Noitru, objChidinh.IdKhoaChidinh, objChidinh.MaKhoaChidinh, objChidinh.MaChidinh, objChidinh.MaBenhpham, objChidinh.IdDoituongKcb, objChidinh.IdLoaidoituongKcb, objChidinh.MaDoituongKcb, objChidinh.KieuChidinh, objChidinh.IdLichsuDoituongKcb, objChidinh.MatheBhyt, objChidinh.IpMaytao, objChidinh.TenMaytao, objChidinh.NguoigiaoMau, objChidinh.NguoinhanMau, objChidinh.MotaThem, objChidinh.DaBangiaomau, objChidinh.LuongmauHoaly, objChidinh.LuongmauVisinh, objChidinh.LuongmauGui, objChidinh.LuuMau, objChidinh.DieukienLuumau, objChidinh.ThanhlyMau, objChidinh.NgayThanhly, objChidinh.NguoiThanhly, objChidinh.LastActionName);
							storedProcedure.Execute();
							this.log.Trace("0.3 Da thuc hien xong cau SP");
							objChidinh.IdChidinh = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							this.log.Trace("1. Da them moi chi dinh CLS");
							SPs.SpKcbCapnhatBacsiKham(objChidinh.IdKham, objChidinh.IdBacsiChidinh, new byte?(1)).Execute();
							this.InsertAssignDetail(objChidinh, objLuotkham, arrAssignDetails);
							this.log.Trace("2. Da them moi chi tiet chi dinh CLS");
						}
					}
					transactionScope.Complete();
					this.log.Trace("FINISH INSERTING..........................................................");
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error(string.Format("Loi khi them moi chi dinh dich vu CLS {0}", ex.Message));
				result = ActionResult.Error;
			}
			finally
			{
				GC.Collect();
			}
			return result;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00018970 File Offset: 0x00016B70
		public void InsertAssignDetail(KcbChidinhcl objChidinh, KcbLuotkham objLuotkham, KcbChidinhclsChitiet[] assignDetail)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				if (objLuotkham != null)
				{
					foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in assignDetail)
					{
						this.log.Info("1.1 Them moi thong tin cua phieu chi dinh chi tiet voi ma phieu Id_chidinh=" + objChidinh.IdChidinh);
						kcbChidinhclsChitiet.IdDoituongKcb = new short?(Utility.Int16Dbnull(objLuotkham.IdDoituongKcb));
						kcbChidinhclsChitiet.IdChidinh = (long)Utility.Int32Dbnull(objChidinh.IdChidinh);
						kcbChidinhclsChitiet.IdKham = new long?((long)Utility.Int32Dbnull(objChidinh.IdKham, -1));
						decimal ptramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
						TinhCLS.GB_TinhPhtramBHYT(kcbChidinhclsChitiet, objLuotkham, Utility.Byte2Bool(objChidinh.Noitru), ptramBHYT);
						kcbChidinhclsChitiet.MaLuotkham = objChidinh.MaLuotkham;
						kcbChidinhclsChitiet.IdBenhnhan = new long?(objChidinh.IdBenhnhan);
						if (Utility.DecimaltoDbnull(kcbChidinhclsChitiet.SoLuong) <= 0m)
						{
							kcbChidinhclsChitiet.SoLuong = new decimal?(1m);
						}
						if (kcbChidinhclsChitiet.IdChitietchidinh <= 0L)
						{
							this.log.Info(string.Concat(new object[]
							{
								"1.2 Bat dau them moi Id_chidinh=",
								objChidinh.IdChidinh,
								"timeprocess in : ",
								globalVariables.SysDate
							}));
							StoredProcedure storedProcedure = SPs.SpKcbThemmoiChitietChidinh(new long?(kcbChidinhclsChitiet.IdChitietchidinh), kcbChidinhclsChitiet.IdKham, new long?(kcbChidinhclsChitiet.IdChidinh), kcbChidinhclsChitiet.IdChidinhChuyengoi, kcbChidinhclsChitiet.IdDichvu, new int?(kcbChidinhclsChitiet.IdChitietdichvu), kcbChidinhclsChitiet.PtramBhytGoc, kcbChidinhclsChitiet.PtramBhyt, new decimal?(kcbChidinhclsChitiet.GiaDanhmuc), kcbChidinhclsChitiet.MadoituongGia, kcbChidinhclsChitiet.DonGia, kcbChidinhclsChitiet.TyleTt, kcbChidinhclsChitiet.PhuThu, kcbChidinhclsChitiet.NguoiTao, kcbChidinhclsChitiet.IdLoaichidinh, kcbChidinhclsChitiet.NgayTao, kcbChidinhclsChitiet.TrangthaiThanhtoan, kcbChidinhclsChitiet.NgayThanhtoan, kcbChidinhclsChitiet.TrangthaiHuy, kcbChidinhclsChitiet.TuTuc, kcbChidinhclsChitiet.LoaiChietkhau, kcbChidinhclsChitiet.IdDoituongKcb, kcbChidinhclsChitiet.IdBenhnhan, kcbChidinhclsChitiet.MaLuotkham, kcbChidinhclsChitiet.SoLuong, kcbChidinhclsChitiet.TrangThai, kcbChidinhclsChitiet.TrangthaiBhyt, new byte?(kcbChidinhclsChitiet.HienthiBaocao), kcbChidinhclsChitiet.BhytChitra, kcbChidinhclsChitiet.BnhanChitra, kcbChidinhclsChitiet.IdThanhtoan, kcbChidinhclsChitiet.IdKhoaThuchien, kcbChidinhclsChitiet.IdPhongThuchien, kcbChidinhclsChitiet.TileChietkhau, kcbChidinhclsChitiet.TienChietkhau, kcbChidinhclsChitiet.KieuChietkhau, kcbChidinhclsChitiet.IdGoi, kcbChidinhclsChitiet.TrongGoi, kcbChidinhclsChitiet.IdBacsiThuchien, kcbChidinhclsChitiet.NguoiThuchien, kcbChidinhclsChitiet.NgayThuchien, kcbChidinhclsChitiet.ImgPath1, kcbChidinhclsChitiet.ImgPath2, kcbChidinhclsChitiet.ImgPath3, kcbChidinhclsChitiet.ImgPath4, kcbChidinhclsChitiet.FTPImage, kcbChidinhclsChitiet.KetQua, kcbChidinhclsChitiet.ChidinhGoidichvu, kcbChidinhclsChitiet.NguonThanhtoan, kcbChidinhclsChitiet.IpMaytao, kcbChidinhclsChitiet.TenMaytao, kcbChidinhclsChitiet.MahoaMau, kcbChidinhclsChitiet.MauUutien, kcbChidinhclsChitiet.NgayhenTrakq);
							storedProcedure.Execute();
							kcbChidinhclsChitiet.IdChitietchidinh = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							kcbChidinhclsChitiet.MahoaMau = Utility.sDbnull(storedProcedure.OutputValues[1]);
							this.log.Info(string.Concat(new object[]
							{
								"1.3 ket thuc them moi Id_chidinh=",
								objChidinh.IdChidinh,
								"timeprocess out: ",
								globalVariables.SysDate
							}));
						}
						else
						{
							SPs.SpKcbCapnhatChitietChidinh(new long?(kcbChidinhclsChitiet.IdChitietchidinh), kcbChidinhclsChitiet.IdKham, new long?(kcbChidinhclsChitiet.IdChidinh), kcbChidinhclsChitiet.IdChidinhChuyengoi, kcbChidinhclsChitiet.IdDichvu, new int?(kcbChidinhclsChitiet.IdChitietdichvu), kcbChidinhclsChitiet.PtramBhytGoc, kcbChidinhclsChitiet.PtramBhyt, new decimal?(kcbChidinhclsChitiet.GiaDanhmuc), kcbChidinhclsChitiet.MadoituongGia, kcbChidinhclsChitiet.DonGia, kcbChidinhclsChitiet.TyleTt, kcbChidinhclsChitiet.PhuThu, kcbChidinhclsChitiet.NguoiTao, kcbChidinhclsChitiet.IdLoaichidinh, kcbChidinhclsChitiet.NgaySua, kcbChidinhclsChitiet.TrangthaiThanhtoan, kcbChidinhclsChitiet.NgayThanhtoan, kcbChidinhclsChitiet.TrangthaiHuy, kcbChidinhclsChitiet.TuTuc, kcbChidinhclsChitiet.LoaiChietkhau, kcbChidinhclsChitiet.IdDoituongKcb, kcbChidinhclsChitiet.IdBenhnhan, kcbChidinhclsChitiet.MaLuotkham, kcbChidinhclsChitiet.SoLuong, kcbChidinhclsChitiet.TrangThai, kcbChidinhclsChitiet.TrangthaiBhyt, new byte?(kcbChidinhclsChitiet.HienthiBaocao), kcbChidinhclsChitiet.BhytChitra, kcbChidinhclsChitiet.BnhanChitra, kcbChidinhclsChitiet.IdThanhtoan, kcbChidinhclsChitiet.IdKhoaThuchien, kcbChidinhclsChitiet.IdPhongThuchien, kcbChidinhclsChitiet.TileChietkhau, kcbChidinhclsChitiet.TienChietkhau, kcbChidinhclsChitiet.KieuChietkhau, kcbChidinhclsChitiet.IdGoi, kcbChidinhclsChitiet.TrongGoi, kcbChidinhclsChitiet.IdBacsiThuchien, kcbChidinhclsChitiet.NguoiThuchien, kcbChidinhclsChitiet.NgayThuchien, kcbChidinhclsChitiet.ImgPath1, kcbChidinhclsChitiet.ImgPath2, kcbChidinhclsChitiet.ImgPath3, kcbChidinhclsChitiet.ImgPath4, kcbChidinhclsChitiet.FTPImage, kcbChidinhclsChitiet.KetQua, kcbChidinhclsChitiet.ChidinhGoidichvu, kcbChidinhclsChitiet.NguonThanhtoan, kcbChidinhclsChitiet.IpMaysua, kcbChidinhclsChitiet.TenMaysua, kcbChidinhclsChitiet.MahoaMau, kcbChidinhclsChitiet.MauUutien, kcbChidinhclsChitiet.NgayhenTrakq).Execute();
						}
					}
					transactionScope.Complete();
				}
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00018EA8 File Offset: 0x000170A8
		public ActionResult UpdateDataChiDinhKiemNghiem(KnChidinhXn objChidinh, KnDangkyXn objLuotkham, KnChidinhChitiet[] arrAssignDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						this.log.Trace("BEGIN UPDATE.................................................................");
						if (objLuotkham == null)
						{
							objLuotkham = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.MaDangky).IsEqualTo(objChidinh.MaDangky).And(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(objChidinh.IdKhachhang)).ExecuteSingle<KnDangkyXn>();
						}
						objChidinh.NgaySua = new DateTime?(globalVariables.SysDate);
						objChidinh.NguoiSua = globalVariables.UserName;
						objChidinh.MarkOld();
						objChidinh.Save();
						this.log.Trace("1. Da cap nhat chi dinh dich vu CLS");
						this.log.Info("Cap nhap lai thong tin cua phieu chi dinh voi Id_chidinh=" + objChidinh.IdChidinh);
						foreach (KnChidinhChitiet knChidinhChitiet in arrAssignDetails)
						{
							if (knChidinhChitiet.IdChidinhChitiet <= 0L)
							{
								knChidinhChitiet.NgayTao = new DateTime?(globalVariables.SysDate);
								knChidinhChitiet.NguoiTao = globalVariables.UserName;
								knChidinhChitiet.IsNew = true;
								knChidinhChitiet.Save();
							}
							else
							{
								knChidinhChitiet.NgaySua = new DateTime?(globalVariables.SysDate);
								knChidinhChitiet.NguoiSua = globalVariables.UserName;
								knChidinhChitiet.MarkOld();
								knChidinhChitiet.Save();
							}
						}
						this.log.Trace("1. Da cap nhat chi tiet chi dinh dich vu CLS");
					}
					transactionScope.Complete();
					this.log.Trace("END UPDATE.................................................................");
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Loi thong tin ", exception);
				result = ActionResult.Error;
			}
			finally
			{
				GC.Collect();
			}
			return result;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00019108 File Offset: 0x00017308
		public ActionResult UpdateDataChiDinhCLS(KcbChidinhcl objChidinh, KcbLuotkham objLuotkham, KcbChidinhclsChitiet[] arrAssignDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						this.log.Trace("BEGIN UPDATE.................................................................");
						if (objLuotkham == null)
						{
							objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objChidinh.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(objChidinh.IdBenhnhan)).ExecuteSingle<KcbLuotkham>();
						}
						SPs.SpKcbCapnhatChidinh(new long?(objChidinh.IdChidinh), new DateTime?(objChidinh.NgayChidinh), objChidinh.IdBacsiChidinh, objChidinh.IdPhongChidinh, objChidinh.NguoiSua, objChidinh.NgaySua, objChidinh.MaChidinh, objChidinh.IpMaysua, objChidinh.TenMaysua, objChidinh.NguoigiaoMau, objChidinh.NguoinhanMau, objChidinh.NgayThanhly, objChidinh.MotaThem, objChidinh.LastActionName).Execute();
						this.log.Trace("1. Da cap nhat chi dinh dich vu CLS");
						if (Utility.Int32Dbnull(objChidinh.IdKham) > 0)
						{
							SPs.SpKcbCapnhatBacsiKham(objChidinh.IdKham, objChidinh.IdBacsiChidinh, new byte?(1)).Execute();
						}
						this.log.Info("Cap nhap lai thong tin cua phieu chi dinh voi Id_chidinh=" + objChidinh.IdChidinh);
						this.InsertAssignDetail(objChidinh, objLuotkham, arrAssignDetails);
						this.log.Trace("1. Da cap nhat chi tiet chi dinh dich vu CLS");
					}
					transactionScope.Complete();
					this.log.Trace("END UPDATE.................................................................");
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Loi thong tin ", exception);
				result = ActionResult.Error;
			}
			finally
			{
				GC.Collect();
			}
			return result;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00019350 File Offset: 0x00017550
		public ActionResult CapnhatnhomchidinhCLS(DmucNhomcanlamsang objNhom, List<DmucNhomcanlamsangChitiet> lstChitiet)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objNhom.Save();
						foreach (DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet in lstChitiet)
						{
							dmucNhomcanlamsangChitiet.IdNhom = objNhom.Id;
							if (Utility.Int32Dbnull(dmucNhomcanlamsangChitiet.SoLuong) <= 0)
							{
								dmucNhomcanlamsangChitiet.SoLuong = 1;
							}
							if (dmucNhomcanlamsangChitiet.IdChitiet <= 0)
							{
								dmucNhomcanlamsangChitiet.IsNew = true;
								dmucNhomcanlamsangChitiet.Save();
							}
							else
							{
								dmucNhomcanlamsangChitiet.MarkOld();
								dmucNhomcanlamsangChitiet.IsNew = false;
								dmucNhomcanlamsangChitiet.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Loi thong tin ", exception);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00019494 File Offset: 0x00017694
		public DataTable DmucLaydanhmucclsTaonhomchidinh(string nhomchidinh)
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = SPs.DmucLaydanhmucclsTaonhomchidinh(nhomchidinh).GetDataSet().Tables[0];
				if (!dataTable.Columns.Contains("TenDichvu_khongdau"))
				{
					dataTable.Columns.Add("TenDichvu_khongdau", typeof(string));
				}
				if (!dataTable.Columns.Contains("TenChitietDichvu_khongdau"))
				{
					dataTable.Columns.Add("TenChitietDichvu_khongdau", typeof(string));
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["TenDichvu_khongdau"] = Utility.UnSignedCharacter(dataRow[DmucDichvucl.Columns.TenDichvu].ToString());
					dataRow["TenChitietDichvu_khongdau"] = Utility.UnSignedCharacter(dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu].ToString());
				}
				dataTable.AcceptChanges();
			}
			catch (Exception)
			{
				return null;
			}
			return dataTable;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000195F4 File Offset: 0x000177F4
		public DataTable MaukiemnghiemLaydanhsachdvukiemnghiem(int idDichvu)
		{
			DataTable result = new DataTable();
			try
			{
				result = SPs.SpMaukiemnghiemLaydanhsachdvukiemnghiem(new int?(idDichvu)).GetDataSet().Tables[0];
			}
			catch (Exception)
			{
				return null;
			}
			return result;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00019648 File Offset: 0x00017848
		public DataTable LaydanhsachCLS_chidinh(string MaDoiTuong, byte Noitru, byte cogiayBHYT, int ID_GoiDV, int dungtuyen, string MA_KHOA_THIEN, string nhomchidinh)
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = SPs.ChidinhclsLaydanhsachclsChidinh(MaDoiTuong, new byte?(Noitru), new byte?(cogiayBHYT), new int?(ID_GoiDV), new int?(dungtuyen), MA_KHOA_THIEN, nhomchidinh).GetDataSet().Tables[0];
				if (!dataTable.Columns.Contains("TenDichvu_khongdau"))
				{
					dataTable.Columns.Add("TenDichvu_khongdau", typeof(string));
				}
				if (!dataTable.Columns.Contains("TenChitietDichvu_khongdau"))
				{
					dataTable.Columns.Add("TenChitietDichvu_khongdau", typeof(string));
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["TenDichvu_khongdau"] = Utility.UnSignedCharacter(dataRow[DmucDichvucl.Columns.TenDichvu].ToString());
					dataRow["TenChitietDichvu_khongdau"] = Utility.UnSignedCharacter(dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu].ToString());
				}
				dataTable.AcceptChanges();
			}
			catch (Exception)
			{
				return null;
			}
			return dataTable;
		}

		// Token: 0x04000034 RID: 52
		private readonly Logger log;
	}
}
