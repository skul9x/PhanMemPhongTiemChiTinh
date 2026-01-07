using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x02000013 RID: 19
	public class DMUC_KIEUDMUC_BUSRULE
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00010274 File Offset: 0x0000E474
		public DataSet dsGetList()
		{
			DataSet result;
			try
			{
				DataTable dataTable = new DmucKieudmucController().FetchAll().ToDataTable();
				dataTable.TableName = DmucKieudmuc.Schema.TableName;
				result = new DataSet
				{
					Tables = 
					{
						dataTable
					}
				};
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public void InsertList(DmucKieudmuc obj, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord(obj.MaLoai);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					obj.IsNew = true;
					obj.Save();
					obj.Id = Utility.Int32Dbnull(DmucKieudmuc.CreateQuery().GetMax(DmucKieudmuc.IdColumn.ColumnName), 0);
					ActResult = ActionResult.Success.ToString();
				}
			}
			catch
			{
				ActResult = ActionResult.Exception.ToString();
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0001037C File Offset: 0x0000E57C
		public ActionResult isExistedRecord(string Maloai)
		{
			ActionResult result;
			try
			{
				DmucKieudmuc dmucKieudmuc = new Select().From(DmucKieudmuc.Schema.TableName).Where(DmucKieudmuc.Columns.MaLoai).IsEqualTo(Maloai).ExecuteSingle<DmucKieudmuc>();
				if (dmucKieudmuc != null)
				{
					result = ActionResult.ExistedRecord;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			catch
			{
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000103E0 File Offset: 0x0000E5E0
		public DmucKieudmuc GetKieuDanhMuc(string MaLoai)
		{
			DmucKieudmuc result;
			try
			{
				DmucKieudmuc dmucKieudmuc = new Select().From(DmucKieudmuc.Schema.TableName).Where(DmucKieudmuc.Columns.MaLoai).IsEqualTo(MaLoai).ExecuteSingle<DmucKieudmuc>();
				result = dmucKieudmuc;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00010464 File Offset: 0x0000E664
		public ActionResult isExistedRecord4Update(string MaMoi, string MaCu)
		{
			ActionResult result;
			try
			{
				DmucKieudmucCollection source = new DmucKieudmucController().FetchByQuery(DmucKieudmuc.CreateQuery().AddWhere(DmucKieudmuc.Columns.MaLoai, Comparison.NotEquals, MaCu));
				List<DmucKieudmuc> source2 = (from p in source
				where p.MaLoai == MaMoi
				select p).ToList<DmucKieudmuc>();
				if (source2.Count<DmucKieudmuc>() > 0)
				{
					result = ActionResult.ExistedRecord;
				}
				else
				{
					result = ActionResult.Success;
				}
			}
			catch
			{
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000104F4 File Offset: 0x0000E6F4
		public void UpdateList(DmucKieudmuc obj, string strOldCode, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord4Update(obj.MaLoai, strOldCode);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					int num = new Update(DmucKieudmuc.Schema).Set(DmucKieudmuc.Columns.MaLoai).EqualTo(obj.MaLoai).Set(DmucKieudmuc.Columns.TenLoai).EqualTo(obj.TenLoai).Set(DmucKieudmuc.Columns.MotaThem).EqualTo(obj.MotaThem).Set(DmucKieudmuc.Columns.TrangThai).EqualTo(obj.TrangThai).Set(DmucKieudmuc.Columns.DungChung).EqualTo(obj.DungChung).Set(DmucKieudmuc.Columns.NgaySua).EqualTo(obj.NgaySua).Set(DmucKieudmuc.Columns.NguoiSua).EqualTo(obj.NguoiSua).Where(DmucKieudmuc.Columns.Id).IsEqualTo(obj.Id).Execute();
					if (num > 0)
					{
						new Update(DmucChung.Schema).Set(DmucChung.Columns.Loai).EqualTo(obj.MaLoai).Where(DmucChung.Columns.Loai).IsEqualTo(strOldCode).Execute();
						ActResult = ActionResult.Success.ToString();
					}
					else
					{
						ActResult = ActionResult.Error.ToString();
					}
				}
			}
			catch
			{
				ActResult = ActionResult.Exception.ToString();
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00010694 File Offset: 0x0000E894
		public ActionResult DeleteList(int ID, string Maloai)
		{
			ActionResult result;
			try
			{
				if (this.isRecordinUsed(Maloai))
				{
					result = ActionResult.DataHasUsedinAnotherTable;
				}
				else
				{
					int num = new Delete().From(DmucKieudmuc.Schema).Where(DmucKieudmuc.Columns.Id).IsEqualTo(ID).Execute();
					result = ActionResult.Success;
				}
			}
			catch
			{
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000106FC File Offset: 0x0000E8FC
		public bool isRecordinUsed(string Maloai)
		{
			bool result;
			try
			{
				DmucChung dmucChung = new Select().From(DmucChung.Schema.TableName).Where(DmucChung.Columns.Ma).IsEqualTo(Maloai).ExecuteSingle<DmucChung>();
				result = (dmucChung != null);
			}
			catch
			{
				result = false;
			}
			return result;
		}
	}
}
