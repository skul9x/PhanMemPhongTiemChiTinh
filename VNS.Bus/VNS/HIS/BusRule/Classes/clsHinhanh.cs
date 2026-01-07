using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000005 RID: 5
	public class clsHinhanh
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00002D0C File Offset: 0x00000F0C
		public static ActionResult UpdateDynamicValues(List<DynamicValue> lstValues)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (DynamicValue dynamicValue in lstValues)
						{
							if (dynamicValue.Id > 0L)
							{
								dynamicValue.MarkOld();
								dynamicValue.IsNew = false;
								dynamicValue.Save();
							}
							else
							{
								dynamicValue.IsNew = true;
								dynamicValue.Save();
							}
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

		// Token: 0x06000043 RID: 67 RVA: 0x00002E1C File Offset: 0x0000101C
		public static DataTable HinhanhLaydanhsachMauKQtheoDichvuCLS(int? IdChitietdichvu)
		{
			DataTable result;
			try
			{
				result = SPs.HinhanhLaydanhsachMauKQtheoDichvuCLS(IdChitietdichvu).GetDataSet().Tables[0];
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002E5C File Offset: 0x0000105C
		public static DataTable GetDynamicFieldsValues(int? IdChitietdichvu, string mafiledoc, string bodypart, string viewposition, long? ImageId, long? idchitietchidinh)
		{
			DataTable result;
			try
			{
				result = SPs.HinhanhGetDynamicFieldsValues(IdChitietdichvu, mafiledoc, bodypart, viewposition, ImageId, idchitietchidinh).GetDataSet().Tables[0];
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}
	}
}
