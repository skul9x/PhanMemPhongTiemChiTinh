using System;
using System.Data;
using Aspose.Words.Reporting;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FB RID: 1275
	internal class c000572 : c00056f, IMailMergeDataSource
	{
		// Token: 0x06002EC1 RID: 11969 RVA: 0x0010EEA8 File Offset: 0x0010D0A8
		internal c000572(DataView view) : base(view.Count)
		{
			this.f001a2a = view;
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x0010EEC0 File Offset: 0x0010D0C0
		string IMailMergeDataSource.p0003e6
		{
			get
			{
				return this.f001a2a.Table.TableName;
			}
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x0010EED4 File Offset: 0x0010D0D4
		bool IMailMergeDataSource.GetValue(string p0, out object p1)
		{
			p1 = null;
			int num = this.f001a2a.Table.Columns.IndexOf(p0);
			if (num >= 0)
			{
				DataRowView dataRowView = this.f001a2a[base.p000269];
				p1 = dataRowView[num];
				return true;
			}
			return false;
		}

		// Token: 0x04002542 RID: 9538
		private DataView f001a2a;
	}
}
