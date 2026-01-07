using System;
using System.Data;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000025 RID: 37
	public class noitru_TamungHoanung
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x00034BC0 File Offset: 0x00032DC0
		public noitru_TamungHoanung()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00034BD8 File Offset: 0x00032DD8
		public static decimal LaySoTienTamUng(string ma_luotkham, long id_benhnhan, short kieu_tamung)
		{
			StoredProcedure storedProcedure = SPs.NoitruTamungGetsotien(ma_luotkham, new long?(id_benhnhan), new byte?(Utility.ByteDbnull(kieu_tamung)));
			DataTable dataTable = storedProcedure.GetDataSet().Tables[0];
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(so_tien)", ""), 0);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00034C40 File Offset: 0x00032E40
		public static bool NoptienTamung(NoitruTamung objTamung)
		{
			bool result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objTamung.Save();
						KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(objTamung.IdBenhnhan, objTamung.MaLuotkham);
						if (kcbLuotkham != null)
						{
							kcbLuotkham.IsNew = false;
							kcbLuotkham.MarkOld();
							if (Utility.ByteDbnull(kcbLuotkham.TrangthaiNoitru, 0) == 1)
							{
								kcbLuotkham.TrangthaiNoitru = 2;
								kcbLuotkham.Save();
							}
						}
					}
					transactionScope.Complete();
				}
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00034D30 File Offset: 0x00032F30
		public static DataTable BaocaoTamungHoanung(int IdTNV, string tungay, string denngay, short IdKhoanoitru, short IdDoituongKcb, byte kieutamung)
		{
			return SPs.BaocaoTamungHoanung(new int?(IdTNV), tungay, denngay, new short?(IdKhoanoitru), new short?(IdDoituongKcb), new byte?(kieutamung)).GetDataSet().Tables[0];
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00034D74 File Offset: 0x00032F74
		public static bool XoaTienTamung(NoitruTamung objTamung, bool VanConTamung, string lydohuy)
		{
			bool result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new KcbLoghuy
						{
							IdBenhnhan = objTamung.IdBenhnhan,
							MaLuotkham = objTamung.MaLuotkham,
							LoaiphieuHuy = 2,
							LydoHuy = lydohuy,
							SotienHuy = Utility.DecimaltoDbnull(objTamung.SoTien, 0),
							IdNhanvien = globalVariables.gv_intIDNhanvien,
							NgayHuy = globalVariables.SysDate,
							NguoiTao = globalVariables.UserName,
							NgayTao = globalVariables.SysDate,
							IsNew = true
						}.Save();
						new Delete().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.Id).IsEqualTo(objTamung.Id).Execute();
						NoitruPhieudieutri noitruPhieudieutri = Utility.getNoitruPhieudieutri(objTamung.IdBenhnhan, objTamung.MaLuotkham);
						KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(objTamung.IdBenhnhan, objTamung.MaLuotkham);
						if (Utility.Byte2Bool(kcbLuotkham.TrangthaiNoitru) && noitruPhieudieutri == null && !VanConTamung)
						{
							kcbLuotkham.IsNew = false;
							kcbLuotkham.TrangthaiNoitru = 1;
							kcbLuotkham.MarkOld();
							kcbLuotkham.Save();
						}
					}
					transactionScope.Complete();
				}
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00034F40 File Offset: 0x00033140
		public bool DathanhtoanhetNgoaitru(long id_benhnhan, string ma_luotkham)
		{
			bool result;
			try
			{
				DataTable dataTable = SPs.KcbKiemtrathanhtoanhetDoituongDVTruockhinhapvien(new long?(id_benhnhan), ma_luotkham).GetDataSet().Tables[0];
				if (dataTable == null)
				{
					result = true;
				}
				else
				{
					result = (Utility.DecimaltoDbnull(dataTable.Compute("SUM(bnhan_chitra)", "1=1"), 0) == 0m);
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00034FBC File Offset: 0x000331BC
		public static DataTable NoitruInphieutamung(long idTamung)
		{
			DataTable result;
			try
			{
				result = SPs.NoitruInphieutamung(new long?(idTamung)).GetDataSet().Tables[0];
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = null;
			}
			return result;
		}

		// Token: 0x0400006D RID: 109
		private Logger log;
	}
}
