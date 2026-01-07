using System;
using System.Data;
using Aspose.Words.Reporting;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FA RID: 1274
	internal class c000571 : IMailMergeDataSource
	{
		// Token: 0x06002EBC RID: 11964 RVA: 0x0010EE08 File Offset: 0x0010D008
		internal c000571(IDataReader dataReader, string tableName)
		{
			this.f0004ba = dataReader;
			this.f001623 = tableName;
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06002EBD RID: 11965 RVA: 0x0010EE20 File Offset: 0x0010D020
		string IMailMergeDataSource.p0003e6
		{
			get
			{
				return this.f001623;
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x0010EE28 File Offset: 0x0010D028
		bool IMailMergeDataSource.GetValue(string p0, out object p1)
		{
			p1 = null;
			for (int i = 0; i < this.f0004ba.FieldCount; i++)
			{
				if (string.Compare(this.f0004ba.GetName(i), p0, true) == 0)
				{
					p1 = this.f0004ba[i];
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x0010EE74 File Offset: 0x0010D074
		bool IMailMergeDataSource.MoveNext()
		{
			if (this.p000381)
			{
				return false;
			}
			this.f001a29 = !this.f0004ba.Read();
			return !this.p000381;
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06002EC0 RID: 11968 RVA: 0x0010EEA0 File Offset: 0x0010D0A0
		private bool p000381
		{
			get
			{
				return this.f001a29;
			}
		}

		// Token: 0x0400253F RID: 9535
		private IDataReader f0004ba;

		// Token: 0x04002540 RID: 9536
		private string f001623;

		// Token: 0x04002541 RID: 9537
		private bool f001a29;
	}
}
