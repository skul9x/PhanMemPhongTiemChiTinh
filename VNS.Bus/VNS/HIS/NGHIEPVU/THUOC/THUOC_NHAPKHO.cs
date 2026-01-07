using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x02000028 RID: 40
	public class THUOC_NHAPKHO
	{
		// Token: 0x060002BD RID: 701 RVA: 0x00036000 File Offset: 0x00034200
		public THUOC_NHAPKHO()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00036018 File Offset: 0x00034218
		public DataTable Laydanhsachphieunhapkho(string FromDate, string ToDate, int id_thuoc, int IDKHOA_NHAP, int IDKHONHAP, int IDKHOXUAT, int? IDNHANVIEN, int IDNHANCCAP, string ma_nhacungcap, string SOPHIEU, int TRANGTHAI, int LoaiPhieu, string MaKho, byte noitru, string KIEUTHUOCVT)
		{
			return SPs.ThuocLaydanhsachphieunhapxuat(FromDate, ToDate, new int?(id_thuoc), new int?(IDKHONHAP), new int?(IDKHOA_NHAP), new int?(IDKHOXUAT), IDNHANVIEN, new int?(IDNHANCCAP), ma_nhacungcap, SOPHIEU, new int?(TRANGTHAI), new int?(LoaiPhieu), MaKho, new byte?(noitru), KIEUTHUOCVT).GetDataSet().Tables[0];
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00036084 File Offset: 0x00034284
		public static int ThuocTongnhapngoaiTrongNam(int? Nam, int? Idthuoc)
		{
			int result;
			try
			{
				int num = 0;
				StoredProcedure storedProcedure = SPs.ThuocTongnhapngoaiTrongNam(Nam, Idthuoc, new int?(num));
				storedProcedure.Execute();
				num = Utility.Int32Dbnull(storedProcedure.OutputValues[0], 0);
				result = num;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = 0;
			}
			return result;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000360E8 File Offset: 0x000342E8
		public DataTable LaythongtinChitietPhieunhapKho(int? ITPhieuNhapxuatthuoc)
		{
			return SPs.ThuocLaychitietphieunhapxuat(ITPhieuNhapxuatthuoc).GetDataSet().Tables[0];
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00036110 File Offset: 0x00034310
		public DataTable Laythongtininphieunhapkhothuoc(int? ITPhieuNhapxuatthuoc)
		{
			return SPs.ThuocLaydulieuinphieunhapxuat(ITPhieuNhapxuatthuoc).GetDataSet().Tables[0];
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00036138 File Offset: 0x00034338
		public ActionResult XoaPhieuNhapKho(int IDPhieu)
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
				Utility.CatchException("Lỗi khi thực hiện xóa phiếu", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00036218 File Offset: 0x00034418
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
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh xoa phieu nhap kho :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00036318 File Offset: 0x00034518
		public ActionResult ThemPhieuNhapKho(TPhieuNhapxuatthuoc objPhieuNhap, List<TPhieuNhapxuatthuocChitiet> arrPhieuNhapCts)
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
				this.log.Error<Exception>("Loi trong qua trinh them phieu nhap kho :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000364E8 File Offset: 0x000346E8
		public ActionResult UpdatePhieuNhapKho(TPhieuNhapxuatthuoc objPhieuNhap, List<TPhieuNhapxuatthuocChitiet> arrPhieuNhapCts)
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

		// Token: 0x060002C6 RID: 710 RVA: 0x0003669C File Offset: 0x0003489C
		public ActionResult XacNhanPhieuNhapKho(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_LUACHON_APDUNG", "0", false), 0) == 1;
						bool flag2 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("TUDONG_CAPNHAT_GIADICHVU", "0", false), 0) == 1;
						bool flag3 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_CHOPHEPNHAPGIAPHUTHU", "0", false), 0) == 1;
						SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuocChitiet.Schema).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu);
						TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuNhapxuatthuocChitietCollection>();
						objPhieuNhap.NgayXacnhan = new DateTime?(ngayxacnhan);
						foreach (TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet in tphieuNhapxuatthuocChitietCollection)
						{
							long num = -1L;
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(objPhieuNhap.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? idKhonhap = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (idKhonhap != null) ? new int?((int)idKhonhap.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, new long?(-1L), new long?(num), new DateTime?(ngayxacnhan), tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(num).Set(TPhieuNhapxuatthuocChitiet.Columns.NgayNhap).EqualTo(ngayxacnhan.Date).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							new TBiendongThuoc
							{
								IdPhieu = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieu)),
								IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdPhieuchitiet)),
								MaPhieu = Utility.sDbnull(objPhieuNhap.MaPhieu),
								NgayNhap = new DateTime?(ngayxacnhan.Date),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan)),
								ThuocVay = objPhieuNhap.PhieuVay,
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaNhap)),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								SoChungtuKemtheo = objPhieuNhap.SoChungtuKemtheo,
								PhuThu = new decimal?(0m),
								SoLuong = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								Vat = new int?(Utility.Int32Dbnull(objPhieuNhap.Vat)),
								IdNhanvien = new short?(Utility.Int16Dbnull(objPhieuNhap.IdNhanvien)),
								IdKho = new short?(Utility.Int16Dbnull(objPhieuNhap.IdKhonhap)),
								NgayHethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan.Date),
								MaNhacungcap = tphieuNhapxuatthuocChitiet.MaNhacungcap,
								SoLo = tphieuNhapxuatthuocChitiet.SoLo,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								SoDky = tphieuNhapxuatthuocChitiet.SoDky,
								SoQdinhthau = tphieuNhapxuatthuocChitiet.SoQdinhthau,
								MaLoaiphieu = new byte?(Utility.ByteDbnull(objPhieuNhap.LoaiPhieu)),
								TenLoaiphieu = Utility.sDbnull(objPhieuNhap.TenLoaiphieu),
								NgayBiendong = objPhieuNhap.NgayXacnhan,
								NgayHoadon = new DateTime?(objPhieuNhap.NgayHoadon),
								IdThuockho = new long?(num),
								MotaThem = objPhieuNhap.MotaThem,
								GiaBhyt = tphieuNhapxuatthuocChitiet.GiaBhyt,
								GiaBhytCu = tphieuNhapxuatthuocChitiet.GiaBhytCu,
								GiaPhuthuDungtuyen = tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen,
								GiaPhuthuTraituyen = tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen,
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								DuTru = new byte?(0),
								KieuThuocvattu = objPhieuNhap.KieuThuocvattu,
								IsNew = true
							}.Save();
							if ((Utility.ByteDbnull(tphieuNhapxuatthuocChitiet.CoBhyt, 0) == 1 && flag) || flag2)
							{
								DmucDoituongkcbCollection dmucDoituongkcbCollection = new Select().From(DmucDoituongkcb.Schema).ExecuteAsCollection<DmucDoituongkcbCollection>();
								DmucThuoc dmucThuoc = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(tphieuNhapxuatthuocChitiet.IdThuoc).ExecuteSingle<DmucThuoc>();
								if (dmucDoituongkcbCollection != null && dmucThuoc != null)
								{
									new Update(DmucThuoc.Schema).Set(DmucThuoc.Columns.DonGia).EqualTo(tphieuNhapxuatthuocChitiet.DonGia).Set(DmucThuoc.Columns.GiaDv).EqualTo(tphieuNhapxuatthuocChitiet.GiaBan).Set(DmucThuoc.Columns.GiaBhyt).EqualTo(tphieuNhapxuatthuocChitiet.GiaBhyt).Set(DmucThuoc.Columns.PhuthuDungtuyen).EqualTo(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen).Set(DmucThuoc.Columns.PhuthuTraituyen).EqualTo(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(dmucThuoc.IdThuoc).Execute();
									foreach (DmucDoituongkcb dmucDoituongkcb in dmucDoituongkcbCollection)
									{
										if ((Utility.ByteDbnull(tphieuNhapxuatthuocChitiet.CoBhyt, 0) == 1 && flag && dmucDoituongkcb.IdLoaidoituongKcb == 0) || (flag2 && dmucDoituongkcb.IdLoaidoituongKcb == 1))
										{
											decimal num2 = 0m;
											decimal num3 = 0m;
											decimal num4 = 0m;
											bool flag4 = false;
											QheDoituongThuoc qheDoituongThuoc = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(tphieuNhapxuatthuocChitiet.IdThuoc).And(QheDoituongThuoc.Columns.IdLoaidoituongKcb).IsEqualTo(dmucDoituongkcb.IdLoaidoituongKcb).ExecuteSingle<QheDoituongThuoc>();
											if (qheDoituongThuoc != null)
											{
												if (dmucDoituongkcb.IdLoaidoituongKcb == 0)
												{
													if (Utility.ByteDbnull(tphieuNhapxuatthuocChitiet.CoBhyt, 0) == 1 && flag)
													{
														flag4 = true;
														num2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt, 0);
														num3 = (flag3 ? Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, 0) : qheDoituongThuoc.PhuthuDungtuyen.Value);
														num4 = (flag3 ? Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, 0) : qheDoituongThuoc.PhuthuTraituyen.Value);
													}
												}
												else if (flag2)
												{
													flag4 = true;
													num2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan, 0);
													num3 = qheDoituongThuoc.PhuthuDungtuyen.Value;
													num4 = qheDoituongThuoc.PhuthuTraituyen.Value;
												}
												if (flag4)
												{
													new Update(QheDoituongThuoc.Schema).Set(QheDoituongThuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(QheDoituongThuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(QheDoituongThuoc.Columns.DonGia).EqualTo(num2).Set(QheDoituongThuoc.Columns.PhuthuDungtuyen).EqualTo(num3).Set(QheDoituongThuoc.Columns.PhuthuTraituyen).EqualTo(num4).Where(QheDoituongThuoc.Columns.IdLoaidoituongKcb).IsEqualTo(dmucDoituongkcb.IdLoaidoituongKcb).And(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(tphieuNhapxuatthuocChitiet.IdThuoc).Execute();
												}
											}
											else
											{
												if (dmucDoituongkcb.IdLoaidoituongKcb == 0)
												{
													if (Utility.ByteDbnull(tphieuNhapxuatthuocChitiet.CoBhyt, 0) == 1 && flag)
													{
														flag4 = true;
														num2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt, 0);
														decimal num5 = flag3 ? Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, 0) : 0m;
														decimal num6 = flag3 ? Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, 0) : 0m;
													}
												}
												else if (flag2)
												{
													flag4 = true;
													num2 = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBan, 0);
												}
												if (flag4)
												{
													new QheDoituongThuoc
													{
														IdDoituongKcb = new int?((int)dmucDoituongkcb.IdDoituongKcb),
														IdLoaithuoc = new short?(dmucThuoc.IdLoaithuoc),
														IdThuoc = tphieuNhapxuatthuocChitiet.IdThuoc,
														TyleGiamgia = 0m,
														KieuGiamgia = "%",
														DonGia = Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaBhyt, 0),
														PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, 0)),
														PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, 0)),
														IdLoaidoituongKcb = (int)dmucDoituongkcb.IdLoaidoituongKcb,
														MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb,
														NguoiTao = globalVariables.UserName,
														NgayTao = new DateTime?(globalVariables.SysDate),
														MaKhoaThuchien = "ALL",
														IsNew = true
													}.Save();
												}
											}
										}
									}
								}
							}
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(globalVariables.gv_intIDNhanvien).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(ngayxacnhan).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh xac nhan don thuoc :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0003739C File Offset: 0x0003559C
		public ActionResult Kiemtrathuochuyxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhonhap).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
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
					this.log.Trace(string.Format("Thuốc thuộc phiếu chi tiết {0} không đủ số lượng để phát", objPhieuNhapCt.IdPhieuchitiet));
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00037510 File Offset: 0x00035710
		public ActionResult Kiemtrathuochuychuyenkho(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt)
		{
			ActionResult result;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhoxuat).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
				if (tthuockhoCollection.Count <= 0)
				{
					new TThuockho
					{
						IdThuoc = objPhieuNhapCt.IdThuoc,
						IdKho = Utility.Int32Dbnull(objPhieuNhap.IdKhoxuat),
						NgayHethan = objPhieuNhapCt.NgayHethan.Date,
						GiaNhap = objPhieuNhapCt.GiaNhap,
						GiaBan = objPhieuNhapCt.GiaBan,
						SoLuong = Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0),
						MaNhacungcap = objPhieuNhapCt.MaNhacungcap,
						Vat = objPhieuNhapCt.Vat.Value,
						SoLo = objPhieuNhapCt.SoLo,
						IsNew = true
					}.Save();
				}
				decimal num = Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0) + tthuockhoCollection[0].SoLuong;
				new Update(TThuockho.Schema).Set(TThuockho.Columns.SoLuong).EqualTo(num).Where(TThuockho.Columns.IdKho).IsEqualTo(objPhieuNhap.IdKhoxuat).And(TThuockho.Columns.IdThuoc).IsEqualTo(objPhieuNhapCt.IdThuoc).And(TThuockho.Columns.GiaNhap).IsEqualTo(objPhieuNhapCt.GiaNhap).And(TThuockho.Columns.GiaBan).IsEqualTo(objPhieuNhapCt.GiaBan).And(TThuockho.Columns.NgayHethan).IsEqualTo(objPhieuNhapCt.NgayHethan).And(TThuockho.Columns.Vat).IsEqualTo(objPhieuNhapCt.Vat).And(TThuockho.Columns.MaNhacungcap).IsEqualTo(objPhieuNhapCt.MaNhacungcap).And(TThuockho.Columns.SoLo).IsEqualTo(objPhieuNhapCt.SoLo).Execute();
				TThuockhoCollection tthuockhoCollection2 = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhonhap).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
				if (tthuockhoCollection2.Count <= 0)
				{
					result = ActionResult.Exceed;
				}
				else
				{
					decimal d = tthuockhoCollection2[0].SoLuong;
					d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
					if (d < 0m)
					{
						result = ActionResult.NotEnoughDrugInStock;
					}
					else
					{
						transactionScope.Complete();
						result = ActionResult.Success;
					}
				}
			}
			return result;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0003796C File Offset: 0x00035B6C
		public ActionResult HuyXacNhanPhieuNhapKho(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
		{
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
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(-1).Set(TPhieuNhapxuatthuocChitiet.Columns.NgayNhap).EqualTo(null).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							short? idKhonhap = objPhieuNhap.IdKhonhap;
							StoredProcedure storedProcedure = SPs.ThuocXuatkho((idKhonhap != null) ? new int?((int)idKhonhap.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(objPhieuNhap.Vat)), tphieuNhapxuatthuocChitiet.SoLuong, tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(0), errMsg);
							storedProcedure.Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.IdNhanvien).EqualTo(-1).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(null).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(0).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi hủy xác nhận nhập kho", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000072 RID: 114
		private Logger log;
	}
}
