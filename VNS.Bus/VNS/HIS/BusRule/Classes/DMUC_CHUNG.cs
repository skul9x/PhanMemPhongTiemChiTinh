using System;
using System.Collections.Generic;
using System.Data;
using NLog;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000018 RID: 24
	public class DMUC_CHUNG
	{
		// Token: 0x06000178 RID: 376 RVA: 0x0001758C File Offset: 0x0001578C
		public DMUC_CHUNG()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000175A4 File Offset: 0x000157A4
		public static DataTable LayDulieuDanhmucChung(List<string> lstLoai)
		{
			DataTable dataTable = new DataTable();
			return new Select(new string[]
			{
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ten,
				DmucChung.Columns.Loai
			}).From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).OrderAsc(new string[]
			{
				DmucChung.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00017624 File Offset: 0x00015824
		public static DataTable GetAllDepartment()
		{
			return new Select().From(DmucKhoaphong.Schema).OrderAsc(new string[]
			{
				DmucKhoaphong.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0001766C File Offset: 0x0001586C
		public static DataTable GetStaffListbyDepartmentId(int departmentId)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.IdKhoa).IsEqualTo(departmentId);
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000176BC File Offset: 0x000158BC
		public static DataTable GetViewDataInDepartment(int Parent_id)
		{
			return SPs.GetViewDataInDepartment(new int?(Parent_id)).GetDataSet().Tables[0];
		}

		// Token: 0x04000033 RID: 51
		private Logger log;
	}
}
