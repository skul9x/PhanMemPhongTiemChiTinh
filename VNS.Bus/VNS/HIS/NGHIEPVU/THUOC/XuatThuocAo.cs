using System;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x02000030 RID: 48
	public class XuatThuocAo
	{
		// Token: 0x06000327 RID: 807 RVA: 0x000476AC File Offset: 0x000458AC
		public XuatThuocAo()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000476C4 File Offset: 0x000458C4
		public ActionResult XacNhanPhieuHuy_thanhly_thuoc(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string errorMessage = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						objPhieuNhap.NgayXacnhan = new DateTime?(ngayxacnhan);
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							ActionResult actionResult = this.Kiemtrathuocxacnhan(objPhieuNhap, tphieuNhapxuatthuocChitiet, ref errMsg);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
							short? idKhoxuat = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocXuatkho((idKhoxuat != null) ? new int?((int)idKhoxuat.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								GiaBhyt = tphieuNhapxuatthuocChitiet.GiaBhyt,
								GiaBhytCu = tphieuNhapxuatthuocChitiet.GiaBhytCu,
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								PhuThu = new decimal?(0m),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								IdThuockho = new long?((long)Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdChuyen)),
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								MaLoaiphieu = objPhieuNhap.LoaiPhieu,
								TenLoaiphieu = objPhieuNhap.TenLoaiphieu,
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IsNew = true
							}.Save();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(ngayxacnhan).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xác nhận phiếu ", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00047CB4 File Offset: 0x00045EB4
		public ActionResult HuyXacNhanPhieuHuy_thanhly_Thuoc(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							long num = -1L;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? idKhoxuat = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (idKhoxuat != null) ? new int?((int)idKhoxuat.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(num), new long?(num), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							if (num != tphieuNhapxuatthuocChitiet.IdThuockho)
							{
								new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							}
						}
						new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi hủy xác nhận phiếu ", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00048054 File Offset: 0x00046254
		public ActionResult XacNhanPhieuXuatKho(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string errorMessage = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						objPhieuNhap.NgayXacnhan = new DateTime?(ngayxacnhan);
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							ActionResult actionResult = this.Kiemtrathuocxacnhan(objPhieuNhap, tphieuNhapxuatthuocChitiet, ref errMsg);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
							long num = -1L;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?(num), new DateTime?(ngayxacnhan), tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							num2 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							tphieuNhapxuatthuocChitiet.IdThuockho = new long?(num);
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								IdChuyen = tphieuNhapxuatthuocChitiet.IdChuyen,
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								GiaBhytCu = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhytCu)),
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								QuayThuoc = new byte?(0),
								ThuocVay = new byte?(0),
								PhuThu = new decimal?(0m),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								IdThuockho = new long?((long)Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuockho)),
								Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								MaLoaiphieu = new byte?(1),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapKho),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IsNew = true
							}.Save();
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								GiaBhytCu = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhytCu)),
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								QuayThuoc = new byte?(0),
								ThuocVay = new byte?(0),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								PhuThu = new decimal?(0m),
								IdChuyen = new long?(-1L),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								IdThuockho = new long?((long)Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdChuyen)),
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								MaLoaiphieu = new byte?(14),
								TenLoaiphieu = Utility.TenLoaiPhieu((LoaiPhieu)14),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IsNew = true
							}.Save();
							new Delete().From(TblKedonthuocTempt.Schema).Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TblKedonthuocTempt.Columns.LoaiPhieu).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(ngayxacnhan).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xác nhận phiếu xuất kho", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00048B10 File Offset: 0x00046D10
		public ActionResult XacnhanPhieuTrathuocNhacungcap(TPhieuNhapxuatthuoc objPhieuNhap)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string text = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
							tbiendongThuoc.IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu));
							tbiendongThuoc.IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet));
							tbiendongThuoc.MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu);
							tbiendongThuoc.DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia));
							tbiendongThuoc.NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon);
							tbiendongThuoc.GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan));
							tbiendongThuoc.GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap));
							tbiendongThuoc.SoDky = tphieuNhapxuatthuocChitiet.SoDky;
							tbiendongThuoc.SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau;
							tbiendongThuoc.SoLo = tphieuNhapxuatthuocChitiet.SoLo;
							tbiendongThuoc.IdThuockho = new long?((long)Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuockho));
							tbiendongThuoc.KieuThuocvattu = Utility.sDbnull(tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							tbiendongThuoc.SoChungtuKemtheo = "";
							tbiendongThuoc.Noitru = new byte?(0);
							tbiendongThuoc.QuayThuoc = new byte?(0);
							tbiendongThuoc.GiaBhyt = new decimal?(0m);
							tbiendongThuoc.GiaBhytCu = new decimal?(0m);
							tbiendongThuoc.GiaPhuthuDungtuyen = new decimal?(0m);
							tbiendongThuoc.GiaPhuthuTraituyen = new decimal?(0m);
							tbiendongThuoc.DuTru = new byte?(0);
							tbiendongThuoc.SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon);
							tbiendongThuoc.PhuThu = new decimal?(0m);
							tbiendongThuoc.SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong));
							tbiendongThuoc.NgayTao = new DateTime?(globalVariables.SysDate);
							tbiendongThuoc.NguoiTao = globalVariables.UserName;
							tbiendongThuoc.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien));
							tbiendongThuoc.IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc);
							tbiendongThuoc.Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat));
							tbiendongThuoc.IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien));
							tbiendongThuoc.IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat));
							tbiendongThuoc.NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date);
							tbiendongThuoc.MaNhacungcap = objPhieuNhap.MaNhacungcap;
							tbiendongThuoc.MaLoaiphieu = objPhieuNhap.LoaiPhieu;
							tbiendongThuoc.TenLoaiphieu = objPhieuNhap.TenLoaiphieu;
							tbiendongThuoc.NgayBiendong = new DateTime?(objPhieuNhap.NgayHoadon);
							tbiendongThuoc.IsNew = true;
							tbiendongThuoc.Save();
							short? idKhoxuat = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocXuatkho((idKhoxuat != null) ? new int?((int)idKhoxuat.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tbiendongThuoc.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error("Loi ban ra tu sp :{0}", text);
				this.log.Error<Exception>("Loi trong qua trinh xac nhan don thuoc :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000490C4 File Offset: 0x000472C4
		public ActionResult Kiemtrathuochuyxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt, ref string errMsg)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhonhap).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				errMsg = string.Format("ID thuốc={0}, không tồn tại trong kho {1}", objPhieuNhapCt.IdThuoc.ToString(), objPhieuNhap.IdKhonhap.ToString());
				result = ActionResult.Exceed;
			}
			else
			{
				decimal d = tthuockhoCollection[0].SoLuong;
				d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
				if (d < 0m)
				{
					errMsg = string.Format("ID thuốc={0}, Số lượng còn trong kho {1}, Số lượng bị trừ {2}", objPhieuNhapCt.IdThuoc.ToString(), tthuockhoCollection[0].SoLuong.ToString(), objPhieuNhapCt.SoLuong.ToString());
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000492A8 File Offset: 0x000474A8
		public ActionResult Kiemtrathuocxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt, ref string errMsg)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhoxuat).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.NgayNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayNhap).AND(TThuockho.GiaBhytColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBhyt).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				errMsg = string.Format("ID thuốc={0}, không tồn tại trong kho {1}", objPhieuNhapCt.IdThuoc.ToString(), objPhieuNhap.IdKhonhap.ToString());
				result = ActionResult.Exceed;
			}
			else
			{
				decimal d = tthuockhoCollection.Sum((TThuockho o) => o.SoLuong);
				d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
				if (d < 0m)
				{
					errMsg = string.Format("ID thuốc={0}, Số lượng còn trong kho {1}, Số lượng bị trừ {2}", objPhieuNhapCt.IdThuoc.ToString(), tthuockhoCollection[0].SoLuong.ToString(), objPhieuNhapCt.SoLuong.ToString());
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000494A8 File Offset: 0x000476A8
		public ActionResult HuyXacNhanPhieuXuatKho(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string errorMessage = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							ActionResult actionResult = this.Kiemtrathuochuyxacnhan(objPhieuNhap, tphieuNhapxuatthuocChitiet, ref errMsg);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(1).Execute();
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(14).Execute();
							long value = -1L;
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(-1).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num != null) ? new int?((int)num.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(tphieuNhapxuatthuocChitiet.IdThuockho.Value), new long?(value), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = objPhieuNhap.IdKhonhap;
							storedProcedure = SPs.ThuocXuatkho((num != null) ? new int?((int)num.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi hủy xác nhận phiếu chuyển kho", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00049960 File Offset: 0x00047B60
		public ActionResult ThemPhieuXuatKho(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet[] arrPhieuNhapCts)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objPhieuNhap.NgayTao = new DateTime?(globalVariables.SysDate);
						objPhieuNhap.NguoiTao = globalVariables.UserName;
						objPhieuNhap.MaPhieu = Utility.sDbnull(THU_VIEN_CHUNG.MaNhapKho(Utility.Int32Dbnull(objPhieuNhap.LoaiPhieu)));
						objPhieuNhap.TongTien = arrPhieuNhapCts.Sum((TPhieuNhapxuatthuocChitiet c) => c.ThanhTien);
						objPhieuNhap.IsNew = true;
						objPhieuNhap.Save();
						objPhieuNhap = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(objPhieuNhap.IdPhieu);
						if (objPhieuNhap != null)
						{
							foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in arrPhieuNhapCts)
							{
								tphieuNhapxuatthuocChitiet.IdPhieu = (long)Utility.Int32Dbnull(objPhieuNhap.IdPhieu, -1);
								tphieuNhapxuatthuocChitiet.IsNew = true;
								tphieuNhapxuatthuocChitiet.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh them :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00049B18 File Offset: 0x00047D18
		public ActionResult UpdatePhieuXuatKho(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet[] arrPhieuNhapCts)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objPhieuNhap.NgaySua = new DateTime?(globalVariables.SysDate);
						objPhieuNhap.NguoiSua = globalVariables.UserName;
						objPhieuNhap.TongTien = arrPhieuNhapCts.Sum((TPhieuNhapxuatthuocChitiet c) => c.ThanhTien);
						objPhieuNhap.Save();
						new Delete().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in arrPhieuNhapCts)
						{
							tphieuNhapxuatthuocChitiet.IdPhieu = (long)Utility.Int32Dbnull(objPhieuNhap.IdPhieu, -1);
							tphieuNhapxuatthuocChitiet.IsNew = true;
							tphieuNhapxuatthuocChitiet.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh sua phieu nhap kho :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000083 RID: 131
		private Logger log;
	}
}
