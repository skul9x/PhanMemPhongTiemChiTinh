using System;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000022 RID: 34
	public class noitru_tonghopchiphi
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0002F594 File Offset: 0x0002D794
		public noitru_tonghopchiphi()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0002F5AC File Offset: 0x0002D7AC
		public static ActionResult TongHopChiPhi(KcbLuotkham objPatientExam, short idKhoanoitru, bool Khoanoitru_tonghop)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.TrangthaiNoitru).EqualTo(Utility.Int32Dbnull(objPatientExam.TrangthaiNoitru)).Set(KcbLuotkham.Columns.TthaiThopNoitru).EqualTo(Utility.Int32Dbnull(objPatientExam.TthaiThopNoitru)).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(DateTime.Now).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(objPatientExam.IdBenhnhan)).Execute();
						SPs.NoitruChotdulieuravien(objPatientExam.MaLuotkham, new long?(objPatientExam.IdBenhnhan), new short?(idKhoanoitru), new byte?(Utility.Bool2byte(Khoanoitru_tonghop)), new byte?(Utility.Byte2Bool(KcbLuotkham.Columns.TthaiThopNoitru) ? 1 : 0)).Execute();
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

		// Token: 0x04000068 RID: 104
		private Logger log;
	}
}
