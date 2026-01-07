using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x02000026 RID: 38
	public class ChotThuoc
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x00035008 File Offset: 0x00033208
		public ChotThuoc()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00035020 File Offset: 0x00033220
		public ActionResult CHOT_CAPPHAT(List<int> lstIDDonthuoc, short id_kho, DateTime Ngay_Chot)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new TLichsuChotthuoc
						{
							NgayChot = Ngay_Chot,
							NguoiChot = globalVariables.UserName,
							Noitru = new byte?(0),
							IsNew = true
						}.Save();
						object max = TLichsuChotthuoc.CreateQuery().GetMax("ID_CHOT");
						TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new TPhieuXuatthuocBenhnhanCollection();
						int num = new Update(TPhieuXuatthuocBenhnhan.Schema.TableName).Set(TPhieuXuatthuocBenhnhan.NgayChotColumn).EqualTo(Ngay_Chot).Set(TPhieuXuatthuocBenhnhan.IdChotColumn).EqualTo(Utility.Int32Dbnull(max, -1)).Set(TPhieuXuatthuocBenhnhan.NgayHuychotColumn).EqualTo(null).Set(TPhieuXuatthuocBenhnhan.NguoiHuychotColumn).EqualTo(string.Empty).Set(TPhieuXuatthuocBenhnhan.LydoHuychotColumn).EqualTo(string.Empty).Where(TPhieuXuatthuocBenhnhan.NgayChotColumn).IsNull().And(TPhieuXuatthuocBenhnhan.IdDonthuocColumn).In(lstIDDonthuoc).And(TPhieuXuatthuocBenhnhan.IdKhoColumn).IsEqualTo(id_kho).Execute();
						new Update(KcbDonthuoc.Schema.TableName).Set(KcbDonthuoc.NgayChotColumn).EqualTo(Ngay_Chot).Set(KcbDonthuoc.IdChotColumn).EqualTo(Utility.Int32Dbnull(max, -1)).Set(KcbDonthuoc.NgayHuychotColumn).EqualTo(null).Set(KcbDonthuoc.NguoiHuychotColumn).EqualTo(string.Empty).Set(KcbDonthuoc.LydoHuychotColumn).EqualTo(string.Empty).Where(KcbDonthuoc.NgayChotColumn).IsNull().And(KcbDonthuoc.IdDonthuocColumn).In(lstIDDonthuoc).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000352B4 File Offset: 0x000334B4
		public ActionResult HUYCHOT_CAPPHAT(List<int> lstIDDonthuoc, short id_kho, DateTime ngayhuy, string lydohuy)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdDonthuocColumn).In(lstIDDonthuoc).And(TPhieuXuatthuocBenhnhan.NgayChotColumn).IsNotNull().And(TPhieuXuatthuocBenhnhan.IdKhoColumn).IsEqualTo(id_kho).ExecuteAsCollection<TPhieuXuatthuocBenhnhanCollection>();
						List<int> vals = (from p in tphieuXuatthuocBenhnhanCollection
						select Utility.Int32Dbnull(p.IdChot, -1)).ToList<int>();
						foreach (TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan in tphieuXuatthuocBenhnhanCollection)
						{
							new Update(TPhieuXuatthuocBenhnhan.Schema.TableName).Set(TPhieuXuatthuocBenhnhan.NgayChotColumn).EqualTo(null).Set(TPhieuXuatthuocBenhnhan.NgayHuychotColumn).EqualTo(ngayhuy).Set(TPhieuXuatthuocBenhnhan.LydoHuychotColumn).EqualTo(lydohuy).Set(TPhieuXuatthuocBenhnhan.NguoiHuychotColumn).EqualTo(globalVariables.UserName).Set(TPhieuXuatthuocBenhnhan.IdChotColumn).EqualTo(null).Where(TPhieuXuatthuocBenhnhan.IdPhieuColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu).Execute();
							new Update(KcbDonthuoc.Schema.TableName).Set(KcbDonthuoc.NgayChotColumn).EqualTo(null).Set(KcbDonthuoc.NgayHuychotColumn).EqualTo(ngayhuy).Set(KcbDonthuoc.LydoHuychotColumn).EqualTo(lydohuy).Set(KcbDonthuoc.NguoiHuychotColumn).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.IdChotColumn).EqualTo(null).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdDonthuoc).Execute();
						}
						int count = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdChotColumn).In(vals).And(TPhieuXuatthuocBenhnhan.NgayChotColumn).IsNotNull().And(TPhieuXuatthuocBenhnhan.IdKhoColumn).IsEqualTo(id_kho).ExecuteAsCollection<TPhieuXuatthuocBenhnhanCollection>().Count;
						if (count <= 0)
						{
							new Delete().From(TLichsuChotthuoc.Schema).Where(TLichsuChotthuoc.IdChotColumn).In(vals).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000355D8 File Offset: 0x000337D8
		public ActionResult LINH_THUOC(int Idcapphat, List<int> lstIDDonthuoc, DateTime Ngay_linh)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						int num = new Update(TPhieuCapphatChitiet.Schema.TableName).Set(TPhieuCapphatChitiet.DaLinhColumn).EqualTo(1).Set(TPhieuCapphatChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(TPhieuCapphatChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(TPhieuCapphatChitiet.Columns.IdCapphat).IsEqualTo(Idcapphat).And(TPhieuCapphatChitiet.IdDonthuocColumn).In(lstIDDonthuoc).And(TPhieuCapphatChitiet.DaLinhColumn).IsEqualTo(0).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0003572C File Offset: 0x0003392C
		public ActionResult HUY_LINHTHUOC(List<int> lstIDDonthuoc, DateTime ngayhuy, string lydohuy)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdDonthuocColumn).In(lstIDDonthuoc).And(TPhieuXuatthuocBenhnhan.NgayChotColumn).IsNotNull().ExecuteAsCollection<TPhieuXuatthuocBenhnhanCollection>();
						List<int> vals = (from p in tphieuXuatthuocBenhnhanCollection
						select Utility.Int32Dbnull(p.IdChot, -1)).ToList<int>();
						foreach (TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan in tphieuXuatthuocBenhnhanCollection)
						{
							new Update(TPhieuXuatthuocBenhnhan.Schema.TableName).Set(TPhieuXuatthuocBenhnhan.NgayChotColumn).EqualTo(null).Set(TPhieuXuatthuocBenhnhan.NgayHuychotColumn).EqualTo(ngayhuy).Set(TPhieuXuatthuocBenhnhan.LydoHuychotColumn).EqualTo(lydohuy).Set(TPhieuXuatthuocBenhnhan.NguoiHuychotColumn).EqualTo(globalVariables.UserName).Set(TPhieuXuatthuocBenhnhan.IdChotColumn).EqualTo(null).Where(TPhieuXuatthuocBenhnhan.IdPhieuColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdPhieu).Execute();
							new Update(KcbDonthuoc.Schema.TableName).Set(KcbDonthuoc.NgayChotColumn).EqualTo(null).Set(KcbDonthuoc.NgayHuychotColumn).EqualTo(ngayhuy).Set(KcbDonthuoc.LydoHuychotColumn).EqualTo(lydohuy).Set(KcbDonthuoc.NguoiHuychotColumn).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.IdChotColumn).EqualTo(null).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(tphieuXuatthuocBenhnhan.IdDonthuoc).Execute();
						}
						int count = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.IdChotColumn).In(vals).And(TPhieuXuatthuocBenhnhan.NgayChotColumn).IsNotNull().ExecuteAsCollection<TPhieuXuatthuocBenhnhanCollection>().Count;
						if (count <= 0)
						{
							new Delete().From(TLichsuChotthuoc.Schema).Where(TLichsuChotthuoc.IdChotColumn).In(vals).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00035A24 File Offset: 0x00033C24
		public ActionResult CHOT_CAPPHAT_NOITRU(int IdCapphat, DateTime Ngay_Chot)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new TLichsuChotthuoc
						{
							NgayChot = Ngay_Chot,
							NguoiChot = globalVariables.UserName,
							Noitru = new byte?(1),
							IsNew = true
						}.Save();
						object max = TLichsuChotthuoc.CreateQuery().GetMax("ID_CHOT");
						int num = new Update(TPhieuCapphatNoitru.Schema.TableName).Set(TPhieuCapphatNoitru.NgayChotColumn).EqualTo(Ngay_Chot).Set(TPhieuCapphatNoitru.NguoiChotColumn).EqualTo(globalVariables.UserName).Set(TPhieuCapphatNoitru.IdChotColumn).EqualTo(Utility.Int32Dbnull(max, -1)).Set(TPhieuCapphatNoitru.NgayHuychotColumn).EqualTo(null).Set(TPhieuCapphatNoitru.NguoiHuychotColumn).EqualTo(string.Empty).Set(TPhieuCapphatNoitru.LydoHuychotColumn).EqualTo(string.Empty).Where(TPhieuCapphatNoitru.NgayChotColumn).IsNull().And(TPhieuCapphatNoitru.Columns.IdCapphat).IsEqualTo(IdCapphat).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00035C14 File Offset: 0x00033E14
		public ActionResult HUYCHOT_CAPPHAT_NOITRU(int IdCapphat, DateTime ngayhuy, string lydohuy)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new Select().From(TPhieuCapphatNoitru.Schema).Where(TPhieuCapphatNoitru.IdCapphatColumn).In(new object[]
						{
							IdCapphat
						}).And(TPhieuCapphatNoitru.NgayChotColumn).IsNotNull().ExecuteAsCollection<TPhieuCapphatNoitruCollection>();
						List<int> vals = (from p in tphieuCapphatNoitruCollection
						select Utility.Int32Dbnull(p.IdChot, -1)).ToList<int>();
						foreach (TPhieuCapphatNoitru tphieuCapphatNoitru in tphieuCapphatNoitruCollection)
						{
							new Update(TPhieuCapphatNoitru.Schema.TableName).Set(TPhieuCapphatNoitru.NgayChotColumn).EqualTo(null).Set(TPhieuCapphatNoitru.NguoiChotColumn).EqualTo(null).Set(TPhieuCapphatNoitru.NgayHuychotColumn).EqualTo(ngayhuy).Set(TPhieuCapphatNoitru.LydoHuychotColumn).EqualTo(lydohuy).Set(TPhieuCapphatNoitru.NguoiHuychotColumn).EqualTo(globalVariables.UserName).Set(TPhieuCapphatNoitru.IdChotColumn).EqualTo(null).Where(TPhieuCapphatNoitru.IdCapphatColumn).IsEqualTo(tphieuCapphatNoitru.IdCapphat).Execute();
						}
						int count = new Select().From(TPhieuCapphatNoitru.Schema).Where(TPhieuCapphatNoitru.IdChotColumn).In(vals).And(TPhieuCapphatNoitru.NgayChotColumn).IsNotNull().ExecuteAsCollection<TPhieuCapphatNoitruCollection>().Count;
						if (count <= 0)
						{
							new Delete().From(TLichsuChotthuoc.Schema).Where(TLichsuChotthuoc.IdChotColumn).In(vals).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:\n" + ex.ToString());
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0400006E RID: 110
		private Logger log;
	}
}
