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
	// Token: 0x0200001C RID: 28
	public class KCB_KEDONTHUOC
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x00020E78 File Offset: 0x0001F078
		public KCB_KEDONTHUOC()
		{
			this.log = LogManager.GetLogger("KCB_KEDONTHUOC");
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00020E93 File Offset: 0x0001F093
		public void XoaChitietDonthuoc(int IdChitietdonthuoc)
		{
			SPs.DonthuocXoaChitiet(new int?(IdChitietdonthuoc)).Execute();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00020EA7 File Offset: 0x0001F0A7
		public void Capnhatchidanchitiet(long IdChitietdonthuoc, string columnName, object _value)
		{
			new Update(KcbDonthuocChitiet.Schema).Set(columnName).EqualTo(_value).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(IdChitietdonthuoc).Execute();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00020EDB File Offset: 0x0001F0DB
		public void NoitruXoachandoan(string lstIdChandoan)
		{
			SPs.NoitruXoachandoan(lstIdChandoan).Execute();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00020EEA File Offset: 0x0001F0EA
		public void NoitruXoaDinhduong(string lstIdChandoan)
		{
			SPs.NoitruXoaDinhduong(lstIdChandoan).Execute();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00020EF9 File Offset: 0x0001F0F9
		public void XoaChitietDonthuoc(string lstIdChitietDonthuoc)
		{
			SPs.DonthuocXoaChitietNew(lstIdChitietDonthuoc).Execute();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00020F08 File Offset: 0x0001F108
		public ActionResult XoaDonthuoctaiquay(long idbenhnhan, string ma_luotkham, long iddonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(iddonthuoc).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
						new Delete().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(iddonthuoc).And(KcbDonthuoc.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
						new Delete().From(TblKedonthuocTempt.Schema).Where(TblKedonthuocTempt.Columns.IdDonthuoc).IsEqualTo(iddonthuoc).And(TblKedonthuocTempt.Columns.LoaiPhieu).IsEqualTo(LoaiPhieu.PhieuXuatKhoBenhNhan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch
			{
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00021044 File Offset: 0x0001F244
		public void XoaChitietDonthuoc(string lstIdChitietDonthuoc, int iddetail, decimal soluong)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				using (new SharedDbConnectionScope())
				{
					if (soluong > 0m)
					{
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.SoLuong).EqualTo(soluong).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(iddetail).Execute();
						new Update(TblKedonthuocTempt.Schema).Set(TblKedonthuocTempt.Columns.SoLuong).EqualTo(soluong).Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc).IsEqualTo(iddetail).Execute();
					}
					else
					{
						lstIdChitietDonthuoc = lstIdChitietDonthuoc + "," + iddetail.ToString();
					}
					SPs.DonthuocXoaChitietNew(lstIdChitietDonthuoc).Execute();
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00021158 File Offset: 0x0001F358
		public static DataTable KcbThamkhamDulieuTiemchungTheoBenhnhan(long id_benhnhan)
		{
			return SPs.KcbThamkhamDulieuTiemchungTheoBenhnhan(new long?(id_benhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00021188 File Offset: 0x0001F388
		public DataTable DmucLaychitietDonThuocMau(int ID)
		{
			return SPs.DmucLaychitietDonthuocmau(new int?(ID)).GetDataSet().Tables[0];
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000211B8 File Offset: 0x0001F3B8
		public DataTable LaythongtinDonthuoc_In(int idDonthuoc)
		{
			return SPs.DonthuocLaythongtinDein(new int?(idDonthuoc)).GetDataSet().Tables[0];
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000211E8 File Offset: 0x0001F3E8
		public DataTable LaythongtinDonthuoc_InGop(string maLuotkham)
		{
			return SPs.DonthuocLaythongtinDeingop(maLuotkham).GetDataSet().Tables[0];
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00021210 File Offset: 0x0001F410
		public DataTable Laythongtinchitietdonthuoc(long id_donthuoc)
		{
			return SPs.DonthuocLaythongtinDexem(new long?(id_donthuoc)).GetDataSet().Tables[0];
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00021240 File Offset: 0x0001F440
		public DataTable LaythongtinchitietdonthuocDeSaoChep(long id_donthuoc)
		{
			return SPs.DonthuocLaythongtinDeSaoChep(new long?(id_donthuoc)).GetDataSet().Tables[0];
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00021270 File Offset: 0x0001F470
		public DataTable LayThuoctrongkhokedon(int id_kho, string KieuThuocVT, string ma_doituong_kcb, int Dungtuyen, int Noitru, string MaKHOATHIEN)
		{
			return SPs.DonthuocLaythongtinThuoctrongkhoKedon(new int?(id_kho), KieuThuocVT, ma_doituong_kcb, new int?(Dungtuyen), new int?(Noitru), MaKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000212B0 File Offset: 0x0001F4B0
		public DataTable LayThuoctrongkho(int id_kho, int id_maloaithuoc, string KieuKho)
		{
			return SPs.ThuocTimkiemThuoctrongkho(new int?(id_kho), new int?(id_maloaithuoc), KieuKho).GetDataSet().Tables[0];
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00021850 File Offset: 0x0001FA50
		public ActionResult CapnhatChandoan(KcbChandoanKetluan objKcbChandoanKetluan)
		{
			ActionResult result;
			try
			{
				if (objKcbChandoanKetluan == null || objKcbChandoanKetluan.IdBenhnhan <= 0L || objKcbChandoanKetluan.IdKham <= 0L)
				{
					result = ActionResult.Cancel;
				}
				else
				{
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(objKcbChandoanKetluan.IdKham);
							if (objKcbChandoanKetluan.IsNew || sqlQuery.GetRecordCount() <= 0)
							{
								StoredProcedure storedProcedure = SPs.SpKcbThemmoiChandoanKetluan(new long?(objKcbChandoanKetluan.IdChandoan), new long?(objKcbChandoanKetluan.IdKham), new long?(objKcbChandoanKetluan.IdBenhnhan), objKcbChandoanKetluan.MaLuotkham, new short?(objKcbChandoanKetluan.IdBacsikham), new DateTime?(objKcbChandoanKetluan.NgayChandoan), objKcbChandoanKetluan.NguoiTao, new DateTime?(objKcbChandoanKetluan.NgayTao), objKcbChandoanKetluan.IdKhoanoitru, objKcbChandoanKetluan.IdBuonggiuong, objKcbChandoanKetluan.IdBuong, objKcbChandoanKetluan.IdGiuong, objKcbChandoanKetluan.IdPhieudieutri, new byte?(objKcbChandoanKetluan.Noitru), objKcbChandoanKetluan.IdPhongkham, objKcbChandoanKetluan.TenPhongkham, objKcbChandoanKetluan.Mach, objKcbChandoanKetluan.Nhietdo, objKcbChandoanKetluan.Huyetap, objKcbChandoanKetluan.Nhiptim, objKcbChandoanKetluan.Nhiptho, objKcbChandoanKetluan.Cannang, objKcbChandoanKetluan.Chieucao, objKcbChandoanKetluan.Nhommau, objKcbChandoanKetluan.Ketluan, objKcbChandoanKetluan.LydoSangloc, objKcbChandoanKetluan.KetquaHbsag, objKcbChandoanKetluan.ChedoDinhduong, objKcbChandoanKetluan.HuongDieutri, objKcbChandoanKetluan.SongayDieutri, objKcbChandoanKetluan.TrieuchungBandau, objKcbChandoanKetluan.Chandoan, objKcbChandoanKetluan.ChandoanKemtheo, objKcbChandoanKetluan.MabenhChinh, objKcbChandoanKetluan.MabenhPhu, objKcbChandoanKetluan.MotaBenhchinh, objKcbChandoanKetluan.IpMaytao, objKcbChandoanKetluan.TenMaytao, objKcbChandoanKetluan.PhanungSautiemchung, objKcbChandoanKetluan.KPL1, objKcbChandoanKetluan.KPL2, objKcbChandoanKetluan.KPL3, objKcbChandoanKetluan.KPL4, objKcbChandoanKetluan.KPL5, objKcbChandoanKetluan.KPL6, objKcbChandoanKetluan.KPL7, objKcbChandoanKetluan.KPL8, objKcbChandoanKetluan.KPL9, objKcbChandoanKetluan.KPL10, objKcbChandoanKetluan.KPL11, objKcbChandoanKetluan.KL1, objKcbChandoanKetluan.KL2, objKcbChandoanKetluan.KL3, objKcbChandoanKetluan.KetluanNguyennhan, objKcbChandoanKetluan.NhanXet, objKcbChandoanKetluan.ChongchidinhKhac, objKcbChandoanKetluan.SoNgayhen, objKcbChandoanKetluan.ChisoIbm, objKcbChandoanKetluan.ThilucMp, objKcbChandoanKetluan.ThilucMt, objKcbChandoanKetluan.NhanapMp, objKcbChandoanKetluan.NhanapMt);
								storedProcedure.Execute();
								objKcbChandoanKetluan.IdChandoan = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							}
							else
							{
								SPs.SpKcbCapnhatChandoanKetluan(new long?(objKcbChandoanKetluan.IdChandoan), new short?(objKcbChandoanKetluan.IdBacsikham), new DateTime?(objKcbChandoanKetluan.NgayChandoan), objKcbChandoanKetluan.NguoiSua, objKcbChandoanKetluan.NgaySua, objKcbChandoanKetluan.IdPhieudieutri, new byte?(objKcbChandoanKetluan.Noitru), objKcbChandoanKetluan.IdPhongkham, objKcbChandoanKetluan.TenPhongkham, objKcbChandoanKetluan.Mach, objKcbChandoanKetluan.Nhietdo, objKcbChandoanKetluan.Huyetap, objKcbChandoanKetluan.Nhiptim, objKcbChandoanKetluan.Nhiptho, objKcbChandoanKetluan.Cannang, objKcbChandoanKetluan.Chieucao, objKcbChandoanKetluan.Nhommau, objKcbChandoanKetluan.Ketluan, objKcbChandoanKetluan.LydoSangloc, objKcbChandoanKetluan.KetquaHbsag, objKcbChandoanKetluan.ChedoDinhduong, objKcbChandoanKetluan.HuongDieutri, objKcbChandoanKetluan.SongayDieutri, objKcbChandoanKetluan.TrieuchungBandau, objKcbChandoanKetluan.Chandoan, objKcbChandoanKetluan.ChandoanKemtheo, objKcbChandoanKetluan.MabenhChinh, objKcbChandoanKetluan.MabenhPhu, objKcbChandoanKetluan.MotaBenhchinh, objKcbChandoanKetluan.IpMaytao, objKcbChandoanKetluan.TenMaytao, objKcbChandoanKetluan.PhanungSautiemchung, objKcbChandoanKetluan.KPL1, objKcbChandoanKetluan.KPL2, objKcbChandoanKetluan.KPL3, objKcbChandoanKetluan.KPL4, objKcbChandoanKetluan.KPL5, objKcbChandoanKetluan.KPL6, objKcbChandoanKetluan.KPL7, objKcbChandoanKetluan.KPL8, objKcbChandoanKetluan.KPL9, objKcbChandoanKetluan.KPL10, objKcbChandoanKetluan.KPL11, objKcbChandoanKetluan.KL1, objKcbChandoanKetluan.KL2, objKcbChandoanKetluan.KL3, objKcbChandoanKetluan.KetluanNguyennhan, objKcbChandoanKetluan.NhanXet, objKcbChandoanKetluan.ChongchidinhKhac, objKcbChandoanKetluan.SoNgayhen, objKcbChandoanKetluan.ChisoIbm, objKcbChandoanKetluan.ThilucMp, objKcbChandoanKetluan.ThilucMt, objKcbChandoanKetluan.NhanapMp, objKcbChandoanKetluan.NhanapMt, new long?(objKcbChandoanKetluan.IdKham), new long?(objKcbChandoanKetluan.IdBenhnhan), objKcbChandoanKetluan.MaLuotkham).Execute();
							}
							DataTable source = SPs.SpKcbLaydulieuChandoanKetluanTheoluotkham(new long?(objKcbChandoanKetluan.IdBenhnhan), objKcbChandoanKetluan.MaLuotkham).GetDataSet().Tables[0];
							string[] value = (from chandoan in source.AsEnumerable()
							let y = Utility.sDbnull(chandoan["Chandoan"])
							where y != ""
							select y).ToArray<string>();
							string chandoan2 = string.Join(";", value);
							string[] value2 = (from chandoan in source.AsEnumerable()
							let y = Utility.sDbnull(chandoan["chandoan_kemtheo"])
							where y != ""
							select y).ToArray<string>();
							string text = string.Join(";", value2);
							string[] value3 = (from benhchinh in source.AsEnumerable()
							let y = Utility.sDbnull(benhchinh["mabenh_chinh"])
							where y != ""
							select y).ToArray<string>();
							string mabenhchinh = string.Join(";", value3);
							string[] value4 = (from benhphu in source.AsEnumerable()
							let y = Utility.sDbnull(benhphu["mabenh_phu"])
							where y != ""
							select y).ToArray<string>();
							string mabenhphu = string.Join(";", value4);
							SPs.SpKcbCapnhatMabenhChoLuotkham(new long?(objKcbChandoanKetluan.IdBenhnhan), objKcbChandoanKetluan.MaLuotkham, mabenhchinh, mabenhphu, chandoan2, new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
						}
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chuẩn đoán cho bệnh nhân {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00021F40 File Offset: 0x00020140
		public ActionResult ThemDonThuoc(KcbDanhsachBenhnhan objBenhnhan, KcbLuotkham objLuotkham, KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDonthuocChitiet, ref long p_intIdDonthuoc, ref Dictionary<long, long> lstChitietDonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objBenhnhan.Save();
						if (objBenhnhan != null)
						{
							objLuotkham.IdBenhnhan = objBenhnhan.IdBenhnhan;
							StoredProcedure storedProcedure = SPs.SpKcbThemmoiLuotkham(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objLuotkham.NgayTiepdon), objLuotkham.NguoiTiepdon, new int?(objLuotkham.Tuoi), new byte?(objLuotkham.LoaiTuoi), new short?(objLuotkham.IdDoituongKcb), objLuotkham.MadoituongGia, objLuotkham.MaDoituongKcb, objLuotkham.IdLoaidoituongKcb, objLuotkham.PtramBhytGoc, objLuotkham.PtramBhyt, objLuotkham.MatheBhyt, objLuotkham.NgaybatdauBhyt, objLuotkham.NgayketthucBhyt, objLuotkham.NoicapBhyt, objLuotkham.MaNoicapBhyt, objLuotkham.MaDoituongBhyt, objLuotkham.MaQuyenloi, objLuotkham.NoiDongtrusoKcbbd, objLuotkham.MaKcbbd, objLuotkham.DungTuyen, objLuotkham.Cmt, objLuotkham.LuongCoban, objLuotkham.TrangthaiCapcuu, objLuotkham.TrieuChung, new byte?(objLuotkham.HienthiBaocao), objLuotkham.IdKhoatiepnhan, objLuotkham.SolanKham, objLuotkham.SttKham, objLuotkham.Noitru, objLuotkham.MaKhoaThuchien, objLuotkham.DiaChi, objLuotkham.DiachiBhyt, objLuotkham.IdBenhvienDen, objLuotkham.TthaiChuyenden, objLuotkham.ChandoanChuyenden, objLuotkham.TrangthaiNgoaitru, new byte?(objLuotkham.TrangthaiNoitru), new byte?(objLuotkham.Locked), objLuotkham.TthaiThopNoitru, objLuotkham.TthaiThanhtoannoitru, objLuotkham.NoiGioithieu, objLuotkham.Email, objLuotkham.NhomBenhnhan, objLuotkham.GiayBhyt, objLuotkham.NgayDu5nam, objLuotkham.MadtuongSinhsong, objLuotkham.IpMaytao, objLuotkham.TenMaytao, objLuotkham.IdLichsuDoituongKcb, objLuotkham.CachTao, objLuotkham.KieuKham, objLuotkham.MotaThem, new DateTime?(objLuotkham.NgayTao), objLuotkham.NguoiTao, objLuotkham.LastActionName, objLuotkham.SoBenhAn);
							storedProcedure.Execute();
							DataTable dataTable = SPs.SpKcbKiemtraTrungMaLuotkham(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham).GetDataSet().Tables[0];
							if (dataTable != null && dataTable.Rows.Count > 0)
							{
								this.log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
								string text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((objBenhnhan.KieuBenhnhan == 0) ? 0 : 1);
								SPs.SpKcbCapnhatLuotkhamMaluotkham(text, objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan)).Execute();
								this.log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
								objLuotkham.MaLuotkham = text;
							}
							SPs.SpKcbCapnhatDmucLuotkham(objLuotkham.MaLuotkham, new byte?((objBenhnhan.KieuBenhnhan == 0) ? 0 : 1), new byte?(1), new byte?(2), globalVariables.UserName).Execute();
							if (objDonthuoc.NgayKedon <= Convert.ToDateTime("01/01/1900"))
							{
								objDonthuoc.NgayKedon = globalVariables.SysDate;
							}
							objDonthuoc.IdBenhnhan = new long?(objBenhnhan.IdBenhnhan);
							objDonthuoc.MaLuotkham = objLuotkham.MaLuotkham;
							objDonthuoc.IdKham = new long?(-1L);
							objDonthuoc.IsNew = true;
							objDonthuoc.TenDonthuoc = "";
							objDonthuoc.Save();
							p_intIdDonthuoc = objDonthuoc.IdDonthuoc;
							foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDonthuocChitiet)
							{
								kcbDonthuocChitiet.IdKham = objDonthuoc.IdKham;
								kcbDonthuocChitiet.MaLuotkham = objDonthuoc.MaLuotkham;
								kcbDonthuocChitiet.IdBenhnhan = objDonthuoc.IdBenhnhan;
								kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
								StoredProcedure storedProcedure2 = SPs.SpKcbThemmoiChitietDonthuoc(new long?(kcbDonthuocChitiet.IdChitietdonthuoc), new long?(kcbDonthuocChitiet.IdDonthuoc), kcbDonthuocChitiet.IdDonthuocChuyengoi, kcbDonthuocChitiet.IdBenhnhan, kcbDonthuocChitiet.MaLuotkham, kcbDonthuocChitiet.IdKham, kcbDonthuocChitiet.IdKho, new int?(kcbDonthuocChitiet.IdThuoc), new DateTime?(kcbDonthuocChitiet.NgayHethan), new decimal?(kcbDonthuocChitiet.SoLuong), kcbDonthuocChitiet.SluongMua, kcbDonthuocChitiet.SluongLinh, new decimal?(kcbDonthuocChitiet.DonGia), kcbDonthuocChitiet.IdThuockho, kcbDonthuocChitiet.NgayNhap, kcbDonthuocChitiet.GiaNhap, kcbDonthuocChitiet.GiaBan, kcbDonthuocChitiet.GiaBhyt, kcbDonthuocChitiet.SoLo, kcbDonthuocChitiet.Vat, kcbDonthuocChitiet.MaNhacungcap, kcbDonthuocChitiet.PhuThu, kcbDonthuocChitiet.PhuthuDungtuyen, kcbDonthuocChitiet.PhuthuTraituyen, kcbDonthuocChitiet.MotaThem, kcbDonthuocChitiet.SoluongHuy, kcbDonthuocChitiet.TrangthaiHuy, kcbDonthuocChitiet.NguoiHuy, kcbDonthuocChitiet.NgayHuy, kcbDonthuocChitiet.TuTuc, kcbDonthuocChitiet.TrangThai, kcbDonthuocChitiet.TrangthaiTonghop, kcbDonthuocChitiet.NgayXacnhan, kcbDonthuocChitiet.TrangthaiBhyt, kcbDonthuocChitiet.SttIn, kcbDonthuocChitiet.MadoituongGia, kcbDonthuocChitiet.PtramBhytGoc, kcbDonthuocChitiet.PtramBhyt, kcbDonthuocChitiet.BhytChitra, kcbDonthuocChitiet.BnhanChitra, kcbDonthuocChitiet.MaDoituongKcb, kcbDonthuocChitiet.IdThanhtoan, kcbDonthuocChitiet.TrangthaiThanhtoan, kcbDonthuocChitiet.NgayThanhtoan, kcbDonthuocChitiet.CachDung, kcbDonthuocChitiet.ChidanThem, kcbDonthuocChitiet.DonviTinh, kcbDonthuocChitiet.SolanDung, kcbDonthuocChitiet.SoluongDung, kcbDonthuocChitiet.TrangthaiChuyen, kcbDonthuocChitiet.NgayTao, kcbDonthuocChitiet.NguoiTao, kcbDonthuocChitiet.TileChietkhau, kcbDonthuocChitiet.TienChietkhau, kcbDonthuocChitiet.KieuChietkhau, kcbDonthuocChitiet.IdGoi, kcbDonthuocChitiet.TrongGoi, kcbDonthuocChitiet.KieuBiendong, kcbDonthuocChitiet.NguonThanhtoan, kcbDonthuocChitiet.IpMaytao, kcbDonthuocChitiet.TenMaytao, kcbDonthuocChitiet.DaDung, kcbDonthuocChitiet.LydoTiemchung, kcbDonthuocChitiet.NguoiTiem, kcbDonthuocChitiet.VitriTiem, kcbDonthuocChitiet.MuiThu, kcbDonthuocChitiet.NgayhenMuiketiep, kcbDonthuocChitiet.PhanungSautiem, kcbDonthuocChitiet.Xutri, kcbDonthuocChitiet.KetluanNguyennhan, kcbDonthuocChitiet.KetQua, kcbDonthuocChitiet.NgaySudung, kcbDonthuocChitiet.SoDky, kcbDonthuocChitiet.SoQdinhthau, new DateTime?(objDonthuoc.NgayKedon));
								storedProcedure2.Execute();
								kcbDonthuocChitiet.IdChitietdonthuoc = Utility.Int64Dbnull(storedProcedure2.OutputValues[0]);
								if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
								{
									lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
								}
								SPs.KcbTblKedonthuocTemptInsert(new long?(kcbDonthuocChitiet.IdChitietdonthuoc), new long?(kcbDonthuocChitiet.IdDonthuoc), kcbDonthuocChitiet.IdKho, new int?(kcbDonthuocChitiet.IdThuoc), kcbDonthuocChitiet.IdThuockho, new byte?(0), new DateTime?(globalVariables.SysDate), new decimal?(kcbDonthuocChitiet.SoLuong), new short?(Utility.Int16Dbnull(LoaiPhieu.PhieuXuatKhoBenhNhan))).Execute();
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
				this.log.Error(string.Format("Loi khi them moi don thuoc {0}", ex.Message));
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000226B4 File Offset: 0x000208B4
		public ActionResult ThemDonThuoc(KcbLuotkham objLuotkham, KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDonthuocChitiet, KcbChandoanKetluan _KcbChandoanKetluan, ref long p_intIdDonthuoc, ref Dictionary<long, long> lstChitietDonthuoc)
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
							this.log.Trace("4. Bat dau luu thuoc vao CSDL");
							if (objDonthuoc.NgayKedon <= Convert.ToDateTime("01/01/1900"))
							{
								objDonthuoc.NgayKedon = globalVariables.SysDate;
							}
							objDonthuoc.IsNew = true;
							objDonthuoc.TenDonthuoc = THU_VIEN_CHUNG.TaoTenDonthuoc(objLuotkham.MaLuotkham, Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1));
							StoredProcedure storedProcedure = SPs.SpKcbThemmoiDonthuoc(new long?(objDonthuoc.IdDonthuoc), objDonthuoc.IdPhieudieutri, objDonthuoc.IdKhoadieutri, objDonthuoc.IdDonthuocthaythe, objDonthuoc.IdKham, objDonthuoc.IdBenhnhan, objDonthuoc.MaLuotkham, new DateTime?(objDonthuoc.NgayKedon), objDonthuoc.IdBacsiChidinh, new byte?(objDonthuoc.TrangThai), objDonthuoc.TthaiTonghop, new byte?(objDonthuoc.TrangthaiThanhtoan), objDonthuoc.NgayThanhtoan, objDonthuoc.IdGoi, objDonthuoc.TrongGoi, objDonthuoc.NguoiTao, new DateTime?(objDonthuoc.NgayTao), objDonthuoc.MotaThem, objDonthuoc.TenDonthuoc, objDonthuoc.MaDoituongKcb, objDonthuoc.Noitru, objDonthuoc.KieuDonthuoc, objDonthuoc.IdPhongkham, objDonthuoc.IdBuongGiuong, objDonthuoc.IdBuongNoitru, objDonthuoc.IdGiuongNoitru, objDonthuoc.LoidanBacsi, objDonthuoc.NgayTaikham, objDonthuoc.TaiKham, objDonthuoc.MaKhoaThuchien, objDonthuoc.NgayCapphat, objDonthuoc.KieuThuocvattu, objDonthuoc.NgayChot, objDonthuoc.IdChot, objDonthuoc.NgayHuychot, objDonthuoc.NguoiHuychot, objDonthuoc.LydoHuychot, objDonthuoc.NgayHuyxacnhan, objDonthuoc.NguoiHuyxacnhan, objDonthuoc.LydoHuyxacnhan, objDonthuoc.NgayXacnhan, objDonthuoc.NguoiXacnhan, objDonthuoc.IdLichsuDoituongKcb, objDonthuoc.MatheBhyt, objDonthuoc.IpMaytao, objDonthuoc.TenMaytao, objDonthuoc.LastActionName);
							storedProcedure.Execute();
							objDonthuoc.IdDonthuoc = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
							this.log.Trace("4.1 Da luu don thuoc CSDL");
							SPs.SpKcbCapnhatBacsiKham(objDonthuoc.IdKham, objDonthuoc.IdBacsiChidinh, new byte?(0)).Execute();
							this.log.Trace("4.2 Cap nhat bac si kham = BS ke don");
							if (!Utility.Byte2Bool(objDonthuoc.Noitru))
							{
								this.CapnhatChandoan(_KcbChandoanKetluan);
							}
							this.log.Trace("4.3 Da luu chan doan ket luan");
							p_intIdDonthuoc = objDonthuoc.IdDonthuoc;
							decimal ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
							bool obj = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_TUDONGDANHDAU_TRANGTHAISUDUNG", "0", false) == "1";
							foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDonthuocChitiet)
							{
								kcbDonthuocChitiet.IdKham = objDonthuoc.IdKham;
								kcbDonthuocChitiet.MaLuotkham = objDonthuoc.MaLuotkham;
								kcbDonthuocChitiet.IdBenhnhan = objDonthuoc.IdBenhnhan;
								kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
								kcbDonthuocChitiet.NgaySudung = new DateTime?(objDonthuoc.NgayKedon);
								kcbDonthuocChitiet.DaDung = new byte?(Utility.Bool2byte(obj));
								this.ThemChitiet(objDonthuoc, kcbDonthuocChitiet, ptramBhyt, objLuotkham);
								if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
								{
									lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
								}
							}
							this.log.Trace("4.4 Da luu xong chi tiet don thuoc");
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh luu don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00022AD0 File Offset: 0x00020CD0
		public void ThemChitiet(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet objDonthuocChitiet, decimal ptramBhyt, KcbLuotkham objLuotkham)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					byte value;
					if (!THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
					{
						value = 0;
						objDonthuocChitiet.TuTuc = new byte?(0);
					}
					else
					{
						value = (globalVariables.gv_blnApdungChedoDuyetBHYT ? 0 : 1);
					}
					objDonthuocChitiet.TrangthaiBhyt = new byte?(value);
					objDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
					StoredProcedure storedProcedure = SPs.SpKcbThemmoiChitietDonthuoc(new long?(objDonthuocChitiet.IdChitietdonthuoc), new long?(objDonthuocChitiet.IdDonthuoc), objDonthuocChitiet.IdDonthuocChuyengoi, objDonthuocChitiet.IdBenhnhan, objDonthuocChitiet.MaLuotkham, objDonthuocChitiet.IdKham, objDonthuocChitiet.IdKho, new int?(objDonthuocChitiet.IdThuoc), new DateTime?(objDonthuocChitiet.NgayHethan), new decimal?(objDonthuocChitiet.SoLuong), objDonthuocChitiet.SluongMua, objDonthuocChitiet.SluongLinh, new decimal?(objDonthuocChitiet.DonGia), objDonthuocChitiet.IdThuockho, objDonthuocChitiet.NgayNhap, objDonthuocChitiet.GiaNhap, objDonthuocChitiet.GiaBan, objDonthuocChitiet.GiaBhyt, objDonthuocChitiet.SoLo, objDonthuocChitiet.Vat, objDonthuocChitiet.MaNhacungcap, objDonthuocChitiet.PhuThu, objDonthuocChitiet.PhuthuDungtuyen, objDonthuocChitiet.PhuthuTraituyen, objDonthuocChitiet.MotaThem, objDonthuocChitiet.SoluongHuy, objDonthuocChitiet.TrangthaiHuy, objDonthuocChitiet.NguoiHuy, objDonthuocChitiet.NgayHuy, objDonthuocChitiet.TuTuc, objDonthuocChitiet.TrangThai, objDonthuocChitiet.TrangthaiTonghop, objDonthuocChitiet.NgayXacnhan, objDonthuocChitiet.TrangthaiBhyt, objDonthuocChitiet.SttIn, objDonthuocChitiet.MadoituongGia, objDonthuocChitiet.PtramBhytGoc, objDonthuocChitiet.PtramBhyt, objDonthuocChitiet.BhytChitra, objDonthuocChitiet.BnhanChitra, objDonthuocChitiet.MaDoituongKcb, objDonthuocChitiet.IdThanhtoan, objDonthuocChitiet.TrangthaiThanhtoan, objDonthuocChitiet.NgayThanhtoan, objDonthuocChitiet.CachDung, objDonthuocChitiet.ChidanThem, objDonthuocChitiet.DonviTinh, objDonthuocChitiet.SolanDung, objDonthuocChitiet.SoluongDung, objDonthuocChitiet.TrangthaiChuyen, objDonthuocChitiet.NgayTao, objDonthuocChitiet.NguoiTao, objDonthuocChitiet.TileChietkhau, objDonthuocChitiet.TienChietkhau, objDonthuocChitiet.KieuChietkhau, objDonthuocChitiet.IdGoi, objDonthuocChitiet.TrongGoi, objDonthuocChitiet.KieuBiendong, objDonthuocChitiet.NguonThanhtoan, objDonthuocChitiet.IpMaytao, objDonthuocChitiet.TenMaytao, objDonthuocChitiet.DaDung, objDonthuocChitiet.LydoTiemchung, objDonthuocChitiet.NguoiTiem, objDonthuocChitiet.VitriTiem, objDonthuocChitiet.MuiThu, objDonthuocChitiet.NgayhenMuiketiep, objDonthuocChitiet.PhanungSautiem, objDonthuocChitiet.Xutri, objDonthuocChitiet.KetluanNguyennhan, objDonthuocChitiet.KetQua, objDonthuocChitiet.NgaySudung, objDonthuocChitiet.SoDky, objDonthuocChitiet.SoQdinhthau, new DateTime?(objDonthuoc.NgayKedon));
					storedProcedure.Execute();
					objDonthuocChitiet.IdChitietdonthuoc = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
					transactionScope.Complete();
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chi tiet luu don thuoc {0}", argument);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00022DBC File Offset: 0x00020FBC
		public void ThemChitietTaiQuay(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet objDonthuocChitiet, decimal ptramBhyt, KcbLuotkham objLuotkham)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					objDonthuocChitiet.TrangthaiBhyt = new byte?(0);
					objDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
					StoredProcedure storedProcedure = SPs.SpKcbThemmoiChitietDonthuoc(new long?(objDonthuocChitiet.IdChitietdonthuoc), new long?(objDonthuocChitiet.IdDonthuoc), objDonthuocChitiet.IdDonthuocChuyengoi, objDonthuocChitiet.IdBenhnhan, objDonthuocChitiet.MaLuotkham, objDonthuocChitiet.IdKham, objDonthuocChitiet.IdKho, new int?(objDonthuocChitiet.IdThuoc), new DateTime?(objDonthuocChitiet.NgayHethan), new decimal?(objDonthuocChitiet.SoLuong), objDonthuocChitiet.SluongMua, objDonthuocChitiet.SluongLinh, new decimal?(objDonthuocChitiet.DonGia), objDonthuocChitiet.IdThuockho, objDonthuocChitiet.NgayNhap, objDonthuocChitiet.GiaNhap, objDonthuocChitiet.GiaBan, objDonthuocChitiet.GiaBhyt, objDonthuocChitiet.SoLo, objDonthuocChitiet.Vat, objDonthuocChitiet.MaNhacungcap, objDonthuocChitiet.PhuThu, objDonthuocChitiet.PhuthuDungtuyen, objDonthuocChitiet.PhuthuTraituyen, objDonthuocChitiet.MotaThem, objDonthuocChitiet.SoluongHuy, objDonthuocChitiet.TrangthaiHuy, objDonthuocChitiet.NguoiHuy, objDonthuocChitiet.NgayHuy, objDonthuocChitiet.TuTuc, objDonthuocChitiet.TrangThai, objDonthuocChitiet.TrangthaiTonghop, objDonthuocChitiet.NgayXacnhan, objDonthuocChitiet.TrangthaiBhyt, objDonthuocChitiet.SttIn, objDonthuocChitiet.MadoituongGia, objDonthuocChitiet.PtramBhytGoc, objDonthuocChitiet.PtramBhyt, objDonthuocChitiet.BhytChitra, objDonthuocChitiet.BnhanChitra, objDonthuocChitiet.MaDoituongKcb, objDonthuocChitiet.IdThanhtoan, objDonthuocChitiet.TrangthaiThanhtoan, objDonthuocChitiet.NgayThanhtoan, objDonthuocChitiet.CachDung, objDonthuocChitiet.ChidanThem, objDonthuocChitiet.DonviTinh, objDonthuocChitiet.SolanDung, objDonthuocChitiet.SoluongDung, objDonthuocChitiet.TrangthaiChuyen, objDonthuocChitiet.NgayTao, objDonthuocChitiet.NguoiTao, objDonthuocChitiet.TileChietkhau, objDonthuocChitiet.TienChietkhau, objDonthuocChitiet.KieuChietkhau, objDonthuocChitiet.IdGoi, objDonthuocChitiet.TrongGoi, objDonthuocChitiet.KieuBiendong, objDonthuocChitiet.NguonThanhtoan, objDonthuocChitiet.IpMaytao, objDonthuocChitiet.TenMaytao, objDonthuocChitiet.DaDung, objDonthuocChitiet.LydoTiemchung, objDonthuocChitiet.NguoiTiem, objDonthuocChitiet.VitriTiem, objDonthuocChitiet.MuiThu, objDonthuocChitiet.NgayhenMuiketiep, objDonthuocChitiet.PhanungSautiem, objDonthuocChitiet.Xutri, objDonthuocChitiet.KetluanNguyennhan, objDonthuocChitiet.KetQua, objDonthuocChitiet.NgaySudung, objDonthuocChitiet.SoDky, objDonthuocChitiet.SoQdinhthau, new DateTime?(objDonthuoc.NgayKedon));
					storedProcedure.Execute();
					objDonthuocChitiet.IdChitietdonthuoc = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
					transactionScope.Complete();
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chi tiet luu don thuoc {0}", argument);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00023060 File Offset: 0x00021260
		private void UpdatePatientInfo(KcbDanhsachBenhnhan objKcbDanhsachBenhnhan)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				new Update(KcbDanhsachBenhnhan.Schema).Set(KcbDanhsachBenhnhan.Columns.TenBenhnhan).EqualTo(objKcbDanhsachBenhnhan.TenBenhnhan).Set(KcbDanhsachBenhnhan.Columns.GioiTinh).EqualTo(objKcbDanhsachBenhnhan.GioiTinh).Set(KcbDanhsachBenhnhan.Columns.IdGioitinh).EqualTo(objKcbDanhsachBenhnhan.IdGioitinh).Set(KcbDanhsachBenhnhan.Columns.DiachiBhyt).EqualTo(objKcbDanhsachBenhnhan.DiachiBhyt).Set(KcbDanhsachBenhnhan.Columns.DiaChi).EqualTo(objKcbDanhsachBenhnhan.DiaChi).Set(KcbDanhsachBenhnhan.Columns.NamSinh).EqualTo(objKcbDanhsachBenhnhan.NamSinh).Set(KcbDanhsachBenhnhan.Columns.NgheNghiep).EqualTo(objKcbDanhsachBenhnhan.NgheNghiep).Set(KcbDanhsachBenhnhan.Columns.Email).EqualTo(objKcbDanhsachBenhnhan.Email).Set(KcbDanhsachBenhnhan.Columns.MaQuocgia).EqualTo(objKcbDanhsachBenhnhan.MaQuocgia).Set(KcbDanhsachBenhnhan.Columns.MaTinhThanhpho).EqualTo(objKcbDanhsachBenhnhan.MaTinhThanhpho).Set(KcbDanhsachBenhnhan.Columns.MaQuanhuyen).EqualTo(objKcbDanhsachBenhnhan.MaQuanhuyen).Set(KcbDanhsachBenhnhan.Columns.DienThoai).EqualTo(objKcbDanhsachBenhnhan.DienThoai).Set(KcbDanhsachBenhnhan.Columns.CoQuan).EqualTo(objKcbDanhsachBenhnhan.CoQuan).Set(KcbDanhsachBenhnhan.Columns.NgaySinh).EqualTo(objKcbDanhsachBenhnhan.NgaySinh).Set(KcbDanhsachBenhnhan.Columns.Cmt).EqualTo(objKcbDanhsachBenhnhan.Cmt).Set(KcbDanhsachBenhnhan.Columns.NgayTiepdon).EqualTo(objKcbDanhsachBenhnhan.NgayTiepdon).Set(KcbDanhsachBenhnhan.Columns.NgaySua).EqualTo(objKcbDanhsachBenhnhan.NgaySua).Set(KcbDanhsachBenhnhan.Columns.NguoiSua).EqualTo(objKcbDanhsachBenhnhan.NguoiSua).Set(KcbDanhsachBenhnhan.Columns.DanToc).EqualTo(objKcbDanhsachBenhnhan.DanToc).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(objKcbDanhsachBenhnhan.IdBenhnhan).Execute();
				transactionScope.Complete();
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00023284 File Offset: 0x00021484
		public ActionResult CapnhatDonthuoc(KcbDanhsachBenhnhan objBenhnhan, KcbLuotkham objLuotkham, KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDonthuocChitiet, ref long p_intIdDonthuoc, ref Dictionary<long, long> lstChitietDonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(objBenhnhan.IdBenhnhan);
						if (sqlQuery.GetRecordCount() > 0)
						{
							this.UpdatePatientInfo(objBenhnhan);
						}
						if (objLuotkham != null)
						{
							objDonthuoc.MaLuotkham = objLuotkham.MaLuotkham;
							objDonthuoc.IdBenhnhan = new long?(objLuotkham.IdBenhnhan);
						}
						p_intIdDonthuoc = objDonthuoc.IdDonthuoc;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayKedon).EqualTo(objDonthuoc.NgayKedon).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
						decimal ptramBhyt = Utility.DecimaltoDbnull(0, 0);
						bool obj = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_TUDONGDANHDAU_TRANGTHAISUDUNG", "0", false) == "1";
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDonthuocChitiet)
						{
							if (kcbDonthuocChitiet != null)
							{
								kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
								if (kcbDonthuocChitiet.IdChitietdonthuoc == -1L)
								{
									kcbDonthuocChitiet.IdKham = objDonthuoc.IdKham;
									kcbDonthuocChitiet.SluongLinh = new decimal?(0m);
									kcbDonthuocChitiet.TrangThai = new byte?(0);
									kcbDonthuocChitiet.IdThanhtoan = new int?(-1);
									kcbDonthuocChitiet.MaLuotkham = objDonthuoc.MaLuotkham;
									kcbDonthuocChitiet.IdBenhnhan = objDonthuoc.IdBenhnhan;
									kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
									kcbDonthuocChitiet.CachDung = kcbDonthuocChitiet.MotaThem;
									kcbDonthuocChitiet.DaDung = new byte?(Utility.Bool2byte(obj));
									this.ThemChitietTaiQuay(objDonthuoc, kcbDonthuocChitiet, ptramBhyt, objLuotkham);
									if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
									{
										lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
									}
								}
								else
								{
									if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
									{
										lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
									}
									SPs.SpKcbCapnhatChitietDonthuoc(new long?(kcbDonthuocChitiet.IdChitietdonthuoc), new decimal?(kcbDonthuocChitiet.SoLuong), kcbDonthuocChitiet.NgaySua, kcbDonthuocChitiet.NguoiSua, kcbDonthuocChitiet.IpMaysua, kcbDonthuocChitiet.TenMaysua).Execute();
								}
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh luu don thuoc", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00023614 File Offset: 0x00021814
		public ActionResult CapnhatDonthuoc(KcbLuotkham objLuotkham, KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDonthuocChitiet, KcbChandoanKetluan _KcbChandoanKetluan, ref long p_intIdDonthuoc, ref Dictionary<long, long> lstChitietDonthuoc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						this.log.Trace("4. Bat dau cap nhat don thuoc");
						p_intIdDonthuoc = objDonthuoc.IdDonthuoc;
						SPs.SpKcbCapnhatDonthuoc(new long?(objDonthuoc.IdDonthuoc), globalVariables.UserName, new DateTime?(globalVariables.SysDate), objDonthuoc.LoidanBacsi, objDonthuoc.NgayTaikham, objDonthuoc.TaiKham, objDonthuoc.IpMaysua, objDonthuoc.TenMaysua, new DateTime?(objDonthuoc.NgayKedon)).Execute();
						this.log.Trace("4.1 Da cap nhat don thuoc");
						if (Utility.Int32Dbnull(objDonthuoc.IdKham) > 0)
						{
							SPs.SpKcbCapnhatBacsiKham(objDonthuoc.IdKham, objDonthuoc.IdBacsiChidinh, new byte?(0)).Execute();
							this.log.Trace("4.2 Da cap nhat BS kham=BS ke don");
						}
						decimal ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDonthuocChitiet)
						{
							kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
						}
						if (objLuotkham.TrangthaiNoitru <= 0)
						{
							this.CapnhatChandoan(_KcbChandoanKetluan);
						}
						this.log.Trace("4.3 Da cap nhat thong tin chan doan ket luan");
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDonthuocChitiet)
						{
							if (kcbDonthuocChitiet.IdChitietdonthuoc == -1L)
							{
								kcbDonthuocChitiet.IdKham = objDonthuoc.IdKham;
								kcbDonthuocChitiet.IsNew = true;
								kcbDonthuocChitiet.SluongLinh = new decimal?(0m);
								kcbDonthuocChitiet.TrangThai = new byte?(0);
								kcbDonthuocChitiet.IdThanhtoan = new int?(-1);
								kcbDonthuocChitiet.MaLuotkham = objDonthuoc.MaLuotkham;
								kcbDonthuocChitiet.IdBenhnhan = objDonthuoc.IdBenhnhan;
								kcbDonthuocChitiet.IdDonthuoc = objDonthuoc.IdDonthuoc;
								kcbDonthuocChitiet.CachDung = kcbDonthuocChitiet.MotaThem;
								this.ThemChitiet(objDonthuoc, kcbDonthuocChitiet, ptramBhyt, objLuotkham);
								if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
								{
									lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
								}
							}
							else
							{
								if (!lstChitietDonthuoc.ContainsKey(kcbDonthuocChitiet.IdThuockho.Value))
								{
									lstChitietDonthuoc.Add(kcbDonthuocChitiet.IdThuockho.Value, kcbDonthuocChitiet.IdChitietdonthuoc);
								}
								SPs.SpKcbCapnhatChitietDonthuoc(new long?(kcbDonthuocChitiet.IdChitietdonthuoc), new decimal?(kcbDonthuocChitiet.SoLuong), kcbDonthuocChitiet.NgaySua, kcbDonthuocChitiet.NguoiSua, kcbDonthuocChitiet.IpMaysua, kcbDonthuocChitiet.TenMaysua).Execute();
							}
						}
						this.log.Trace("4.4 Da cap nhat xong chi tiet don thuoc");
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error(string.Format("Loi khi cap nhat don thuoc {0}", ex.Message));
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00023998 File Offset: 0x00021B98
		public ActionResult CapnhatChitiet(long id_chitiet, decimal PtramBHYT, byte tu_tuc)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(id_chitiet);
						if (kcbDonthuocChitiet != null)
						{
							if (tu_tuc == 1)
							{
								kcbDonthuocChitiet.BhytChitra = new decimal?(0m);
								kcbDonthuocChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0));
								kcbDonthuocChitiet.PtramBhyt = new decimal?(0m);
							}
							else
							{
								kcbDonthuocChitiet.BhytChitra = new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia) * Utility.DecimaltoDbnull(PtramBHYT) / 100m);
								kcbDonthuocChitiet.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia, 0) - Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra, 0));
								kcbDonthuocChitiet.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(PtramBHYT));
							}
							kcbDonthuocChitiet.IsNew = false;
							kcbDonthuocChitiet.MarkOld();
							kcbDonthuocChitiet.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh luu don thuoc", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00023B68 File Offset: 0x00021D68
		public ActionResult CapnhatnhomDonThuocMau(DmucDonthuocmau objNhom, List<DmucDonthuocmauChitiet> lstChitiet)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objNhom.Save();
						foreach (DmucDonthuocmauChitiet dmucDonthuocmauChitiet in lstChitiet)
						{
							dmucDonthuocmauChitiet.IdNhom = objNhom.Id;
							if (Utility.Int32Dbnull(dmucDonthuocmauChitiet.SoLuong) <= 0)
							{
								dmucDonthuocmauChitiet.SoLuong = new decimal?(1m);
							}
							if (dmucDonthuocmauChitiet.IdChitiet <= 0)
							{
								dmucDonthuocmauChitiet.IsNew = true;
								dmucDonthuocmauChitiet.Save();
							}
							else
							{
								dmucDonthuocmauChitiet.MarkOld();
								dmucDonthuocmauChitiet.IsNew = false;
								dmucDonthuocmauChitiet.Save();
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

		// Token: 0x060001E2 RID: 482 RVA: 0x00023CBC File Offset: 0x00021EBC
		public ActionResult ThemnhomDonThuocMau(DmucDonthuocmau objNhom, List<DmucDonthuocmauChitiet> lstChitiet)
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
							foreach (DmucDonthuocmauChitiet dmucDonthuocmauChitiet in lstChitiet)
							{
								dmucDonthuocmauChitiet.IdNhom = objNhom.Id;
								if (Utility.Int32Dbnull(dmucDonthuocmauChitiet.SoLuong) <= 0)
								{
									dmucDonthuocmauChitiet.SoLuong = new decimal?(1m);
								}
								if (dmucDonthuocmauChitiet.IdChitiet <= 0)
								{
									dmucDonthuocmauChitiet.IsNew = true;
									dmucDonthuocmauChitiet.Save();
								}
								else
								{
									dmucDonthuocmauChitiet.MarkOld();
									dmucDonthuocmauChitiet.IsNew = false;
									dmucDonthuocmauChitiet.Save();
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

		// Token: 0x04000038 RID: 56
		private Logger log;
	}
}
