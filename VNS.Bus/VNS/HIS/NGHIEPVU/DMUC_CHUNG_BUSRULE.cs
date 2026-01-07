using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x02000012 RID: 18
	public class DMUC_CHUNG_BUSRULE
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		public DataSet dsGetList(string p_strLoai)
		{
			DataSet result;
			try
			{
				DataSet dataSet = SPs.DmucLaydulieudanhmuchung(p_strLoai, globalVariables.UserName).GetDataSet();
				dataSet.Tables[0].TableName = DmucChung.Schema.TableName;
				result = dataSet;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000FB50 File Offset: 0x0000DD50
		public void InsertList(DmucChung obj, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord(obj.Ma, obj.Loai);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					DmucChungCollection dmucChungCollection = new DmucChungController().FetchByQuery(DmucChung.CreateQuery().AddWhere(DmucChung.Columns.SttHthi, Comparison.Equals, obj.SttHthi).AND(DmucChung.Columns.Loai, Comparison.Equals, obj.Loai));
					if (dmucChungCollection.Count > 0)
					{
						new Update(DmucChung.Schema).Set(DmucChung.Columns.SttHthi).EqualTo(intSTTCu).Where(DmucChung.Columns.Ma).IsEqualTo(dmucChungCollection[0].Ma).And(DmucChung.Columns.Loai).IsEqualTo(dmucChungCollection[0].Loai).Execute();
					}
					obj.IsNew = true;
					obj.Save();
					if (Utility.Byte2Bool(obj.TrangthaiMacdinh))
					{
						new Update(DmucChung.Schema).Set(DmucChung.Columns.TrangthaiMacdinh).EqualTo(0).Where(DmucChung.Columns.Ma).IsNotEqualTo(obj.Ma).And(DmucChung.Columns.Loai).IsEqualTo(obj.Loai).Execute();
					}
					ActResult = ActionResult.Success.ToString();
				}
			}
			catch
			{
				ActResult = ActionResult.Exception.ToString();
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		public ActionResult isExistedRecord(string Ma, string Loai)
		{
			ActionResult result;
			try
			{
				DmucChung dmucChung = new Select().From(DmucChung.Schema.TableName).Where(DmucChung.Columns.Ma).IsEqualTo(Ma).And(DmucChung.Columns.Loai).IsEqualTo(Loai).ExecuteSingle<DmucChung>();
				if (dmucChung != null)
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

		// Token: 0x060000E5 RID: 229 RVA: 0x0000FD60 File Offset: 0x0000DF60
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

		// Token: 0x060000E6 RID: 230 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		public ActionResult isExistedRecord4Update(string Loai, string MaMoi, string MaCu)
		{
			ActionResult result;
			try
			{
				DmucChungCollection source = new DmucChungController().FetchByQuery(DmucChung.CreateQuery().AddWhere(DmucChung.Columns.Ma, Comparison.NotEquals, MaCu).AND(DmucChung.Columns.Loai, Comparison.Equals, Loai));
				List<DmucChung> source2 = (from p in source
				where p.Ma == MaMoi
				select p).ToList<DmucChung>();
				if (source2.Count<DmucChung>() > 0)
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

		// Token: 0x060000E7 RID: 231 RVA: 0x0000FE80 File Offset: 0x0000E080
		public void UpdateList(DmucChung obj, string strOldCode, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord4Update(obj.Loai, obj.Ma, strOldCode);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					DmucChungCollection dmucChungCollection = new DmucChungController().FetchByQuery(DmucChung.CreateQuery().AddWhere(DmucChung.Columns.SttHthi, Comparison.Equals, obj.SttHthi).AND(DmucChung.Columns.Loai, Comparison.Equals, obj.Loai));
					if (dmucChungCollection.Count > 0)
					{
						new Update(DmucChung.Schema).Set(DmucChung.Columns.SttHthi).EqualTo(intSTTCu).Where(DmucChung.Columns.Ma).IsEqualTo(dmucChungCollection[0].Ma).And(DmucChung.Columns.Loai).IsEqualTo(dmucChungCollection[0].Loai).Execute();
					}
					if (Utility.Byte2Bool(obj.TrangthaiMacdinh))
					{
						new Update(DmucChung.Schema).Set(DmucChung.Columns.TrangthaiMacdinh).EqualTo(0).Where(DmucChung.Columns.Ma).IsNotEqualTo(obj.Ma).And(DmucChung.Columns.Loai).IsEqualTo(obj.Loai).Execute();
					}
					int num = new Update(DmucChung.Schema).Set(DmucChung.Columns.Ma).EqualTo(obj.Ma).Set(DmucChung.Columns.Ten).EqualTo(obj.Ten).Set(DmucChung.Columns.VietTat).EqualTo(obj.VietTat).Set(DmucChung.Columns.SttHthi).EqualTo(obj.SttHthi).Set(DmucChung.Columns.MotaThem).EqualTo(obj.MotaThem).Set(DmucChung.Columns.TrangThai).EqualTo(obj.TrangThai).Set(DmucChung.Columns.TrangthaiMacdinh).EqualTo(obj.TrangthaiMacdinh).Set(DmucChung.Columns.NgaySua).EqualTo(obj.NgaySua).Set(DmucChung.Columns.NguoiSua).EqualTo(obj.NguoiSua).Where(DmucChung.Columns.Ma).IsEqualTo(strOldCode).And(DmucChung.Columns.Loai).IsEqualTo(obj.Loai).Execute();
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

		// Token: 0x060000E8 RID: 232 RVA: 0x00010134 File Offset: 0x0000E334
		public void DeleteList(string p_strMa, string LoaiDanhmuc, ref string ActResult)
		{
			try
			{
				int num = new Delete().From(DmucChung.Schema).Where(DmucChung.Columns.Ma).IsEqualTo(p_strMa).And(DmucChung.Columns.Loai).IsEqualTo(LoaiDanhmuc).Execute();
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

		// Token: 0x060000E9 RID: 233 RVA: 0x000101E0 File Offset: 0x0000E3E0
		public short GetMaxSTT(string m_strListType)
		{
			short result;
			try
			{
				DmucChungCollection dmucChungCollection = new DmucChungController().FetchByQuery(DmucChung.CreateQuery().AddWhere(DmucChung.Columns.Loai, Comparison.Equals, m_strListType));
				int num = 0;
				if (dmucChungCollection.Count > 0)
				{
					num = dmucChungCollection.Max((DmucChung c) => c.SttHthi);
				}
				result = Convert.ToInt16(num + 1);
			}
			catch
			{
				result = Convert.ToInt16(1);
			}
			return result;
		}
	}
}
