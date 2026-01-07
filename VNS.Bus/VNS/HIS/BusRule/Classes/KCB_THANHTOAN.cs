using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000020 RID: 32
	public class KCB_THANHTOAN
	{
		// Token: 0x06000222 RID: 546 RVA: 0x00025A3F File Offset: 0x00023C3F
		public KCB_THANHTOAN()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00025A58 File Offset: 0x00023C58
		public DataTable LayDsachBenhnhanThanhtoan(int PatientID, string patient_code, string patientName, DateTime fromDate, DateTime toDate, string MaDoituongKcb, int BHYT, byte? noi_tru, string KieuTimKiem, string MAKHOATHIEN, string loaiBN)
		{
			return SPs.KcbThanhtoanLaydanhsachBenhnhanThanhtoan(new int?(-1), patient_code, patientName, new DateTime?(fromDate), new DateTime?(toDate), MaDoituongKcb, new int?(BHYT), noi_tru, KieuTimKiem, MAKHOATHIEN, loaiBN).GetDataSet().Tables[0];
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00025AA8 File Offset: 0x00023CA8
		public DataTable LaythongtininbienlaiDichvu(int? PaymentID, string MaLuotkham, int? PatientID)
		{
			int? num = PaymentID;
			long? idthanhtoan = (num != null) ? new long?((long)num.GetValueOrDefault()) : null;
			num = PatientID;
			return SPs.KcbThanhtoanLaythongtinInbienlaiDv(idthanhtoan, MaLuotkham, (num != null) ? new long?((long)num.GetValueOrDefault()) : null).GetDataSet().Tables[0];
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00025B18 File Offset: 0x00023D18
		public DataTable LaythongtininbienlaiBHYT(int? PaymentID, string MaLuotkham, int? PatientID)
		{
			int? num = PaymentID;
			long? idthanhtoan = (num != null) ? new long?((long)num.GetValueOrDefault()) : null;
			num = PatientID;
			return SPs.KcbThanhtoanLaythongtinInbienlaiBhyt(idthanhtoan, MaLuotkham, (num != null) ? new long?((long)num.GetValueOrDefault()) : null).GetDataSet().Tables[0];
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00025B88 File Offset: 0x00023D88
		public DataTable LaythongtininbienlaiDichvu_GiongBHYT(KcbThanhtoan objThanhtoan)
		{
			return SPs.BhytLaythongtinInphoi(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan)), new int?(0)).GetDataSet().Tables[0];
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00025BE8 File Offset: 0x00023DE8
		public DataTable LaythongtininbienlaiDichvu(KcbThanhtoan objThanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinInbienlaiDv(new long?(objThanhtoan.IdThanhtoan), objThanhtoan.MaLuotkham, new long?(objThanhtoan.IdBenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00025C2C File Offset: 0x00023E2C
		public DataTable LaythongtininbienlaiDichvuQuayThuoc(KcbThanhtoan objThanhtoan)
		{
			return SPs.QuaythuocThanhtoanLaythongtinInbienlaiDv(new long?(objThanhtoan.IdThanhtoan), objThanhtoan.MaLuotkham, new long?(objThanhtoan.IdBenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00025C70 File Offset: 0x00023E70
		public DataTable LaythongtininbienlaiBHYT(KcbThanhtoan objThanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinInbienlaiBhyt(new long?(objThanhtoan.IdThanhtoan), objThanhtoan.MaLuotkham, new long?(objThanhtoan.IdBenhnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00025CB4 File Offset: 0x00023EB4
		public ActionResult HuyThanhtoan(KcbThanhtoan objPayment, KcbLuotkham objPatientExam, string lydohuy, int idHdonLog, bool huyBienlai)
		{
			ActionResult result;
			try
			{
				KcbThanhtoan kcbThanhtoan = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.IdThanhtoanColumn.ColumnName).IsEqualTo(objPayment.IdThanhtoan).And(KcbThanhtoan.TrangthaiChotColumn.ColumnName).IsEqualTo(1).ExecuteSingle<KcbThanhtoan>();
				if (kcbThanhtoan != null)
				{
					Utility.ShowMsg("Thanh toán đang chọn đã được chốt nên bạn không thể hủy thanh toán. Mời bạn xem lại!");
					result = ActionResult.ExistedRecord;
				}
				else
				{
					KcbThanhtoanChitiet kcbThanhtoanChitiet = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(objPayment.IdThanhtoan).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(1).ExecuteSingle<KcbThanhtoanChitiet>();
					if (kcbThanhtoanChitiet != null)
					{
						Utility.ShowMsg("Thanh toán đang chọn đã có chi tiết bị trả lại tiền nên bạn không thể hủy thanh toán. Mời bạn xem lại!");
						result = ActionResult.ExistedRecord;
					}
					else
					{
						DataTable dataTable = this.KiemtraTrangthaidonthuocTruockhihuythanhtoan(objPayment.IdThanhtoan);
						if (!Utility.Byte2Bool(objPayment.NoiTru) && dataTable.Rows.Count > 0)
						{
							Utility.ShowMsg("Lần thanh toán đang chọn có chứa đơn thuốc đã được duyệt cấp phát. Bạn cần liên hệ bộ phận Dược hủy duyệt đơn thuốc trước khi hủy thanh toán");
							result = ActionResult.ExistedRecord;
						}
						else
						{
							result = this.HuyThongTinLanThanhToan(objPayment, objPatientExam, lydohuy, idHdonLog, huyBienlai);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00025E14 File Offset: 0x00024014
		public ActionResult HuyThanhtoanDonthuoctaiquay(int v_id_thanhtoan, KcbLuotkham ObjPatientExam, string lydohuy, int IdHdonLog, bool HuyBienlai)
		{
			ActionResult result;
			if (PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan)
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", v_id_thanhtoan), "Thông báo", true))
				{
					result = this.HuyThongTinLanThanhToan_Donthuoctaiquay(v_id_thanhtoan, ObjPatientExam, lydohuy, IdHdonLog, HuyBienlai);
				}
				else
				{
					result = ActionResult.Cancel;
				}
			}
			else
			{
				result = this.HuyThongTinLanThanhToan_Donthuoctaiquay(v_id_thanhtoan, ObjPatientExam, lydohuy, IdHdonLog, HuyBienlai);
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00025E80 File Offset: 0x00024080
		public DataTable LaythongtinBenhnhan(string MaLuotkham, int? PatientID)
		{
			return SPs.KcbThanhtoanLaythongtinBenhnhanThanhtoanTheomalankham(MaLuotkham, PatientID).GetDataSet().Tables[0];
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00025EAC File Offset: 0x000240AC
		public DataTable LayThongtinChuaThanhtoan(string MaLuotkham, int PatientID, int HosStatus, string MAKHOATHIEN, string MADOITUONG, string kieukham)
		{
			return SPs.KcbThanhtoanLaythongtindvuChuathanhtoan(MaLuotkham, new int?(PatientID), new int?(HosStatus), MAKHOATHIEN, MADOITUONG, kieukham).GetDataSet().Tables[0];
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00025EE8 File Offset: 0x000240E8
		public DataTable NoitruKcbThanhtoanLaythongtindvuChuathanhtoan(string MaLuotkham, int PatientID, int HosStatus, string MAKHOATHIEN, string MADOITUONG)
		{
			return SPs.NoitruKcbThanhtoanLaythongtindvuChuathanhtoan(MaLuotkham, new int?(PatientID), new int?(HosStatus), MAKHOATHIEN, MADOITUONG).GetDataSet().Tables[0];
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00025F20 File Offset: 0x00024120
		public DataTable LayThongtinDaThanhtoan(string MaLuotkham, int PatientID, int HosStatus)
		{
			return SPs.KcbThanhtoanLaythongtindvuDathanhtoan(MaLuotkham, new int?(PatientID), new int?(HosStatus)).GetDataSet().Tables[0];
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00025F54 File Offset: 0x00024154
		public DataTable LayHoaDonCapPhat(string UserName)
		{
			return SPs.HoadondoLaydanhsachHoadonDacapphatTheouser(UserName).GetDataSet().Tables[0];
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00025F7C File Offset: 0x0002417C
		public DataTable LaythongtinCacLanthanhtoan(string maLuotkham, int? IdBenhnhan, int? kieuThanhToan, byte? noi_tru, byte Loaithanhtoan, string MA_KHOA_THIEN)
		{
			return SPs.KcbThanhtoanLaydanhsachCaclanthanhtoanTheobenhnhan(maLuotkham, IdBenhnhan, kieuThanhToan, noi_tru, new byte?(Loaithanhtoan), MA_KHOA_THIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00025FB4 File Offset: 0x000241B4
		public DataTable QuayThuocLayThongtindonthuocdathanhtoan(long idDonThuoc, int idKho, int noitru, long idThanhtoan)
		{
			return SPs.QuaythuocLaythongtinDonthuocDathanhtoan(new long?(idDonThuoc), new int?(idKho), new int?(noitru), new long?(idThanhtoan)).GetDataSet().Tables[0];
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00025FF4 File Offset: 0x000241F4
		public DataTable Laythongtinhoadondo(long PaymentID)
		{
			return SPs.HoadondoLaythongtinhoadonTheothanhtoan(new decimal?(PaymentID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00026028 File Offset: 0x00024228
		public DataTable KcbThanhtoanLaythongtinphieuchi(long PaymentID)
		{
			return SPs.KcbThanhtoanLaythongtinphieuchi(new long?(PaymentID)).GetDataSet().Tables[0];
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00026058 File Offset: 0x00024258
		public DataTable KtraXnhanthuoc(int IdThanhtoan)
		{
			return null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0002606C File Offset: 0x0002426C
		public DataTable LaythongtinInphoiBHYT(int PaymentID, string MaLuotkham, int? PatientID, int TuTuc)
		{
			return SPs.BhytLaythongtinInphoi(new int?(PaymentID), MaLuotkham, PatientID, new int?(TuTuc)).GetDataSet().Tables[0];
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000260A4 File Offset: 0x000242A4
		public DataTable NoiTruLaythongtinInphoiBHYT(int PaymentID, string MaLuotkham, int? PatientID, int TuTuc)
		{
			return SPs.NoiTruBhytLaythongtinInphoi(new int?(PaymentID), MaLuotkham, PatientID, new int?(TuTuc)).GetDataSet().Tables[0];
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000260DC File Offset: 0x000242DC
		private string LayChiKhauChiTiet()
		{
			string result = "KHONG";
			SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("PTRAM_CHITIET");
			SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
			if (sysSystemParameter != null)
			{
				result = sysSystemParameter.SValue;
			}
			return result;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00026134 File Offset: 0x00024334
		public void XuLyChiKhauDacBietBHYT(KcbLuotkham objLuotkham, decimal ptramBHYT)
		{
			KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan));
			foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
			{
				KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietController().FetchByQuery(KcbThanhtoanChitiet.CreateQuery().AddWhere(KcbThanhtoanChitiet.Columns.IdThanhtoan, Comparison.Equals, kcbThanhtoan.IdThanhtoan).AND(KcbThanhtoanChitiet.Columns.TuTuc, Comparison.Equals, 0));
				string maDoituongKcb = objLuotkham.MaDoituongKcb;
				if (maDoituongKcb == null)
				{
					goto IL_D0;
				}
				if (!(maDoituongKcb == "BHYT"))
				{
					goto IL_D0;
				}
				string val = (Utility.Int32Dbnull(objLuotkham.DungTuyen, "0") == 1) ? "DT" : "TT";
				IL_D8:
				foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
				{
					SqlQuery sqlQuery = new Select().From(DmucBhytChitraDacbiet.Schema).Where(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet).IsEqualTo(kcbThanhtoanChitiet.IdChitietdichvu).And(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan).IsEqualTo(kcbThanhtoanChitiet.IdLoaithanhtoan).And(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen).IsEqualTo(val).And(DmucBhytChitraDacbiet.Columns.MaDoituongKcb).IsEqualTo(objLuotkham.MaDoituongKcb);
					DmucBhytChitraDacbiet dmucBhytChitraDacbiet = sqlQuery.ExecuteSingle<DmucBhytChitraDacbiet>();
					if (dmucBhytChitraDacbiet != null)
					{
						this.log.Info("Neu trong ton tai trong bang cau hinh chi tiet chiet khau void Id_Chitiet=" + kcbThanhtoanChitiet.IdChitiet);
						kcbThanhtoanChitiet.PtramBhyt = dmucBhytChitraDacbiet.TileGiam;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
					else
					{
						kcbThanhtoanChitiet.PtramBhyt = ptramBHYT;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(ptramBHYT, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(ptramBHYT, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
					this.log.Info("Thuc hien viec cap nhap thong tin lai gia can phai xem lại gia truoc khi thanh toan");
				}
				continue;
				IL_D0:
				val = "KHAC";
				goto IL_D8;
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002642C File Offset: 0x0002462C
		private decimal TongtienKhongTutuc(List<KcbThanhtoanChitiet> lstPaymentDetail)
		{
			decimal num = 0m;
			foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in lstPaymentDetail)
			{
				if (kcbThanhtoanChitiet.TuTuc == 0 && Utility.Byte2Bool(kcbThanhtoanChitiet.TinhChiphi))
				{
					num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m;
				}
			}
			return num;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00026508 File Offset: 0x00024708
		public decimal LayThongtinPtramBhyt(decimal vDecTotalMoney, KcbLuotkham objLuotkham, ref decimal PtramBHYT)
		{
			decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_LUONGCOBAN", "0", false), 0);
			decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			decimal num2;
			if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb.Value))
			{
				if (objLuotkham.DungTuyen == 1)
				{
					if (Utility.Byte2Bool(objLuotkham.GiayBhyt) || globalVariables.gv_strMaQuyenLoiHuongBHYT100Phantram.Contains(objLuotkham.MaQuyenloi.ToString()))
					{
						num2 = 0m;
						PtramBHYT = 100m;
						this.log.Info("Benh nhan tuong ung voi muc =" + objLuotkham.MaQuyenloi);
					}
					else if (num > 0m)
					{
						if (vDecTotalMoney >= objLuotkham.LuongCoban * num / 100m)
						{
							PtramBHYT = ((objLuotkham.TrangthaiNoitru <= 0) ? Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) : Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0));
							num2 = vDecTotalMoney * (100m - Utility.DecimaltoDbnull(PtramBHYT, 0)) / 100m;
							this.log.Info(string.Concat(new object[]
							{
								"Tổng tiền lớn hơn lương cơ bản*% quy định -->Bệnh nhân =",
								objLuotkham.MaLuotkham,
								" phải trả ",
								num2
							}));
						}
						else
						{
							PtramBHYT = 100m;
							num2 = vDecTotalMoney * (100m - Utility.DecimaltoDbnull(PtramBHYT, 0)) / 100m;
							this.log.Info("BHYT chi trả 100% tiền dịch vụ do tổng tiền nhỏ hơn lương cơ bản*% quy định. Mã khám=" + objLuotkham.MaLuotkham);
						}
					}
					else
					{
						if (objLuotkham.TrangthaiNoitru <= 0)
						{
							PtramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
						}
						else
						{
							PtramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0);
						}
						num2 = vDecTotalMoney * (100m - Utility.DecimaltoDbnull(PtramBHYT, 0)) / 100m;
					}
				}
				else
				{
					if (objLuotkham.TrangthaiNoitru <= 0)
					{
						PtramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
					}
					else
					{
						PtramBHYT = Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) * d / 100m;
					}
					num2 = vDecTotalMoney * (100m - Utility.DecimaltoDbnull(PtramBHYT)) / 100m;
				}
			}
			else
			{
				PtramBHYT = ((objLuotkham.TrangthaiNoitru <= 0) ? Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) : Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0));
				num2 = vDecTotalMoney * (100 - Utility.Int32Dbnull(PtramBHYT, 0)) / 100m;
			}
			return num2;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00026970 File Offset: 0x00024B70
		public ActionResult ThanhtoanDonthuoctaiquay(KcbThanhtoan objThanhtoan, KcbDanhsachBenhnhan objBenhnhan, List<KcbThanhtoanChitiet> objArrPaymentDetail, ref int id_thanhtoan, long IdHdonLog, bool Layhoadondo)
		{
			decimal d = 0m;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						decimal num = this.TongtienKhongTutuc(objArrPaymentDetail);
						KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objBenhnhan.IdBenhnhan).AND(KcbThanhtoan.Columns.NoiTru, Comparison.Equals, 0).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, 0));
						int num2 = -1;
						foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
						{
							KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(kcbThanhtoan.IdThanhtoan).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(0).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
							foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
							{
								if (num2 == -1)
								{
									num2 = kcbThanhtoanChitiet.IdPhieu;
								}
								if (kcbThanhtoanChitiet.TuTuc == 0)
								{
									d += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia);
								}
							}
						}
						this.log.Trace("Tong tien chua luu: " + objThanhtoan.TongTien.ToString());
						objThanhtoan.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(Convert.ToDateTime(objThanhtoan.NgayThanhtoan));
						objThanhtoan.IsNew = true;
						objThanhtoan.Save();
						if (num2 == -1)
						{
							num2 = objArrPaymentDetail[0].IdPhieu;
						}
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("QUAYTHUOC_THANHTOAN_TUDONG_CAPPHAT", "0", false) == "1")
						{
							KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num2);
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(num2).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							if (kcbDonthuoc != null && kcbDonthuocChitietCollection.Count > 0)
							{
								if (!XuatThuoc.InValiKiemTraDonThuocQuayThuoc(kcbDonthuocChitietCollection, 0))
								{
									return ActionResult.NotEnoughDrugInStock;
								}
								ActionResult actionResult = new XuatThuoc().LinhThuocBenhNhanTaiQuay((long)num2, Utility.Int16Dbnull(kcbDonthuocChitietCollection[0].IdKho, 0), globalVariables.SysDate);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 == ActionResult.Error)
								{
									return actionResult;
								}
								if (actionResult2 != ActionResult.Success)
								{
								}
							}
						}
						decimal num3 = 0m;
						decimal num4 = 0m;
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in objArrPaymentDetail)
						{
							decimal d2 = kcbThanhtoanChitiet2.DonGia * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
							this.log.Trace("thanh tien truoc: " + num3.ToString());
							num3 += d2;
							this.log.Trace("thanh tien sau: " + num3.ToString());
							kcbThanhtoanChitiet2.IdThanhtoan = (long)Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
							kcbThanhtoanChitiet2.IsNew = true;
							kcbThanhtoanChitiet2.Save();
							this.UpdatePaymentStatus(objThanhtoan, kcbThanhtoanChitiet2);
						}
						objThanhtoan.TongTien = num3;
						this.log.Trace("Tong tien thanh toan: " + objThanhtoan.TongTien.ToString());
						if (Layhoadondo)
						{
							if (IdHdonLog > 0L)
							{
								int num5 = new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
								if (num5 <= 0)
								{
									Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin serie hóa đơn đã hủy để cấp lại cho lần thanh toán này.");
									return ActionResult.Error;
								}
							}
							HoadonLog hoadonLog = new HoadonLog();
							hoadonLog.IdThanhtoan = objThanhtoan.IdThanhtoan;
							hoadonLog.TongTien = objThanhtoan.TongTien - Utility.DecimaltoDbnull(objThanhtoan.TongtienChietkhau, 0);
							hoadonLog.IdBenhnhan = objThanhtoan.IdBenhnhan;
							hoadonLog.MaLuotkham = objThanhtoan.MaLuotkham;
							hoadonLog.MauHoadon = objThanhtoan.MauHoadon;
							hoadonLog.KiHieu = objThanhtoan.KiHieu;
							hoadonLog.IdCapphat = objThanhtoan.IdCapphat.Value;
							hoadonLog.MaQuyen = objThanhtoan.MaQuyen;
							hoadonLog.Serie = objThanhtoan.Serie;
							hoadonLog.MaNhanvien = globalVariables.UserName;
							hoadonLog.MaLydo = "0";
							hoadonLog.NgayIn = globalVariables.SysDate;
							hoadonLog.TrangThai = 0;
							hoadonLog.IsNew = true;
							hoadonLog.Save();
							IdHdonLog = hoadonLog.IdHdonLog;
							new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(objThanhtoan.Serie).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(hoadonLog.IdCapphat).Execute();
						}
						KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
						kcbPhieuthu.IdBenhnhan = new long?(objThanhtoan.IdBenhnhan);
						kcbPhieuthu.MaLuotkham = objThanhtoan.MaLuotkham;
						kcbPhieuthu.IdThanhtoan = objThanhtoan.IdThanhtoan;
						kcbPhieuthu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0);
						kcbPhieuthu.SoluongChungtugoc = new short?(1);
						kcbPhieuthu.LoaiPhieuthu = new byte?(Convert.ToByte(0));
						kcbPhieuthu.NgayThuchien = globalVariables.SysDate;
						kcbPhieuthu.SoTien = num3 - num4;
						kcbPhieuthu.SotienGoc = new decimal?(num3);
						kcbPhieuthu.MaLydoChietkhau = objThanhtoan.MaLydoChietkhau;
						kcbPhieuthu.TienChietkhauchitiet = new decimal?(num4);
						kcbPhieuthu.TienChietkhau = new decimal?(objThanhtoan.TongtienChietkhau);
						kcbPhieuthu.TienChietkhauhoadon = kcbPhieuthu.TienChietkhau - kcbPhieuthu.TienChietkhauchitiet;
						kcbPhieuthu.NguoiNop = globalVariables.UserName;
						kcbPhieuthu.TaikhoanCo = "";
						kcbPhieuthu.TaikhoanNo = "";
						kcbPhieuthu.LydoNop = "Thu tiền bệnh nhân";
						kcbPhieuthu.IdKhoaThuchien = new short?(globalVariables.idKhoatheoMay);
						kcbPhieuthu.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
						kcbPhieuthu.IsNew = true;
						kcbPhieuthu.Save();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(objThanhtoan.TongTien).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(objThanhtoan.TongTien).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(0).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(0).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(0).Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(IdHdonLog).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.TrangthaiThanhtoan).EqualTo(1).Set(KcbDonthuoc.Columns.NgayThanhtoan).EqualTo(objThanhtoan.NgayThanhtoan).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(num2).Execute();
					}
					transactionScope.Complete();
					id_thanhtoan = Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
					result = ActionResult.Success;
				}
			}
			catch (Exception arg)
			{
				this.log.Error("Loi thuc hien thanh toan:" + arg);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000272F0 File Offset: 0x000254F0
		public void TinhlaitienBhyTtruocThanhtoan(DataTable mDtData, KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, List<KcbThanhtoanChitiet> objArrPaymentDetail, ref decimal ptramBhyt)
		{
			if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
			{
				ptramBhyt = 0m;
				decimal d = 0m;
				decimal num = 0m;
				d = this.TongtienKhongTutuc(objArrPaymentDetail);
				KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, objThanhtoan.KieuThanhtoan));
				List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
				foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
				{
					KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(kcbThanhtoan.IdThanhtoan).And(KcbThanhtoanChitiet.Columns.NoiTru).IsEqualTo(objThanhtoan.NoiTru).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(0).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
					foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
					{
						if (kcbThanhtoanChitiet.TuTuc == 0)
						{
							list.Add(kcbThanhtoanChitiet);
							kcbThanhtoanChitiet.IsNew = false;
							kcbThanhtoanChitiet.MarkOld();
							num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt) / 100m;
						}
					}
				}
				List<long> list2 = (from q in list
				select q.IdThanhtoan).ToList<long>();
				this.LayThongtinPtramBhyt(d + num, objLuotkham, ref ptramBhyt);
				THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, mDtData, ptramBhyt);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00027658 File Offset: 0x00025858
		public ActionResult ThanhtoanChiphiDvuKcb(KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, List<KcbThanhtoanChitiet> objArrPaymentDetail, ref int idThanhtoan, long idHdonLog, bool layhoadondo, ref decimal tongtienBNchitra, ref string errMsg)
		{
			if (errMsg == null)
			{
				throw new ArgumentNullException("errMsg");
			}
			errMsg = "";
			decimal num = 0m;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						if (Utility.Byte2Bool(objThanhtoan.NoiTru))
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONGHOANUNG_KHITHANHTOANNOITRU", "0", false) == "1")
							{
								SPs.NoitruHoanung(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objThanhtoan.NgayThanhtoan), new int?((int)globalVariables.gv_intIDNhanvien), globalVariables.UserName, new int?((int)Utility.Int16Dbnull(objLuotkham.IdKhoanoitru, 0)), new long?(Utility.Int64Dbnull(objLuotkham.IdRavien, -1)), new int?((int)Utility.Int16Dbnull(objLuotkham.IdBuong, 0)), new int?((int)Utility.Int16Dbnull(objLuotkham.IdGiuong, 0)), new byte?(1)).Execute();
							}
						}
						else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KICHHOAT_TAMUNG_NGOAITRU", "0", false) == "1" && THU_VIEN_CHUNG.Laygiatrithamsohethong("NGOAITRU_TUDONGHOANUNG_KHITHANHTOANNGOAITRU", "0", false) == "1")
						{
							SPs.NoitruHoanung(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new DateTime?(objThanhtoan.NgayThanhtoan), new int?((int)globalVariables.gv_intIDNhanvien), globalVariables.UserName, new int?((int)Utility.Int16Dbnull(objLuotkham.IdKhoanoitru, 0)), new long?(Utility.Int64Dbnull(objLuotkham.IdRavien, -1)), new int?((int)Utility.Int16Dbnull(objLuotkham.IdBuong, 0)), new int?((int)Utility.Int16Dbnull(objLuotkham.IdGiuong, 0)), new byte?(0)).Execute();
						}
						decimal d = this.TongtienKhongTutuc(objArrPaymentDetail);
						KcbThanhtoanCollection source = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, 0));
						List<long> list = (from q in source
						select q.IdThanhtoan).Distinct<long>().ToList<long>();
						List<KcbThanhtoanChitiet> source2 = new List<KcbThanhtoanChitiet>();
						if (list.Count > 0)
						{
							source2 = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).In(list).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
						}
						decimal d2 = (from p in source2
						where p.TuTuc == 0
						select p).Sum((KcbThanhtoanChitiet c) => Utility.DecimaltoDbnull(c.SoLuong) * c.DonGia * Utility.DecimaltoDbnull(c.TyleTt, 0) / 100m);
						this.LayThongtinPtramBhyt(d + d2, objLuotkham, ref num);
						objThanhtoan.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(Convert.ToDateTime(objThanhtoan.NgayThanhtoan));
						objThanhtoan.PtramBhyt = new short?(Utility.Int16Dbnull(num, 0));
						byte? idLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
						objThanhtoan.IdLoaidoituongKcb = ((idLoaidoituongKcb != null) ? new short?((short)idLoaidoituongKcb.GetValueOrDefault()) : null);
						StoredProcedure storedProcedure = SPs.SpKcbThanhtoanInsert(new long?(objThanhtoan.IdThanhtoan), objThanhtoan.MaLuotkham, new long?(objThanhtoan.IdBenhnhan), objThanhtoan.MaDoituongKcb, objThanhtoan.IdDoituongKcb, objThanhtoan.IdLoaidoituongKcb, new DateTime?(objThanhtoan.NgayThanhtoan), new int?(objThanhtoan.IdNhanvienThanhtoan), objThanhtoan.MaThanhtoan, new byte?(objThanhtoan.KieuThanhtoan), objThanhtoan.TrangthaiIn, objThanhtoan.NgayIn, objThanhtoan.NguoiIn, objThanhtoan.NgayTonghop, objThanhtoan.NguoiTonghop, objThanhtoan.MaKhoaThuchien, objThanhtoan.NgayChot, objThanhtoan.TrangthaiChot, new decimal?(objThanhtoan.TongTien), new decimal?(objThanhtoan.BhytChitra), new decimal?(objThanhtoan.BnhanChitra), objThanhtoan.PtramBhyt, new decimal?(objThanhtoan.TileChietkhau), objThanhtoan.KieuChietkhau, new decimal?(objThanhtoan.TongtienChietkhau), objThanhtoan.TongtienChietkhauHoadon, objThanhtoan.TongtienChietkhauChitiet, objThanhtoan.MaLydoChietkhau, objThanhtoan.NguoiTao, new DateTime?(objThanhtoan.NgayTao), objThanhtoan.NguoiSua, objThanhtoan.NgaySua, objThanhtoan.IdCapphat, objThanhtoan.MauHoadon, objThanhtoan.KiHieu, objThanhtoan.MaQuyen, objThanhtoan.Serie, objThanhtoan.TrangthaiSeri, objThanhtoan.IdHdonLog, new byte?(objThanhtoan.NoiTru), objThanhtoan.MaPttt, objThanhtoan.IpMaytao, objThanhtoan.IpMaysua, objThanhtoan.TenMaytao, objThanhtoan.TenMaysua, objThanhtoan.NgayRavien, objThanhtoan.PhuThu, objThanhtoan.TuTuc, objThanhtoan.MaLydoHuy);
						storedProcedure.Execute();
						objThanhtoan.IdThanhtoan = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
						THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref objArrPaymentDetail, ref source2, num);
						decimal num2 = 0m;
						decimal num3 = 0m;
						decimal num4 = 0m;
						decimal num5 = 0m;
						decimal num6 = 0m;
						decimal num7 = 0m;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TINHLAI_TOANBODICHVU", "1", false) == "1")
						{
							using (List<long>.Enumerator enumerator = list.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									int IdThanhtoan = (int)enumerator.Current;
									num2 = 0m;
									num6 = 0m;
									num4 = 0m;
									num5 = 0m;
									num3 = 0m;
									num7 = 0m;
									List<KcbThanhtoanChitiet> list2 = (from q in source2
									where q.IdThanhtoan == (long)IdThanhtoan
									select q).ToList<KcbThanhtoanChitiet>();
									if (list2.Count > 0)
									{
										foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in list2)
										{
											if (!Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
											{
												num6 += kcbThanhtoanChitiet.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
											}
											num7 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TienChietkhau, 0);
											num4 += kcbThanhtoanChitiet.PhuThu * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
											if (Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
											{
												num5 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
											}
											else
											{
												num3 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
											}
											kcbThanhtoanChitiet.IsNew = false;
											kcbThanhtoanChitiet.MarkOld();
											kcbThanhtoanChitiet.Save();
										}
										num2 += num4 + num3 + num5;
										new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num6 + num2).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num3).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num6).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(num4).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(num5).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(idHdonLog).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
										new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.SoTien).EqualTo(num2 - num7).Set(KcbPhieuthu.Columns.SotienGoc).EqualTo(num2).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
									}
								}
							}
						}
						num2 = 0m;
						num6 = 0m;
						num4 = 0m;
						num5 = 0m;
						num3 = 0m;
						num7 = 0m;
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in objArrPaymentDetail)
						{
							if (!Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
							{
								num6 += kcbThanhtoanChitiet.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							num7 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TienChietkhau, 0);
							num4 += kcbThanhtoanChitiet.PhuThu * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							if (Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
							{
								num5 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							else
							{
								num3 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							kcbThanhtoanChitiet.IdThanhtoan = (long)Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
							StoredProcedure storedProcedure2 = SPs.SpKcbThanhtoanChitietInsert(new long?(kcbThanhtoanChitiet.IdChitiet), new long?(kcbThanhtoanChitiet.IdThanhtoan), kcbThanhtoanChitiet.MadoituongGia, kcbThanhtoanChitiet.PtramBhytGoc, new decimal?(kcbThanhtoanChitiet.PtramBhyt), kcbThanhtoanChitiet.SoLuong, new decimal?(kcbThanhtoanChitiet.DonGia), kcbThanhtoanChitiet.TyleTt, new decimal?(kcbThanhtoanChitiet.BnhanChitra), new decimal?(kcbThanhtoanChitiet.BhytChitra), new decimal?(kcbThanhtoanChitiet.PhuThu), new byte?(kcbThanhtoanChitiet.TuTuc), new int?(kcbThanhtoanChitiet.IdPhieu), new int?(kcbThanhtoanChitiet.IdPhieuChitiet), new int?(kcbThanhtoanChitiet.IdDichvu), new int?(kcbThanhtoanChitiet.IdChitietdichvu), kcbThanhtoanChitiet.TenChitietdichvu, kcbThanhtoanChitiet.TenBhyt, kcbThanhtoanChitiet.DonviTinh, kcbThanhtoanChitiet.SttIn, kcbThanhtoanChitiet.IdKhoakcb, kcbThanhtoanChitiet.IdPhongkham, kcbThanhtoanChitiet.IdBacsiChidinh, new byte?(kcbThanhtoanChitiet.IdLoaithanhtoan), kcbThanhtoanChitiet.TenLoaithanhtoan, kcbThanhtoanChitiet.MaDoituongKcb, kcbThanhtoanChitiet.KieuChietkhau, kcbThanhtoanChitiet.TileChietkhau, kcbThanhtoanChitiet.TienChietkhau, kcbThanhtoanChitiet.TrangthaiHuy, kcbThanhtoanChitiet.TrangthaiBhyt, kcbThanhtoanChitiet.TrangthaiChuyen, kcbThanhtoanChitiet.TinhChiphi, new byte?(kcbThanhtoanChitiet.NoiTru), kcbThanhtoanChitiet.IdGoi, kcbThanhtoanChitiet.TrongGoi, kcbThanhtoanChitiet.IdKham, kcbThanhtoanChitiet.NguonGoc, kcbThanhtoanChitiet.IdThanhtoanhuy, kcbThanhtoanChitiet.IdLichsuDoituongKcb, kcbThanhtoanChitiet.MatheBhyt, new DateTime?(kcbThanhtoanChitiet.NgayTao), kcbThanhtoanChitiet.NguoiTao);
							storedProcedure2.Execute();
							kcbThanhtoanChitiet.IdChitiet = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
							int num8 = this.UpdatePaymentStatus(objThanhtoan, kcbThanhtoanChitiet);
							if (num8 <= 0)
							{
								errMsg = string.Format("Dịch vụ {0} đã bị người dùng khác hủy bỏ nên bạn không thể thanh toán. Hãy nhấn nút OK và chọn lại Bệnh nhân để lấy lại các chi phí thanh toán mới nhất", kcbThanhtoanChitiet.TenChitietdichvu);
								return ActionResult.Cancel;
							}
						}
						num2 += num4 + num3 + num5;
						tongtienBNchitra = num2;
						objThanhtoan.TongTien = num2 + num6;
						if (layhoadondo)
						{
							if (idHdonLog > 0L)
							{
								int num9 = new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(idHdonLog).Execute();
								if (num9 <= 0)
								{
									Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin serie hóa đơn đã hủy để cấp lại cho lần thanh toán này.");
									return ActionResult.Error;
								}
							}
							HoadonLog hoadonLog = new HoadonLog();
							hoadonLog.IdThanhtoan = objThanhtoan.IdThanhtoan;
							hoadonLog.TongTien = objThanhtoan.TongTien - Utility.DecimaltoDbnull(objThanhtoan.TongtienChietkhau, 0);
							hoadonLog.IdBenhnhan = objThanhtoan.IdBenhnhan;
							hoadonLog.MaLuotkham = objThanhtoan.MaLuotkham;
							hoadonLog.MauHoadon = objThanhtoan.MauHoadon;
							hoadonLog.KiHieu = objThanhtoan.KiHieu;
							hoadonLog.IdCapphat = objThanhtoan.IdCapphat.Value;
							hoadonLog.MaQuyen = objThanhtoan.MaQuyen;
							hoadonLog.Serie = objThanhtoan.Serie;
							hoadonLog.MaNhanvien = globalVariables.UserName;
							hoadonLog.MaLydo = "0";
							hoadonLog.NgayIn = globalVariables.SysDate;
							hoadonLog.TrangThai = 0;
							hoadonLog.IsNew = true;
							hoadonLog.Save();
							idHdonLog = hoadonLog.IdHdonLog;
							new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(objThanhtoan.Serie).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(hoadonLog.IdCapphat).Execute();
							new Update(SysHoadonMau.Schema).Set(SysHoadonMau.Columns.KhoaLai).EqualTo(1).Where(SysHoadonMau.Columns.MauHoadon).IsEqualTo(objThanhtoan.MauHoadon).And(SysHoadonMau.Columns.MaQuyen).IsEqualTo(objThanhtoan.MaQuyen).And(SysHoadonMau.Columns.KiHieu).IsEqualTo(objThanhtoan.KiHieu).And(SysHoadonMau.Columns.SerieHientai).IsEqualTo(Utility.Int32Dbnull(objThanhtoan.Serie)).Execute();
							SqlQuery sqlQuery = new Select().From<HoadonMau>().Where(HoadonMau.Columns.MauHoadon).IsEqualTo(objThanhtoan.MauHoadon);
							HoadonMau hoadonMau = sqlQuery.ExecuteSingle<HoadonMau>();
							if (hoadonMau != null)
							{
								if (Utility.Int32Dbnull(hoadonMau.SerieCuoi) <= Utility.Int32Dbnull(objThanhtoan.Serie))
								{
									hoadonMau.MarkOld();
									hoadonMau.TrangThai = 2;
									hoadonMau.Save();
								}
							}
						}
						SPs.SpKcbPhieuThuInsert(THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0), new long?(objThanhtoan.IdThanhtoan), new long?(objThanhtoan.IdBenhnhan), objThanhtoan.MaLuotkham, new DateTime?(globalVariables.SysDate), globalVariables.UserName, "Thu tiền bệnh nhân", new decimal?(num2 - num7), new decimal?(num2), objThanhtoan.MaLydoChietkhau, new decimal?(num7), new decimal?(objThanhtoan.TongtienChietkhau), new decimal?(objThanhtoan.TongtienChietkhau - num7), new short?(1), "", "", new byte?(Convert.ToByte(0)), new short?(globalVariables.gv_intIDNhanvien), new short?(globalVariables.idKhoatheoMay), new byte?(objThanhtoan.NoiTru), "", globalVariables.UserName, new DateTime?(globalVariables.SysDate), "", new DateTime?(globalVariables.SysDate)).Execute();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num6 + num2).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num3).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num6).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(num4).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(num5).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(idHdonLog).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						SPs.SpKcbThanhtoanPhanbotheoPTTTInsert(new long?(objThanhtoan.IdThanhtoan), objThanhtoan.MaPttt, new long?(objThanhtoan.IdBenhnhan), objThanhtoan.MaLuotkham, new byte?(objThanhtoan.NoiTru), new decimal?(num2 - num7), new decimal?(num2 - num7), objThanhtoan.NguoiTao, new DateTime?(objThanhtoan.NgayTao), "", new DateTime?(objThanhtoan.NgayTao)).Execute();
						int num10 = SPs.SpKcbLuotkhamTrangthaithanhtoan(new long?(objLuotkham.IdBenhnhan), objLuotkham.MaLuotkham, new int?((int)Utility.Int16Dbnull(objLuotkham.TrangthaiNoitru, 0)), new int?((int)Utility.Int16Dbnull(objThanhtoan.NoiTru, 0)), new DateTime?(objThanhtoan.NgayThanhtoan), objLuotkham.MaDoituongKcb).Execute();
						if (num10 <= 0)
						{
							errMsg = string.Format("Chưa update thành công trạng thái thanh toán của bệnh nhân {0}", objLuotkham.MaLuotkham);
						}
						this.log.Trace("Gia tri tham so:" + THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CAPPHATLUON_DUOCKHOTAIQUAY", "0", false));
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CAPPHATLUON_DUOCKHOTAIQUAY", "0", false) == "1")
						{
							IEnumerable<int> enumerable = from i in objArrPaymentDetail
							where i.IdLoaithanhtoan == 3
							select i.IdPhieu;
							IEnumerable<int> source3 = (enumerable as int[]) ?? enumerable.ToArray<int>();
							if (source3.Any<int>())
							{
								List<int> list3 = source3.Distinct<int>().ToList<int>();
								foreach (int keyValue in list3)
								{
									KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(keyValue);
									if (kcbDonthuoc != null)
									{
										KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(kcbDonthuoc.IdDonthuoc).AndExpression(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).Or(KcbDonthuocChitiet.Columns.TrangthaiTonghop).IsEqualTo(1).CloseExpression().ExecuteAsCollection<KcbDonthuocChitietCollection>();
										if (kcbDonthuoc != null && kcbDonthuocChitietCollection.Count > 0)
										{
											if (ReadOnlyRecord<TDmucKho>.FetchByID(kcbDonthuocChitietCollection[0].IdKho).LaQuaythuoc == 1)
											{
												if (!XuatThuoc.InValiKiemTraDonThuoc(kcbDonthuocChitietCollection, 0))
												{
													return ActionResult.NotEnoughDrugInStock;
												}
												ActionResult actionResult = new XuatThuoc().LinhThuocBenhNhan(kcbDonthuoc.IdDonthuoc, Utility.Int16Dbnull(kcbDonthuocChitietCollection[0].IdKho, 0), objThanhtoan.NgayThanhtoan);
												ActionResult actionResult2 = actionResult;
												if (actionResult2 == ActionResult.Error)
												{
													this.log.Error("Phat thuoc khong thanh cong:" + objThanhtoan.MaLuotkham);
													return actionResult;
												}
												if (actionResult2 == ActionResult.Success)
												{
													this.log.Trace("Phat thuoc thanh cong:" + objThanhtoan.MaLuotkham);
												}
											}
										}
									}
								}
							}
						}
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					idThanhtoan = Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
					result = ActionResult.Success;
				}
			}
			catch (Exception arg)
			{
				this.log.Error("Loi thuc hien thanh toan:" + arg);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00028C20 File Offset: 0x00026E20
		public ActionResult ThanhtoanChiphiDVuKCB_Ao(KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, List<KcbThanhtoanChitiet> objArrPaymentDetail, ref int id_thanhtoan, long IdHdonLog, bool Layhoadondo)
		{
			decimal ptramBHYT = 0m;
			decimal d = 0m;
			decimal num = 0m;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						d = this.TongtienKhongTutuc(objArrPaymentDetail);
						KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, objThanhtoan.KieuThanhtoan));
						List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
						foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
						{
							KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(kcbThanhtoan.IdThanhtoan).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(0).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
							foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
							{
								if (kcbThanhtoanChitiet.TuTuc == 0)
								{
									list.Add(kcbThanhtoanChitiet);
									num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia);
								}
							}
						}
						this.LayThongtinPtramBhyt(d + num, objLuotkham, ref ptramBHYT);
						objThanhtoan.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(Convert.ToDateTime(objThanhtoan.NgayThanhtoan));
						objThanhtoan.IsNew = true;
						objThanhtoan.Save();
						THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref objArrPaymentDetail, ref list, ptramBHYT);
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in list)
						{
							kcbThanhtoanChitiet2.IsNew = false;
							kcbThanhtoanChitiet2.MarkOld();
							kcbThanhtoanChitiet2.Save();
						}
						decimal num2 = 0m;
						decimal num3 = 0m;
						decimal num4 = 0m;
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in objArrPaymentDetail)
						{
							num2 += (kcbThanhtoanChitiet2.BnhanChitra + kcbThanhtoanChitiet2.PhuThu) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
							num3 += kcbThanhtoanChitiet2.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
							num4 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.TienChietkhau, 0);
							kcbThanhtoanChitiet2.IdThanhtoan = (long)Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
							kcbThanhtoanChitiet2.IsNew = true;
							kcbThanhtoanChitiet2.Save();
							this.UpdatePaymentStatus(objThanhtoan, kcbThanhtoanChitiet2);
						}
						if (Layhoadondo)
						{
							if (IdHdonLog > 0L)
							{
								int num5 = new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
								if (num5 <= 0)
								{
									Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin serie hóa đơn đã hủy để cấp lại cho lần thanh toán này.");
									return ActionResult.Error;
								}
							}
							HoadonLog hoadonLog = new HoadonLog();
							hoadonLog.IdThanhtoan = objThanhtoan.IdThanhtoan;
							hoadonLog.TongTien = objThanhtoan.TongTien - Utility.DecimaltoDbnull(objThanhtoan.TongtienChietkhau, 0);
							hoadonLog.IdBenhnhan = objThanhtoan.IdBenhnhan;
							hoadonLog.MaLuotkham = objThanhtoan.MaLuotkham;
							hoadonLog.MauHoadon = objThanhtoan.MauHoadon;
							hoadonLog.KiHieu = objThanhtoan.KiHieu;
							hoadonLog.IdCapphat = objThanhtoan.IdCapphat.Value;
							hoadonLog.MaQuyen = objThanhtoan.MaQuyen;
							hoadonLog.Serie = objThanhtoan.Serie;
							hoadonLog.MaNhanvien = globalVariables.UserName;
							hoadonLog.MaLydo = "0";
							hoadonLog.NgayIn = globalVariables.SysDate;
							hoadonLog.TrangThai = 0;
							hoadonLog.IsNew = true;
							hoadonLog.Save();
							IdHdonLog = hoadonLog.IdHdonLog;
							new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(objThanhtoan.Serie).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(hoadonLog.IdCapphat).Execute();
						}
						KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
						kcbPhieuthu.IdBenhnhan = new long?(objThanhtoan.IdBenhnhan);
						kcbPhieuthu.MaLuotkham = objThanhtoan.MaLuotkham;
						kcbPhieuthu.IdThanhtoan = objThanhtoan.IdThanhtoan;
						kcbPhieuthu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0);
						kcbPhieuthu.SoluongChungtugoc = new short?(1);
						kcbPhieuthu.LoaiPhieuthu = new byte?(Convert.ToByte(0));
						kcbPhieuthu.NgayThuchien = globalVariables.SysDate;
						kcbPhieuthu.SoTien = num2 - num4;
						kcbPhieuthu.SotienGoc = new decimal?(num2);
						kcbPhieuthu.MaLydoChietkhau = objThanhtoan.MaLydoChietkhau;
						kcbPhieuthu.TienChietkhauchitiet = new decimal?(num4);
						kcbPhieuthu.TienChietkhau = new decimal?(objThanhtoan.TongtienChietkhau);
						kcbPhieuthu.TienChietkhauhoadon = kcbPhieuthu.TienChietkhau - kcbPhieuthu.TienChietkhauchitiet;
						kcbPhieuthu.NguoiNop = globalVariables.UserName;
						kcbPhieuthu.TaikhoanCo = "";
						kcbPhieuthu.TaikhoanNo = "";
						kcbPhieuthu.NoiTru = new byte?(objThanhtoan.KieuThanhtoan);
						kcbPhieuthu.LydoNop = "Thu tiền bệnh nhân";
						kcbPhieuthu.IdKhoaThuchien = new short?(globalVariables.idKhoatheoMay);
						kcbPhieuthu.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
						kcbPhieuthu.IsNew = true;
						kcbPhieuthu.Save();
						objLuotkham.IsNew = false;
						objLuotkham.MarkOld();
						objLuotkham.Save();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num3 + num2).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num3).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(IdHdonLog).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
					}
					transactionScope.Complete();
					id_thanhtoan = Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1);
					result = ActionResult.Success;
				}
			}
			catch (Exception arg)
			{
				this.log.Error("Loi thuc hien thanh toan:" + arg);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000294AC File Offset: 0x000276AC
		public ActionResult LayHoadondo(long id_thanhtoan, string MauHoadon, string KiHieu, string MaQuyen, string Serie, int IdCapphat, long IdHdonLog_huy, ref long IdHdonLog)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(id_thanhtoan);
						if (kcbThanhtoan == null)
						{
							return ActionResult.Error;
						}
						if (IdHdonLog_huy > 0L)
						{
							int num = new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog_huy).Execute();
						}
						HoadonLog hoadonLog = new HoadonLog();
						hoadonLog.IdThanhtoan = kcbThanhtoan.IdThanhtoan;
						hoadonLog.TongTien = kcbThanhtoan.TongTien - Utility.DecimaltoDbnull(kcbThanhtoan.TongtienChietkhau, 0);
						hoadonLog.IdBenhnhan = kcbThanhtoan.IdBenhnhan;
						hoadonLog.MaLuotkham = kcbThanhtoan.MaLuotkham;
						hoadonLog.MauHoadon = MauHoadon;
						hoadonLog.KiHieu = KiHieu;
						hoadonLog.IdCapphat = IdCapphat;
						hoadonLog.MaQuyen = MaQuyen;
						hoadonLog.Serie = Serie;
						hoadonLog.MaNhanvien = globalVariables.UserName;
						hoadonLog.MaLydo = "0";
						hoadonLog.NgayIn = globalVariables.SysDate;
						hoadonLog.TrangThai = 0;
						hoadonLog.IsNew = true;
						hoadonLog.Save();
						IdHdonLog = hoadonLog.IdHdonLog;
						new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(Serie).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(IdCapphat).Execute();
						new Update(SysHoadonMau.Schema).Set(SysHoadonMau.Columns.KhoaLai).EqualTo(1).Where(SysHoadonMau.Columns.MauHoadon).IsEqualTo(MauHoadon).And(SysHoadonMau.Columns.MaQuyen).IsEqualTo(MaQuyen).And(SysHoadonMau.Columns.KiHieu).IsEqualTo(KiHieu).And(SysHoadonMau.Columns.SerieHientai).IsEqualTo(Utility.Int32Dbnull(Serie)).Execute();
						SqlQuery sqlQuery = new Select().From<HoadonMau>().Where(HoadonMau.Columns.MauHoadon).IsEqualTo(MauHoadon);
						HoadonMau hoadonMau = sqlQuery.ExecuteSingle<HoadonMau>();
						if (hoadonMau != null)
						{
							if (Utility.Int32Dbnull(hoadonMau.SerieCuoi) <= Utility.Int32Dbnull(kcbThanhtoan.Serie))
							{
								hoadonMau.MarkOld();
								hoadonMau.TrangThai = 2;
								hoadonMau.Save();
							}
						}
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.Serie).EqualTo(Serie).Set(KcbThanhtoan.Columns.MauHoadon).EqualTo(MauHoadon).Set(KcbThanhtoan.Columns.MaQuyen).EqualTo(MaQuyen).Set(KcbThanhtoan.Columns.KiHieu).EqualTo(KiHieu).Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(hoadonLog.IdHdonLog).Set(KcbThanhtoan.Columns.IdCapphat).EqualTo(hoadonLog.IdCapphat).Set(KcbThanhtoan.Columns.TrangthaiSeri).EqualTo(0).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(id_thanhtoan).Execute();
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

		// Token: 0x06000241 RID: 577 RVA: 0x0002985C File Offset: 0x00027A5C
		public ActionResult BoHoadondo(long IdHdonLog)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.Serie).EqualTo("").Set(KcbThanhtoan.Columns.MauHoadon).EqualTo("").Set(KcbThanhtoan.Columns.MaQuyen).EqualTo("").Set(KcbThanhtoan.Columns.KiHieu).EqualTo("").Set(KcbThanhtoan.Columns.IdHdonLog).EqualTo(-1).Set(KcbThanhtoan.Columns.IdCapphat).EqualTo(-1).Set(KcbThanhtoan.Columns.TrangthaiSeri).EqualTo(0).Where(KcbThanhtoan.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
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

		// Token: 0x06000242 RID: 578 RVA: 0x000299DC File Offset: 0x00027BDC
		public ActionResult UpdatePtramBHYT(KcbLuotkham objLuotKham, int option)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						decimal phanTramBh = Utility.DecimaltoDbnull(objLuotKham.PtramBhyt, 0m);
						if (option == 1 || option == -1)
						{
							KcbDangkyKcbCollection kcbDangkyKcbCollection = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(objLuotKham.MaLuotkham).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsNotEqualTo(1).ExecuteAsCollection<KcbDangkyKcbCollection>();
							foreach (KcbDangkyKcb kcbDangkyKcb in kcbDangkyKcbCollection)
							{
								decimal donGia = kcbDangkyKcb.DonGia;
								if (kcbDangkyKcb.TuTuc == 0)
								{
									decimal d = THU_VIEN_CHUNG.TinhBhytChitra(phanTramBh, donGia, 0);
									decimal num = donGia - d;
								}
							}
						}
						else if (option != 2 && option != -1)
						{
							if (option == 3 || option == -1)
							{
							}
						}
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

		// Token: 0x06000243 RID: 579 RVA: 0x00029BEC File Offset: 0x00027DEC
		public void HUYTHONGTIN_THANHTOAN_quaythuoc(KcbThanhtoanChitietCollection objArrPaymentDetail, KcbThanhtoan objThanhtoan)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					byte value = (objThanhtoan.MaDoituongKcb == "DV") ? 1 : 0;
					StoredProcedure storedProcedure = SPs.QuaythuocHuythanhtoanTaiquay(new long?(objThanhtoan.IdThanhtoan), new byte?(value), new DateTime?(globalVariables.SysDate), globalVariables.UserName, new long?(objThanhtoan.IdBenhnhan), objThanhtoan.MaLuotkham);
					storedProcedure.Execute();
					transactionScope.Complete();
				}
			}
			catch (Exception @object)
			{
				this.log.Error(new LogMessageGenerator(@object.ToString));
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00029CB4 File Offset: 0x00027EB4
		public void HUYTHONGTIN_THANHTOAN(KcbThanhtoanChitietCollection objArrPaymentDetail, KcbThanhtoan objThanhtoan)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					byte value = (objThanhtoan.MaDoituongKcb == "DV") ? 1 : 0;
					StoredProcedure storedProcedure = SPs.SpKcbHuythanhtoan(new long?(objThanhtoan.IdThanhtoan), new byte?(value), new DateTime?(globalVariables.SysDate), globalVariables.UserName, new long?(objThanhtoan.IdBenhnhan), objThanhtoan.MaLuotkham);
					storedProcedure.Execute();
					transactionScope.Complete();
				}
			}
			catch (Exception @object)
			{
				this.log.Error(new LogMessageGenerator(@object.ToString));
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00029D7C File Offset: 0x00027F7C
		public ActionResult HuyThongTinLanThanhToan_Donthuoctaiquay(int id_thanhtoan, KcbLuotkham objLuotkham, string lydohuy, int IdHdonLog, bool HuyBienlai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (IdHdonLog > 0)
						{
							if (HuyBienlai)
							{
								new Update(HoadonLog.Schema).Set(HoadonLog.Columns.TrangThai).EqualTo(1).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
							}
							else
							{
								new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
							}
						}
						SqlQuery sqlQuery = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(id_thanhtoan);
						KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = sqlQuery.ExecuteAsCollection<KcbThanhtoanChitietCollection>();
						KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(id_thanhtoan);
						int num = -1;
						if (kcbThanhtoanChitietCollection.Count > 0)
						{
							num = kcbThanhtoanChitietCollection[0].IdPhieu;
						}
						if (kcbThanhtoan != null)
						{
							this.HUYTHONGTIN_THANHTOAN_quaythuoc(kcbThanhtoanChitietCollection, kcbThanhtoan);
						}
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("QUAYTHUOC_THANHTOAN_TUDONG_CAPPHAT", "0", false) == "1")
						{
							KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							if (kcbDonthuoc != null && kcbDonthuocChitietCollection.Count > 0)
							{
								ActionResult actionResult = new XuatThuoc().HuyXacNhanDonThuocBNTaiQuay((long)num, (int)Utility.Int16Dbnull(kcbDonthuocChitietCollection[0].IdKho, 0), DateTime.Now, lydohuy);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 == ActionResult.Error)
								{
									return actionResult;
								}
								if (actionResult2 != ActionResult.Success)
								{
								}
							}
						}
						ActiveRecord<KcbThanhtoan>.Delete(id_thanhtoan);
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh huy thong tin {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002A010 File Offset: 0x00028210
		public ActionResult HuyThongTinLanThanhToan_Ao(int id_thanhtoan, KcbLuotkham objLuotkham, string lydohuy, int IdHdonLog, bool HuyBienlai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (IdHdonLog > 0)
						{
							if (HuyBienlai)
							{
								new Update(HoadonLog.Schema).Set(HoadonLog.Columns.TrangThai).EqualTo(1).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
							}
							else
							{
								new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(IdHdonLog).Execute();
							}
						}
						SqlQuery sqlQuery = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(id_thanhtoan);
						KcbThanhtoanChitietCollection objArrPaymentDetail = sqlQuery.ExecuteAsCollection<KcbThanhtoanChitietCollection>();
						KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(id_thanhtoan);
						if (kcbThanhtoan != null)
						{
							this.HUYTHONGTIN_THANHTOAN(objArrPaymentDetail, kcbThanhtoan);
						}
						new Delete().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(kcbThanhtoan.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(kcbThanhtoan.IdBenhnhan).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(kcbThanhtoan.KieuThanhtoan).Execute();
						if (objLuotkham != null)
						{
							byte b = (objLuotkham.MaDoituongKcb == "DV") ? objLuotkham.Locked : 0;
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(null).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(string.Empty).Set(KcbLuotkham.Columns.Locked).EqualTo(b).Set(KcbLuotkham.Columns.TrangthaiNgoaitru).EqualTo(b).Set(KcbLuotkham.Columns.BoVien).EqualTo(0).Set(KcbLuotkham.Columns.LydoKetthuc).EqualTo("").Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
						}
						ActiveRecord<KcbThanhtoan>.Delete(id_thanhtoan);
						if (objLuotkham != null)
						{
							this.log.Info(string.Format("Phiếu thanh toán ID: {0} của bệnh nhân: {1} - ID Bệnh nhân: {2} đã được hủy bởi :{3} với lý do hủy :{4}", new object[]
							{
								id_thanhtoan,
								objLuotkham.MaLuotkham,
								objLuotkham.IdBenhnhan,
								globalVariables.UserName,
								lydohuy
							}));
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh huy thong tin {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002A35C File Offset: 0x0002855C
		public ActionResult HuyThongTinLanThanhToan(KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, string lydohuy, int idHdonLog, bool huyBienlai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (Utility.Byte2Bool(objLuotkham.TrangthaiNoitru) && Utility.Byte2Bool(objThanhtoan.NoiTru))
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONGHOANUNG_KHITHANHTOANNOITRU", "0", false) == "1")
							{
								SPs.NoitruHuyhoanung(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new byte?(1)).Execute();
							}
						}
						else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KICHHOAT_TAMUNG_NGOAITRU", "0", false) == "1" && THU_VIEN_CHUNG.Laygiatrithamsohethong("NGOAITRU_TUDONGHOANUNG_KHITHANHTOANNGOAITRU", "0", false) == "1")
						{
							SPs.NoitruHuyhoanung(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new byte?(0)).Execute();
						}
						if (idHdonLog > 0)
						{
							if (huyBienlai)
							{
								new Update(HoadonLog.Schema).Set(HoadonLog.Columns.TrangThai).EqualTo(1).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(idHdonLog).Execute();
							}
							else
							{
								new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(idHdonLog).Execute();
							}
						}
						SqlQuery sqlQuery = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan);
						KcbThanhtoanChitietCollection objArrPaymentDetail = sqlQuery.ExecuteAsCollection<KcbThanhtoanChitietCollection>();
						new KcbLoghuy
						{
							IdBenhnhan = objThanhtoan.IdBenhnhan,
							MaLuotkham = objThanhtoan.MaLuotkham,
							IdNhanvien = globalVariables.gv_intIDNhanvien,
							SotienHuy = objThanhtoan.TongTien,
							LydoHuy = lydohuy,
							NgayHuy = DateTime.Now,
							NgayTao = DateTime.Now,
							NguoiTao = globalVariables.UserName,
							IsNew = true,
							LoaiphieuHuy = Utility.ByteDbnull(objThanhtoan.KieuThanhtoan, 0)
						}.Save();
						this.HUYTHONGTIN_THANHTOAN(objArrPaymentDetail, objThanhtoan);
						this.log.Info(string.Format("Phiếu thanh toán ID: {0} của bệnh nhân: {1} - ID Bệnh nhân: {2} đã được hủy bởi :{3} với lý do hủy :{4}", new object[]
						{
							objThanhtoan.IdThanhtoan,
							objLuotkham.MaLuotkham,
							objLuotkham.IdBenhnhan,
							globalVariables.UserName,
							lydohuy
						}));
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh huy thong tin {0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002A6B4 File Offset: 0x000288B4
		public DataTable Laychitietthanhtoan(int IdThanhtoan, byte kieuthanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinchitietTheoid(new int?(IdThanhtoan), new byte?(kieuthanhtoan)).GetDataSet().Tables[0];
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002A6E8 File Offset: 0x000288E8
		public DataTable KcbThanhtoanLaydulieuphanbothanhtoanTheoPttt(int IdThanhtoan)
		{
			return SPs.KcbThanhtoanLaydulieuphanbothanhtoanTheoPTTT(new int?(IdThanhtoan)).GetDataSet().Tables[0];
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002A718 File Offset: 0x00028918
		public DataTable KiemtraTrangthaidonthuocTruockhihuythanhtoan(long IdThanhtoan)
		{
			return SPs.DonthuocKiemtraxacnhanthuocTrongdon(new long?(IdThanhtoan)).GetDataSet().Tables[0];
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002A748 File Offset: 0x00028948
		public ActionResult UpdateTienphanbotheoPttt(DataTable dtData, ref string msg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						long num = Utility.Int64Dbnull(dtData.Select("id_thanhtoan>0")[0][KcbThanhtoan.Columns.IdThanhtoan], 0);
						decimal tongTien = Utility.Int64Dbnull(dtData.Select("tong_tien>0")[0]["tong_tien"], 0);
						if (num > 0L)
						{
							KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(num);
							new Delete().From(KcbThanhtoanPhanbotheoPTTT.Schema).Where(KcbThanhtoanPhanbotheoPTTT.Columns.IdThanhtoan).IsEqualTo(num).Execute();
							foreach (object obj in dtData.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (Utility.DecimaltoDbnull(dataRow["so_tien"], 0) > 0m)
								{
									new KcbThanhtoanPhanbotheoPTTT
									{
										IdThanhtoan = num,
										MaPttt = Utility.sDbnull(dataRow["ma_pttt"], ""),
										IdBenhnhan = kcbThanhtoan.IdBenhnhan,
										MaLuotkham = kcbThanhtoan.MaLuotkham,
										TongTien = tongTien,
										NoiTru = kcbThanhtoan.NoiTru,
										SoTien = Utility.DecimaltoDbnull(dataRow["so_tien"], 0),
										NguoiTao = globalVariables.UserName,
										NgayTao = globalVariables.SysDate,
										IsNew = true
									}.Save();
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
				msg = ex.Message;
				this.log.Error("Loi trong qua trinh tra tien lai:{0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0002A9EC File Offset: 0x00028BEC
		public ActionResult UpdateHuyInPhoiBHYT(KcbLuotkham objLuotkham, KieuThanhToan kieuThanhToan)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
						new Delete().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(kieuThanhToan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh tra tien lai:{0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0002AB6C File Offset: 0x00028D6C
		private decimal SumOfPaymentDetail(KcbThanhtoanChitiet[] objArrPaymentDetail)
		{
			decimal num = 0m;
			foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in objArrPaymentDetail)
			{
				if (kcbThanhtoanChitiet.TuTuc == 0)
				{
					num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia) + Utility.DecimaltoDbnull(kcbThanhtoanChitiet.PhuThu, 0) * Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong, 0);
				}
			}
			return num;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002ACCC File Offset: 0x00028ECC
		public ActionResult Tratien(KcbThanhtoan objPhieuchi, KcbLuotkham objLuotkham, List<long> lstIdChitiet, string malydohuy, string noidunghuy, string lydotratien)
		{
			decimal ptramBHYT = 0m;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						decimal num = 0m;
						decimal num2 = 0m;
						decimal num3 = 0m;
						decimal num4 = 0m;
						decimal num5 = 0m;
						decimal num6 = 0m;
						List<KcbThanhtoanChitiet> list = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdChitiet).In(lstIdChitiet).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
						objPhieuchi.KieuThanhtoan = 1;
						objPhieuchi.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
						objPhieuchi.NgayThanhtoan = globalVariables.SysDate;
						objPhieuchi.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate);
						objPhieuchi.MaLydoHuy = malydohuy;
						objPhieuchi.IsNew = true;
						objPhieuchi.Save();
						num = 0m;
						num2 = 0m;
						num3 = 0m;
						num4 = 0m;
						num5 = 0m;
						num6 = 0m;
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in list)
						{
							if (!Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
							{
								num5 += kcbThanhtoanChitiet.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							num6 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TienChietkhau, 0);
							num3 += kcbThanhtoanChitiet.PhuThu * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							if (Utility.Byte2Bool(kcbThanhtoanChitiet.TuTuc))
							{
								num4 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							else
							{
								num2 += kcbThanhtoanChitiet.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.SoLuong);
							}
							if (kcbThanhtoanChitiet.IdLoaithanhtoan == 1)
							{
								new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbThanhtoanChitiet.IdPhieu).Execute();
							}
							if (kcbThanhtoanChitiet.IdLoaithanhtoan == 2)
							{
								KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(kcbThanhtoanChitiet.IdPhieuChitiet);
								if (globalVariables.UserName != "ADMIN")
								{
									if (kcbChidinhclsChitiet != null && kcbChidinhclsChitiet.TrangThai >= 3)
									{
										return ActionResult.AssginIsConfirmed;
									}
								}
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbThanhtoanChitiet.IdPhieuChitiet).Execute();
							}
							if (kcbThanhtoanChitiet.IdLoaithanhtoan == 3)
							{
								KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbThanhtoanChitiet.IdPhieuChitiet);
								if (globalVariables.UserName != "ADMIN")
								{
									if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
									{
										return ActionResult.PresIsConfirmed;
									}
								}
								new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(0).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbThanhtoanChitiet.IdPhieu).Execute();
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbThanhtoanChitiet.IdPhieuChitiet).Execute();
							}
							kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(objPhieuchi.IdThanhtoan);
							kcbThanhtoanChitiet.TrangthaiHuy = new byte?(1);
							kcbThanhtoanChitiet.IsNew = false;
							kcbThanhtoanChitiet.MarkOld();
							kcbThanhtoanChitiet.Save();
						}
						num += num3 + num2 + num4;
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num5 + num).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num5).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(num3).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(num4).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objPhieuchi.IdThanhtoan).Execute();
						KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
						kcbPhieuthu.IdThanhtoan = objPhieuchi.IdThanhtoan;
						kcbPhieuthu.IdBenhnhan = new long?(objPhieuchi.IdBenhnhan);
						kcbPhieuthu.MaLuotkham = objPhieuchi.MaLuotkham;
						kcbPhieuthu.NoiDung = noidunghuy;
						kcbPhieuthu.SoluongChungtugoc = new short?(1);
						kcbPhieuthu.LoaiPhieuthu = new byte?(Convert.ToByte(1));
						kcbPhieuthu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 1);
						kcbPhieuthu.NgayThuchien = globalVariables.SysDate;
						kcbPhieuthu.SoTien = num - num6;
						kcbPhieuthu.SotienGoc = new decimal?(num);
						kcbPhieuthu.MaLydoChietkhau = objPhieuchi.MaLydoChietkhau;
						kcbPhieuthu.TienChietkhauchitiet = new decimal?(num6);
						kcbPhieuthu.TienChietkhau = new decimal?(objPhieuchi.TongtienChietkhau);
						kcbPhieuthu.TienChietkhauhoadon = kcbPhieuthu.TienChietkhau - kcbPhieuthu.TienChietkhauchitiet;
						kcbPhieuthu.NguoiNop = globalVariables.UserName;
						kcbPhieuthu.TaikhoanCo = "";
						kcbPhieuthu.TaikhoanNo = "";
						kcbPhieuthu.NoiTru = new byte?(objPhieuchi.NoiTru);
						kcbPhieuthu.LydoNop = lydotratien;
						kcbPhieuthu.IdKhoaThuchien = new short?(globalVariables.idKhoatheoMay);
						kcbPhieuthu.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
						kcbPhieuthu.IsNew = true;
						kcbPhieuthu.Save();
						if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
						{
							decimal d = this.TongtienKhongTutuc(list);
							KcbThanhtoanCollection source = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, 0));
							List<long> list2 = (from q in source
							select q.IdThanhtoan).Distinct<long>().ToList<long>();
							List<KcbThanhtoanChitiet> source2 = new List<KcbThanhtoanChitiet>();
							if (list2.Count > 0)
							{
								source2 = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).In(list2).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
							}
							decimal d2 = (from p in source2
							where p.TuTuc == 0
							select p).Sum((KcbThanhtoanChitiet c) => Utility.DecimaltoDbnull(c.SoLuong) * c.DonGia);
							this.LayThongtinPtramBhyt(d2 - d, objLuotkham, ref ptramBHYT);
							List<KcbThanhtoanChitiet> list3 = new List<KcbThanhtoanChitiet>();
							THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref list3, ref source2, ptramBHYT);
							List<long> list4 = (from q in source2
							select q.IdThanhtoan).Distinct<long>().ToList<long>();
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_TINHLAITONGTIEN_CACTHANHTOAN_BITRALAITIEN", "1", false) == "1")
							{
								using (List<long>.Enumerator enumerator2 = list4.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										int IdThanhtoan = (int)enumerator2.Current;
										num = 0m;
										num2 = 0m;
										num3 = 0m;
										num4 = 0m;
										num5 = 0m;
										num6 = 0m;
										List<KcbThanhtoanChitiet> list5 = (from p in source2
										where p.IdThanhtoan == (long)IdThanhtoan
										select p).ToList<KcbThanhtoanChitiet>();
										if (list5.Count > 0)
										{
											foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in list5)
											{
												kcbThanhtoanChitiet2.MarkOld();
												kcbThanhtoanChitiet2.IsNew = false;
												kcbThanhtoanChitiet2.Save();
												if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TrangthaiHuy))
												{
													if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
													{
														num5 += kcbThanhtoanChitiet2.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
													}
													num6 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.TienChietkhau, 0);
													num3 += kcbThanhtoanChitiet2.PhuThu * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
													if (Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
													{
														num4 += kcbThanhtoanChitiet2.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
													}
													else
													{
														num2 += kcbThanhtoanChitiet2.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
													}
												}
											}
											num += num3 + num2 + num4;
											new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num5 + num).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num5).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(num3).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(num4).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
											new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.SoTien).EqualTo(num - num6).Set(KcbPhieuthu.Columns.SotienGoc).EqualTo(num).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
										}
									}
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
				this.log.Error("Loi trong qua trinh tra tien lai:{0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0002B9D8 File Offset: 0x00029BD8
		public ActionResult HuyPhieuchi(KcbThanhtoan objPhieuchi, KcbLuotkham objLuotkham, string lydohuy)
		{
			ActionResult result;
			try
			{
				decimal ptramBHYT = 0m;
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objPhieuchi != null)
						{
							KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoanhuy).IsEqualTo(objPhieuchi.IdThanhtoan).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
							List<long> list = (from p in kcbThanhtoanChitietCollection
							select Utility.Int64Dbnull(p.IdThanhtoan, -1)).ToList<long>();
							foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
							{
								kcbThanhtoanChitiet.IsNew = false;
								kcbThanhtoanChitiet.MarkOld();
								kcbThanhtoanChitiet.TrangthaiHuy = new byte?(0);
								kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(-1L);
								kcbThanhtoanChitiet.Save();
								if (kcbThanhtoanChitiet.IdLoaithanhtoan == 1)
								{
									new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbThanhtoanChitiet.IdPhieu).Execute();
								}
								if (kcbThanhtoanChitiet.IdLoaithanhtoan == 2)
								{
									KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(kcbThanhtoanChitiet.IdPhieuChitiet);
									if (kcbChidinhclsChitiet != null && kcbChidinhclsChitiet.TrangThai >= 3)
									{
										return ActionResult.AssginIsConfirmed;
									}
									new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbThanhtoanChitiet.IdPhieuChitiet).Execute();
								}
								if (kcbThanhtoanChitiet.IdLoaithanhtoan == 3)
								{
									KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbThanhtoanChitiet.IdPhieuChitiet);
									if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
									{
										return ActionResult.PresIsConfirmed;
									}
									new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbThanhtoanChitiet.IdPhieuChitiet).Execute();
								}
							}
							new KcbLoghuy
							{
								IdBenhnhan = objPhieuchi.IdBenhnhan,
								MaLuotkham = objPhieuchi.MaLuotkham,
								IdNhanvien = globalVariables.gv_intIDNhanvien,
								SotienHuy = objPhieuchi.TongTien,
								LydoHuy = lydohuy,
								NgayHuy = DateTime.Now,
								NgayTao = DateTime.Now,
								NguoiTao = globalVariables.UserName,
								IsNew = true,
								LoaiphieuHuy = Utility.ByteDbnull(objPhieuchi.KieuThanhtoan, 0)
							}.Save();
							new Delete().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objPhieuchi.IdThanhtoan).Execute();
							new Delete().From(KcbPhieuthu.Schema).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(objPhieuchi.IdThanhtoan).And(KcbPhieuthu.Columns.LoaiPhieuthu).IsEqualTo(1).Execute();
							if (THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
							{
								decimal num = 0m;
								decimal num2 = 0m;
								decimal num3 = 0m;
								decimal num4 = 0m;
								decimal num5 = 0m;
								decimal num6 = 0m;
								KcbThanhtoanCollection source = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, 0));
								List<long> list2 = (from q in source
								select q.IdThanhtoan).Distinct<long>().ToList<long>();
								List<KcbThanhtoanChitiet> source2 = new List<KcbThanhtoanChitiet>();
								if (list2.Count > 0)
								{
									source2 = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).In(list2).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
								}
								decimal vDecTotalMoney = (from p in source2
								where p.TuTuc == 0
								select p).Sum((KcbThanhtoanChitiet c) => Utility.DecimaltoDbnull(c.SoLuong) * c.DonGia);
								this.LayThongtinPtramBhyt(vDecTotalMoney, objLuotkham, ref ptramBHYT);
								List<KcbThanhtoanChitiet> list3 = new List<KcbThanhtoanChitiet>();
								THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref list3, ref source2, ptramBHYT);
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_TINHLAITONGTIEN_CACTHANHTOAN_BITRALAITIEN", "1", false) == "1")
								{
									using (List<long>.Enumerator enumerator2 = list2.GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											int IdThanhtoan = (int)enumerator2.Current;
											num = 0m;
											num2 = 0m;
											num3 = 0m;
											num4 = 0m;
											num5 = 0m;
											num6 = 0m;
											List<KcbThanhtoanChitiet> list4 = (from p in source2
											where p.IdThanhtoan == (long)IdThanhtoan
											select p).ToList<KcbThanhtoanChitiet>();
											if (list4.Count > 0)
											{
												foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in list4)
												{
													if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TrangthaiHuy))
													{
														if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
														{
															num5 += kcbThanhtoanChitiet2.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
														}
														num6 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.TienChietkhau, 0);
														num3 += kcbThanhtoanChitiet2.PhuThu * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
														if (Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
														{
															num4 += kcbThanhtoanChitiet2.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
														}
														else
														{
															num2 += kcbThanhtoanChitiet2.BnhanChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
														}
													}
												}
												num += num3 + num2 + num4;
												new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num5 + num).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num5).Set(KcbThanhtoan.Columns.PhuThu).EqualTo(num3).Set(KcbThanhtoan.Columns.TuTuc).EqualTo(num4).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
												new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.SoTien).EqualTo(num - num6).Set(KcbPhieuthu.Columns.SotienGoc).EqualTo(num).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
											}
										}
									}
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
				this.log.Error<Exception>("Ban ra loi Exception={0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0002C35C File Offset: 0x0002A55C
		public ActionResult Tratien_Old(KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, List<long> lstIdChitiet, string malydohuy, string noidunghuy, string lydotratien)
		{
			decimal ptramBHYT = 0m;
			decimal d = 0m;
			decimal d2 = 0m;
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						List<KcbThanhtoanChitiet> list = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdChitiet).In(lstIdChitiet).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
						List<long> list2 = (from q in list
						select q.IdThanhtoan).ToList<long>();
						d = this.TongtienKhongTutuc(list);
						KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objLuotkham.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objLuotkham.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, objThanhtoan.KieuThanhtoan));
						List<KcbThanhtoanChitiet> list3 = new List<KcbThanhtoanChitiet>();
						foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
						{
							KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(kcbThanhtoan.IdThanhtoan).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(0).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
							foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
							{
								if (kcbThanhtoanChitiet.TuTuc == 0)
								{
									if (!lstIdChitiet.Contains(kcbThanhtoanChitiet.IdChitiet))
									{
										list3.Add(kcbThanhtoanChitiet);
										kcbThanhtoanChitiet.IsNew = false;
										kcbThanhtoanChitiet.MarkOld();
									}
									d2 += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia);
								}
							}
						}
						List<long> list4 = (from q in list3
						select q.IdThanhtoan).Distinct<long>().ToList<long>();
						this.LayThongtinPtramBhyt(d2 - d, objLuotkham, ref ptramBHYT);
						objThanhtoan.KieuThanhtoan = 1;
						objThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
						objThanhtoan.NgayThanhtoan = globalVariables.SysDate;
						objThanhtoan.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate);
						objThanhtoan.MaLydoHuy = malydohuy;
						objThanhtoan.IsNew = true;
						objThanhtoan.Save();
						List<KcbThanhtoanChitiet> list5 = new List<KcbThanhtoanChitiet>();
						THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref list5, ref list3, ptramBHYT);
						decimal num = 0m;
						decimal num2 = 0m;
						decimal num3 = 0m;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_TINHLAITONGTIEN_CACTHANHTOAN_BITRALAITIEN", "1", false) == "1")
						{
							using (List<long>.Enumerator enumerator3 = list4.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									int IdThanhtoan = (int)enumerator3.Current;
									num = 0m;
									num2 = 0m;
									num3 = 0m;
									List<KcbThanhtoanChitiet> list6 = (from q in list3
									where q.IdThanhtoan == (long)IdThanhtoan
									select q).ToList<KcbThanhtoanChitiet>();
									if (list6.Count > 0)
									{
										foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in list6)
										{
											num += (kcbThanhtoanChitiet2.BnhanChitra + kcbThanhtoanChitiet2.PhuThu) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
											if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
											{
												num2 += kcbThanhtoanChitiet2.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
											}
											num3 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.TienChietkhau, 0);
											kcbThanhtoanChitiet2.IsNew = false;
											kcbThanhtoanChitiet2.MarkOld();
											kcbThanhtoanChitiet2.Save();
										}
										new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num2 + num).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
										new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.SoTien).EqualTo(num - num3).Set(KcbPhieuthu.Columns.SotienGoc).EqualTo(num).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
									}
								}
							}
						}
						num = 0m;
						num2 = 0m;
						num3 = 0m;
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet3 in list)
						{
							num += (kcbThanhtoanChitiet3.BnhanChitra + kcbThanhtoanChitiet3.PhuThu) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet3.SoLuong);
							if (!Utility.Byte2Bool(kcbThanhtoanChitiet3.TuTuc))
							{
								num2 += kcbThanhtoanChitiet3.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet3.SoLuong);
							}
							num3 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet3.TienChietkhau, 0);
							new Update(KcbThanhtoanChitiet.Schema).Set(KcbThanhtoanChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbThanhtoanChitiet.Columns.IdChitiet).IsEqualTo(kcbThanhtoanChitiet3.IdChitiet).Execute();
							if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 1)
							{
								new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbThanhtoanChitiet3.IdPhieu).Execute();
							}
							if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 2)
							{
								KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(kcbThanhtoanChitiet3.IdPhieuChitiet);
								if (globalVariables.UserName != "ADMIN")
								{
									if (kcbChidinhclsChitiet != null && kcbChidinhclsChitiet.TrangThai >= 3)
									{
										return ActionResult.AssginIsConfirmed;
									}
								}
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbThanhtoanChitiet3.IdPhieuChitiet).Execute();
							}
							if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 3)
							{
								KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbThanhtoanChitiet3.IdPhieuChitiet);
								if (globalVariables.UserName != "ADMIN")
								{
									if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
									{
										return ActionResult.PresIsConfirmed;
									}
								}
								new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.TrangThai).EqualTo(0).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(kcbThanhtoanChitiet3.IdPhieu).Execute();
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbThanhtoanChitiet3.IdPhieuChitiet).Execute();
							}
							kcbThanhtoanChitiet3.IdThanhtoanhuy = new long?(objThanhtoan.IdThanhtoan);
							kcbThanhtoanChitiet3.TrangthaiHuy = new byte?(0);
							kcbThanhtoanChitiet3.IsNew = true;
							kcbThanhtoanChitiet3.Save();
						}
						KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
						kcbPhieuthu.IdThanhtoan = objThanhtoan.IdThanhtoan;
						kcbPhieuthu.IdBenhnhan = new long?(objThanhtoan.IdBenhnhan);
						kcbPhieuthu.MaLuotkham = objThanhtoan.MaLuotkham;
						kcbPhieuthu.NoiDung = noidunghuy;
						kcbPhieuthu.SoluongChungtugoc = new short?(1);
						kcbPhieuthu.LoaiPhieuthu = new byte?(Convert.ToByte(1));
						kcbPhieuthu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 1);
						kcbPhieuthu.NgayThuchien = globalVariables.SysDate;
						kcbPhieuthu.SoTien = num - num3;
						kcbPhieuthu.SotienGoc = new decimal?(num);
						kcbPhieuthu.MaLydoChietkhau = objThanhtoan.MaLydoChietkhau;
						kcbPhieuthu.TienChietkhauchitiet = new decimal?(num3);
						kcbPhieuthu.TienChietkhau = new decimal?(objThanhtoan.TongtienChietkhau);
						kcbPhieuthu.TienChietkhauhoadon = kcbPhieuthu.TienChietkhau - kcbPhieuthu.TienChietkhauchitiet;
						kcbPhieuthu.NguoiNop = globalVariables.UserName;
						kcbPhieuthu.TaikhoanCo = "";
						kcbPhieuthu.TaikhoanNo = "";
						kcbPhieuthu.NoiTru = new byte?(objThanhtoan.NoiTru);
						kcbPhieuthu.LydoNop = lydotratien;
						kcbPhieuthu.IdKhoaThuchien = new short?(globalVariables.idKhoatheoMay);
						kcbPhieuthu.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
						kcbPhieuthu.IsNew = true;
						kcbPhieuthu.Save();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num2 + num).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh tra tien lai:{0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002CFB8 File Offset: 0x0002B1B8
		public ActionResult UpdatePhieuDCT(KcbPhieuDct objPhieuDct, KcbLuotkham objLuotkham)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new Select().From<KcbPhieuDct>().Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(objPhieuDct.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(objPhieuDct.IdBenhnhan).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(objPhieuDct.LoaiThanhtoan);
						if (sqlQuery.GetRecordCount() <= 0)
						{
							StoredProcedure storedProcedure = SPs.SpKcbPhieudctInsert(objPhieuDct.MaPhieuDct, objPhieuDct.MaLuotkham, objPhieuDct.IdBenhnhan, objPhieuDct.TongTien, objPhieuDct.BhytChitra, objPhieuDct.BnhanChitra, objPhieuDct.NguoiTao, new DateTime?(objPhieuDct.NgayTao), objPhieuDct.NgaySua, objPhieuDct.NguoiSua, objPhieuDct.LoaiThanhtoan, objPhieuDct.MaKhoaThuchien, objPhieuDct.TenLoaithanhtoan, objPhieuDct.IdLichsuDoituongKcb, objPhieuDct.MatheBhyt, objPhieuDct.IpMaytao, objPhieuDct.IpMaysua, objPhieuDct.TenMaytao, objPhieuDct.TenMaysua, objPhieuDct.TrangthaiXml);
							storedProcedure.Execute();
							objLuotkham.TrangthaiNgoaitru = new byte?(1);
							objLuotkham.Locked = 1;
							objLuotkham.NgayKetthuc = new DateTime?(objPhieuDct.NgayTao);
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(objLuotkham.Locked).Set(KcbLuotkham.Columns.TrangthaiNgoaitru).EqualTo(Utility.Int32Dbnull(objLuotkham.TrangthaiNgoaitru)).Set(KcbLuotkham.Columns.LydoKetthuc).EqualTo("In phôi bảo hiểm").Set(KcbLuotkham.Columns.IpMaysua).EqualTo(objPhieuDct.IpMaysua).Set(KcbLuotkham.Columns.TenMaysua).EqualTo(objPhieuDct.TenMaysua).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPhieuDct.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPhieuDct.IdBenhnhan).Execute();
						}
						else
						{
							StoredProcedure storedProcedure = SPs.SpKcbPhieudctUpdate(objPhieuDct.MaLuotkham, objPhieuDct.IdBenhnhan, objPhieuDct.TongTien, objPhieuDct.BhytChitra, objPhieuDct.BnhanChitra, new DateTime?(globalVariables.SysDate), globalVariables.UserName, objPhieuDct.LoaiThanhtoan, globalVariables.gv_strIPAddress, globalVariables.gv_strComputerName);
							storedProcedure.Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Error("Loi trong qua trinh tra tien lai:{0}", ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0002D340 File Offset: 0x0002B540
		public ActionResult HuyPhieuchi_old(KcbThanhtoan objThanhtoan, KcbLuotkham objLuotkham, string lydohuy)
		{
			ActionResult result;
			try
			{
				decimal ptramBHYT = 0m;
				decimal num = 0m;
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objThanhtoan == null)
						{
							return ActionResult.Error;
						}
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KHOIPHUCLAIDULIEU_KHIHUYPHIEUCHI", "0", false) == "1")
						{
							KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanController().FetchByQuery(KcbThanhtoan.CreateQuery().AddWhere(KcbThanhtoan.Columns.MaLuotkham, Comparison.Equals, objThanhtoan.MaLuotkham).AND(KcbThanhtoan.Columns.IdBenhnhan, Comparison.Equals, objThanhtoan.IdBenhnhan).AND(KcbThanhtoan.Columns.KieuThanhtoan, Comparison.Equals, objThanhtoan.KieuThanhtoan));
							List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
							foreach (KcbThanhtoan kcbThanhtoan in kcbThanhtoanCollection)
							{
								KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(kcbThanhtoan.IdThanhtoan).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
								foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in kcbThanhtoanChitietCollection)
								{
									if (kcbThanhtoanChitiet.TuTuc == 0)
									{
										list.Add(kcbThanhtoanChitiet);
										kcbThanhtoanChitiet.IsNew = false;
										kcbThanhtoanChitiet.MarkOld();
										if (!Utility.Byte2Bool(kcbThanhtoanChitiet.TrangthaiHuy))
										{
											num += Utility.Int32Dbnull(kcbThanhtoanChitiet.SoLuong) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia);
										}
									}
								}
							}
							KcbThanhtoanChitietCollection source = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).ExecuteAsCollection<KcbThanhtoanChitietCollection>();
							List<long> vals = (from p in source
							select Utility.Int64Dbnull(p.IdThanhtoanhuy, -1)).ToList<long>();
							List<KcbThanhtoanChitiet> list2 = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdChitiet).In(vals).ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
							decimal d = this.TongtienKhongTutuc(list2);
							this.LayThongtinPtramBhyt(d + num, objLuotkham, ref ptramBHYT);
							THU_VIEN_CHUNG.TinhPhamTramBHYT(objLuotkham, ref list2, ref list, ptramBHYT);
							List<long> list3 = (from q in list
							select Utility.Int64Dbnull(q.IdThanhtoan, -1)).Distinct<long>().ToList<long>();
							decimal num2 = 0m;
							decimal num3 = 0m;
							decimal num4 = 0m;
							using (List<long>.Enumerator enumerator3 = list3.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									int IdThanhtoan = (int)enumerator3.Current;
									num2 = 0m;
									num3 = 0m;
									num4 = 0m;
									List<KcbThanhtoanChitiet> list4 = (from q in list
									where q.IdThanhtoan == (long)IdThanhtoan
									select q).ToList<KcbThanhtoanChitiet>();
									if (list4.Count > 0)
									{
										foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet2 in list4)
										{
											num2 += (kcbThanhtoanChitiet2.BnhanChitra + kcbThanhtoanChitiet2.PhuThu) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
											if (!Utility.Byte2Bool(kcbThanhtoanChitiet2.TuTuc))
											{
												num3 += kcbThanhtoanChitiet2.BhytChitra * Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.SoLuong);
											}
											num4 += Utility.DecimaltoDbnull(kcbThanhtoanChitiet2.TienChietkhau, 0);
											kcbThanhtoanChitiet2.IsNew = false;
											kcbThanhtoanChitiet2.MarkOld();
											kcbThanhtoanChitiet2.Save();
										}
										new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TongTien).EqualTo(num3 + num2).Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(num2).Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(num3).Set(KcbThanhtoan.Columns.MaDoituongKcb).EqualTo(objLuotkham.MaDoituongKcb).Set(KcbThanhtoan.Columns.IdDoituongKcb).EqualTo(objLuotkham.IdDoituongKcb).Set(KcbThanhtoan.Columns.PtramBhyt).EqualTo(objLuotkham.PtramBhyt).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
										new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.SoTien).EqualTo(num2 - num4).Set(KcbPhieuthu.Columns.SotienGoc).EqualTo(num2).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(IdThanhtoan).Execute();
									}
								}
							}
							foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet3 in list2)
							{
								kcbThanhtoanChitiet3.IsNew = false;
								kcbThanhtoanChitiet3.MarkOld();
								kcbThanhtoanChitiet3.TrangthaiHuy = new byte?(0);
								kcbThanhtoanChitiet3.IdThanhtoanhuy = new long?(-1L);
								kcbThanhtoanChitiet3.Save();
								if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 1)
								{
									new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbThanhtoanChitiet3.IdPhieu).Execute();
								}
								if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 2)
								{
									KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(kcbThanhtoanChitiet3.IdPhieuChitiet);
									if (globalVariables.UserName != "ADMIN")
									{
										if (kcbChidinhclsChitiet != null && kcbChidinhclsChitiet.TrangThai >= 3)
										{
											return ActionResult.AssginIsConfirmed;
										}
									}
									new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbThanhtoanChitiet3.IdPhieuChitiet).Execute();
								}
								if (kcbThanhtoanChitiet3.IdLoaithanhtoan == 3)
								{
									KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(kcbThanhtoanChitiet3.IdPhieuChitiet);
									if (globalVariables.UserName != "ADMIN")
									{
										if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
										{
											return ActionResult.PresIsConfirmed;
										}
									}
									new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbThanhtoanChitiet3.IdPhieuChitiet).Execute();
								}
							}
						}
						new KcbLoghuy
						{
							IdBenhnhan = objThanhtoan.IdBenhnhan,
							MaLuotkham = objThanhtoan.MaLuotkham,
							IdNhanvien = globalVariables.gv_intIDNhanvien,
							SotienHuy = objThanhtoan.TongTien,
							LydoHuy = lydohuy,
							NgayHuy = DateTime.Now,
							NgayTao = DateTime.Now,
							NguoiTao = globalVariables.UserName,
							IsNew = true,
							LoaiphieuHuy = Utility.ByteDbnull(objThanhtoan.KieuThanhtoan, 0)
						}.Save();
						new Delete().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Delete().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Delete().From(KcbPhieuthu.Schema).Where(KcbPhieuthu.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).And(KcbPhieuthu.Columns.LoaiPhieuthu).IsEqualTo(1).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Ban ra loi Exception={0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002DD44 File Offset: 0x0002BF44
		public ActionResult UpdateNgayThanhtoan(KcbThanhtoan objThanhtoan)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.SpUpdateNgaythanhtoan(new long?(objThanhtoan.IdThanhtoan), new DateTime?(objThanhtoan.NgayThanhtoan));
						storedProcedure.Execute();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.NgayThanhtoan).EqualTo(objThanhtoan.NgayThanhtoan).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.NgayThanhtoan).EqualTo(objThanhtoan.NgayThanhtoan).Where(KcbDangkyKcb.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgayThanhtoan).EqualTo(objThanhtoan.NgayThanhtoan).Where(KcbChidinhclsChitiet.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.NgayThanhtoan).EqualTo(objThanhtoan.NgayThanhtoan).Where(KcbDonthuocChitiet.Columns.IdThanhtoan).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
						new Update(TTongChiphi.Schema).Set(TTongChiphi.Columns.PaymentDate).EqualTo(objThanhtoan.NgayThanhtoan).Where(TTongChiphi.Columns.PaymentId).IsEqualTo(objThanhtoan.IdThanhtoan).Execute();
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

		// Token: 0x06000254 RID: 596 RVA: 0x0002DF64 File Offset: 0x0002C164
		private int UpdatePaymentStatus(KcbThanhtoan objThanhtoan, KcbThanhtoanChitiet objChitietThanhtoan)
		{
			int result = -1;
			using (TransactionScope transactionScope = new TransactionScope())
			{
				StoredProcedure storedProcedure = SPs.SpUpdateTrangthaithanhtoan(new byte?(objChitietThanhtoan.IdLoaithanhtoan), new long?(objThanhtoan.IdThanhtoan), new DateTime?(objThanhtoan.NgayThanhtoan), new byte?(objThanhtoan.KieuThanhtoan), objChitietThanhtoan.KieuChietkhau, objChitietThanhtoan.TileChietkhau, objChitietThanhtoan.TienChietkhau, new int?(objChitietThanhtoan.IdPhieu), new int?(objChitietThanhtoan.IdPhieuChitiet), new DateTime?(objChitietThanhtoan.NgayTao), objChitietThanhtoan.NguoiTao);
				result = storedProcedure.Execute();
				transactionScope.Complete();
			}
			return result;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002E020 File Offset: 0x0002C220
		public ActionResult UpdateIcd10(KcbLuotkham objLuotkham, string ICDCode, string ICDTen)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.MabenhChinh).EqualTo(ICDCode).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.TrangthaiNgoaitru).EqualTo(1).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).Execute();
						KcbChandoanKetluan kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<KcbChandoanKetluan>();
						if (kcbChandoanKetluan != null)
						{
							new Update(KcbChandoanKetluan.Schema).Set(KcbChandoanKetluan.Columns.MabenhChinh).EqualTo(ICDCode).Set(KcbChandoanKetluan.Columns.MotaBenhchinh).EqualTo(ICDTen).Where(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).And(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).And(KcbChandoanKetluan.Columns.Noitru).IsEqualTo(0).Execute();
						}
						else
						{
							new KcbChandoanKetluan
							{
								IdBenhnhan = Utility.Int64Dbnull(objLuotkham.IdBenhnhan),
								MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham, ""),
								SongayDieutri = new short?(1),
								MabenhChinh = ICDCode,
								MotaBenhchinh = ICDTen,
								NgayChandoan = globalVariables.SysDate,
								NgayTao = globalVariables.SysDate,
								NguoiTao = globalVariables.UserName,
								IdBacsikham = globalVariables.gv_intIDNhanvien,
								IpMaytao = globalVariables.gv_strIPAddress,
								Noitru = 0,
								IsNew = true
							}.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Ban ra loi exception=", exception);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0002E2F0 File Offset: 0x0002C4F0
		public ActionResult Capnhattrangthaithanhtoan(long idThanhtoan)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbThanhtoan.Columns.NgayIn).EqualTo(globalVariables.SysDate).Set(KcbThanhtoan.Columns.TrangthaiIn).EqualTo(1).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(idThanhtoan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Ban ra loi exception=", exception);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002E3EC File Offset: 0x0002C5EC
		public ActionResult UpdateDataPhieuThu(KcbPhieuthu objPhieuthu)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.KcbThanhtoanThemmoiPhieuthu(objPhieuthu.MaPhieuthu, new long?(objPhieuthu.IdThanhtoan), new DateTime?(objPhieuthu.NgayThuchien), objPhieuthu.NguoiNop, objPhieuthu.LydoNop, new decimal?(objPhieuthu.SoTien), objPhieuthu.SotienGoc, objPhieuthu.TienChietkhau, objPhieuthu.TienChietkhauchitiet, objPhieuthu.TienChietkhauhoadon, objPhieuthu.SoluongChungtugoc, objPhieuthu.TaikhoanNo, objPhieuthu.TaikhoanCo, objPhieuthu.LoaiPhieuthu, globalVariables.UserName, new DateTime?(globalVariables.SysDate), new int?((int)globalVariables.gv_intIDNhanvien), new int?((int)globalVariables.idKhoatheoMay), globalVariables.UserName, new DateTime?(globalVariables.SysDate));
						storedProcedure.Execute();
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbThanhtoan.Columns.NgayIn).EqualTo(globalVariables.SysDate).Set(KcbThanhtoan.Columns.TrangthaiIn).EqualTo(1).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objPhieuthu.IdThanhtoan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception exception)
			{
				this.log.InfoException("Ban ra loi exception=", exception);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0002E5B4 File Offset: 0x0002C7B4
		public ActionResult UpdateDataPhieuThu(KcbPhieuthu objPhieuthu, KcbThanhtoanChitiet[] arrPaymentDetail)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.KcbThanhtoanThemmoiPhieuthu(objPhieuthu.MaPhieuthu, new long?(objPhieuthu.IdThanhtoan), new DateTime?(objPhieuthu.NgayThuchien), objPhieuthu.NguoiNop, objPhieuthu.LydoNop, new decimal?(objPhieuthu.SoTien), objPhieuthu.SotienGoc, objPhieuthu.TienChietkhau, objPhieuthu.TienChietkhauchitiet, objPhieuthu.TienChietkhauhoadon, objPhieuthu.SoluongChungtugoc, objPhieuthu.TaikhoanNo, objPhieuthu.TaikhoanCo, objPhieuthu.LoaiPhieuthu, globalVariables.UserName, new DateTime?(globalVariables.SysDate), new int?((int)globalVariables.gv_intIDNhanvien), new int?((int)globalVariables.idKhoatheoMay), globalVariables.UserName, new DateTime?(globalVariables.SysDate));
						storedProcedure.Execute();
						foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in arrPaymentDetail)
						{
							new Update(KcbThanhtoanChitiet.Schema).Set(KcbThanhtoanChitiet.Columns.SttIn).EqualTo(kcbThanhtoanChitiet.SttIn).Where(KcbThanhtoanChitiet.Columns.IdChitiet).IsEqualTo(kcbThanhtoanChitiet.IdChitiet).Execute();
							this.log.Info("Cạp nhạp lại thong tin cua voi ma ID=" + kcbThanhtoanChitiet.IdChitiet);
						}
						new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbThanhtoan.Columns.NgayIn).EqualTo(globalVariables.SysDate).Set(KcbThanhtoan.Columns.TrangthaiIn).EqualTo(1).Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objPhieuthu.IdThanhtoan).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Ban ra loi Exception={0}", argument);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0002E80C File Offset: 0x0002CA0C
		public DataTable GetDataInphieuDichvu(KcbThanhtoan objThanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinInphieuDichvu(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0002E86C File Offset: 0x0002CA6C
		public DataTable GetDataInphieuBh(KcbThanhtoan objThanhtoan, bool IsBH)
		{
			DataTable dataTable = SPs.BhytLaythongtinInphieubhyt(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
			if (IsBH)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["TuTuc"].ToString() == "1")
					{
						dataRow.Delete();
					}
				}
				dataTable.AcceptChanges();
			}
			return dataTable;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0002E95C File Offset: 0x0002CB5C
		public DataTable INPHIEUBH_CHOBENHNHAN(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0002E970 File Offset: 0x0002CB70
		public DataTable KYDONG_GetDataInphieuBH(KcbThanhtoan objThanhtoan, bool TuTuc)
		{
			return null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0002E984 File Offset: 0x0002CB84
		public DataTable KYDONG_GetDataInphieuBH_TraiTuyen(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002E998 File Offset: 0x0002CB98
		public void XuLyThongTinPhieu_DichVu(ref DataTable m_dtReportPhieuThu)
		{
			Utility.AddColumToDataTable(ref m_dtReportPhieuThu, "TONG_BN", typeof(decimal));
			Utility.AddColumToDataTable(ref m_dtReportPhieuThu, "PHU_THU", typeof(decimal));
			foreach (object obj in m_dtReportPhieuThu.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["TotalSurcharge_Price"] = Utility.Int32Dbnull(dataRow["SoLuong"], 0) * Utility.DecimaltoDbnull(dataRow[KcbThanhtoanChitiet.Columns.PhuThu], 0);
			}
			m_dtReportPhieuThu.AcceptChanges();
			foreach (object obj2 in m_dtReportPhieuThu.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				dataRow["TONG_BN"] = Utility.Int32Dbnull(dataRow["SoLuong"], 0) * Utility.DecimaltoDbnull(dataRow["Discount_Price"], 0);
				dataRow["PHU_THU"] = Utility.Int32Dbnull(dataRow["SoLuong"], 0) * Utility.DecimaltoDbnull(dataRow[KcbThanhtoanChitiet.Columns.PhuThu], 0);
			}
			m_dtReportPhieuThu.AcceptChanges();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0002EB60 File Offset: 0x0002CD60
		public DataTable KydongInphieuBaohiemChoBenhnhan(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002EB74 File Offset: 0x0002CD74
		public DataTable KydongInPhieubaohiemTraituyen(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0002EB88 File Offset: 0x0002CD88
		public DataTable DetmayPrintAllExtendExamPaymentDetail(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0002EB9C File Offset: 0x0002CD9C
		public DataTable DetmayInphieuBhPhuthu(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0002EBB0 File Offset: 0x0002CDB0
		public DataTable LaokhoaInbienlaiBhyt(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
		public DataTable LaokhoaInphieuBaohiemNgoaitru(KcbThanhtoan objThanhtoan)
		{
			return null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0002EBD8 File Offset: 0x0002CDD8
		public ActionResult UPDATE_SOBIENLAI(HoadonLog lHoadonLog)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						int num = new Update(HoadonLog.Schema).Set(HoadonLog.Columns.MauHoadon).EqualTo(lHoadonLog.MauHoadon).Set(HoadonLog.Columns.KiHieu).EqualTo(lHoadonLog.KiHieu).Set(HoadonLog.Columns.MaQuyen).EqualTo(lHoadonLog.MaQuyen).Set(HoadonLog.Columns.Serie).EqualTo(lHoadonLog.Serie).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(lHoadonLog.IdHdonLog).Execute();
						if (num <= 0)
						{
							return ActionResult.Error;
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

		// Token: 0x06000266 RID: 614 RVA: 0x0002ECE8 File Offset: 0x0002CEE8
		public ActionResult CHUYEN_DOITUONG(KcbLuotkham objLuotkham, string DOITUONG)
		{
			return ActionResult.Error;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0002ECFC File Offset: 0x0002CEFC
		public ActionResult Chotbaocao(DateTime NgayChot, DateTime ngayThanhToan)
		{
			ActionResult result;
			try
			{
				string userName = globalVariables.UserName;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHOTSOLIEU_THEOTHUNGANVIEN", "0", false) == "0")
				{
					userName = "ALL";
				}
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SPs.KcbThanhtoanChot(NgayChot.ToString("dd/MM/yyyy"), ngayThanhToan.ToString("dd/MM/yyyy"), userName).Execute();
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

		// Token: 0x06000268 RID: 616 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
		public ActionResult ChotVetbaocao(DateTime NgayChot, DateTime NgayThanhToan)
		{
			ActionResult result;
			try
			{
				string userName = globalVariables.UserName;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHOTSOLIEU_THEOTHUNGANVIEN", "0", false) == "0")
				{
					userName = "ALL";
				}
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SPs.KcbThanhtoanChotvet(NgayChot.ToString("dd/MM/yyyy"), NgayThanhToan.ToString("dd/MM/yyyy"), userName).Execute();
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

		// Token: 0x04000053 RID: 83
		private readonly Logger log;
	}
}
