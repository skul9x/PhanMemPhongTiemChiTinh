using System;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x0200000D RID: 13
	public class dmucThuoc_busrule
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000E54C File Offset: 0x0000C74C
		public static string Insert(DmucThuoc objThuoc, QheCamchidinhChungphieuCollection lstQhe)
		{
			string result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objThuoc.Save();
						if (!objThuoc.IsNew)
						{
						}
						new Delete().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.IdDichvu).IsEqualTo(objThuoc.IdThuoc).And(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).Execute();
						new Delete().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung).IsEqualTo(objThuoc.IdThuoc).And(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).Execute();
						foreach (QheCamchidinhChungphieu qheCamchidinhChungphieu in lstQhe)
						{
							qheCamchidinhChungphieu.IdDichvu = objThuoc.IdThuoc;
						}
						lstQhe.SaveAll();
					}
					transactionScope.Complete();
				}
				result = string.Empty;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000E704 File Offset: 0x0000C904
		public static string Delete(DmucDichvuclsChitiet objClsChitiet)
		{
			string result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
					}
					transactionScope.Complete();
				}
				result = string.Empty;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}
	}
}
