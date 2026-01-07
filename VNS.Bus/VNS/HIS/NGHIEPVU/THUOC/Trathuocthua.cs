using System;
using System.Collections.Generic;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x02000029 RID: 41
	public class Trathuocthua
	{
		// Token: 0x060002CC RID: 716 RVA: 0x00037C94 File Offset: 0x00035E94
		public Trathuocthua()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00037CAC File Offset: 0x00035EAC
		public static bool ThuocNoitruKiemtraThuoctralai(long id_capphat, long id_donthuoc)
		{
			return SPs.ThuocNoitruKiemtraThuoctralai(new long?(id_capphat), new long?(id_donthuoc)).GetDataSet().Tables[0].Rows.Count > 0;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00037CEC File Offset: 0x00035EEC
		public ActionResult CappnhatPhieuTrathuocthua(TPhieutrathuocthua _phieutra, List<long> lstIdCt)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(TPhieutrathuocthua.Schema).Set(TPhieutrathuocthua.NgayLapphieuColumn).EqualTo(_phieutra.NgayLapphieu.Date).Set(TPhieutrathuocthua.NguoiLapphieuColumn).EqualTo(_phieutra.NguoiLapphieu).Set(TPhieutrathuocthua.IdKhoatraColumn).EqualTo(_phieutra.IdKhoatra).Set(TPhieutrathuocthua.IdKhonhanColumn).EqualTo(_phieutra.IdKhonhan).Set(TPhieutrathuocthua.NgaySuaColumn).EqualTo(_phieutra.NgaySua.Value).Set(TPhieutrathuocthua.NguoiSuaColumn).EqualTo(_phieutra.NguoiSua).Where(TPhieutrathuocthua.IdColumn).IsEqualTo(_phieutra.Id).Execute();
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.IdPhieutralai).EqualTo(-1).Set(TPhieuCapphatChitiet.Columns.TrangthaiTralai).EqualTo(0).Where(TPhieuCapphatChitiet.Columns.IdPhieutralai).IsEqualTo(_phieutra.Id).Execute();
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.IdPhieutralai).EqualTo(_phieutra.Id).Set(TPhieuCapphatChitiet.Columns.TrangthaiTralai).EqualTo(1).Where(TPhieuCapphatChitiet.Columns.IdChitiet).In(lstIdCt).Execute();
						transactionScope.Complete();
					}
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi cập nhật phiếu trả thuốc thừa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00037F14 File Offset: 0x00036114
		public ActionResult ThemPhieutrathuocthua(TPhieutrathuocthua _phieutra, List<long> lstIdCt)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						_phieutra.IsNew = true;
						_phieutra.Save();
						if (_phieutra.Id > 0L)
						{
							new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.IdPhieutralai).EqualTo(_phieutra.Id).Set(TPhieuCapphatChitiet.Columns.TrangthaiTralai).EqualTo(1).Where(TPhieuCapphatChitiet.Columns.IdChitiet).In(lstIdCt).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi thêm phiếu trả thuốc thừa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00038014 File Offset: 0x00036214
		public ActionResult XoaPhieuTrathuocthua(int idphieu)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(TPhieutrathuocthua.Schema).Where(TPhieutrathuocthua.Columns.Id).IsEqualTo(idphieu).Execute();
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.IdPhieutralai).EqualTo(-1).Set(TPhieuCapphatChitiet.Columns.TrangthaiTralai).EqualTo(0).Where(TPhieuCapphatChitiet.Columns.IdPhieutralai).IsEqualTo(idphieu).Execute();
						transactionScope.Complete();
					}
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xóa phiếu trả thuốc thừa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0003811C File Offset: 0x0003631C
		public ActionResult Xacnhanphieutrathuocthua(TPhieutrathuocthua _phieutrathuocthua)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						long id = _phieutrathuocthua.Id;
						short idKhonhan = _phieutrathuocthua.IdKhonhan;
						DateTime value = _phieutrathuocthua.NgayTra.Value;
						int value2 = (int)_phieutrathuocthua.NguoiTra.Value;
						TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdPhieutralai).IsEqualTo(id).ExecuteAsCollection<TPhieuCapphatChitietCollection>();
						bool flag = false;
						foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in tphieuCapphatChitietCollection)
						{
							flag = true;
							KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(tphieuCapphatChitiet.IdChitietdonthuoc).ExecuteSingle<KcbDonthuocChitiet>();
							TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).ExecuteSingle<TPhieuXuatthuocBenhnhanChitiet>();
							TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = ReadOnlyRecord<TPhieuXuatthuocBenhnhan>.FetchByID(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
							if (kcbDonthuocChitiet == null)
							{
								return ActionResult.Exceed;
							}
							long num = -1L;
							long value3 = tphieuXuatthuocBenhnhanChitiet.IdThuockho.Value;
							DateTime? ngayhethan = new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuXuatthuocBenhnhanChitiet.GiaNhap);
							decimal? giaBan = tphieuXuatthuocBenhnhanChitiet.GiaBan;
							decimal? soLuongtralai = tphieuCapphatChitiet.SoLuongtralai;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
							int? idthuoc = new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
							short? idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soLuongtralai, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, new long?(tphieuXuatthuocBenhnhanChitiet.IdThuockho.Value), new long?(num), tphieuXuatthuocBenhnhanChitiet.NgayNhap, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, _phieutrathuocthua.KieuThuocVt);
							storedProcedure.Execute();
							num = (long)Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
							if (num != -1L)
							{
								kcbDonthuocChitiet.IdThuockho = new long?(num);
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdThuockho).IsEqualTo(value3).Execute();
								new Update(TBiendongThuoc.Schema).Set(TBiendongThuoc.Columns.IdThuockho).EqualTo(num).Where(TBiendongThuoc.Columns.IdThuockho).IsEqualTo(value3).Execute();
								new Update(TPhieuXuatthuocBenhnhanChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(value3).Execute();
								new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(value3).Execute();
							}
							tphieuCapphatChitiet.TrangthaiTralai = new byte?(2);
							tphieuCapphatChitiet.IsNew = false;
							tphieuCapphatChitiet.MarkOld();
							tphieuCapphatChitiet.Save();
							new TBiendongThuoc
							{
								NgayHethan = new DateTime?(kcbDonthuocChitiet.NgayHethan),
								IdThuockho = kcbDonthuocChitiet.IdThuockho,
								SoLo = kcbDonthuocChitiet.SoLo,
								SoDky = kcbDonthuocChitiet.SoDky,
								SoQdinhthau = kcbDonthuocChitiet.SoQdinhthau,
								MaNhacungcap = kcbDonthuocChitiet.MaNhacungcap,
								Vat = new int?((int)kcbDonthuocChitiet.Vat.Value),
								QuayThuoc = tphieuXuatthuocBenhnhan.QuayThuoc,
								MaPhieu = Utility.sDbnull(_phieutrathuocthua.MaPhieu),
								Noitru = tphieuXuatthuocBenhnhan.Noitru,
								NgayHoadon = new DateTime?(value),
								NgayBiendong = new DateTime?(value),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								SoLuong = new decimal?(Utility.Int32Dbnull(tphieuCapphatChitiet.SoLuongtralai)),
								DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.DonGia)),
								GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.GiaBan)),
								GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.GiaNhap)),
								PhuThu = kcbDonthuocChitiet.PhuThu,
								SoHoadon = "-1",
								IdThuoc = Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdThuoc),
								IdPhieu = new int?((int)_phieutrathuocthua.Id),
								IdPhieuChitiet = new int?((int)tphieuCapphatChitiet.IdChitiet),
								IdNhanvien = new short?(globalVariables.gv_intIDNhanvien),
								NgayNhap = new DateTime?(value),
								GiaPhuthuTraituyen = kcbDonthuocChitiet.PhuthuTraituyen,
								GiaPhuthuDungtuyen = kcbDonthuocChitiet.PhuthuDungtuyen,
								MaNhacungcap = tphieuXuatthuocBenhnhanChitiet.MaNhacungcap,
								IdKho = new short?(_phieutrathuocthua.IdKhonhan),
								MaLoaiphieu = new byte?(Utility.ByteDbnull((LoaiPhieu)11)),
								TenLoaiphieu = Utility.TenLoaiPhieu((LoaiPhieu)11),
								IdKhoaLinh = new short?(_phieutrathuocthua.IdKhoatra),
								KieuThuocvattu = _phieutrathuocthua.KieuThuocVt,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.DonGia) * Utility.Int32Dbnull(tphieuCapphatChitiet.SoLuongtralai)),
								IsNew = true
							}.Save();
						}
						if (!flag)
						{
							return (ActionResult)16;
						}
						new Update(TPhieutrathuocthua.Schema).Set(TPhieutrathuocthua.TrangThaiColumn.ColumnName).EqualTo(1).Set(TPhieutrathuocthua.NgayTraColumn.ColumnName).EqualTo(value).Set(TPhieutrathuocthua.NguoiNhanColumn.ColumnName).EqualTo((globalVariablesPrivate.objNhanvien != null) ? globalVariablesPrivate.objNhanvien.IdNhanvien : globalVariables.gv_intIDNhanvien).Set(TPhieutrathuocthua.NguoiTraColumn.ColumnName).EqualTo(value2).Set(TPhieutrathuocthua.NgaySuaColumn.ColumnName).EqualTo(globalVariables.SysDate).Set(TPhieutrathuocthua.NguoiSuaColumn.ColumnName).EqualTo(globalVariables.UserName).Where(TPhieutrathuocthua.IdColumn).IsEqualTo(id).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xác nhận phiếu trả thuốc thừa", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00038908 File Offset: 0x00036B08
		public ActionResult HuyXacnhanphieuphieutrathuocthua(TPhieutrathuocthua _phieutrathuocthua, ref string errMsg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						bool flag = false;
						long id = _phieutrathuocthua.Id;
						short idKhonhan = _phieutrathuocthua.IdKhonhan;
						TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdPhieutralai).IsEqualTo(id).ExecuteAsCollection<TPhieuCapphatChitietCollection>();
						ActionResult actionResult = this.Kiemtratonthuoc(tphieuCapphatChitietCollection, idKhonhan);
						if (actionResult != ActionResult.Success)
						{
							return actionResult;
						}
						foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in tphieuCapphatChitietCollection)
						{
							flag = true;
							KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(tphieuCapphatChitiet.IdChitietdonthuoc).ExecuteSingle<KcbDonthuocChitiet>();
							TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).ExecuteSingle<TPhieuXuatthuocBenhnhanChitiet>();
							TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = ReadOnlyRecord<TPhieuXuatthuocBenhnhan>.FetchByID(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
							StoredProcedure storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(_phieutrathuocthua.IdKhonhan)), new int?(Utility.Int32Dbnull(tphieuCapphatChitiet.IdThuoc, -1)), new DateTime?(kcbDonthuocChitiet.NgayHethan), kcbDonthuocChitiet.GiaNhap, new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.GiaBan)), new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.Vat)), tphieuCapphatChitiet.SoLuongtralai, kcbDonthuocChitiet.IdThuockho, kcbDonthuocChitiet.MaNhacungcap, kcbDonthuocChitiet.SoLo, new int?(PropertyLib._HisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errMsg);
							storedProcedure.Execute();
							tphieuCapphatChitiet.TrangthaiTralai = new byte?(1);
							tphieuCapphatChitiet.IsNew = false;
							tphieuCapphatChitiet.MarkOld();
							tphieuCapphatChitiet.Save();
						}
						new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieu).IsEqualTo(_phieutrathuocthua.Id).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo((LoaiPhieu)11).Execute();
						if (!flag)
						{
							return (ActionResult)16;
						}
						new Update(TPhieutrathuocthua.Schema).Set(TPhieutrathuocthua.TrangThaiColumn.ColumnName).EqualTo(0).Set(TPhieutrathuocthua.NgayTraColumn.ColumnName).EqualTo(null).Set(TPhieutrathuocthua.NguoiNhanColumn.ColumnName).EqualTo(-1).Set(TPhieutrathuocthua.NguoiTraColumn.ColumnName).EqualTo(-1).Set(TPhieutrathuocthua.NgaySuaColumn.ColumnName).EqualTo(null).Set(TPhieutrathuocthua.NguoiSuaColumn.ColumnName).EqualTo("").Where(TPhieutrathuocthua.IdColumn).IsEqualTo(id).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi hủy xác nhận phiếu trả thuốc thừa", ex);
				errMsg = ex.Message;
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00038CD8 File Offset: 0x00036ED8
		public ActionResult Kiemtratonthuoc(TPhieuCapphatChitietCollection lstChitiet, short ID_KHO)
		{
			ActionResult result;
			try
			{
				foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in lstChitiet)
				{
					if (tphieuCapphatChitiet.DaLinh == 1)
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

		// Token: 0x060002D4 RID: 724 RVA: 0x00038D84 File Offset: 0x00036F84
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

		// Token: 0x04000075 RID: 117
		private Logger log;
	}
}
