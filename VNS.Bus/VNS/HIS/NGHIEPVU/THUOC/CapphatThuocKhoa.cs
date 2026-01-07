using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002E RID: 46
	public class CapphatThuocKhoa
	{
		// Token: 0x060002EC RID: 748 RVA: 0x0003BB70 File Offset: 0x00039D70
		public CapphatThuocKhoa()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0003BB88 File Offset: 0x00039D88
		public ActionResult Kiemtrathuocxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt, ref string errMsg)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhoxuat).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.NgayNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayNhap).AND(TThuockho.GiaBhytColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBhyt).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				errMsg = string.Format("ID thuốc={0}, không tồn tại trong kho {1}", objPhieuNhapCt.IdThuoc.ToString(), objPhieuNhap.IdKhonhap.ToString());
				result = ActionResult.Exceed;
			}
			else
			{
				decimal num = Utility.DecimaltoDbnull(objPhieuNhapCt.SluongChia, 1);
				if (num <= 0m)
				{
					num = 1m;
				}
				decimal d = tthuockhoCollection[0].SoLuong;
				if (num > 1m)
				{
					d = tthuockhoCollection[0].SoLuong * num;
				}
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

		// Token: 0x060002EE RID: 750 RVA: 0x0003BDC8 File Offset: 0x00039FC8
		public ActionResult XacNhanPhieuCapphatThuoc(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan, ref string errMsg)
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
							int num2 = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1);
							if (num2 <= 0)
							{
								num2 = 1;
							}
							decimal value = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong, 0) * num2;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soluong = new decimal?(value);
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num3 = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soluong, vat, idthuoc, (num3 != null) ? new int?((int)num3.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?(num), new DateTime?(ngayxacnhan), tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							num3 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num3 != null) ? new int?((int)num3.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							if (num > 0L)
							{
								new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							}
							else
							{
								num = Utility.Int64Dbnull(tphieuNhapxuatthuocChitiet.IdThuockho, -1);
							}
							tphieuNhapxuatthuocChitiet.IdThuockho = new long?(num);
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen)),
								GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen)),
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								IdChuyen = tphieuNhapxuatthuocChitiet.IdChuyen,
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								PhuThu = new decimal?(0m),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								SluongChia = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1)),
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
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								IdKhoaLinh = objPhieuNhap.IdKhoalinh,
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
								GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen)),
								GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen)),
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								PhuThu = new decimal?(0m),
								IdChuyen = new long?(-1L),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								SluongChia = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1)),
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
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								MaLoaiphieu = new byte?(6),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKhoa),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IdKhoaLinh = objPhieuNhap.IdKhoalinh,
								IsNew = true
							}.Save();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(ngayxacnhan).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xác nhận phiếu cấp phát thuốc-khoa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0003C8E4 File Offset: 0x0003AAE4
		public ActionResult XacNhanPhieuTrathuocTutrucKhoaveKho(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan, ref string errMsg)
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
							int num3 = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1);
							if (num3 <= 0)
							{
								num3 = 1;
							}
							decimal value = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong, 0) * num3;
							num2 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(value), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							if (num > 0L)
							{
								new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							}
							else
							{
								num = Utility.Int64Dbnull(tphieuNhapxuatthuocChitiet.IdThuockho, -1);
							}
							tphieuNhapxuatthuocChitiet.IdThuockho = new long?(num);
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen)),
								GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen)),
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								GiaBhytCu = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhytCu)),
								IdChuyen = tphieuNhapxuatthuocChitiet.IdChuyen,
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								PhuThu = new decimal?(0m),
								DuTru = objPhieuNhap.DuTru,
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								SluongChia = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1)),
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
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								IdKhoaLinh = objPhieuNhap.IdKhoalinh,
								MaLoaiphieu = new byte?(5),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraKhoLe),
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
								GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen)),
								GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen)),
								GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt)),
								GiaBhytCu = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhytCu)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								PhuThu = new decimal?(0m),
								IdChuyen = tphieuNhapxuatthuocChitiet.IdChuyen,
								DuTru = objPhieuNhap.DuTru,
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								SluongChia = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1)),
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
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								MaLoaiphieu = new byte?(5),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraKhoLe),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IdKhoaLinh = objPhieuNhap.IdKhoalinh,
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
				Utility.CatchException("Lỗi khi xác nhận phiếu trả thuốc từ tủ trực khoa nội trú về kho lẻ", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003D4A8 File Offset: 0x0003B6A8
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
				decimal num = Utility.Int32Dbnull(objPhieuNhapCt.SluongChia, 1);
				if (num <= 0m)
				{
					num = 1m;
				}
				decimal d = tthuockhoCollection[0].SoLuong;
				if (num > 1m)
				{
					d = tthuockhoCollection[0].SoLuong * num;
				}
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

		// Token: 0x060002F1 RID: 753 RVA: 0x0003D6D4 File Offset: 0x0003B8D4
		public ActionResult HuyXacNhanPhieuCapphatThuoc(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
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
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(6).Execute();
							long value = -1L;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num != null) ? new int?((int)num.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?(value), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							decimal num2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1);
							if (num2 <= 0m)
							{
								num2 = 1m;
							}
							decimal value2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong, 0) * num2;
							num = objPhieuNhap.IdKhonhap;
							storedProcedure = SPs.ThuocXuatkho((num != null) ? new int?((int)num.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(value2), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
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
				Utility.CatchException("Lỗi khi hủy xác nhận phiếu cấp phát thuốc-khoa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0003DB68 File Offset: 0x0003BD68
		public ActionResult HuyXacNhanPhieuTrathuocTutrucKhoaVeKho(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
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
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(5).Execute();
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(5).Execute();
							long value = -1L;
							decimal num = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SluongChia, 1);
							if (num <= 0m)
							{
								num = 1m;
							}
							decimal value2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong, 0) * num;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soluong = new decimal?(value2);
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soluong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?(value), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							value = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							num2 = objPhieuNhap.IdKhonhap;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), tphieuNhapxuatthuocChitiet.SoLuong, tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(-1).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi hủy xác nhận phiếu trả thuốc từ tủ trực về kho lẻ nội trú", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0003E054 File Offset: 0x0003C254
		public ActionResult CappnhatPhieucapphatNoitru(TPhieuCapphatNoitru _phieucapphat, List<TPhieuCapphatChitiet> lstPhieuCapphatCt, List<TThuocCapphatChitiet> lstThuocCapphatCt)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(TPhieuCapphatNoitru.Schema).Set(TPhieuCapphatNoitru.NgayNhapColumn).EqualTo(_phieucapphat.NgayNhap.Date).Set(TPhieuCapphatNoitru.TuNgayColumn).EqualTo(_phieucapphat.TuNgay.Date).Set(TPhieuCapphatNoitru.DenNgayColumn).EqualTo(_phieucapphat.DenNgay.Date).Set(TPhieuCapphatNoitru.IdKhoXuatColumn).EqualTo(_phieucapphat.IdKhoXuat).Set(TPhieuCapphatNoitru.NgaySuaColumn).EqualTo(_phieucapphat.NgaySua.Value.Date).Set(TPhieuCapphatNoitru.NguoiSuaColumn).EqualTo(_phieucapphat.NguoiSua).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(_phieucapphat.IdCapphat).Execute();
						new Delete().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(_phieucapphat.IdCapphat).Execute();
						foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in lstPhieuCapphatCt)
						{
							tphieuCapphatChitiet.IdCapphat = _phieucapphat.IdCapphat;
							tphieuCapphatChitiet.IsNew = true;
							tphieuCapphatChitiet.Save();
						}
						new Delete().From(TThuocCapphatChitiet.Schema).Where(TThuocCapphatChitiet.Columns.IdCapphat).IsEqualTo(_phieucapphat.IdCapphat).Execute();
						foreach (TThuocCapphatChitiet tthuocCapphatChitiet in lstThuocCapphatCt)
						{
							tthuocCapphatChitiet.IdCapphat = (long)_phieucapphat.IdCapphat;
							tthuocCapphatChitiet.IsNew = true;
							tthuocCapphatChitiet.Save();
						}
						transactionScope.Complete();
					}
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0003E318 File Offset: 0x0003C518
		public ActionResult XoaPhieuCapPhatNoiTru(int ID_CAPPHAT)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(TPhieuCapphatNoitru.Schema).Where(TPhieuCapphatNoitru.Columns.IdCapphat).IsEqualTo(ID_CAPPHAT).Execute();
						new Delete().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(ID_CAPPHAT).Execute();
						new Delete().From(TThuocCapphatChitiet.Schema).Where(TThuocCapphatChitiet.Columns.IdCapphat).IsEqualTo(ID_CAPPHAT).Execute();
						transactionScope.Complete();
					}
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0003E414 File Offset: 0x0003C614
		public ActionResult BenhNhanLinhThuoc13123(int ID_CAPPHAT, int ID_DONTHUOC, long IdChitietdonthuoc, int Trang_thai, int soluongtralai, int thuclinh)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.DaLinhColumn.ColumnName).EqualTo(Trang_thai).Set(TPhieuCapphatChitiet.ThucLinhColumn.ColumnName).EqualTo(thuclinh).Set(TPhieuCapphatChitiet.SoLuongtralaiColumn.ColumnName).EqualTo(soluongtralai).Where(TPhieuCapphatChitiet.IdCapphatColumn).IsEqualTo(ID_CAPPHAT).And(TPhieuCapphatChitiet.IdDonthuocColumn).IsEqualTo(ID_DONTHUOC).And(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc).IsEqualTo(IdChitietdonthuoc).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0003E538 File Offset: 0x0003C738
		public static ActionResult BenhNhanLinhThuoc(int idPhieucapphat, List<int> lstIdDonthuoc, int Trang_thai, ref List<int> lstNoValidData)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (int num in lstIdDonthuoc)
						{
							if (Trathuocthua.ThuocNoitruKiemtraThuoctralai((long)idPhieucapphat, (long)num))
							{
								lstNoValidData.Add(num);
							}
							else
							{
								DataTable dataTable = SPs.ThuocNoitruLaychitietdonthuocTheophieulinhthuocnoitru(new int?(idPhieucapphat), new int?(num)).GetDataSet().Tables[0];
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									int num2 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdCapphat], -1);
									int num3 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdDonthuoc], -1);
									int num4 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdChitietdonthuoc], -1);
									int num5 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.SoLuongtralai], 0);
									int num6 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.SoLuong], 0);
									int num7 = num6 - num5;
									if (Trang_thai == 0)
									{
										num5 = 0;
										num7 = 0;
									}
									new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.DaLinhColumn.ColumnName).EqualTo(Trang_thai).Set(TPhieuCapphatChitiet.ThucLinhColumn.ColumnName).EqualTo(num7).Set(TPhieuCapphatChitiet.SoLuongtralaiColumn.ColumnName).EqualTo(num5).Set(TPhieuCapphatChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuCapphatChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(TPhieuCapphatChitiet.IdCapphatColumn).IsEqualTo(num2).And(TPhieuCapphatChitiet.IdDonthuocColumn).IsEqualTo(num3).And(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num4).Execute();
								}
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0003E84C File Offset: 0x0003CA4C
		public static ActionResult CapnhatThuclinh(long id_chitiet, decimal thuc_linh, decimal so_luongtralai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.ThucLinh).EqualTo(thuc_linh).Set(TPhieuCapphatChitiet.Columns.SoLuongtralai).EqualTo(so_luongtralai).Where(TPhieuCapphatChitiet.Columns.IdChitiet).IsEqualTo(id_chitiet).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0003E920 File Offset: 0x0003CB20
		public static ActionResult BenhNhanLinhThuoc(DataTable dtData, int Trang_thai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (object obj in dtData.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							int num = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdCapphat], -1);
							int num2 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdDonthuoc], -1);
							int num3 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.SoLuong], 0);
							int num4 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.IdChitietdonthuoc], -1);
							int num5 = Utility.Int32Dbnull(dataRow[TPhieuCapphatChitiet.Columns.SoLuongtralai], 0);
							int num6 = num3 - num5;
							if (Trang_thai == 0)
							{
								num5 = 0;
								num6 = 0;
							}
							new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.DaLinhColumn.ColumnName).EqualTo(Trang_thai).Set(TPhieuCapphatChitiet.ThucLinhColumn.ColumnName).EqualTo(num6).Set(TPhieuCapphatChitiet.SoLuongtralaiColumn.ColumnName).EqualTo(num5).Set(TPhieuCapphatChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuCapphatChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(TPhieuCapphatChitiet.IdCapphatColumn).IsEqualTo(num).And(TPhieuCapphatChitiet.IdDonthuocColumn).IsEqualTo(num2).And(TPhieuCapphatChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num4).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0003EB98 File Offset: 0x0003CD98
		public ActionResult XacnhanphieuCapphatNoitru(long ID_CAPPHAT, short ID_KHO, DateTime ngaythuchien)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						DataTable dataTable = SPs.ThuocLaydonthuocTrongphieucapphatNoitru(new int?(Utility.Int32Dbnull(ID_CAPPHAT))).GetDataSet().Tables[0];
						bool flag = false;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							flag = true;
							KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(dataRow[KcbDonthuoc.Columns.IdDonthuoc]));
							TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = this.CreatePhieuXuatBenhNhanNoitru(kcbDonthuoc, ID_KHO, (int)ID_CAPPHAT);
							tphieuXuatthuocBenhnhan.NgayXacnhan = new DateTime?(globalVariables.SysDate);
							ActionResult actionResult = new XuatThuoc().Linhthuocnoitru(kcbDonthuoc, tphieuXuatthuocBenhnhan, (int)ID_KHO, ngaythuchien);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
						}
						if (!flag)
						{
							return (ActionResult)16;
						}
						new Update(TPhieuCapphatNoitru.Schema).Set(TPhieuCapphatNoitru.TrangThaiColumn.ColumnName).EqualTo(1).Set(TPhieuCapphatNoitru.IdKhoXuatColumn.ColumnName).EqualTo(ID_KHO).Set(TPhieuCapphatNoitru.IdNhanviencapphatColumn.ColumnName).EqualTo((globalVariablesPrivate.objNhanvien != null) ? globalVariablesPrivate.objNhanvien.IdNhanvien : globalVariables.gv_intIDNhanvien).Set(TPhieuCapphatNoitru.NguoiXacnhanColumn.ColumnName).EqualTo(globalVariables.UserName).Set(TPhieuCapphatNoitru.NgayXacnhanColumn.ColumnName).EqualTo(globalVariables.SysDate).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(ID_CAPPHAT).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0003EE00 File Offset: 0x0003D000
		public ActionResult Kiemtratonthuoc(long ID_CAPPHAT, short ID_KHO)
		{
			ActionResult result;
			try
			{
				TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.IdCapphatColumn).IsEqualTo(ID_CAPPHAT).ExecuteAsCollection<TPhieuCapphatChitietCollection>();
				foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in tphieuCapphatChitietCollection)
				{
					if (tphieuCapphatChitiet.DaLinh == 0)
					{
						ActionResult actionResult = this.Kiemtrasoluongthuoctrongkho(tphieuCapphatChitiet, (int)ID_KHO);
						if (actionResult != ActionResult.Success)
						{
							return actionResult;
						}
					}
				}
				result = ActionResult.Success;
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0003EEDC File Offset: 0x0003D0DC
		public ActionResult HuyXacnhanphieuCapphatNoitru(long ID_CAPPHAT, short ID_KHO, ref string err)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						bool flag = false;
						TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdCapphatColumn).IsEqualTo(ID_CAPPHAT).ExecuteAsCollection<TPhieuXuatthuocBenhnhanCollection>();
						foreach (TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan in tphieuXuatthuocBenhnhanCollection)
						{
							flag = true;
							TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.IdPhieuColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu).ExecuteAsCollection<TPhieuXuatthuocBenhnhanChitietCollection>();
							foreach (TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet in tphieuXuatthuocBenhnhanChitietCollection)
							{
								long num = -1L;
								long value = tphieuXuatthuocBenhnhanChitiet.IdThuockho.Value;
								DateTime? ngayhethan = new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan);
								decimal? dongia = new decimal?(tphieuXuatthuocBenhnhanChitiet.GiaNhap);
								decimal? giaBan = tphieuXuatthuocBenhnhanChitiet.GiaBan;
								decimal? soluong = new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong);
								decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
								int? idthuoc = new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
								short? idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
								StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soluong, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, new long?(tphieuXuatthuocBenhnhanChitiet.IdThuockho.Value), new long?(num), tphieuXuatthuocBenhnhanChitiet.NgayNhap, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, tphieuXuatthuocBenhnhan.KieuThuocvattu);
								storedProcedure.Execute();
								num = (long)Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
								new Delete().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).Execute();
								new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo(LoaiPhieu.PhieuXuatKhoBenhNhan).Execute();
								if (num != -1L)
								{
									new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdThuockho).IsEqualTo(value).Execute();
									new Update(TBiendongThuoc.Schema).Set(TBiendongThuoc.Columns.IdThuockho).EqualTo(num).Where(TBiendongThuoc.Columns.IdThuockho).IsEqualTo(value).Execute();
									new Update(TPhieuXuatthuocBenhnhanChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(value).Execute();
									new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(value).Execute();
								}
								KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdChitietdonthuocColumn).IsEqualTo(tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc).ExecuteSingle<KcbDonthuocChitiet>();
								if (kcbDonthuocChitiet != null)
								{
									DateTime? dateTime = kcbDonthuocChitiet.NgayXacnhan;
									decimal d = kcbDonthuocChitiet.SluongLinh.Value - tphieuXuatthuocBenhnhanChitiet.SoLuong;
									byte b = (d > 0m) ? 1 : 0;
									dateTime = ((b == 0) ? null : dateTime);
									new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.SluongLinhColumn).EqualTo(kcbDonthuocChitiet.SluongLinh - tphieuXuatthuocBenhnhanChitiet.SoLuong).Set(KcbDonthuocChitiet.TrangThaiColumn).EqualTo(b).Set(KcbDonthuocChitiet.NgayXacnhanColumn).EqualTo(dateTime).Where(KcbDonthuocChitiet.IdChitietdonthuocColumn).IsEqualTo(tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc).Execute();
								}
							}
							new Delete().From(TXuatthuocTheodon.Schema).Where(TXuatthuocTheodon.IdPhieuXuatColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu).Execute();
							SqlQuery sqlQuery = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.Columns.IdPhieu).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu);
							if (sqlQuery.GetRecordCount() > 0)
							{
								return ActionResult.Exceed;
							}
							ActiveRecord<TPhieuXuatthuocBenhnhan>.Delete(tphieuXuatthuocBenhnhan.IdPhieu);
							SqlQuery sqlQuery2 = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(tphieuXuatthuocBenhnhan.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
							int num2 = (sqlQuery2.GetRecordCount() <= 0) ? 1 : 0;
							new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num2).Set(KcbDonthuoc.Columns.NgayCapphat).EqualTo(null).Set(KcbDonthuoc.Columns.NgayXacnhan).EqualTo(null).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(tphieuXuatthuocBenhnhan.IdDonthuoc).Execute();
							new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.DaLinh).EqualTo(0).Set(TPhieuCapphatChitiet.Columns.ThucLinh).EqualTo(0).Set(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan).EqualTo(-1).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(ID_CAPPHAT).And(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu).Execute();
						}
						if (!flag)
						{
							return (ActionResult)16;
						}
						new Update(TPhieuCapphatNoitru.Schema).Set(TPhieuCapphatNoitru.TrangThaiColumn.ColumnName).EqualTo(0).Set(TPhieuCapphatNoitru.IdNhanviencapphatColumn.ColumnName).EqualTo(null).Set(TPhieuCapphatNoitru.NguoiXacnhanColumn.ColumnName).EqualTo(null).Set(TPhieuCapphatNoitru.NgayXacnhanColumn.ColumnName).EqualTo(null).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(ID_CAPPHAT).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				err = ex.Message;
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0003F6EC File Offset: 0x0003D8EC
		private TPhieuXuatthuocBenhnhan CreatePhieuXuatBenhNhanNoitru(KcbDonthuoc objPrescription, short ID_KHO, int ID_CAPPHAT)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(objPrescription.IdBenhnhan);
			KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPrescription.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPrescription.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
			return new TPhieuXuatthuocBenhnhan
			{
				NgayXacnhan = new DateTime?(globalVariables.SysDate),
				IdPhongChidinh = new short?(Utility.Int16Dbnull(objPrescription.IdPhongkham)),
				IdKhoaChidinh = new short?(Utility.Int16Dbnull(objPrescription.IdKhoadieutri)),
				IdBacsiKedon = new short?(Utility.Int16Dbnull(objPrescription.IdBacsiChidinh)),
				IdDonthuoc = new long?((long)Utility.Int32Dbnull(objPrescription.IdDonthuoc)),
				IdNhanvien = new short?(globalVariables.gv_intIDNhanvien),
				IdCapphat = new int?(ID_CAPPHAT),
				ChanDoan = Utility.sDbnull(kcbLuotkham.ChanDoan),
				MabenhChinh = Utility.sDbnull(kcbLuotkham.MabenhChinh),
				IdDoituongKcb = new short?(Utility.Int16Dbnull(kcbLuotkham.IdDoituongKcb)),
				MaDoituongKcb = kcbLuotkham.MaDoituongKcb,
				GioiTinh = kcbDanhsachBenhnhan.GioiTinh,
				TenBenhnhan = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan),
				TenKhongdau = Utility.sDbnull(Utility.UnSignedCharacter(kcbDanhsachBenhnhan.TenBenhnhan)),
				DiaChi = Utility.sDbnull(kcbDanhsachBenhnhan.DiaChi),
				NamSinh = new int?(Utility.Int32Dbnull(kcbDanhsachBenhnhan.NamSinh)),
				MatheBhyt = Utility.sDbnull(kcbLuotkham.MatheBhyt),
				NgayKedon = new DateTime?(objPrescription.NgayKedon),
				NgayTao = new DateTime?(globalVariables.SysDate),
				NguoiTao = globalVariables.UserName,
				Noitru = objPrescription.Noitru,
				KieuThuocvattu = objPrescription.KieuThuocvattu,
				IdKho = new short?(ID_KHO),
				LoaiPhieu = new byte?(3)
			};
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0003F91C File Offset: 0x0003DB1C
		private ActionResult Kiemtrasoluongthuoctrongkho(KcbDonthuoc pres, int ID_KHO)
		{
			KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(pres.IdDonthuoc).ExecuteAsCollection<KcbDonthuocChitietCollection>();
			foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
			{
				int idThuoc = kcbDonthuocChitiet.IdThuoc;
				DmucThuoc dmucThuoc = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.IdThuocColumn).IsEqualTo(idThuoc).ExecuteSingle<DmucThuoc>();
				if (dmucThuoc == null)
				{
					return ActionResult.UNKNOW;
				}
				string tenThuoc = dmucThuoc.TenThuoc;
				decimal soLuong = kcbDonthuocChitiet.SoLuong;
				decimal d = CommonLoadDuoc.SoLuongTonTrongKho(kcbDonthuocChitiet.IdDonthuoc, ID_KHO, idThuoc, (long)((int)kcbDonthuocChitiet.IdThuockho.Value), new int?(1), Utility.ByteDbnull(pres.Noitru, 0));
				if (d < soLuong)
				{
					Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc,Vì thuốc :{0} số lượng tồn hiện tại trong kho({1}) không đủ cấp cho số lượng yêu cầu({2})\n Mời bạn xem lại số lượng", tenThuoc, d.ToString(), soLuong.ToString()));
					return ActionResult.NotEnoughDrugInStock;
				}
			}
			return ActionResult.Success;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0003FA7C File Offset: 0x0003DC7C
		private ActionResult Kiemtrasoluongthuoctrongkho(TPhieuCapphatChitiet pres, int ID_KHO)
		{
			int idThuoc = pres.IdThuoc;
			DmucThuoc dmucThuoc = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.IdThuocColumn).IsEqualTo(idThuoc).ExecuteSingle<DmucThuoc>();
			ActionResult result;
			if (dmucThuoc == null)
			{
				result = ActionResult.UNKNOW;
			}
			else
			{
				string tenThuoc = dmucThuoc.TenThuoc;
				decimal soLuong = pres.SoLuong;
				decimal d = CommonLoadDuoc.SoLuongTonTrongKho((long)pres.IdDonthuoc, ID_KHO, idThuoc, (long)((int)pres.IdThuockho.Value), new int?(1), 1);
				if (d < soLuong)
				{
					Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc,Vì thuốc :{0} số lượng tồn hiện tại trong kho({1}) không đủ cấp cho số lượng yêu cầu({2})\n Mời bạn xem lại số lượng", tenThuoc, d.ToString(), soLuong.ToString()));
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0003FB44 File Offset: 0x0003DD44
		public ActionResult ThemPhieuCapPhatNoiTru(TPhieuCapphatNoitru _phieucapphat, List<TPhieuCapphatChitiet> lstPhieuCapphatCt, List<TThuocCapphatChitiet> lstThuocCapphatCt)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						_phieucapphat.IsNew = true;
						_phieucapphat.Save();
						if (_phieucapphat.IdCapphat > 0)
						{
							foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in lstPhieuCapphatCt)
							{
								tphieuCapphatChitiet.IdCapphat = _phieucapphat.IdCapphat;
								tphieuCapphatChitiet.IsNew = true;
								tphieuCapphatChitiet.Save();
							}
							foreach (TThuocCapphatChitiet tthuocCapphatChitiet in lstThuocCapphatCt)
							{
								tthuocCapphatChitiet.IdCapphat = (long)_phieucapphat.IdCapphat;
								tthuocCapphatChitiet.IsNew = true;
								tthuocCapphatChitiet.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0400007A RID: 122
		private Logger log;
	}
}
