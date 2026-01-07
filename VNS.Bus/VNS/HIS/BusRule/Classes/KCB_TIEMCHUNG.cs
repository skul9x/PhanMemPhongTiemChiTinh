using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000017 RID: 23
	public class KCB_TIEMCHUNG
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00017368 File Offset: 0x00015568
		public KCB_TIEMCHUNG()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00017380 File Offset: 0x00015580
		public static DataSet KcbTiemchungPhieuhen(long idBenhnhan, string maluotkham)
		{
			return SPs.KcbTiemchungPhieuhen(new long?(idBenhnhan), maluotkham).GetDataSet();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000173A4 File Offset: 0x000155A4
		public static ActionResult CapnhatPhieuhen(List<KcbPhieuhenTiemchungChitiet> lstItems, List<long> lstDel, ref string ErrMsg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (lstDel.Count > 0)
						{
							new Delete().From(KcbPhieuhenTiemchungChitiet.Schema).Where(KcbPhieuhenTiemchungChitiet.Columns.IdChitiet).In(lstDel).Execute();
						}
						foreach (KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet in lstItems)
						{
							kcbPhieuhenTiemchungChitiet.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				ErrMsg = ex.Message;
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000174B0 File Offset: 0x000156B0
		public static ActionResult Xoaphieuhen(long id, ref string ErrMsg)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(KcbPhieuhenTiemchungChitiet.Schema).Where(KcbPhieuhenTiemchungChitiet.Columns.Id).IsEqualTo(id).Execute();
						new Delete().From(KcbPhieuhenTiemchung.Schema).Where(KcbPhieuhenTiemchung.Columns.Id).IsEqualTo(id).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				ErrMsg = ex.Message;
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000032 RID: 50
		private Logger log;
	}
}
