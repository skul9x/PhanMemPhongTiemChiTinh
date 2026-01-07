using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002F RID: 47
	public class XuatThuoc
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0003FCE4 File Offset: 0x0003DEE4
		public XuatThuoc()
		{
			this.log = LogManager.GetLogger("KCB_KEDONTHUOC");
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0003FD00 File Offset: 0x0003DF00
		public ActionResult LinhThuocBenhNhan(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrPresDetails, TPhieuXuatthuocBenhnhan objXuatBnhan)
		{
			ActionResult result;
			try
			{
				HisDuocProperties hisDuocProperties = new HisDuocProperties();
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						hisDuocProperties = PropertyLib._HisDuocProperties;
						objXuatBnhan.IdBenhnhan = objDonthuoc.IdBenhnhan;
						objXuatBnhan.MaLuotkham = objDonthuoc.MaLuotkham;
						objXuatBnhan.MaPhieu = THU_VIEN_CHUNG.MaPhieuXuatBN();
						objXuatBnhan.Noitru = new byte?(Utility.ByteDbnull(objDonthuoc.Noitru));
						objXuatBnhan.TenKhongdau = Utility.UnSignedCharacter(objXuatBnhan.TenBenhnhan);
						objXuatBnhan.IdDonthuoc = new long?((long)Utility.Int32Dbnull(objDonthuoc.IdDonthuoc));
						objXuatBnhan.IsNew = true;
						objXuatBnhan.Save();
						int value = 0;
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objDonthuoc.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objDonthuoc.IdBenhnhan);
						KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
						if (kcbLuotkham != null)
						{
							value = Utility.Int32Dbnull(kcbLuotkham.PtramBhyt);
						}
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrPresDetails)
						{
							ActionResult actionResult = this.TruThuocTrongKho(objDonthuoc, kcbDonthuocChitiet, objXuatBnhan);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 == ActionResult.NotEnoughDrugInStock)
							{
								return actionResult;
							}
							new TXuatthuocTheodon
							{
								IdPhieuXuat = Utility.Int32Dbnull(objXuatBnhan.IdPhieu),
								IdThuoc = Utility.Int32Dbnull(kcbDonthuocChitiet.IdThuoc),
								NgayTao = new DateTime?(globalVariables.SysDate),
								SoLuong = Utility.DecimaltoDbnull(kcbDonthuocChitiet.SoLuong),
								NguoiTao = globalVariables.UserName,
								PhuThu = Utility.DecimaltoDbnull(kcbDonthuocChitiet.PhuThu),
								DonGia = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia),
								BnhanChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BnhanChitra),
								BhytChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra),
								ChiDan = Utility.sDbnull(kcbDonthuocChitiet.MotaThem),
								ChidanThem = Utility.sDbnull(kcbDonthuocChitiet.ChidanThem),
								SolanDung = Utility.sDbnull(kcbDonthuocChitiet.SolanDung),
								SoluongDung = Utility.sDbnull(kcbDonthuocChitiet.SoluongDung),
								CachDung = Utility.sDbnull(kcbDonthuocChitiet.CachDung),
								PtramBhyt = new int?(value),
								IdChitietdonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdChitietdonthuoc)),
								IdDonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdDonthuoc)),
								IsNew = true
							}.Save();
						}
						sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00040150 File Offset: 0x0003E350
		public ActionResult LinhThuocBenhNhanTaiQuay(long Pres_ID, short id_kho, DateTime ngaythuchien)
		{
			ActionResult result;
			try
			{
				string errorMessage = "";
				using (TransactionScope transactionScope = new TransactionScope())
				{
					KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Pres_ID);
					KcbDanhsachBenhnhan objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(kcbDonthuoc.IdBenhnhan);
					KcbLuotkham kcbLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(kcbDonthuoc.MaLuotkham);
					TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = this.CreatePhieuXuatBenhNhan(kcbDonthuoc, objBenhnhan, kcbLuotkham);
					tphieuXuatthuocBenhnhan.NgayXacnhan = new DateTime?(ngaythuchien);
					tphieuXuatthuocBenhnhan.MaPhieu = THU_VIEN_CHUNG.MaPhieuXuatBN();
					tphieuXuatthuocBenhnhan.IdKho = new short?(id_kho);
					tphieuXuatthuocBenhnhan.IsNew = true;
					tphieuXuatthuocBenhnhan.Save();
					int value = 0;
					if (kcbLuotkham != null)
					{
						value = Utility.Int32Dbnull(kcbLuotkham.PtramBhyt);
					}
					KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.IdKho).IsEqualTo(id_kho).ExecuteAsCollection<KcbDonthuocChitietCollection>();
					foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
					{
						TThuockho tthuockho = new Select().From(TThuockho.Schema).Where(TThuockho.IdThuockhoColumn).IsEqualTo(kcbDonthuocChitiet.IdThuockho).ExecuteSingle<TThuockho>();
						if (tthuockho.SoLuong < kcbDonthuocChitiet.SluongMua)
						{
							return ActionResult.NotEnoughDrugInStock;
						}
						this.UpdateXuatChiTietBN(kcbDonthuoc, kcbDonthuocChitiet, tthuockho, new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.SluongMua)), tphieuXuatthuocBenhnhan);
						StoredProcedure storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), kcbDonthuocChitiet.GiaNhap, new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), kcbDonthuocChitiet.SluongMua, new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(PropertyLib._HisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
						storedProcedure.Execute();
						TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
						txuatthuocTheodon.IdPhieuXuat = Utility.Int32Dbnull(tphieuXuatthuocBenhnhan.IdPhieu);
						txuatthuocTheodon.IdThuoc = Utility.Int32Dbnull(kcbDonthuocChitiet.IdThuoc);
						txuatthuocTheodon.NgayTao = new DateTime?(globalVariables.SysDate);
						txuatthuocTheodon.SoLuong = Utility.DecimaltoDbnull(kcbDonthuocChitiet.SluongMua);
						txuatthuocTheodon.NguoiTao = globalVariables.UserName;
						txuatthuocTheodon.PhuThu = Utility.DecimaltoDbnull(kcbDonthuocChitiet.PhuThu);
						txuatthuocTheodon.DonGia = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia);
						txuatthuocTheodon.BnhanChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BnhanChitra);
						txuatthuocTheodon.BhytChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra);
						txuatthuocTheodon.ChiDan = Utility.sDbnull(kcbDonthuocChitiet.MotaThem);
						txuatthuocTheodon.ChidanThem = Utility.sDbnull(kcbDonthuocChitiet.ChidanThem);
						txuatthuocTheodon.SolanDung = Utility.sDbnull(kcbDonthuocChitiet.SolanDung);
						txuatthuocTheodon.SoluongDung = Utility.sDbnull(kcbDonthuocChitiet.SoluongDung);
						txuatthuocTheodon.CachDung = Utility.sDbnull(kcbDonthuocChitiet.CachDung);
						txuatthuocTheodon.PtramBhyt = new int?(value);
						txuatthuocTheodon.IdChitietdonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdChitietdonthuoc));
						txuatthuocTheodon.IdDonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdDonthuoc));
						StoredProcedure storedProcedure2 = SPs.SpTXuatthuocTheodonInsert(new int?(txuatthuocTheodon.IdPhieuXuat), new int?(txuatthuocTheodon.IdThuoc), new decimal?(txuatthuocTheodon.SoLuong), new decimal?(txuatthuocTheodon.DonGia), new decimal?(txuatthuocTheodon.PhuThu), new decimal?(txuatthuocTheodon.BnhanChitra), new decimal?(txuatthuocTheodon.BhytChitra), txuatthuocTheodon.PtramBhyt, txuatthuocTheodon.ChiDan, txuatthuocTheodon.CachDung, txuatthuocTheodon.ChidanThem, txuatthuocTheodon.SolanDung, txuatthuocTheodon.SoluongDung, txuatthuocTheodon.NgayTao, txuatthuocTheodon.NguoiTao, txuatthuocTheodon.IdChitietdonthuoc, txuatthuocTheodon.IdDonthuoc, new DateTime?(ngaythuchien));
						storedProcedure2.Execute();
					}
					SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
					int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
					new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayXacnhan).EqualTo(ngaythuchien).Set(KcbDonthuoc.Columns.NgayCapphat).EqualTo(ngaythuchien).Set(KcbDonthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num).Set(KcbDonthuoc.Columns.NgayHuyxacnhan).EqualTo(null).Set(KcbDonthuoc.Columns.NguoiHuyxacnhan).EqualTo("").Set(KcbDonthuoc.Columns.LydoHuyxacnhan).EqualTo("").Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).Execute();
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0004078C File Offset: 0x0003E98C
		public ActionResult LinhThuocBenhNhan(long presId, short idKho, DateTime ngaythuchien)
		{
			ActionResult result;
			try
			{
				string errorMessage = "";
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						KcbDanhsachBenhnhan objBenhnhan = new KcbDanhsachBenhnhan();
						KcbLuotkham kcbLuotkham = new KcbLuotkham();
						KcbDonthuoc kcbDonthuoc = new KcbDonthuoc();
						this.log.Trace(string.Format("1.1 Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
						if (presId <= 0L)
						{
							return ActionResult.Error;
						}
						this.log.Trace(string.Format("1.1.1 Phát thuốc thành công của bệnh nhân: {0}", presId));
						kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(presId);
						this.log.Trace(string.Format("1.1.2 Phát thuốc thành công của bệnh nhân: {0}", presId));
						if (kcbDonthuoc == null)
						{
							return ActionResult.Error;
						}
						this.log.Trace(string.Format("1.1.3 Phát thuốc thành công của bệnh nhân: {0}", presId));
						objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(kcbDonthuoc.IdBenhnhan);
						kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(kcbDonthuoc.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(kcbDonthuoc.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
						this.log.Trace(string.Format("1.1.4 Phát thuốc thành công của bệnh nhân: {0}", kcbDonthuoc.IdBenhnhan));
						TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = this.CreatePhieuXuatBenhNhan(kcbDonthuoc, objBenhnhan, kcbLuotkham);
						this.log.Trace(string.Format("1.1.5 Phát thuốc thành công của bệnh nhân: {0}", ngaythuchien));
						tphieuXuatthuocBenhnhan.NgayXacnhan = new DateTime?(ngaythuchien);
						this.log.Trace(string.Format("1.1.7 Phát thuốc thành công của bệnh nhân: {0}", ngaythuchien));
						tphieuXuatthuocBenhnhan.MaPhieu = THU_VIEN_CHUNG.MaPhieuXuatBN();
						this.log.Trace(string.Format("1.1.8 Phát thuốc thành công của bệnh nhân: {0}", tphieuXuatthuocBenhnhan.MaPhieu));
						tphieuXuatthuocBenhnhan.IdKho = new short?(idKho);
						this.log.Trace(string.Format("1.2 Phát thuốc thành công của bệnh nhân: {0}", idKho));
						StoredProcedure storedProcedure = SPs.SpTPhieuXuatthuocBenhnhanInsert(new long?(tphieuXuatthuocBenhnhan.IdPhieu), tphieuXuatthuocBenhnhan.IdDonthuoc, tphieuXuatthuocBenhnhan.IdBenhnhan, tphieuXuatthuocBenhnhan.MaLuotkham, tphieuXuatthuocBenhnhan.MaPhieu, tphieuXuatthuocBenhnhan.NgayXacnhan, tphieuXuatthuocBenhnhan.NgayChot, tphieuXuatthuocBenhnhan.IdChot, tphieuXuatthuocBenhnhan.NgayHuychot, tphieuXuatthuocBenhnhan.NguoiHuychot, tphieuXuatthuocBenhnhan.LydoHuychot, tphieuXuatthuocBenhnhan.NgayKedon, tphieuXuatthuocBenhnhan.TenBenhnhan, tphieuXuatthuocBenhnhan.TenKhongdau, tphieuXuatthuocBenhnhan.GioiTinh, tphieuXuatthuocBenhnhan.ChanDoan, tphieuXuatthuocBenhnhan.MabenhChinh, tphieuXuatthuocBenhnhan.DiaChi, tphieuXuatthuocBenhnhan.NamSinh, tphieuXuatthuocBenhnhan.MatheBhyt, tphieuXuatthuocBenhnhan.IdDoituongKcb, tphieuXuatthuocBenhnhan.MaDoituongKcb, tphieuXuatthuocBenhnhan.IdCapphat, tphieuXuatthuocBenhnhan.IdNhanvien, tphieuXuatthuocBenhnhan.IdKhoaChidinh, tphieuXuatthuocBenhnhan.IdPhongChidinh, tphieuXuatthuocBenhnhan.IdBacsiKedon, tphieuXuatthuocBenhnhan.IdKho, tphieuXuatthuocBenhnhan.Noitru, tphieuXuatthuocBenhnhan.NguoiPhatthuoc, tphieuXuatthuocBenhnhan.NguoiTao, tphieuXuatthuocBenhnhan.NgayTao, tphieuXuatthuocBenhnhan.LoaiPhieu, tphieuXuatthuocBenhnhan.TenLoaiphieu, tphieuXuatthuocBenhnhan.QuayThuoc, tphieuXuatthuocBenhnhan.KieuThuocvattu);
						storedProcedure.Execute();
						tphieuXuatthuocBenhnhan.IdPhieu = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						this.log.Trace(string.Format("1.3 Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
						int value = 0;
						if (kcbLuotkham != null)
						{
							value = Utility.Int32Dbnull(kcbLuotkham.PtramBhyt);
						}
						KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(kcbDonthuoc.IdDonthuoc).AndExpression(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).Or(KcbDonthuocChitiet.Columns.TrangthaiTonghop).IsEqualTo(1).CloseExpression().And(KcbDonthuocChitiet.Columns.IdKho).IsEqualTo(idKho).ExecuteAsCollection<KcbDonthuocChitietCollection>();
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
						{
							if (kcbDonthuocChitiet.SoLuong != kcbDonthuocChitiet.SluongMua)
							{
								THU_VIEN_CHUNG.Log("XuatThuoc", globalVariables.UserName, string.Format("Số lượng mua {0} không bằng số lượng kê {1}", kcbDonthuocChitiet.SluongMua, kcbDonthuocChitiet.SoLuong), action.Select, "Class");
							}
							TThuockho tthuockho = new Select().From(TThuockho.Schema).Where(TThuockho.IdThuockhoColumn).IsEqualTo(kcbDonthuocChitiet.IdThuockho).ExecuteSingle<TThuockho>();
							if (tthuockho.SoLuong < kcbDonthuocChitiet.SoLuong)
							{
								return ActionResult.NotEnoughDrugInStock;
							}
							this.UpdateXuatChiTietBN(kcbDonthuoc, kcbDonthuocChitiet, tthuockho, new decimal?(kcbDonthuocChitiet.SoLuong), tphieuXuatthuocBenhnhan);
							this.log.Trace(string.Format("1.4 Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
							StoredProcedure storedProcedure2 = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), kcbDonthuocChitiet.GiaNhap, new decimal?(Utility.DecimaltoDbnull(kcbDonthuocChitiet.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(kcbDonthuocChitiet.SoLuong), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(PropertyLib._HisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure2.Execute();
							this.log.Trace(string.Format("1.5 Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
							TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
							txuatthuocTheodon.IdPhieuXuat = Utility.Int32Dbnull(tphieuXuatthuocBenhnhan.IdPhieu);
							txuatthuocTheodon.IdThuoc = Utility.Int32Dbnull(kcbDonthuocChitiet.IdThuoc);
							txuatthuocTheodon.NgayTao = new DateTime?(globalVariables.SysDate);
							txuatthuocTheodon.SoLuong = Utility.DecimaltoDbnull(kcbDonthuocChitiet.SoLuong);
							txuatthuocTheodon.NguoiTao = globalVariables.UserName;
							txuatthuocTheodon.PhuThu = Utility.DecimaltoDbnull(kcbDonthuocChitiet.PhuThu);
							txuatthuocTheodon.DonGia = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia);
							txuatthuocTheodon.BnhanChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BnhanChitra);
							txuatthuocTheodon.BhytChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra);
							txuatthuocTheodon.ChiDan = Utility.sDbnull(kcbDonthuocChitiet.MotaThem);
							txuatthuocTheodon.ChidanThem = Utility.sDbnull(kcbDonthuocChitiet.ChidanThem);
							txuatthuocTheodon.SolanDung = Utility.sDbnull(kcbDonthuocChitiet.SolanDung);
							txuatthuocTheodon.SoluongDung = Utility.sDbnull(kcbDonthuocChitiet.SoluongDung);
							txuatthuocTheodon.CachDung = Utility.sDbnull(kcbDonthuocChitiet.CachDung);
							txuatthuocTheodon.PtramBhyt = new int?(value);
							txuatthuocTheodon.IdChitietdonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdChitietdonthuoc));
							txuatthuocTheodon.IdDonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdDonthuoc));
							StoredProcedure storedProcedure3 = SPs.SpTXuatthuocTheodonInsert(new int?(txuatthuocTheodon.IdPhieuXuat), new int?(txuatthuocTheodon.IdThuoc), new decimal?(txuatthuocTheodon.SoLuong), new decimal?(txuatthuocTheodon.DonGia), new decimal?(txuatthuocTheodon.PhuThu), new decimal?(txuatthuocTheodon.BnhanChitra), new decimal?(txuatthuocTheodon.BhytChitra), txuatthuocTheodon.PtramBhyt, txuatthuocTheodon.ChiDan, txuatthuocTheodon.CachDung, txuatthuocTheodon.ChidanThem, txuatthuocTheodon.SolanDung, txuatthuocTheodon.SoluongDung, txuatthuocTheodon.NgayTao, txuatthuocTheodon.NguoiTao, txuatthuocTheodon.IdChitietdonthuoc, txuatthuocTheodon.IdDonthuoc, new DateTime?(ngaythuchien));
							storedProcedure3.Execute();
						}
						this.log.Trace(string.Format("1.5 Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
						SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.NgayCapphat).EqualTo(ngaythuchien).Set(KcbDonthuoc.Columns.NgayXacnhan).EqualTo(ngaythuchien).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num).Set(KcbDonthuoc.Columns.NgayHuyxacnhan).EqualTo(null).Set(KcbDonthuoc.Columns.NguoiHuyxacnhan).EqualTo("").Set(KcbDonthuoc.Columns.LydoHuyxacnhan).EqualTo("").Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
						this.log.Trace(string.Format("Phát thuốc thành công của bệnh nhân: {0}", kcbLuotkham.MaLuotkham));
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000411C0 File Offset: 0x0003F3C0
		public static bool InValiKiemTraDonThuocQuayThuoc(KcbDonthuocChitietCollection lstChitiet, byte noitru)
		{
			bool result;
			try
			{
				foreach (KcbDonthuocChitiet kcbDonthuocChitiet in lstChitiet)
				{
					if (CommonLoadDuoc.SoLuongTonTrongKho(kcbDonthuocChitiet.IdDonthuoc, Utility.Int32Dbnull(kcbDonthuocChitiet.IdKho, -1), kcbDonthuocChitiet.IdThuoc, Utility.Int64Dbnull(kcbDonthuocChitiet.IdThuockho, -1), new int?(0), noitru) < kcbDonthuocChitiet.SluongMua)
					{
						Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc, Vì thuốc :{0} số lượng tồn hiện tại trong kho không đủ\n Mời bạn xem lại số lượng", kcbDonthuocChitiet.IdThuoc));
						return false;
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000412C8 File Offset: 0x0003F4C8
		public static bool InValiKiemTraDonThuoc(KcbDonthuocChitietCollection lstChitiet, byte noitru)
		{
			bool result;
			try
			{
				foreach (KcbDonthuocChitiet kcbDonthuocChitiet in lstChitiet)
				{
					decimal d = CommonLoadDuoc.SoLuongTonTrongKho(kcbDonthuocChitiet.IdDonthuoc, Utility.Int32Dbnull(kcbDonthuocChitiet.IdKho, -1), kcbDonthuocChitiet.IdThuoc, Utility.Int64Dbnull(kcbDonthuocChitiet.IdThuockho, -1), new int?(0), noitru);
					if (d < kcbDonthuocChitiet.SoLuong)
					{
						Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc, Vì thuốc :{0} số lượng tồn hiện tại trong kho không đủ\n Mời bạn xem lại số lượng", kcbDonthuocChitiet.IdThuoc));
						return false;
					}
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000413B4 File Offset: 0x0003F5B4
		public TPhieuXuatthuocBenhnhan CreatePhieuXuatBenhNhan(KcbDonthuoc objDonthuoc, KcbDanhsachBenhnhan objBenhnhan, KcbLuotkham objLuotkham)
		{
			TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = new TPhieuXuatthuocBenhnhan();
			tphieuXuatthuocBenhnhan.IdBenhnhan = objDonthuoc.IdBenhnhan;
			tphieuXuatthuocBenhnhan.MaLuotkham = objDonthuoc.MaLuotkham;
			tphieuXuatthuocBenhnhan.NgayXacnhan = new DateTime?(globalVariables.SysDate);
			tphieuXuatthuocBenhnhan.IdPhongChidinh = new short?(Utility.Int16Dbnull(objDonthuoc.IdPhongkham));
			tphieuXuatthuocBenhnhan.IdKhoaChidinh = new short?(Utility.Int16Dbnull(objDonthuoc.IdKhoadieutri));
			tphieuXuatthuocBenhnhan.IdBacsiKedon = new short?(Utility.Int16Dbnull(objDonthuoc.IdBacsiChidinh));
			tphieuXuatthuocBenhnhan.IdDonthuoc = new long?(Utility.Int64Dbnull(objDonthuoc.IdDonthuoc));
			tphieuXuatthuocBenhnhan.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			if (objLuotkham != null)
			{
				tphieuXuatthuocBenhnhan.ChanDoan = Utility.sDbnull(objLuotkham.ChanDoan);
				tphieuXuatthuocBenhnhan.MabenhChinh = Utility.sDbnull(objLuotkham.MabenhChinh);
				tphieuXuatthuocBenhnhan.IdDoituongKcb = new short?(Utility.Int16Dbnull(objLuotkham.IdDoituongKcb));
				tphieuXuatthuocBenhnhan.MaDoituongKcb = objLuotkham.MaDoituongKcb;
				tphieuXuatthuocBenhnhan.MatheBhyt = Utility.sDbnull(objLuotkham.MatheBhyt);
			}
			tphieuXuatthuocBenhnhan.GioiTinh = objBenhnhan.GioiTinh;
			tphieuXuatthuocBenhnhan.KieuThuocvattu = objDonthuoc.KieuThuocvattu;
			tphieuXuatthuocBenhnhan.TenBenhnhan = Utility.sDbnull(objBenhnhan.TenBenhnhan);
			tphieuXuatthuocBenhnhan.TenKhongdau = Utility.sDbnull(Utility.UnSignedCharacter(objBenhnhan.TenBenhnhan));
			tphieuXuatthuocBenhnhan.DiaChi = Utility.sDbnull(objBenhnhan.DiaChi);
			tphieuXuatthuocBenhnhan.NamSinh = new int?(Utility.Int32Dbnull(objBenhnhan.NamSinh));
			tphieuXuatthuocBenhnhan.NgayKedon = new DateTime?(objDonthuoc.NgayKedon);
			tphieuXuatthuocBenhnhan.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuXuatthuocBenhnhan.NguoiTao = objDonthuoc.NguoiTao;
			tphieuXuatthuocBenhnhan.NguoiPhatthuoc = globalVariables.UserName;
			tphieuXuatthuocBenhnhan.QuayThuoc = new byte?((objDonthuoc.KieuDonthuoc == 2) ? 1 : 0);
			tphieuXuatthuocBenhnhan.Noitru = objDonthuoc.Noitru;
			tphieuXuatthuocBenhnhan.LoaiPhieu = new byte?(3);
			return tphieuXuatthuocBenhnhan;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000415DC File Offset: 0x0003F7DC
		public ActionResult LinhThuocBenhNhan_Tutruc(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrPresDetails, TPhieuXuatthuocBenhnhan objXuatBnhan)
		{
			ActionResult result;
			try
			{
				HisDuocProperties hisDuocProperties = new HisDuocProperties();
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						hisDuocProperties = PropertyLib._HisDuocProperties;
						objXuatBnhan.IdBenhnhan = objDonthuoc.IdBenhnhan;
						objXuatBnhan.MaLuotkham = objDonthuoc.MaLuotkham;
						objXuatBnhan.MaPhieu = THU_VIEN_CHUNG.MaPhieuXuatBN();
						objXuatBnhan.Noitru = new byte?(Utility.ByteDbnull(objDonthuoc.Noitru));
						objXuatBnhan.TenKhongdau = Utility.UnSignedCharacter(objXuatBnhan.TenBenhnhan);
						objXuatBnhan.IdDonthuoc = new long?((long)Utility.Int32Dbnull(objDonthuoc.IdDonthuoc));
						objXuatBnhan.IsNew = true;
						objXuatBnhan.Save();
						int value = 0;
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objDonthuoc.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objDonthuoc.IdBenhnhan);
						KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
						if (kcbLuotkham != null)
						{
							value = Utility.Int32Dbnull(kcbLuotkham.PtramBhyt);
						}
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrPresDetails)
						{
							ActionResult actionResult = this.TruThuocTrongTuTruc(objDonthuoc, kcbDonthuocChitiet, objXuatBnhan);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 == ActionResult.NotEnoughDrugInStock)
							{
								return actionResult;
							}
							new TXuatthuocTheodon
							{
								IdPhieuXuat = Utility.Int32Dbnull(objXuatBnhan.IdPhieu),
								IdThuoc = Utility.Int32Dbnull(kcbDonthuocChitiet.IdThuoc),
								NgayTao = new DateTime?(globalVariables.SysDate),
								SoLuong = Utility.DecimaltoDbnull(kcbDonthuocChitiet.SoLuong),
								NguoiTao = globalVariables.UserName,
								PhuThu = Utility.DecimaltoDbnull(kcbDonthuocChitiet.PhuThu),
								DonGia = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia),
								BnhanChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BnhanChitra),
								BhytChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra),
								ChiDan = Utility.sDbnull(kcbDonthuocChitiet.MotaThem),
								ChidanThem = Utility.sDbnull(kcbDonthuocChitiet.ChidanThem),
								SolanDung = Utility.sDbnull(kcbDonthuocChitiet.SolanDung),
								SoluongDung = Utility.sDbnull(kcbDonthuocChitiet.SoluongDung),
								CachDung = Utility.sDbnull(kcbDonthuocChitiet.CachDung),
								PtramBhyt = new int?(value),
								IdChitietdonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdChitietdonthuoc)),
								IdDonthuoc = new int?(Utility.Int32Dbnull(kcbDonthuocChitiet.IdDonthuoc)),
								IsNew = true
							}.Save();
						}
						sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00041A34 File Offset: 0x0003FC34
		public ActionResult Linhthuocnoitru(KcbDonthuoc objDonthuoc, TPhieuXuatthuocBenhnhan objXuatBnhan, int ID_KHO_XUAT, DateTime ngaythuchien)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOITRU_XACNHANDALINH_KHIXACNHANDONTHUOC", "0", false);
						HisDuocProperties hisDuocProperties = new HisDuocProperties();
						objXuatBnhan.IdBenhnhan = objDonthuoc.IdBenhnhan;
						objXuatBnhan.MaLuotkham = objDonthuoc.MaLuotkham;
						objXuatBnhan.MaPhieu = THU_VIEN_CHUNG.MaPhieuXuatBN();
						objXuatBnhan.Noitru = new byte?(Utility.ByteDbnull(objDonthuoc.Noitru));
						objXuatBnhan.TenKhongdau = Utility.UnSignedCharacter(objXuatBnhan.TenBenhnhan);
						objXuatBnhan.IdDonthuoc = new long?((long)Utility.Int32Dbnull(objDonthuoc.IdDonthuoc));
						objXuatBnhan.IsNew = true;
						objXuatBnhan.Save();
						int value = 0;
						SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objDonthuoc.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objDonthuoc.IdBenhnhan);
						KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
						if (kcbLuotkham != null)
						{
							value = Utility.Int32Dbnull(kcbLuotkham.PtramBhyt);
						}
						sqlQuery = new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(objXuatBnhan.IdCapphat).And(TPhieuCapphatChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc);
						TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuCapphatChitietCollection>();
						foreach (TPhieuCapphatChitiet tphieuCapphatChitiet in tphieuCapphatChitietCollection)
						{
							KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(tphieuCapphatChitiet.IdChitietdonthuoc).ExecuteSingle<KcbDonthuocChitiet>();
							if (kcbDonthuocChitiet == null)
							{
								return ActionResult.Exceed;
							}
							kcbDonthuocChitiet.SetColumnValue("id_kho", ID_KHO_XUAT);
							ActionResult actionResult = this.TruThuocTrongKho_Noitru(objDonthuoc, tphieuCapphatChitiet, kcbDonthuocChitiet, objXuatBnhan, ID_KHO_XUAT, ngaythuchien);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 == ActionResult.NotEnoughDrugInStock)
							{
								return actionResult;
							}
							new TXuatthuocTheodon
							{
								IdPhieuXuat = Utility.Int32Dbnull(objXuatBnhan.IdPhieu),
								IdThuoc = Utility.Int32Dbnull(tphieuCapphatChitiet.IdThuoc),
								NgayTao = new DateTime?(globalVariables.SysDate),
								SoLuong = tphieuCapphatChitiet.SoLuong,
								NguoiTao = globalVariables.UserName,
								PhuThu = Utility.DecimaltoDbnull(kcbDonthuocChitiet.PhuThu),
								DonGia = Utility.DecimaltoDbnull(kcbDonthuocChitiet.DonGia),
								BnhanChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BnhanChitra),
								BhytChitra = Utility.DecimaltoDbnull(kcbDonthuocChitiet.BhytChitra),
								ChiDan = Utility.sDbnull(kcbDonthuocChitiet.MotaThem),
								ChidanThem = Utility.sDbnull(kcbDonthuocChitiet.ChidanThem),
								SolanDung = Utility.sDbnull(kcbDonthuocChitiet.SolanDung),
								SoluongDung = Utility.sDbnull(kcbDonthuocChitiet.SoluongDung),
								CachDung = Utility.sDbnull(kcbDonthuocChitiet.CachDung),
								PtramBhyt = new int?(value),
								IdChitietdonthuoc = new int?(Utility.Int32Dbnull(tphieuCapphatChitiet.IdChitietdonthuoc)),
								IdDonthuoc = new int?(Utility.Int32Dbnull(tphieuCapphatChitiet.IdThuoc)),
								IsNew = true
							}.Save();
							if (a == "1")
							{
								tphieuCapphatChitiet.ThucLinh = new decimal?(tphieuCapphatChitiet.SoLuong);
								tphieuCapphatChitiet.IsNew = false;
								tphieuCapphatChitiet.MarkOld();
								tphieuCapphatChitiet.Save();
							}
						}
						byte b = (a == "1") ? 1 : 0;
						new Update(TPhieuCapphatChitiet.Schema).Set(TPhieuCapphatChitiet.Columns.DaLinh).EqualTo(b).Set(TPhieuCapphatChitiet.Columns.IdPhieuxuatthuocBenhnhan).EqualTo(objXuatBnhan.IdPhieu).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(objXuatBnhan.IdCapphat).Execute();
						sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
				}
				result = ActionResult.Success;
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh cap don thuoc {0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00042038 File Offset: 0x00040238
		private ActionResult TruThuocTrongKho_Noitru(KcbDonthuoc objDonthuoc, TPhieuCapphatChitiet objCapphatDetail, KcbDonthuocChitiet objDetail, TPhieuXuatthuocBenhnhan objPhieuXuatBnhan, int ID_KHO_XUAT, DateTime ngaythuchien)
		{
			string argument = "";
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						TThuockho tthuockho = new Select().From(TThuockho.Schema).Where(TThuockho.IdThuockhoColumn).IsEqualTo(objDetail.IdThuockho).ExecuteSingle<TThuockho>();
						if (tthuockho.SoLuong < objCapphatDetail.SoLuong)
						{
							return ActionResult.NotEnoughDrugInStock;
						}
						decimal num = 0m;
						decimal soLuong = objCapphatDetail.SoLuong;
						num = ((objDetail.SluongLinh == null) ? 0m : objDetail.SluongLinh.Value);
						num += soLuong;
						List<TThuockho> list = new List<TThuockho>();
						list.Add(tthuockho);
						decimal num2 = soLuong;
						if (list.Sum((TThuockho c) => c.SoLuong) < num2)
						{
							return ActionResult.NotEnoughDrugInStock;
						}
						foreach (TThuockho tthuockho2 in list)
						{
							string errorMessage = "";
							decimal num3 = Utility.Int32Dbnull(tthuockho2.SoLuong);
							decimal num4;
							StoredProcedure storedProcedure;
							if (num3 >= num2)
							{
								num4 = num3 - num2;
								this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho2, new decimal?(num2), objPhieuXuatBnhan);
								storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho2.IdKho)), new int?(Utility.Int32Dbnull(tthuockho2.IdThuoc, -1)), new DateTime?(tthuockho2.NgayHethan), objDetail.GiaNhap, new decimal?(Utility.DecimaltoDbnull(objDetail.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num2), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(PropertyLib._HisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
								storedProcedure.Execute();
								break;
							}
							num4 = num2 - num3;
							num2 = num4;
							this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho2, new decimal?(num3), objPhieuXuatBnhan);
							storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho2.IdKho)), new int?(Utility.Int32Dbnull(tthuockho2.IdThuoc, -1)), new DateTime?(tthuockho2.NgayHethan), objDetail.GiaNhap, new decimal?(Utility.DecimaltoDbnull(objDetail.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num3), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(PropertyLib._HisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
						}
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(1).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(tthuockho.IdThuockho).Set(KcbDonthuocChitiet.Columns.IdKho).EqualTo(ID_KHO_XUAT).Set(KcbDonthuocChitiet.Columns.NgayXacnhan).EqualTo(ngaythuchien).Set(KcbDonthuocChitiet.Columns.SluongLinh).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objDetail.IdChitietdonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi ban ra tu sp :{0}", argument);
				this.log.Error("loi trong qua trinh tru thuoc trong kho :{0}", ex.ToString());
			}
			return ActionResult.Success;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0004250C File Offset: 0x0004070C
		private ActionResult TruThuocTrongKho(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet objDetail, TPhieuXuatthuocBenhnhan objPhieuXuatBnhan)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string text = "";
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						TThuockhoCollection objThuocKhoCollection = this.GetObjThuocKhoCollection(objDetail);
						int num = Utility.Int32Dbnull(objDetail.SoLuong);
						if (objThuocKhoCollection.Sum((TThuockho c) => c.SoLuong) < num)
						{
							return ActionResult.NotEnoughDrugInStock;
						}
						foreach (TThuockho tthuockho in objThuocKhoCollection)
						{
							int num2 = Utility.Int32Dbnull(tthuockho.SoLuong);
							int num3;
							StoredProcedure storedProcedure;
							if (num2 >= num)
							{
								num3 = num2 - num;
								this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho, new decimal?(num), objPhieuXuatBnhan);
								storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), new decimal?(tthuockho.GiaNhap), new decimal?(Utility.DecimaltoDbnull(tthuockho.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
								storedProcedure.Execute();
								break;
							}
							num3 = num - num2;
							num = num3;
							this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho, new decimal?(num2), objPhieuXuatBnhan);
							storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), new decimal?(tthuockho.GiaNhap), new decimal?(Utility.DecimaltoDbnull(tthuockho.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num2), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
						}
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objDetail.IdChitietdonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi ban ra tu sp :{0}", text);
				this.log.Error("loi trong qua trinh tru thuoc trong kho :{0}", ex.ToString());
			}
			return ActionResult.Success;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000428F8 File Offset: 0x00040AF8
		private ActionResult TruThuocTrongTuTruc(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet objDetail, TPhieuXuatthuocBenhnhan objPhieuXuatBnhan)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string text = "";
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						decimal num = 0m;
						decimal num2 = 0m;
						num = ((objDetail.SluongLinh == null) ? 0m : objDetail.SluongLinh.Value);
						if (objDetail.SluongLinh.Value <= 0m)
						{
							num2 = objDetail.SoLuong;
						}
						else if (objDetail.SluongMua.Value > objDetail.SluongLinh.Value)
						{
							num2 = objDetail.SluongMua.Value - objDetail.SluongLinh.Value;
						}
						num += num2;
						List<TThuockho> objThuocKhoCollection_Tutruc = this.GetObjThuocKhoCollection_Tutruc(objDetail, (int)objPhieuXuatBnhan.IdKho.Value);
						decimal num3 = num2;
						if (objThuocKhoCollection_Tutruc.Sum((TThuockho c) => c.SoLuong) < num3)
						{
							return ActionResult.NotEnoughDrugInStock;
						}
						foreach (TThuockho tthuockho in objThuocKhoCollection_Tutruc)
						{
							decimal num4 = Utility.Int32Dbnull(tthuockho.SoLuong);
							decimal num5;
							StoredProcedure storedProcedure;
							if (num4 >= num3)
							{
								num5 = num4 - num3;
								this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho, new decimal?(num3), objPhieuXuatBnhan);
								storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), new decimal?(tthuockho.GiaNhap), new decimal?(Utility.DecimaltoDbnull(tthuockho.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num3), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
								storedProcedure.Execute();
								break;
							}
							num5 = num3 - num4;
							num3 = num5;
							this.UpdateXuatChiTietBN(objDonthuoc, objDetail, tthuockho, new decimal?(num4), objPhieuXuatBnhan);
							storedProcedure = SPs.ThuocXuatkho(new int?(Utility.Int32Dbnull(tthuockho.IdKho)), new int?(Utility.Int32Dbnull(tthuockho.IdThuoc, -1)), new DateTime?(tthuockho.NgayHethan), new decimal?(tthuockho.GiaNhap), new decimal?(Utility.DecimaltoDbnull(tthuockho.GiaBan)), new decimal?(Utility.DecimaltoDbnull(tthuockho.Vat)), new decimal?(num4), new long?(tthuockho.IdThuockho), tthuockho.MaNhacungcap, tthuockho.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), text);
							storedProcedure.Execute();
						}
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(1).Set(KcbDonthuocChitiet.Columns.SluongLinh).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objDetail.IdChitietdonthuoc).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi ban ra tu sp :{0}", text);
				this.log.Error("loi trong qua trinh tru thuoc trong kho :{0}", ex.ToString());
			}
			return ActionResult.Success;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00042DAC File Offset: 0x00040FAC
		private TThuockhoCollection GetObjThuocKhoCollection(KcbDonthuocChitiet objDetail)
		{
			SqlQuery sqlQuery = new Select().From(TThuockho.Schema).Where(TThuockho.Columns.IdKho).IsEqualTo(objDetail.IdKho).And(TThuockho.Columns.NgayHethan).IsGreaterThanOrEqualTo(globalVariables.SysDate.Date).And(TThuockho.Columns.IdThuoc).IsEqualTo(objDetail.IdThuoc).And(TThuockho.Columns.SoLuong).IsGreaterThan(0).OrderAsc(new string[]
			{
				TThuockho.Columns.NgayHethan
			}).OrderAsc(new string[]
			{
				TThuockho.Columns.GiaNhap
			});
			return sqlQuery.ExecuteAsCollection<TThuockhoCollection>();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00042E68 File Offset: 0x00041068
		public DataTable GetObjThuocKhoCollection(int id_kho, int id_thuoc, int id_thuockho, decimal so_luong, byte id_loaidoituong_kcb, byte Dungtuyen, byte Noitru, byte tutuc)
		{
			this.log.Trace("2-->Bat dau lay thong tin thuoc ke don");
			DataTable dataTable = SPs.ThuocLaythuocTrongkhoKedon(new int?(id_kho), new int?(id_thuoc), new int?(id_thuockho), new byte?(id_loaidoituong_kcb), new byte?(Dungtuyen), new byte?(Noitru), new byte?(tutuc)).GetDataSet().Tables[0];
			this.log.Trace("2.1. Da lay xong thong tin thuoc trong kho ke don");
			DataTable dataTable2 = dataTable.Clone();
			DataTable dataTable3 = SPs.ThuocLaythuocKedontrongngayChuaxacnhan(new int?(id_kho), new int?(id_thuoc), new decimal?(so_luong)).GetDataSet().Tables[0];
			this.log.Trace("2.2. Da lay thong tin thuoc trong ngay chua xac nhan");
			List<TThuockho> list = new List<TThuockho>();
			decimal num = so_luong;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = dataTable3.Select(TThuockho.Columns.IdThuockho + "=" + Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]));
				decimal d;
				if (array.Length > 0)
				{
					d = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(" + KcbDonthuocChitiet.Columns.SoLuong + ")", "1=1"), 0);
				}
				else
				{
					d = 0m;
				}
				decimal num2 = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.SoLuong], 0) - d;
				decimal num3;
				if (num2 >= num)
				{
					num3 = num2 - num;
					dataRow[TThuockho.Columns.SoLuong] = num;
					if (Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.SoLuong], 0) > 0m)
					{
						dataTable2.ImportRow(dataRow);
					}
					break;
				}
				num3 = num - num2;
				num = num3;
				dataRow[TThuockho.Columns.SoLuong] = num2;
				if (Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.SoLuong], 0) > 0m)
				{
					dataTable2.ImportRow(dataRow);
				}
			}
			this.log.Trace("2-->Da lay xong thong tin thuoc dung de ke don");
			return dataTable2;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0004311C File Offset: 0x0004131C
		private List<TThuockho> GetObjThuocKhoCollection_Tutruc(KcbDonthuocChitiet objDetail, int KHO)
		{
			return new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().AddWhere(TThuockho.Columns.IdKho, Comparison.Equals, KHO).AND(TThuockho.Columns.NgayHethan, Comparison.GreaterOrEquals, globalVariables.SysDate.Date).AND(TThuockho.Columns.IdThuoc, Comparison.Equals, objDetail.IdThuoc).AND(TThuockho.Columns.SoLuong, Comparison.GreaterThan, 0).ORDER_BY(TThuockho.NgayHethanColumn, "ASC")).ToList<TThuockho>();
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000431A4 File Offset: 0x000413A4
		private void UpdateXuatChiTietBN(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet objDetail, TThuockho objTThuockho, decimal? iSoLuonTru, TPhieuXuatthuocBenhnhan objPhieuXuatBnhan)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
				{
					TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
					tphieuXuatthuocBenhnhanChitiet.IdPhieu = Utility.Int64Dbnull(objPhieuXuatBnhan.IdPhieu);
					tphieuXuatthuocBenhnhanChitiet.SoLuong = Utility.DecimaltoDbnull(iSoLuonTru);
					tphieuXuatthuocBenhnhanChitiet.ChiDan = objDetail.MotaThem;
					tphieuXuatthuocBenhnhanChitiet.IdThuoc = Utility.Int32Dbnull(objDetail.IdThuoc);
					tphieuXuatthuocBenhnhanChitiet.NgayHethan = objDetail.NgayHethan;
					tphieuXuatthuocBenhnhanChitiet.IdThuockho = objDetail.IdThuockho;
					tphieuXuatthuocBenhnhanChitiet.SoLo = objDetail.SoLo;
					tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = objDetail.MaNhacungcap;
					tphieuXuatthuocBenhnhanChitiet.Vat = (int)Utility.Int16Dbnull(objDetail.Vat);
					tphieuXuatthuocBenhnhanChitiet.DonGia = Utility.DecimaltoDbnull(objDetail.DonGia);
					tphieuXuatthuocBenhnhanChitiet.Vat = Utility.Int32Dbnull(objDetail.Vat);
					tphieuXuatthuocBenhnhanChitiet.GiaBan = new decimal?(Utility.DecimaltoDbnull(objDetail.GiaBan));
					tphieuXuatthuocBenhnhanChitiet.GiaNhap = Utility.DecimaltoDbnull(objDetail.GiaNhap);
					tphieuXuatthuocBenhnhanChitiet.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(objDetail.GiaBhyt));
					tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = new long?(objDetail.IdDonthuoc);
					tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = objDetail.PhuthuTraituyen;
					tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = objDetail.PhuthuDungtuyen;
					tphieuXuatthuocBenhnhanChitiet.IdKho = new short?(Utility.Int16Dbnull(objDetail.IdKho));
					tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = (long)Utility.Int32Dbnull(objDetail.IdChitietdonthuoc);
					tphieuXuatthuocBenhnhanChitiet.SoDky = Utility.sDbnull(objTThuockho.SoDky);
					tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = Utility.sDbnull(objTThuockho.SoQdinhthau);
					tphieuXuatthuocBenhnhanChitiet.NgayNhap = objTThuockho.NgayNhap;
					StoredProcedure storedProcedure = SPs.SpTPhieuXuatthuocBenhnhanChitietInsert(new long?(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet), new long?(tphieuXuatthuocBenhnhanChitiet.IdPhieu), tphieuXuatthuocBenhnhanChitiet.IdKho, new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc), new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong), new decimal?(tphieuXuatthuocBenhnhanChitiet.DonGia), new decimal?(tphieuXuatthuocBenhnhanChitiet.GiaNhap), tphieuXuatthuocBenhnhanChitiet.GiaBan, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, tphieuXuatthuocBenhnhanChitiet.SoLo, new int?(tphieuXuatthuocBenhnhanChitiet.Vat), new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan), new long?(tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc), tphieuXuatthuocBenhnhanChitiet.IdDonthuoc, tphieuXuatthuocBenhnhanChitiet.ChiDan, tphieuXuatthuocBenhnhanChitiet.IdThuockho, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.NgayNhap, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau);
					storedProcedure.Execute();
					tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
					TBiendongThuoc tbiendongThuoc = new TBiendongThuoc();
					tbiendongThuoc.NgayHethan = new DateTime?(objDetail.NgayHethan);
					tbiendongThuoc.IdThuockho = objDetail.IdThuockho;
					tbiendongThuoc.SoDky = objDetail.SoDky;
					tbiendongThuoc.SoQdinhthau = objDetail.SoQdinhthau;
					tbiendongThuoc.SoLo = objDetail.SoLo;
					tbiendongThuoc.MaNhacungcap = objDetail.MaNhacungcap;
					tbiendongThuoc.QuayThuoc = objPhieuXuatBnhan.QuayThuoc;
					tbiendongThuoc.MaPhieu = Utility.sDbnull(objPhieuXuatBnhan.MaPhieu);
					tbiendongThuoc.Noitru = objPhieuXuatBnhan.Noitru;
					tbiendongThuoc.NgayHoadon = new DateTime?(objDonthuoc.NgayKedon);
					tbiendongThuoc.NgayBiendong = objPhieuXuatBnhan.NgayXacnhan;
					tbiendongThuoc.NgayTao = new DateTime?(globalVariables.SysDate);
					tbiendongThuoc.NguoiTao = globalVariables.UserName;
					tbiendongThuoc.SoLuong = new decimal?(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.SoLuong));
					tbiendongThuoc.Vat = new int?(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
					tbiendongThuoc.DonGia = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.DonGia));
					tbiendongThuoc.GiaBan = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.GiaBan));
					tbiendongThuoc.GiaNhap = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.GiaNhap));
					tbiendongThuoc.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.GiaBhyt));
					tbiendongThuoc.PhuThu = objDetail.PhuThu;
					tbiendongThuoc.SoHoadon = "-1";
					tbiendongThuoc.IdThuoc = Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
					tbiendongThuoc.IdPhieu = new int?(Utility.Int32Dbnull(objPhieuXuatBnhan.IdPhieu));
					tbiendongThuoc.IdPhieuChitiet = new int?(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet));
					tbiendongThuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
					tbiendongThuoc.NgayNhap = objTThuockho.NgayNhap;
					tbiendongThuoc.KieuThuocvattu = objPhieuXuatBnhan.KieuThuocvattu;
					tbiendongThuoc.IdBenhnhan = objDetail.IdBenhnhan;
					tbiendongThuoc.MaLuotkham = objDetail.MaLuotkham;
					tbiendongThuoc.IdDoituongKcb = objPhieuXuatBnhan.IdDoituongKcb;
					tbiendongThuoc.GiaPhuthuTraituyen = objDetail.PhuthuTraituyen;
					tbiendongThuoc.GiaPhuthuDungtuyen = objDetail.PhuthuDungtuyen;
					tbiendongThuoc.MaNhacungcap = tphieuXuatthuocBenhnhanChitiet.MaNhacungcap;
					tbiendongThuoc.IdKho = new short?(Utility.Int16Dbnull(objPhieuXuatBnhan.IdKho));
					tbiendongThuoc.MaPhieu = Utility.sDbnull(objPhieuXuatBnhan.MaPhieu);
					tbiendongThuoc.MaLoaiphieu = new byte?(Utility.ByteDbnull(objPhieuXuatBnhan.LoaiPhieu));
					tbiendongThuoc.TenLoaiphieu = Utility.TenLoaiPhieu((LoaiPhieu)objPhieuXuatBnhan.LoaiPhieu.Value);
					tbiendongThuoc.IdKhoaLinh = objPhieuXuatBnhan.IdKhoaChidinh;
					tbiendongThuoc.KieuThuocvattu = objDonthuoc.KieuThuocvattu;
					tbiendongThuoc.ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.DonGia) * Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.SoLuong));
					StoredProcedure storedProcedure2 = SPs.SpTBiendongThuocInsert(new long?(tbiendongThuoc.IdBiendong), tbiendongThuoc.MaPhieu, tbiendongThuoc.IdKho, new int?(tbiendongThuoc.IdThuoc), tbiendongThuoc.NgayHethan, tbiendongThuoc.SoLuong, tbiendongThuoc.SluongChia, tbiendongThuoc.DonGia, tbiendongThuoc.ThanhTien, tbiendongThuoc.PhuThu, tbiendongThuoc.IdPhieuChitiet, tbiendongThuoc.IdPhieu, tbiendongThuoc.Vat, tbiendongThuoc.SoHoadon, tbiendongThuoc.MaNhacungcap, tbiendongThuoc.MaLoaiphieu, tbiendongThuoc.TenLoaiphieu, tbiendongThuoc.NgayHoadon, tbiendongThuoc.NgayBiendong, tbiendongThuoc.IdNhanvien, tbiendongThuoc.NguoiTao, tbiendongThuoc.NgayTao, tbiendongThuoc.IdKhoaLinh, tbiendongThuoc.GiaBan, tbiendongThuoc.GiaNhap, tbiendongThuoc.SoLo, tbiendongThuoc.IdThuockho, tbiendongThuoc.IdChuyen, tbiendongThuoc.KieuThuocvattu, tbiendongThuoc.MotaThem, tbiendongThuoc.SoChungtuKemtheo, tbiendongThuoc.Noitru, tbiendongThuoc.QuayThuoc, tbiendongThuoc.GiaBhyt, tbiendongThuoc.GiaBhytCu, tbiendongThuoc.GiaPhuthuDungtuyen, tbiendongThuoc.GiaPhuthuTraituyen, tbiendongThuoc.DuTru, tbiendongThuoc.NgayNhap, tbiendongThuoc.KieuBiendong, tbiendongThuoc.ThuocVay, tbiendongThuoc.IdBenhnhan, tbiendongThuoc.IdDoituongKcb, tbiendongThuoc.MaLuotkham, tbiendongThuoc.SoDky, tbiendongThuoc.SoQdinhthau);
					storedProcedure2.Execute();
					tbiendongThuoc.IdBiendong = Utility.Int64Dbnull(storedProcedure2.OutputValues[0]);
					sharedDbConnectionScope.Dispose();
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00043960 File Offset: 0x00041B60
		private void UpdateTrangThaiDonThuoc(KcbDonthuoc objDonthuoc)
		{
			using (TransactionScope transactionScope = new TransactionScope())
			{
				using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
				{
					new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(0).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
					new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
					sharedDbConnectionScope.Dispose();
				}
				transactionScope.Complete();
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00043A4C File Offset: 0x00041C4C
		public ActionResult XacNhanPhieuHuy_thanhly_thuoc(TPhieuNhapxuatthuoc objPhieuNhap, DateTime ngayxacnhan, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			string errorMessage = "";
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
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
							StoredProcedure storedProcedure = SPs.ThuocXuatkho((idKhoxuat != null) ? new int?((int)idKhoxuat.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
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
								SoLuong = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								IdThuockho = new long?(Utility.Int64Dbnull(tphieuNhapxuatthuocChitiet.IdChuyen)),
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
								MotaThem = objPhieuNhap.MotaThem,
								IsNew = true
							}.Save();
							new Delete().From(TblKedonthuocTempt.Schema).Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TblKedonthuocTempt.Columns.LoaiPhieu).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
						}
						new Update(TPhieuNhapxuatthuoc.Schema).Set(TPhieuNhapxuatthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(TPhieuNhapxuatthuoc.Columns.NguoiXacnhan).EqualTo(globalVariables.UserName).Set(TPhieuNhapxuatthuoc.Columns.NgayXacnhan).EqualTo(ngayxacnhan).Set(TPhieuNhapxuatthuoc.Columns.TrangThai).EqualTo(1).Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(objPhieuNhap.IdPhieu).And(TPhieuNhapxuatthuoc.LoaiPhieuColumn).IsEqualTo(objPhieuNhap.LoaiPhieu).Execute();
						sharedDbConnectionScope.Dispose();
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

		// Token: 0x06000312 RID: 786 RVA: 0x00044090 File Offset: 0x00042290
		public ActionResult HuyXacNhanPhieuHuy_thanhly_Thuoc(TPhieuNhapxuatthuoc objPhieuNhap, ref string errMsg)
		{
			HisDuocProperties hisDuocProperties = PropertyLib._HisDuocProperties;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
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
						sharedDbConnectionScope.Dispose();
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

		// Token: 0x06000313 RID: 787 RVA: 0x00044438 File Offset: 0x00042638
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
							storedProcedure = SPs.ThuocXuatkho((num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdChuyen, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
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
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								ThuocVay = new byte?(0),
								PhuThu = new decimal?(0m),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
								NgayTao = new DateTime?(globalVariables.SysDate),
								NguoiTao = globalVariables.UserName,
								ThanhTien = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.ThanhTien)),
								IdThuoc = Utility.Int32Dbnull(tphieuNhapxuatthuocChitiet.IdThuoc),
								IdThuockho = new long?(Utility.Int64Dbnull(tphieuNhapxuatthuocChitiet.IdThuockho)),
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
								Noitru = new byte?(0),
								QuayThuoc = new byte?(0),
								ThuocVay = new byte?(0),
								SoHoadon = Utility.sDbnull(objPhieuNhap.SoHoadon),
								PhuThu = new decimal?(0m),
								IdChuyen = new long?(-1L),
								DuTru = objPhieuNhap.DuTru,
								SoLuong = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)),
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
								MaLoaiphieu = new byte?(2),
								TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKho),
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
				this.log.Trace(ex.Message);
				Utility.CatchException("Lỗi khi xác nhận phiếu xuất kho", ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00044F10 File Offset: 0x00043110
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

		// Token: 0x06000315 RID: 789 RVA: 0x000450F4 File Offset: 0x000432F4
		public ActionResult Kiemtrathuocxacnhan(TPhieuNhapxuatthuoc objPhieuNhap, TPhieuNhapxuatthuocChitiet objPhieuNhapCt, ref string errMsg)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoController().FetchByQuery(TThuockho.CreateQuery().WHERE(TThuockho.IdKhoColumn.ColumnName, Comparison.Equals, objPhieuNhap.IdKhoxuat).AND(TThuockho.IdThuocColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.IdThuoc).AND(TThuockho.NgayHethanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayHethan.Date).AND(TThuockho.GiaNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaNhap).AND(TThuockho.GiaBanColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBan).AND(TThuockho.MaNhacungcapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.MaNhacungcap).AND(TThuockho.SoLoColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.SoLo).AND(TThuockho.NgayNhapColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.NgayNhap).AND(TThuockho.GiaBhytColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.GiaBhyt).AND(TThuockho.VatColumn.ColumnName, Comparison.Equals, objPhieuNhapCt.Vat));
			ActionResult result;
			if (tthuockhoCollection.Count <= 0)
			{
				errMsg = string.Format("ID thuốc={0}, không tồn tại trong kho {1}", objPhieuNhapCt.IdThuoc.ToString(), objPhieuNhap.IdKhonhap.ToString());
				this.log.Trace(errMsg);
				result = ActionResult.Exceed;
			}
			else
			{
				decimal d = tthuockhoCollection.Sum((TThuockho o) => o.SoLuong);
				d -= Utility.DecimaltoDbnull(objPhieuNhapCt.SoLuong, 0);
				if (d < 0m)
				{
					errMsg = string.Format("ID thuốc={0}, Số lượng còn trong kho {1}, Số lượng bị trừ {2}", objPhieuNhapCt.IdThuoc.ToString(), tthuockhoCollection[0].SoLuong.ToString(), objPhieuNhapCt.SoLuong.ToString());
					this.log.Trace(errMsg);
					result = ActionResult.NotEnoughDrugInStock;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			return result;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00045328 File Offset: 0x00043528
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
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.IdPhieuColumn).IsEqualTo(objPhieuNhap.IdPhieu).And(TBiendongThuoc.IdPhieuChitietColumn).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).And(TBiendongThuoc.MaLoaiphieuColumn).IsEqualTo(2).Execute();
							long value = -1L;
							new Update(TPhieuNhapxuatthuocChitiet.Schema).Set(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho).EqualTo(-1).Where(TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet).IsEqualTo(tphieuNhapxuatthuocChitiet.IdPhieuchitiet).Execute();
							DateTime? ngayhethan = new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap);
							decimal? giaban = new decimal?(tphieuNhapxuatthuocChitiet.GiaBan);
							decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat));
							int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							short? num = objPhieuNhap.IdKhoxuat;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaban, soLuong, vat, idthuoc, (num != null) ? new int?((int)num.GetValueOrDefault()) : null, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, tphieuNhapxuatthuocChitiet.SoDky, tphieuNhapxuatthuocChitiet.SoQdinhthau, tphieuNhapxuatthuocChitiet.IdThuockho, new long?(value), tphieuNhapxuatthuocChitiet.NgayNhap, tphieuNhapxuatthuocChitiet.GiaBhyt, tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen, tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen, tphieuNhapxuatthuocChitiet.KieuThuocvattu);
							storedProcedure.Execute();
							num = objPhieuNhap.IdKhonhap;
							storedProcedure = SPs.ThuocXuatkho((num != null) ? new int?((int)num.GetValueOrDefault()) : null, new int?(tphieuNhapxuatthuocChitiet.IdThuoc), new DateTime?(tphieuNhapxuatthuocChitiet.NgayHethan), new decimal?(tphieuNhapxuatthuocChitiet.GiaNhap), new decimal?(tphieuNhapxuatthuocChitiet.GiaBan), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.Vat)), new decimal?(Utility.DecimaltoDbnull(tphieuNhapxuatthuocChitiet.SoLuong)), tphieuNhapxuatthuocChitiet.IdThuockho, tphieuNhapxuatthuocChitiet.MaNhacungcap, tphieuNhapxuatthuocChitiet.SoLo, new int?(hisDuocProperties.XoaDulieuKhiThuocDaHet ? 1 : 0), errorMessage);
							storedProcedure.Execute();
							Thread.Sleep(100);
							long? idchitietdonthuoc = new long?(tphieuNhapxuatthuocChitiet.IdPhieuchitiet);
							long? iddonthuoc = new long?(tphieuNhapxuatthuocChitiet.IdPhieu);
							num = objPhieuNhap.IdKhoxuat;
							int? idkho = (num != null) ? new int?((int)num.GetValueOrDefault()) : null;
							int? idthuoc2 = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
							long? idThuockho = tphieuNhapxuatthuocChitiet.IdThuockho;
							byte? trangthai = new byte?(0);
							DateTime? ngaykedon = new DateTime?(globalVariables.SysDate);
							decimal? soLuong2 = tphieuNhapxuatthuocChitiet.SoLuong;
							byte? loaiPhieu = objPhieuNhap.LoaiPhieu;
							StoredProcedure storedProcedure2 = SPs.KcbTblKedonthuocTemptInsert(idchitietdonthuoc, iddonthuoc, idkho, idthuoc2, idThuockho, trangthai, ngaykedon, soLuong2, (loaiPhieu != null) ? new short?((short)loaiPhieu.GetValueOrDefault()) : null);
							storedProcedure2.Execute();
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
				this.log.Trace<Exception>(ex);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00045884 File Offset: 0x00043A84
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
								Thread.Sleep(100);
								long? idchitietdonthuoc = new long?(tphieuNhapxuatthuocChitiet.IdPhieuchitiet);
								long? iddonthuoc = new long?(tphieuNhapxuatthuocChitiet.IdPhieu);
								short? idKhoxuat = objPhieuNhap.IdKhoxuat;
								int? idkho = (idKhoxuat != null) ? new int?((int)idKhoxuat.GetValueOrDefault()) : null;
								int? idthuoc = new int?(tphieuNhapxuatthuocChitiet.IdThuoc);
								long? idThuockho = tphieuNhapxuatthuocChitiet.IdThuockho;
								byte? trangthai = new byte?(0);
								DateTime? ngaykedon = new DateTime?(globalVariables.SysDate);
								decimal? soLuong = tphieuNhapxuatthuocChitiet.SoLuong;
								byte? loaiPhieu = objPhieuNhap.LoaiPhieu;
								StoredProcedure storedProcedure = SPs.KcbTblKedonthuocTemptInsert(idchitietdonthuoc, iddonthuoc, idkho, idthuoc, idThuockho, trangthai, ngaykedon, soLuong, (loaiPhieu != null) ? new short?((short)loaiPhieu.GetValueOrDefault()) : null);
								storedProcedure.Execute();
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

		// Token: 0x06000318 RID: 792 RVA: 0x00045AEC File Offset: 0x00043CEC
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

		// Token: 0x06000319 RID: 793 RVA: 0x00045C78 File Offset: 0x00043E78
		public ActionResult XoaThongTinChiTietDonThuoc(ArrayList arrayList, int Pres_ID)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(arrayList).Execute();
						SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(Pres_ID);
						if (sqlQuery.GetRecordCount() <= 0)
						{
							ActiveRecord<KcbDonthuoc>.Delete(Pres_ID);
						}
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

		// Token: 0x0600031A RID: 794 RVA: 0x00045D74 File Offset: 0x00043F74
		public ActionResult XoaThongTinThongTinDonThuoc(int Pres_ID)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).In(new object[]
						{
							Pres_ID
						}).Execute();
						ActiveRecord<KcbDonthuoc>.Delete(Pres_ID);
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

		// Token: 0x0600031B RID: 795 RVA: 0x00045E4C File Offset: 0x0004404C
		public ActionResult ThayTheLoThuoc_KeNgoaiTru(KcbDonthuoc objPrescription, KcbDonthuocChitiet objPrescriptionDetail, int id_thuockho_moi, ref string returnmessage, string Form)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions
				{
					IsolationLevel = System.Transactions.IsolationLevel.Snapshot,
					Timeout = TimeSpan.FromMinutes(300.0)
				}))
				{
					using (new SharedDbConnectionScope())
					{
						int num = new Update(TblKedonthuocTempt.Schema).Set(TblKedonthuocTempt.Columns.IdThuockho).EqualTo(id_thuockho_moi).Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc).IsEqualTo(objPrescriptionDetail.IdChitietdonthuoc).And(TblKedonthuocTempt.Columns.IdDonthuoc).IsEqualTo(objPrescriptionDetail.IdDonthuoc).Execute();
						this.log.Trace("Update idthuoc_kho bảng tạm kê :{0}", objPrescriptionDetail.IdChitietdonthuoc);
						int num2 = new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(id_thuockho_moi).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(objPrescriptionDetail.IdChitietdonthuoc).AndExpression(KcbDonthuocChitiet.Columns.TrangthaiTonghop).IsEqualTo(0).Or(KcbDonthuocChitiet.Columns.TrangthaiTonghop).IsNull().CloseExpression().Execute();
						this.log.Trace("Update idthuoc_kho bảng kê đơn chi tiết:{0}", objPrescriptionDetail.IdChitietdonthuoc);
						if (num2 <= 0 || num <= 0)
						{
							return ActionResult.PresIsConfirmed;
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh chuyen id thuoc kho :{0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00046048 File Offset: 0x00044248
		public ActionResult HuyXacNhanDonThuocBN(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						HisDuocProperties hisDuocProperties = new HisDuocProperties();
						hisDuocProperties = PropertyLib._HisDuocProperties;
						int num = -1;
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDetails)
						{
							SqlQuery sqlQuery = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc);
							TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuXuatthuocBenhnhanChitietCollection>();
							foreach (TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet in tphieuXuatthuocBenhnhanChitietCollection)
							{
								DateTime? ngayhethan = new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan);
								decimal? dongia = new decimal?(tphieuXuatthuocBenhnhanChitiet.DonGia);
								decimal? giaBan = tphieuXuatthuocBenhnhanChitiet.GiaBan;
								decimal? soluong = new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong);
								decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
								int? idthuoc = new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
								short? idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
								StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soluong, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, new long?(-1L), new long?((long)num), objDonthuoc.NgayXacnhan, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, objDonthuoc.KieuThuocvattu);
								storedProcedure.Execute();
								new Delete().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).Execute();
								new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo(3).Execute();
								sqlQuery = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu).IsEqualTo(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
								if (sqlQuery.GetRecordCount() <= 0)
								{
									ActiveRecord<TPhieuXuatthuocBenhnhan>.Delete(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
								}
							}
							new Delete().From(TXuatthuocTheodon.Schema).Where(TXuatthuocTheodon.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
						}
						SqlQuery sqlQuery2 = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num2 = (sqlQuery2.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num2).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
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

		// Token: 0x0600031D RID: 797 RVA: 0x000464C0 File Offset: 0x000446C0
		public ActionResult HuyXacNhanDonThuocBN(long Pres_ID, int id_kho, DateTime ngay_huy, string lydohuy)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						HisDuocProperties hisDuocProperties = new HisDuocProperties();
						hisDuocProperties = PropertyLib._HisDuocProperties;
						KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Pres_ID);
						KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.IdKho).IsEqualTo(id_kho).ExecuteAsCollection<KcbDonthuocChitietCollection>();
						IEnumerable<KcbDonthuocChitiet> source = from p in kcbDonthuocChitietCollection
						where Utility.Byte2Bool(p.DaDung)
						select p;
						if (source.Any<KcbDonthuocChitiet>())
						{
							return (ActionResult)17;
						}
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
						{
							TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).ExecuteAsCollection<TPhieuXuatthuocBenhnhanChitietCollection>();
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
								StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soluong, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, new long?(tphieuXuatthuocBenhnhanChitiet.IdThuockho.Value), new long?(num), tphieuXuatthuocBenhnhanChitiet.NgayNhap, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, kcbDonthuoc.KieuThuocvattu);
								storedProcedure.Execute();
								num = (long)Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
								new Delete().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).Execute();
								new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).And(TBiendongThuoc.Columns.IdPhieu).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieu)).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo(LoaiPhieu.PhieuXuatKhoBenhNhan).Execute();
								if (num != -1L)
								{
									new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdThuockho).IsEqualTo(value).Execute();
									new Update(TBiendongThuoc.Schema).Set(TBiendongThuoc.Columns.IdThuockho).EqualTo(num).Where(TBiendongThuoc.Columns.IdThuockho).IsEqualTo(value).Execute();
									new Update(TPhieuXuatthuocBenhnhanChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(value).Execute();
								}
								long? idchitietdonthuoc = new long?(tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc);
								long? idDonthuoc = tphieuXuatthuocBenhnhanChitiet.IdDonthuoc;
								idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
								SPs.KcbTblKedonthuocTemptInsert(idchitietdonthuoc, idDonthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc), tphieuXuatthuocBenhnhanChitiet.IdThuockho, new byte?(0), new DateTime?(globalVariables.SysDate), new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong), new short?(Utility.Int16Dbnull(LoaiPhieu.PhieuXuatKhoBenhNhan))).Execute();
							}
							new Delete().From(TXuatthuocTheodon.Schema).Where(TXuatthuocTheodon.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(0).Set(KcbDonthuocChitiet.Columns.NgayXacnhan).EqualTo(DBNull.Value).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
						}
						new Delete().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdDonthuocColumn).IsEqualTo(Pres_ID).And(TPhieuXuatthuocBenhnhan.IdKhoColumn).IsEqualTo(id_kho).Execute();
						SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num2 = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num2).Set(KcbDonthuoc.Columns.NgayCapphat).EqualTo(null).Set(KcbDonthuoc.Columns.NgayXacnhan).EqualTo(null).Set(KcbDonthuoc.Columns.NgayHuyxacnhan).EqualTo(ngay_huy).Set(KcbDonthuoc.Columns.LydoHuyxacnhan).EqualTo(lydohuy).Set(KcbDonthuoc.Columns.NguoiHuyxacnhan).EqualTo(globalVariables.UserName).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).Execute();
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

		// Token: 0x0600031E RID: 798 RVA: 0x00046BDC File Offset: 0x00044DDC
		public ActionResult HuyXacNhanDonThuocBNTaiQuay(long Pres_ID, int id_kho, DateTime ngay_huy, string lydohuy)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					HisDuocProperties hisDuocProperties = new HisDuocProperties();
					hisDuocProperties = PropertyLib._HisDuocProperties;
					KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Pres_ID);
					KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdDonthuocColumn).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.IdKho).IsEqualTo(id_kho).ExecuteAsCollection<KcbDonthuocChitietCollection>();
					foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
					{
						TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).ExecuteAsCollection<TPhieuXuatthuocBenhnhanChitietCollection>();
						foreach (TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet in tphieuXuatthuocBenhnhanChitietCollection)
						{
							long num = -1L;
							long num2 = Utility.Int64Dbnull(tphieuXuatthuocBenhnhanChitiet.IdThuockho);
							DateTime? ngayhethan = new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan);
							decimal? dongia = new decimal?(tphieuXuatthuocBenhnhanChitiet.GiaNhap);
							decimal? giaBan = tphieuXuatthuocBenhnhanChitiet.GiaBan;
							decimal? soluong = new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong);
							decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
							int? idthuoc = new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
							short? idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
							StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soluong, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, Utility.sDbnull(tphieuXuatthuocBenhnhanChitiet.SoDky, ""), Utility.sDbnull(tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, ""), new long?(Utility.Int64Dbnull(tphieuXuatthuocBenhnhanChitiet.IdThuockho)), new long?(num), tphieuXuatthuocBenhnhanChitiet.NgayNhap, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, 0)), new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, 0)), kcbDonthuoc.KieuThuocvattu);
							storedProcedure.Execute();
							num = (long)Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
							new Delete().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).Execute();
							new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo(LoaiPhieu.PhieuXuatKhoBenhNhan).Execute();
							if (num != -1L)
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.IdThuockho).EqualTo(num).Where(KcbDonthuocChitiet.Columns.IdThuockho).IsEqualTo(num2).Execute();
								new Update(TBiendongThuoc.Schema).Set(TBiendongThuoc.Columns.IdThuockho).EqualTo(num).Where(TBiendongThuoc.Columns.IdThuockho).IsEqualTo(num2).Execute();
								new Update(TPhieuXuatthuocBenhnhanChitiet.Schema).Set(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).EqualTo(num).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho).IsEqualTo(num2).Execute();
							}
							SPs.KcbTblKedonthuocTemptInsert(new long?(kcbDonthuocChitiet.IdChitietdonthuoc), new long?(kcbDonthuocChitiet.IdDonthuoc), kcbDonthuocChitiet.IdKho, new int?(kcbDonthuocChitiet.IdThuoc), kcbDonthuocChitiet.IdThuockho, new byte?(0), new DateTime?(globalVariables.SysDate), new decimal?(kcbDonthuocChitiet.SoLuong), new short?(Utility.Int16Dbnull(LoaiPhieu.PhieuXuatKhoBenhNhan))).Execute();
						}
						new Delete().From(TXuatthuocTheodon.Schema).Where(TXuatthuocTheodon.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(0).Set(KcbDonthuocChitiet.Columns.NgayXacnhan).EqualTo(DBNull.Value).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
					}
					new Delete().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdDonthuocColumn).IsEqualTo(Pres_ID).And(TPhieuXuatthuocBenhnhan.IdKhoColumn).IsEqualTo(id_kho).Execute();
					SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
					int num3 = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
					new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayHuyxacnhan).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiHuyxacnhan).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num3).Set(KcbDonthuoc.Columns.NgayCapphat).EqualTo(null).Set(KcbDonthuoc.Columns.NgayXacnhan).EqualTo(null).Set(KcbDonthuoc.Columns.LydoHuyxacnhan).EqualTo(lydohuy).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).Execute();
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

		// Token: 0x0600031F RID: 799 RVA: 0x00047250 File Offset: 0x00045450
		public ActionResult HuyXacNhanDonThuocBN_Tutruc(KcbDonthuoc objDonthuoc, KcbDonthuocChitiet[] arrDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						HisDuocProperties hisDuocProperties = new HisDuocProperties();
						hisDuocProperties = PropertyLib._HisDuocProperties;
						int num = -1;
						foreach (KcbDonthuocChitiet kcbDonthuocChitiet in arrDetails)
						{
							SqlQuery sqlQuery = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc);
							TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = sqlQuery.ExecuteAsCollection<TPhieuXuatthuocBenhnhanChitietCollection>();
							foreach (TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet in tphieuXuatthuocBenhnhanChitietCollection)
							{
								DateTime? ngayhethan = new DateTime?(tphieuXuatthuocBenhnhanChitiet.NgayHethan);
								decimal? dongia = new decimal?(tphieuXuatthuocBenhnhanChitiet.DonGia);
								decimal? giaBan = tphieuXuatthuocBenhnhanChitiet.GiaBan;
								decimal? soluong = new decimal?(tphieuXuatthuocBenhnhanChitiet.SoLuong);
								decimal? vat = new decimal?(Utility.DecimaltoDbnull(tphieuXuatthuocBenhnhanChitiet.Vat));
								int? idthuoc = new int?(tphieuXuatthuocBenhnhanChitiet.IdThuoc);
								short? idKho = tphieuXuatthuocBenhnhanChitiet.IdKho;
								StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(ngayhethan, dongia, giaBan, soluong, vat, idthuoc, (idKho != null) ? new int?((int)idKho.GetValueOrDefault()) : null, tphieuXuatthuocBenhnhanChitiet.MaNhacungcap, tphieuXuatthuocBenhnhanChitiet.SoLo, tphieuXuatthuocBenhnhanChitiet.SoDky, tphieuXuatthuocBenhnhanChitiet.SoQdinhthau, new long?(-1L), new long?((long)num), objDonthuoc.NgayXacnhan, tphieuXuatthuocBenhnhanChitiet.GiaBhyt, tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen, tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen, objDonthuoc.KieuThuocvattu);
								storedProcedure.Execute();
								new Delete().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).Execute();
								new Delete().From(TBiendongThuoc.Schema).Where(TBiendongThuoc.Columns.IdPhieuChitiet).IsEqualTo(Utility.Int32Dbnull(tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet)).And(TBiendongThuoc.Columns.MaLoaiphieu).IsEqualTo(3).Execute();
								sqlQuery = new Select().From(TPhieuXuatthuocBenhnhanChitiet.Schema).Where(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu).IsEqualTo(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
								if (sqlQuery.GetRecordCount() <= 0)
								{
									ActiveRecord<TPhieuXuatthuocBenhnhan>.Delete(tphieuXuatthuocBenhnhanChitiet.IdPhieu);
								}
							}
							new Delete().From(TXuatthuocTheodon.Schema).Where(TXuatthuocTheodon.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangThai).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
						}
						SqlQuery sqlQuery2 = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
						int num2 = (sqlQuery2.GetRecordCount() <= 0) ? 1 : 0;
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(num2).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(objDonthuoc.IdDonthuoc).Execute();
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

		// Token: 0x0400007B RID: 123
		private Logger log;
	}
}
