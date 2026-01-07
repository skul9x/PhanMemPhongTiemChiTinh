using System;
using System.Data;
using Aspose.Words.Reporting;

namespace Aspose.Words.NS066
{
	// Token: 0x020004F9 RID: 1273
	internal class c000570 : c00056f, IMailMergeDataSource
	{
		// Token: 0x06002EB9 RID: 11961 RVA: 0x0010ED90 File Offset: 0x0010CF90
		internal c000570(DataTable table) : base(table.Rows.Count)
		{
			this.f00014e = table;
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x0010EDAC File Offset: 0x0010CFAC
		string IMailMergeDataSource.p0003e6
		{
			get
			{
				return this.f00014e.TableName;
			}
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x0010EDBC File Offset: 0x0010CFBC
		bool IMailMergeDataSource.GetValue(string p0, out object p1)
		{
			p1 = null;
			int num = this.f00014e.Columns.IndexOf(p0);
			if (num >= 0)
			{
				DataRow dataRow = this.f00014e.Rows[base.p000269];
				p1 = dataRow[num];
				return true;
			}
			return false;
		}

		// Token: 0x0400253E RID: 9534
		private DataTable f00014e;
	}
}
