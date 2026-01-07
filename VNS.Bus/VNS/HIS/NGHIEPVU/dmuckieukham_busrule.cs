using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x02000011 RID: 17
	public class dmuckieukham_busrule
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x0000F554 File Offset: 0x0000D754
		public DataSet dsGetList(string nhombaocao, string madoituongkcb)
		{
			DataSet result;
			try
			{
				result = SPs.DmucLaydanhmuckieukham(nhombaocao, madoituongkcb).GetDataSet();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000F58C File Offset: 0x0000D78C
		public void InsertList(DmucKieukham obj, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord(obj.MaKieukham);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamController().FetchByQuery(DmucKieukham.CreateQuery().AddWhere(DmucKieukham.Columns.SttHthi, Comparison.Equals, obj.SttHthi));
					if (dmucKieukhamCollection.Count > 0)
					{
						new Update(DmucKieukham.Schema).Set(DmucKieukham.Columns.SttHthi).EqualTo(intSTTCu).Where(DmucKieukham.Columns.IdKieukham).IsEqualTo(dmucKieukhamCollection[0].IdKieukham).Execute();
					}
					obj.IsNew = true;
					obj.Save();
					ActResult = ActionResult.Success.ToString();
				}
			}
			catch
			{
				ActResult = ActionResult.Exception.ToString();
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000F690 File Offset: 0x0000D890
		public ActionResult isExistedRecord(string Ma)
		{
			ActionResult result;
			try
			{
				DmucKieukham dmucKieukham = new Select().From(DmucKieukham.Schema.TableName).Where(DmucKieukham.Columns.MaKieukham).IsEqualTo(Ma).ExecuteSingle<DmucKieukham>();
				if (dmucKieukham != null)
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

		// Token: 0x060000DC RID: 220 RVA: 0x0000F720 File Offset: 0x0000D920
		public ActionResult isExistedRecord4Update(string MaMoi, string MaCu)
		{
			ActionResult result;
			try
			{
				DmucKieukhamCollection source = new DmucKieukhamController().FetchByQuery(DmucKieukham.CreateQuery().AddWhere(DmucKieukham.Columns.MaKieukham, Comparison.NotEquals, MaCu));
				List<DmucKieukham> source2 = (from p in source
				where p.MaKieukham == MaMoi
				select p).ToList<DmucKieukham>();
				if (source2.Count<DmucKieukham>() > 0)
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

		// Token: 0x060000DD RID: 221 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
		public void UpdateList(DmucKieukham obj, string strOldCode, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord4Update(obj.MaKieukham, strOldCode);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamController().FetchByQuery(DmucKieukham.CreateQuery().AddWhere(DmucKieukham.Columns.SttHthi, Comparison.Equals, obj.SttHthi));
					if (dmucKieukhamCollection.Count > 0)
					{
						new Update(DmucKieukham.Schema).Set(DmucKieukham.Columns.SttHthi).EqualTo(intSTTCu).Where(DmucKieukham.Columns.MaKieukham).IsEqualTo(dmucKieukhamCollection[0].MaKieukham).Execute();
					}
					int num = new Update(DmucKieukham.Schema).Set(DmucKieukham.Columns.MaKieukham).EqualTo(obj.MaKieukham).Set(DmucKieukham.Columns.TenKieukham).EqualTo(obj.TenKieukham).Set(DmucKieukham.Columns.DonGia).EqualTo(obj.DonGia).Set(DmucKieukham.Columns.SttHthi).EqualTo(obj.SttHthi).Set(DmucKieukham.Columns.MaDoituongkcb).EqualTo(obj.MaDoituongkcb).Set(DmucKieukham.Columns.NhomBaocao).EqualTo(obj.NhomBaocao).Set(DmucKieukham.Columns.TrangThai).EqualTo(obj.TrangThai).Set(DmucKieukham.Columns.NgaySua).EqualTo(obj.NgaySua).Set(DmucKieukham.Columns.NguoiSua).EqualTo(obj.NguoiSua).Where(DmucKieukham.Columns.IdKieukham).IsEqualTo(obj.IdKieukham).Execute();
					if (num > 0)
					{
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

		// Token: 0x060000DE RID: 222 RVA: 0x0000F9C8 File Offset: 0x0000DBC8
		public void DeleteList(short id, ref string ActResult)
		{
			try
			{
				int num = new Delete().From(DmucKieukham.Schema).Where(DmucKieukham.Columns.IdKieukham).IsEqualTo(id).Execute();
				if (num > 0)
				{
					ActResult = ActionResult.Success.ToString();
				}
				else
				{
					ActResult = ActionResult.Error.ToString();
				}
			}
			catch
			{
				ActResult = ActionResult.Exception.ToString();
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000FA68 File Offset: 0x0000DC68
		public short GetMaxSTT(string m_strListType)
		{
			short result;
			try
			{
				DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamController().FetchByQuery(DmucKieukham.CreateQuery());
				short num = 0;
				if (dmucKieukhamCollection.Count > 0)
				{
					num = dmucKieukhamCollection.Max((DmucKieukham c) => c.SttHthi).Value;
				}
				result = Convert.ToInt16((int)(num + 1));
			}
			catch
			{
				result = Convert.ToInt16(1);
			}
			return result;
		}
	}
}
