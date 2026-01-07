using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039A RID: 922
	internal class c0001c9
	{
		// Token: 0x060020E5 RID: 8421 RVA: 0x000AE3A4 File Offset: 0x000AC5A4
		public c0001c9(string id, string type, string target, bool isExternal)
		{
			c0001c3.m000651(id, "id");
			c0001c3.m000651(type, "type");
			c0001c3.m000651(target, "target");
			this.f0001ce = id;
			this.f00094a = target;
			this.f000041 = type;
			this.f00094b = isExternal;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x000AE3F8 File Offset: 0x000AC5F8
		public string p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x000AE400 File Offset: 0x000AC600
		public string p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x000AE408 File Offset: 0x000AC608
		public string p000138
		{
			get
			{
				return this.f00094a;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000AE410 File Offset: 0x000AC610
		public bool p000139
		{
			get
			{
				return this.f00094b;
			}
		}

		// Token: 0x04001CB0 RID: 7344
		private readonly string f0001ce;

		// Token: 0x04001CB1 RID: 7345
		private readonly string f000041;

		// Token: 0x04001CB2 RID: 7346
		private readonly string f00094a;

		// Token: 0x04001CB3 RID: 7347
		private readonly bool f00094b;
	}
}
