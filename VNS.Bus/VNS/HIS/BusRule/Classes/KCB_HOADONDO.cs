using System;
using System.Data;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000019 RID: 25
	public class KCB_HOADONDO
	{
		// Token: 0x0600017D RID: 381 RVA: 0x000176EC File Offset: 0x000158EC
		public ActionResult UpdateBienLaiHoaDon(HoadonLog objhoalog, KcbThanhtoan objPayment, int hoadonCapphatID)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objhoalog.IdThanhtoan = (long)Utility.Int32Dbnull(objPayment.IdThanhtoan);
						objhoalog.IdBenhnhan = (long)Utility.Int32Dbnull(objPayment.IdBenhnhan);
						objhoalog.MaLuotkham = Utility.sDbnull(objPayment.MaLuotkham);
						objhoalog.MaNhanvien = globalVariables.UserName;
						objhoalog.NgayIn = globalVariables.SysDate;
						objhoalog.TrangThai = 0;
						objhoalog.IsNew = true;
						objhoalog.Save();
						new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(objhoalog.Serie).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(hoadonCapphatID).Execute();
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

		// Token: 0x0600017E RID: 382 RVA: 0x00017850 File Offset: 0x00015A50
		public static int DeleteRedInVoice(int idHdonLog)
		{
			return new Delete().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(idHdonLog).Execute();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001788C File Offset: 0x00015A8C
		public static int UpdateTrangThaiHoaDon(int idHdonLog)
		{
			return new Update(HoadonLog.Schema).Set(HoadonLog.Columns.TrangThai).EqualTo(1).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(idHdonLog).Execute();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000178D8 File Offset: 0x00015AD8
		public static void LoadHoaDonDo(ref string mahoadon, ref string kihieu, ref string maQuyen, ref string seri, ref int hoaMauID, ref string error, int status)
		{
			HoadonMau hoadonMau = ReadOnlyRecord<HoadonMau>.FetchByID(hoaMauID);
			if (hoadonMau != null)
			{
				StoredProcedure storedProcedure = SPs.SinhSysHoadonMau(new int?(hoaMauID), hoadonMau.MauHoadon, hoadonMau.KiHieu, hoadonMau.MaQuyen, "BV01", new int?(1));
				DataTable dataTable = storedProcedure.GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					mahoadon = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MauHoadon]);
					seri = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.SerieHientai]);
					kihieu = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.KiHieu]);
					maQuyen = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MaQuyen]);
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000179C4 File Offset: 0x00015BC4
		public static DataTable Red_LayHoaDonDo(string macoso, string mabenhvien, string username)
		{
			return SPs.SpGetHoaDonCapPhat(username, macoso, mabenhvien).GetDataSet().Tables[0];
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000179F0 File Offset: 0x00015BF0
		public static int RedInsertHoaDonLog(HoadonLog objhoalog, string macoso, string mabenhvien, int status)
		{
			objhoalog.MaNhanvien = globalVariables.UserName;
			objhoalog.NgayIn = globalVariables.SysDate;
			objhoalog.DaGui = new byte?(0);
			objhoalog.TrangThai = 0;
			StoredProcedure storedProcedure = SPs.VienPhiUpdateHoaDonLog(new int?(Utility.Int32Dbnull(objhoalog.IdHdonLog)), new int?(Utility.Int32Dbnull(objhoalog.IdCapphat)), new int?(Utility.Int32Dbnull(objhoalog.IdThanhtoan)), new decimal?(objhoalog.TongTien), new int?(Utility.Int32Dbnull(objhoalog.IdBenhnhan)), objhoalog.MaLuotkham, objhoalog.MauHoadon, objhoalog.KiHieu, objhoalog.MaQuyen, objhoalog.Serie, objhoalog.MaNhanvien, objhoalog.MaLydo, new DateTime?(objhoalog.NgayIn), new short?(Utility.Int16Dbnull(objhoalog.TrangThai)), new short?(Utility.Int16Dbnull(objhoalog.LanIn)), objhoalog.InGop, objhoalog.DaGui, Utility.sDbnull(objhoalog.QrDatacode), new int?(status), globalVariables.gv_strIPAddress, globalVariables.gv_strMacAddress);
			int result = storedProcedure.Execute();
			objhoalog.IdHdonLog = (long)Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
			return result;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00017B3C File Offset: 0x00015D3C
		public static void InsertHoaDonDo(HoadonLog objhoalog, KcbThanhtoan objPayment, int hoadonCapphatID, int status)
		{
			if (string.IsNullOrEmpty(objhoalog.Serie))
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string empty4 = string.Empty;
				string empty5 = string.Empty;
				KCB_HOADONDO.LoadHoaDonDo(ref empty, ref empty2, ref empty3, ref empty4, ref hoadonCapphatID, ref empty5, -1);
				objhoalog.MaQuyen = empty3;
				objhoalog.KiHieu = empty2;
				objhoalog.Serie = empty4;
				objhoalog.MauHoadon = empty;
				objhoalog.IdCapphat = hoadonCapphatID;
			}
			if (!string.IsNullOrEmpty(objhoalog.Serie))
			{
				objhoalog.IdThanhtoan = (long)Utility.Int32Dbnull(objPayment.IdThanhtoan);
				objhoalog.IdBenhnhan = (long)Utility.Int32Dbnull(objPayment.IdBenhnhan);
				objhoalog.MaLuotkham = Utility.sDbnull(objPayment.MaLuotkham);
				objhoalog.MaNhanvien = globalVariables.UserName;
				objhoalog.NgayIn = globalVariables.SysDate;
				objhoalog.TrangThai = 0;
				int num = KCB_HOADONDO.RedInsertHoaDonLog(objhoalog, "BV01", "", status);
				if (num > 0)
				{
					new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(objhoalog.Serie).Where(HoadonCapphat.Columns.IdHoadonMau).IsEqualTo(hoadonCapphatID).Execute();
				}
			}
		}
	}
}
