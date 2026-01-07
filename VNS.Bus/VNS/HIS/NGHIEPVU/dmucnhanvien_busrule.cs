using System;
using System.Transactions;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x0200000F RID: 15
	public class dmucnhanvien_busrule
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000EAC4 File Offset: 0x0000CCC4
		public static string Insert(DmucNhanvien objDmucNhanvien, QheNhanvienKhoCollection lstQhekho, QheBacsiKhoaphongCollection lstQhekhoa, QheNhanvienQuyensudungCollection lstQheQuyensudung, QheNhanvienDanhmucCollection lstQheDmuc)
		{
			string result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objDmucNhanvien.Save();
						new Delete().From(QheNhanvienDanhmuc.Schema).Where(QheNhanvienDanhmuc.Columns.IdNhanvien).IsEqualTo(objDmucNhanvien.IdNhanvien).Execute();
						new Delete().From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(objDmucNhanvien.IdNhanvien).Execute();
						new Delete().From(QheBacsiKhoaphong.Schema).Where(QheBacsiKhoaphong.Columns.IdBacsi).IsEqualTo(objDmucNhanvien.IdNhanvien).Execute();
						new Delete().From(QheNhanvienQuyensudung.Schema).Where(QheNhanvienQuyensudung.Columns.IdNhanvien).IsEqualTo(objDmucNhanvien.IdNhanvien).Execute();
						foreach (QheNhanvienDanhmuc qheNhanvienDanhmuc in lstQheDmuc)
						{
							qheNhanvienDanhmuc.IdNhanvien = objDmucNhanvien.IdNhanvien;
						}
						foreach (QheNhanvienKho qheNhanvienKho in lstQhekho)
						{
							qheNhanvienKho.IdNhanvien = objDmucNhanvien.IdNhanvien;
						}
						foreach (QheBacsiKhoaphong qheBacsiKhoaphong in lstQhekhoa)
						{
							qheBacsiKhoaphong.IdBacsi = (int)objDmucNhanvien.IdNhanvien;
						}
						foreach (QheNhanvienQuyensudung qheNhanvienQuyensudung in lstQheQuyensudung)
						{
							qheNhanvienQuyensudung.IdNhanvien = objDmucNhanvien.IdNhanvien;
						}
						lstQheDmuc.SaveAll();
						lstQhekho.SaveAll();
						lstQhekhoa.SaveAll();
						lstQheQuyensudung.SaveAll();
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

		// Token: 0x060000CE RID: 206 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		public static string Delete(int idNhanvien)
		{
			string result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(QheNhanvienDanhmuc.Schema).Where(QheNhanvienDanhmuc.Columns.IdNhanvien).IsEqualTo(idNhanvien).Execute();
						new Delete().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.IdNhanvien).IsEqualTo(idNhanvien).Execute();
						new Delete().From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(idNhanvien).Execute();
						new Delete().From(QheBacsiKhoaphong.Schema).Where(QheBacsiKhoaphong.Columns.IdBacsi).IsEqualTo(idNhanvien).Execute();
						new Delete().From(QheNhanvienQuyensudung.Schema).Where(QheNhanvienQuyensudung.Columns.IdNhanvien).IsEqualTo(idNhanvien).Execute();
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
