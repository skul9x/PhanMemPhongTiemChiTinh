using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS053
{
	// Token: 0x0200043F RID: 1087
	internal class c0004b6
	{
		// Token: 0x06002732 RID: 10034 RVA: 0x000DABC8 File Offset: 0x000D8DC8
		public c0004b6(int id, string name, object value)
		{
			this.f000012 = id;
			this.f000353 = name;
			this.f00075f = value;
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x000DABE8 File Offset: 0x000D8DE8
		public bool p000350
		{
			get
			{
				return c0001c3.m00064e(this.f000353);
			}
		}

		// Token: 0x04002052 RID: 8274
		public int f000012;

		// Token: 0x04002053 RID: 8275
		public string f000353;

		// Token: 0x04002054 RID: 8276
		public object f00075f;
	}
}
