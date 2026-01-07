using System;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x0200000E RID: 14
	public class dmucDichvuCLS_busrule
	{
		// Token: 0x060000CA RID: 202 RVA: 0x0000E79C File Offset: 0x0000C99C
		public static string Insert(DmucDichvuclsChitiet objClsChitiet, QheCamchidinhChungphieuCollection lstQhe, QheDichvuMauketquaCollection lstqhemauKq)
		{
			string result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objClsChitiet.Save();
						if (!objClsChitiet.IsNew)
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.IdDichvu).EqualTo(objClsChitiet.IdDichvu).Where(KcbChidinhclsChitiet.Columns.IdChitietdichvu).IsEqualTo(objClsChitiet.IdChitietdichvu).Execute();
						}
						new Delete().From(QheDichvuMauketqua.Schema).Where(QheDichvuMauketqua.Columns.IdDichvuChitiet).IsEqualTo(objClsChitiet.IdChitietdichvu).Execute();
						new Delete().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.IdDichvu).IsEqualTo(objClsChitiet.IdChitietdichvu).And(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).Execute();
						new Delete().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung).IsEqualTo(objClsChitiet.IdChitietdichvu).And(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).Execute();
						foreach (QheCamchidinhChungphieu qheCamchidinhChungphieu in lstQhe)
						{
							qheCamchidinhChungphieu.IdDichvu = objClsChitiet.IdChitietdichvu;
						}
						lstQhe.SaveAll();
						foreach (QheDichvuMauketqua qheDichvuMauketqua in lstqhemauKq)
						{
							qheDichvuMauketqua.IdDichvuChitiet = objClsChitiet.IdChitietdichvu;
						}
						lstqhemauKq.SaveAll();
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

		// Token: 0x060000CB RID: 203 RVA: 0x0000EA2C File Offset: 0x0000CC2C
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
