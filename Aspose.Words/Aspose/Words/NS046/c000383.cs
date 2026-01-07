using System;
using Aspose.Words.NS012;
using Aspose.Words.NS037;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DB RID: 987
	internal class c000383 : c00036c
	{
		// Token: 0x0600231B RID: 8987 RVA: 0x000BE7BC File Offset: 0x000BC9BC
		internal c000383(c000395 context) : base(context)
		{
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000BE7C8 File Offset: 0x000BC9C8
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f00143a)
			{
				return;
			}
			this.m000a71();
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000BE7F0 File Offset: 0x000BC9F0
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\lsdstimax":
				this.p00027d.p0001a8 = p0.m000a81();
				return;
			case "\\lsdlockeddef":
				this.p00027d.p0001a3 = p0.m000a78();
				return;
			case "\\lsdsemihiddendef":
				this.p00027d.p0001a5 = p0.m000a78();
				return;
			case "\\lsdunhideuseddef":
				this.p00027d.p0001a7 = p0.m000a78();
				return;
			case "\\lsdqformatdef":
				this.p00027d.p0001a4 = p0.m000a78();
				return;
			case "\\lsdprioritydef":
				this.p00027d.p0001a6 = p0.m000a81();
				return;
			case "\\lsdsemihidden":
				this.f000c86 = p0.m000a78();
				return;
			case "\\lsdunhideused":
				this.f000c88 = p0.m000a78();
				return;
			case "\\lsdqformat":
				this.f0013be = p0.m000a78();
				return;
			case "\\lsdpriority":
				this.f000c87 = p0.m000a81();
				return;
			case "\\lsdlocked":
				this.f000c84 = p0.m000a78();
				break;

				return;
			}
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x000BE9A0 File Offset: 0x000BCBA0
		internal override void m000a4e(c000389 p0)
		{
			string p = p0.m000a7a().Trim();
			StyleIdentifier styleIdentifier = c0001b3.m0005e2(p);
			if (styleIdentifier != StyleIdentifier.User)
			{
				this.p00027d.p0001a9.m000063(new c000291(styleIdentifier, this.f000c84, this.f0013be, this.f000c86, this.f000c87, this.f000c88));
			}
			this.m000a71();
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x000BEA04 File Offset: 0x000BCC04
		private void m000a71()
		{
			this.f000c84 = this.p00027d.p0001a3;
			this.f0013be = this.p00027d.p0001a4;
			this.f000c86 = this.p00027d.p0001a5;
			this.f000c87 = this.p00027d.p0001a6;
			this.f000c88 = this.p00027d.p0001a7;
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x000BEA68 File Offset: 0x000BCC68
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a == enum00039f.f00143a)
			{
				return this;
			}
			return null;
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x000BEA84 File Offset: 0x000BCC84
		private c000238 p00027d
		{
			get
			{
				return base.p000275.p00001f.Styles.p00027d;
			}
		}

		// Token: 0x04001DD7 RID: 7639
		private bool f000c84;

		// Token: 0x04001DD8 RID: 7640
		private bool f0013be;

		// Token: 0x04001DD9 RID: 7641
		private bool f000c86;

		// Token: 0x04001DDA RID: 7642
		private int f000c87;

		// Token: 0x04001DDB RID: 7643
		private bool f000c88;
	}
}
