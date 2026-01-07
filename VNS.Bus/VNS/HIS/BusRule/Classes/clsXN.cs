using System;
using System.Collections.Generic;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000006 RID: 6
	public class clsXN
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002EAC File Offset: 0x000010AC
		public static ActionResult UpdateResult(List<KcbKetquaCl> lstResult, List<KcbChidinhclsChitiet> lstDetails)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (KcbKetquaCl kcbKetquaCl in lstResult)
						{
							kcbKetquaCl.Save();
						}
						foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in lstDetails)
						{
							kcbChidinhclsChitiet.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}
	}
}
