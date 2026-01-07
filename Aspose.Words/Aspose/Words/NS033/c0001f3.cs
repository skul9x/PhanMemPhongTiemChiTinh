using System;
using System.Collections;
using Aspose.Words.NS040;

namespace Aspose.Words.NS033
{
	// Token: 0x02000341 RID: 833
	internal class c0001f3
	{
		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x00097B18 File Offset: 0x00095D18
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x00097B20 File Offset: 0x00095D20
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				this.f00055e = value;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x00097B2C File Offset: 0x00095D2C
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x00097B34 File Offset: 0x00095D34
		internal string p00016b
		{
			get
			{
				return this.f000aa7;
			}
			set
			{
				this.f000aa7 = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x00097B40 File Offset: 0x00095D40
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x00097B48 File Offset: 0x00095D48
		internal c0001cb p00016c
		{
			get
			{
				return this.f000aa8;
			}
			set
			{
				this.f000aa8 = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00097B54 File Offset: 0x00095D54
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00097B5C File Offset: 0x00095D5C
		internal c0001cb p00016d
		{
			get
			{
				return this.f000aa9;
			}
			set
			{
				this.f000aa9 = value;
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00097B68 File Offset: 0x00095D68
		internal string m0006bc(enum0001b2 p0)
		{
			switch (p0)
			{
			case enum0001b2.f0008ff:
			case enum0001b2.f000902:
				if (this.f000aa8 == null || this.f000aa8.f000640 == null)
				{
					return "";
				}
				return this.f000aa8.f000640.Name;
			case enum0001b2.f000900:
				if (this.f000aa8 == null || this.f000aa8.f000952 == null)
				{
					return "";
				}
				return this.f000aa8.f000952.Name;
			case enum0001b2.f000901:
				if (this.f000aa8 == null || this.f000aa8.f000953 == null)
				{
					return "";
				}
				return this.f000aa8.f000953.Name;
			case enum0001b2.f000903:
			case enum0001b2.f000906:
				if (this.f000aa9 == null || this.f000aa9.f000640 == null)
				{
					return "";
				}
				return this.f000aa9.f000640.Name;
			case enum0001b2.f000904:
				if (this.f000aa9 == null || this.f000aa9.f000952 == null)
				{
					return "";
				}
				return this.f000aa9.f000952.Name;
			case enum0001b2.f000905:
				if (this.f000aa9 == null || this.f000aa9.f000953 == null)
				{
					return "";
				}
				return this.f000aa9.f000953.Name;
			default:
				return "";
			}
		}

		// Token: 0x04001928 RID: 6440
		internal c0001f2 f000aa5;

		// Token: 0x04001929 RID: 6441
		internal Hashtable f000aa6 = new Hashtable();

		// Token: 0x0400192A RID: 6442
		private string f00055e;

		// Token: 0x0400192B RID: 6443
		private string f000aa7;

		// Token: 0x0400192C RID: 6444
		private c0001cb f000aa8;

		// Token: 0x0400192D RID: 6445
		private c0001cb f000aa9;
	}
}
