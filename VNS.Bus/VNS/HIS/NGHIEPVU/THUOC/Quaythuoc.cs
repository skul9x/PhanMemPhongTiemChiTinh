using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002B RID: 43
	public class Quaythuoc
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00038EDF File Offset: 0x000370DF
		public Quaythuoc()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00038EF8 File Offset: 0x000370F8
		public static DataTable QuaythuocLaydanhsachkhachhang(int? idbenhnhan, string patientName, DateTime? Tungay, DateTime? Denngay, int idKho, int kieuTimkiem)
		{
			return SPs.QuaythuocLaydanhsachkhachhang(idbenhnhan, patientName, Tungay, Denngay, new int?(idKho), new int?(kieuTimkiem)).GetDataSet().Tables[0];
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00038F34 File Offset: 0x00037134
		public static DataTable QuaythuocLaydonthuockhachhang(int? iddonthuoc)
		{
			return SPs.QuaythuocLaydonthuockhachhang(iddonthuoc).GetDataSet().Tables[0];
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00038F5C File Offset: 0x0003715C
		public static DataTable QuaythuocBaoCaobanthuocchitiet(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? Kieuthongke, string kieuthuoc_vt)
		{
			return SPs.QuaythuocBanthuocChitiet(FromDate, ToDate, IDKHOXUAT, iddoituong, Kieuthongke, kieuthuoc_vt).GetDataSet().Tables[0];
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00038F8C File Offset: 0x0003718C
		public static DataTable QuaythuocBaoCaoDoanhThu(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int id_thuoc)
		{
			return SPs.QuaythuocBaocaoDoanhthu(FromDate, ToDate, IDKHOXUAT, iddoituong, new int?(id_thuoc)).GetDataSet().Tables[0];
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00038FC0 File Offset: 0x000371C0
		public ActionResult TralaiThuoc(KcbThanhtoan objPhieuchi, KcbLuotkham objLuotkham, List<KcbThanhtoanChitiet> lstIdChitiet, string malydohuy, string noidunghuy, string lydotratien)
		{
			ActionResult result;
			try
			{
				TransactionOptions transactionOptions = default(TransactionOptions);
				transactionOptions.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
				transactionOptions.Timeout = TimeSpan.FromMinutes(100.0);
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception value)
			{
				this.log.Trace<Exception>(value);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000077 RID: 119
		private Logger log;
	}
}
