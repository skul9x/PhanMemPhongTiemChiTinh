using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.NGHIEPVU
{
	// Token: 0x02000010 RID: 16
	public class dmucgiagiuong_busrule
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x0000EF64 File Offset: 0x0000D164
		public DataSet dsGetList(string nhombaocao)
		{
			DataSet result;
			try
			{
				result = SPs.DmucLaydanhmucGiabuonggiuong(nhombaocao).GetDataSet();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000EF9C File Offset: 0x0000D19C
		public void InsertList(NoitruGiabuonggiuong obj, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord(obj.MaGia);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongController().FetchByQuery(NoitruGiabuonggiuong.CreateQuery().AddWhere(NoitruGiabuonggiuong.Columns.SttHthi, Comparison.Equals, obj.SttHthi));
					if (noitruGiabuonggiuongCollection.Count > 0)
					{
						new Update(NoitruGiabuonggiuong.Schema).Set(NoitruGiabuonggiuong.Columns.SttHthi).EqualTo(intSTTCu).Where(NoitruGiabuonggiuong.Columns.IdGia).IsEqualTo(noitruGiabuonggiuongCollection[0].IdGia).Execute();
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

		// Token: 0x060000D2 RID: 210 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
		public ActionResult isExistedRecord(string Ma)
		{
			ActionResult result;
			try
			{
				NoitruGiabuonggiuong noitruGiabuonggiuong = new Select().From(NoitruGiabuonggiuong.Schema.TableName).Where(NoitruGiabuonggiuong.Columns.MaGia).IsEqualTo(Ma).ExecuteSingle<NoitruGiabuonggiuong>();
				if (noitruGiabuonggiuong != null)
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

		// Token: 0x060000D3 RID: 211 RVA: 0x0000F130 File Offset: 0x0000D330
		public ActionResult isExistedRecord4Update(string MaMoi, string MaCu)
		{
			ActionResult result;
			try
			{
				NoitruGiabuonggiuongCollection source = new NoitruGiabuonggiuongController().FetchByQuery(NoitruGiabuonggiuong.CreateQuery().AddWhere(NoitruGiabuonggiuong.Columns.MaGia, Comparison.NotEquals, MaCu));
				List<NoitruGiabuonggiuong> source2 = (from p in source
				where p.MaGia == MaMoi
				select p).ToList<NoitruGiabuonggiuong>();
				if (source2.Count<NoitruGiabuonggiuong>() > 0)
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

		// Token: 0x060000D4 RID: 212 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
		public void UpdateList(NoitruGiabuonggiuong obj, string strOldCode, int intSTTCu, ref string ActResult)
		{
			try
			{
				ActionResult actionResult = this.isExistedRecord4Update(obj.MaGia, strOldCode);
				if (actionResult == ActionResult.ExistedRecord || actionResult == ActionResult.Exception)
				{
					ActResult = actionResult.ToString();
				}
				else
				{
					NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongController().FetchByQuery(NoitruGiabuonggiuong.CreateQuery().AddWhere(NoitruGiabuonggiuong.Columns.SttHthi, Comparison.Equals, obj.SttHthi));
					if (noitruGiabuonggiuongCollection.Count > 0)
					{
						new Update(NoitruGiabuonggiuong.Schema).Set(NoitruGiabuonggiuong.Columns.SttHthi).EqualTo(intSTTCu).Where(NoitruGiabuonggiuong.Columns.MaGia).IsEqualTo(noitruGiabuonggiuongCollection[0].MaGia).Execute();
					}
					int num = new Update(NoitruGiabuonggiuong.Schema).Set(NoitruGiabuonggiuong.Columns.MaGia).EqualTo(obj.MaGia).Set(NoitruGiabuonggiuong.Columns.TenGia).EqualTo(obj.TenGia).Set(NoitruGiabuonggiuong.Columns.GiaDichvu).EqualTo(obj.GiaDichvu).Set(NoitruGiabuonggiuong.Columns.GiaBhyt).EqualTo(obj.GiaBhyt).Set(NoitruGiabuonggiuong.Columns.GiaKhac).EqualTo(obj.GiaKhac).Set(NoitruGiabuonggiuong.Columns.PhuthuDungtuyen).EqualTo(obj.PhuthuDungtuyen).Set(NoitruGiabuonggiuong.Columns.PhuthuTraituyen).EqualTo(obj.PhuthuTraituyen).Set(NoitruGiabuonggiuong.Columns.SttHthi).EqualTo(obj.SttHthi).Set(NoitruGiabuonggiuong.Columns.NhomBaocao).EqualTo(obj.NhomBaocao).Set(NoitruGiabuonggiuong.Columns.TrangThai).EqualTo(obj.TrangThai).Set(NoitruGiabuonggiuong.Columns.NgaySua).EqualTo(obj.NgaySua).Set(NoitruGiabuonggiuong.Columns.NguoiSua).EqualTo(obj.NguoiSua).Where(NoitruGiabuonggiuong.Columns.IdGia).IsEqualTo(obj.IdGia).Execute();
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

		// Token: 0x060000D5 RID: 213 RVA: 0x0000F42C File Offset: 0x0000D62C
		public void DeleteList(short id, ref string ActResult)
		{
			try
			{
				int num = new Delete().From(NoitruGiabuonggiuong.Schema).Where(NoitruGiabuonggiuong.Columns.IdGia).IsEqualTo(id).Execute();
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

		// Token: 0x060000D6 RID: 214 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		public short GetMaxSTT(string m_strListType)
		{
			short result;
			try
			{
				NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongController().FetchByQuery(NoitruGiabuonggiuong.CreateQuery());
				short num = 0;
				if (noitruGiabuonggiuongCollection.Count > 0)
				{
					num = noitruGiabuonggiuongCollection.Max((NoitruGiabuonggiuong c) => c.SttHthi);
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
