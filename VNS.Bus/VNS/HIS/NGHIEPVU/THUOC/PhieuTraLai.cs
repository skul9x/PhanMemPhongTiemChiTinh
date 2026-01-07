using System;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002C RID: 44
	public class PhieuTraLai
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00039078 File Offset: 0x00037278
		public PhieuTraLai()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00039090 File Offset: 0x00037290
		public ActionResult ThemPhieuTraLaiKho(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet[] arrPhieuNhapCts)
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
						objPhieuNhap.MaPhieu = Utility.sDbnull(THU_VIEN_CHUNG.MaTraLaiKho());
						objPhieuNhap.IsNew = true;
						objPhieuNhap.Save();
						if (objPhieuNhap != null)
						{
							foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in arrPhieuNhapCts)
							{
								tphieuNhapxuatthuocChitiet.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap) * Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong));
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
				this.log.Error<Exception>("Loi trong qua trinh them phieu nhap kho :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00039220 File Offset: 0x00037420
		public ActionResult XoaPhieuNhapTraKho(int IDPhieu)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(IDPhieu).Execute();
						new Delete().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(IDPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xóa phiếu trả thuốc từ kho lẻ về kho chẵn", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00039300 File Offset: 0x00037500
		public ActionResult UpdatePhieuTraLaiKho(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet[] arrPhieuNhapCts)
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
						objPhieuNhap.MarkOld();
						objPhieuNhap.IsNew = false;
						objPhieuNhap.Save();
						new Delete().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in arrPhieuNhapCts)
						{
							tphieuNhapxuatthuocChitiet.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap) * Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong));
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

		// Token: 0x060002E3 RID: 739 RVA: 0x000394A4 File Offset: 0x000376A4
		public ActionResult Kiemtrathuochuyxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhonhap).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				result = ActionResult.Exceed;
			}
			else
			{
				decimal d = tthuockhoCollection[0].SoLuong;
				d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
				if (d < 0m)
				{
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000395AC File Offset: 0x000377AC
		public ActionResult Kiemtrathuochuyxacnhan_tralai(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdThuockhoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuockho));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				result = ActionResult.Exceed;
			}
			else
			{
				decimal d = tthuockhoCollection[0].SoLuong;
				d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
				if (d < 0m)
				{
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0003963C File Offset: 0x0003783C
		public ActionResult HuyXacNhanPhieuTralaiKho(TPhieuNhapxuatthuoc objPhieuNhapTra, ref string ErrMsg)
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
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhapTra.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							ActionResult actionResult = this.Kiemtrathuochuyxacnhan_tralai(objPhieuNhapTra, tphieuNhapxuatthuocChitiet);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhapTra.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan).Execute();
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhapTra.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(LoaiPhieu.PhieuXuatKhoLeTraKhoChan).Execute();
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(-1).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							int num = -1;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhapTra.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, tphieuNhapxuatthuocChitiet.IdChuyen, new long?((long)num), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num2 = objPhieuNhapTra.IdKhonhap;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhapTra.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhapTra.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				ErrMsg = "Lỗi khi hủy xác nhận phiếu trả thuốc từ kho lẻ về kho chẵn-->" + ex.Message;
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00039AD0 File Offset: 0x00037CD0
		public ActionResult XacNhanTraLaiKhoLeVeKhoChan(TPhieuNhapxuatthuoc objPhieuNhap, DateTime _ngayxacnhan, ref string ErrMsg)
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
							long num = -1L;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, tphieuNhapxuatthuocChitiet.IdChuyen, new long?(num), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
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
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = Utility.sDbnull(tphieuNhapxuatthuocChitiet.KieuThuocvattu),
								MotaThem = objPhieuNhap.MotaThem,
								SoChungtuKemtheo = "",
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								GiaBhyt = tphieuNhapxuatthuocChitiet.GiaBhyt,
								GiaBhytCu = new decimal?(0m),
								ThuocVay = new byte?(0),
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								DuTru = new byte?(0),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								IdThuockho = tphieuNhapxuatthuocChitiet.IdThuockho,
								SoHoadon = string.Empty,
								PhuThu = new decimal?(0m),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKhoaLinh = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan),
								MaLoaiphieu = new byte?(Utility.ByteDbnull(LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan)),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan),
								NgayBiendong = new DateTime?(_ngayxacnhan),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IsNew = true
							}.Save();
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								NgayNhap = tphieuNhapxuatthuocChitiet.NgayNhap,
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								KieuThuocvattu = Utility.sDbnull(tphieuNhapxuatthuocChitiet.KieuThuocvattu),
								MotaThem = objPhieuNhap.MotaThem,
								SoChungtuKemtheo = "",
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								GiaBhyt = tphieuNhapxuatthuocChitiet.GiaBhyt,
								GiaBhytCu = new decimal?(0m),
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								DuTru = new byte?(0),
								ThuocVay = new byte?(0),
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								IdThuockho = tphieuNhapxuatthuocChitiet.IdThuockho,
								SoHoadon = string.Empty,
								PhuThu = new decimal?(0m),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKhoaLinh = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan),
								MaLoaiphieu = new byte?(Utility.ByteDbnull(LoaiPhieu.PhieuXuatKhoLeTraKhoChan)),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKhoLeTraKhoChan),
								NgayBiendong = new DateTime?(_ngayxacnhan),
								KieuThuocvattu = tphieuNhapxuatthuocChitiet.KieuThuocvattu,
								IsNew = true
							}.Save();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				ErrMsg = "Lỗi khi xác nhận phiếu trả thuốc từ kho lẻ về kho chẵn-->" + ex.Message;
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0003A56C File Offset: 0x0003876C
		public ActionResult XacNhanPhieuNhapTraNhaCungCap(TPhieuNhapxuatthuoc objPhieuNhap)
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
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								MotaThem = objPhieuNhap.MotaThem,
								SoHoadon = string.Empty,
								PhuThu = new decimal?(0m),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.Vat)),
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKhoaLinh = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan),
								MaNhacungcap = objPhieuNhap.MaNhacungcap,
								MaLoaiphieu = new byte?(Utility.ByteDbnull(LoaiPhieu.PhieuTraNCC)),
								TenLoaiphieu = Utility.sDbnull(objPhieuNhap.TenLoaiphieu),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								IsNew = true
							}.Save();
							int num = -1;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?((long)num), objPhieuNhap.NgayXacnhan, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							this.log.Info(string.Format("Nhạp tra lai kho {0} voi so phieu {1}", objPhieuNhap.IdKhonhap, tphieuNhapxuatthuocChitiet.IdPhieuchitiet));
							TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
							tbiendongThuoc.IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu));
							tbiendongThuoc.IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet));
							tbiendongThuoc.MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu);
							tbiendongThuoc.GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap));
							tbiendongThuoc.DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia));
							tbiendongThuoc.GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan));
							tbiendongThuoc.SoHoadon = string.Empty;
							tbiendongThuoc.PhuThu = new decimal?(0m);
							tbiendongThuoc.SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong));
							tbiendongThuoc.NgayTao = new DateTime?(globalVariables.SysDate);
							tbiendongThuoc.NguoiTao = globalVariables.UserName;
							tbiendongThuoc.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien));
							tbiendongThuoc.IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc);
							tbiendongThuoc.Vat = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.Vat));
							tbiendongThuoc.SoDky = tphieuNhapxuatthuocChitiet.SoDky;
							tbiendongThuoc.SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau;
							tbiendongThuoc.SoLo = tphieuNhapxuatthuocChitiet.SoLo;
							tbiendongThuoc.IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien));
							tbiendongThuoc.IdKhoaLinh = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap));
							tbiendongThuoc.IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap));
							tbiendongThuoc.NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							tbiendongThuoc.MaNhacungcap = objPhieuNhap.MaNhacungcap;
							tbiendongThuoc.MaLoaiphieu = new byte?(Utility.ByteDbnull(LoaiPhieu.PhieuXuatKho));
							tbiendongThuoc.TenLoaiphieu = Utility.sDbnull(objPhieuNhap.TenLoaiphieu);
							tbiendongThuoc.NgayBiendong = objPhieuNhap.NgayXacnhan;
							tbiendongThuoc.MotaThem = objPhieuNhap.MotaThem;
							tbiendongThuoc.IsNew = true;
							tbiendongThuoc.Save();
							num2 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tbiendongThuoc.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
							this.log.Info(string.Format("xuat tra lai kho {0} voi so phieu {1}", objPhieuNhap.IdKhoxuat, tphieuNhapxuatthuocChitiet.IdPhieuchitiet));
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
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

		// Token: 0x04000078 RID: 120
		private Logger log;
	}
}
