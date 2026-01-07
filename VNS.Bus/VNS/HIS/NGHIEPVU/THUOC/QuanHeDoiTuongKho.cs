using System;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x02000027 RID: 39
	public class QuanHeDoiTuongKho
	{
		// Token: 0x060002BA RID: 698 RVA: 0x00035EA8 File Offset: 0x000340A8
		public static void THEM_DOITUONG_KHO(QheDoituongKho objThemDoiTuongKho)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objThemDoiTuongKho.IsNew = true;
						objThemDoiTuongKho.Save();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00035F34 File Offset: 0x00034134
		public static void XOA_DOITUONG_KHO(QheDoituongKho objXoaDoiTuongKho)
		{
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.MaDoituongKcb).IsEqualTo(objXoaDoiTuongKho.MaDoituongKcb).And(QheDoituongKho.Columns.IdKho).IsEqualTo(objXoaDoiTuongKho.IdKho).Execute();
					}
					transactionScope.Complete();
				}
			}
			catch (Exception ex)
			{
			}
		}
	}
}
