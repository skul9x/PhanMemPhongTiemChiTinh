using System;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000009 RID: 9
	public class ChuyenPhongkham
	{
		// Token: 0x060000AE RID: 174 RVA: 0x0000BBC0 File Offset: 0x00009DC0
		public static ActionResult DoiPhongkham(long idKham, string lydoChuyen, DmucDichvukcb objDichvuKcb, KcbLuotkham objLuotkham, KcbDangkyKcb objDangkyKcb)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (objLuotkham != null)
						{
							objLuotkham.MarkOld();
							objLuotkham.IsNew = false;
							objLuotkham.Save();
						}
						if (objDangkyKcb != null)
						{
							objDangkyKcb.MarkOld();
							objDangkyKcb.IsNew = false;
							objDangkyKcb.Save();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển đối tượng:\n" + ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}
	}
}
