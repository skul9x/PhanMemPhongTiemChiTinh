using System;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002D RID: 45
	public class PhieuTralaiThuocKhoaVeKho
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0003AE5C File Offset: 0x0003905C
		public PhieuTralaiThuocKhoaVeKho()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0003AE74 File Offset: 0x00039074
		public ActionResult XacNhanPhieuTraThuocVeKho(TPhieuNhapxuatthuoc objPhieuNhap, DateTime _ngayxacnhan)
		{
			string text = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								PhuThu = new decimal?(0m),
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat)),
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date),
								MaNhacungcap = objPhieuNhap.MaNhacungcap,
								MaLoaiphieu = new byte?(5),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraKhoLe),
								IdKhoaLinh = objPhieuNhap.IdKhoalinh,
								NgayBiendong = new DateTime?(_ngayxacnhan),
								IsNew = true
							}.Save();
							TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
							tbiendongThuoc.IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu));
							tbiendongThuoc.IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet));
							tbiendongThuoc.MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu);
							tbiendongThuoc.DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia));
							tbiendongThuoc.GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap));
							tbiendongThuoc.GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan));
							tbiendongThuoc.SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon);
							tbiendongThuoc.PhuThu = new decimal?(0m);
							tbiendongThuoc.SoLuong = new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong));
							tbiendongThuoc.NgayTao = new DateTime?(globalVariables.SysDate);
							tbiendongThuoc.NguoiTao = globalVariables.UserName;
							tbiendongThuoc.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien));
							tbiendongThuoc.IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc);
							tbiendongThuoc.Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat));
							tbiendongThuoc.SoDky = tphieuNhapxuatthuocChitiet.SoDky;
							tbiendongThuoc.SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau;
							tbiendongThuoc.SoLo = tphieuNhapxuatthuocChitiet.SoLo;
							tbiendongThuoc.IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien));
							tbiendongThuoc.IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhoxuat));
							tbiendongThuoc.NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date);
							tbiendongThuoc.MaNhacungcap = objPhieuNhap.MaNhacungcap;
							tbiendongThuoc.MaLoaiphieu = new byte?(2);
							tbiendongThuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKho);
							tbiendongThuoc.IdKhoaLinh = objPhieuNhap.IdKhoalinh;
							tbiendongThuoc.NgayBiendong = new DateTime?(_ngayxacnhan);
							tbiendongThuoc.IsNew = true;
							tbiendongThuoc.Save();
							int num = -1;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num2 = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?((long)num), new DateTime?(_ngayxacnhan), tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num2 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tbiendongThuoc.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
							text = Utility.sDbnull(storedProcedure.OutputValues[0]);
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh xac nhan don thuoc :{0}", argument);
				this.log.Error("Loi ban ra tu sp :{0}", text);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0003B698 File Offset: 0x00039898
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

		// Token: 0x060002EB RID: 747 RVA: 0x0003B7A0 File Offset: 0x000399A0
		public ActionResult HuyXacNhanPhieuTraLaiKho(TPhieuNhapxuatthuoc objPhieuNhap)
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
							ActionResult actionResult = this.Kiemtrathuochuyxacnhan(objPhieuNhap, tphieuNhapxuatthuocChitiet);
							if (actionResult != ActionResult.Success)
							{
								return actionResult;
							}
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
							num2 = objPhieuNhap.IdKhoxuat;
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
							text = Utility.sDbnull(storedProcedure.OutputValues[0]);
						}
						new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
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

		// Token: 0x04000079 RID: 121
		private Logger log;
	}
}
