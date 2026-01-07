using System;
using System.Data;
using Aspose.Words.Reporting;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FC RID: 1276
	internal class c000573 : c00056f, IMailMergeDataSource
	{
		// Token: 0x06002EC4 RID: 11972 RVA: 0x0010EF20 File Offset: 0x0010D120
		internal c000573(DataRow row) : base(1)
		{
			this.f001a2b = row;
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002EC5 RID: 11973 RVA: 0x0010EF30 File Offset: 0x0010D130
		string IMailMergeDataSource.p0003e6
		{
			get
			{
				return this.f001a2b.Table.TableName;
			}
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0010EF44 File Offset: 0x0010D144
		bool IMailMergeDataSource.GetValue(string p0, out object p1)
		{
			p1 = null;
			int num = this.f001a2b.Table.Columns.IndexOf(p0);
			if (num >= 0)
			{
				p1 = this.f001a2b[num];
				return true;
			}
			return false;
		}

		// Token: 0x04002543 RID: 9539
		private DataRow f001a2b;
	}
}
