using System;
using System.Collections;
using System.Collections.Specialized;
using Aspose.Words.Reporting;

namespace Aspose.Words.NS066
{
	// Token: 0x020004F7 RID: 1271
	internal class c00056e : c00056f, IMailMergeDataSource
	{
		// Token: 0x06002EB2 RID: 11954 RVA: 0x0010ECB4 File Offset: 0x0010CEB4
		internal c00056e(string[] fieldNames, object[] values) : base(1)
		{
			if (values.Length != fieldNames.Length)
			{
				throw new ArgumentException(string.Intern("Length of values must be same as length of fieldNames."));
			}
			this.f001a2b = CollectionsUtil.CreateCaseInsensitiveHashtable();
			for (int i = 0; i < fieldNames.Length; i++)
			{
				this.f001a2b[fieldNames[i]] = values[i];
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x0010ED0C File Offset: 0x0010CF0C
		string IMailMergeDataSource.p0003e6
		{
			get
			{
				return "";
			}
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x0010ED14 File Offset: 0x0010CF14
		bool IMailMergeDataSource.GetValue(string p0, out object p1)
		{
			p1 = null;
			if (this.f001a2b.ContainsKey(p0))
			{
				p1 = this.f001a2b[p0];
				return true;
			}
			return false;
		}

		// Token: 0x0400253B RID: 9531
		private Hashtable f001a2b;
	}
}
