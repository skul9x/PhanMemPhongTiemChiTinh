using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000168 RID: 360
	internal class c00026c : i00026f
	{
		// Token: 0x06000E13 RID: 3603 RVA: 0x00038D20 File Offset: 0x00036F20
		internal c00026c(c00009f revPr, string author, DateTime dateTime)
		{
			if (revPr == null)
			{
				throw new ArgumentNullException("revPr");
			}
			if (author == null)
			{
				throw new ArgumentNullException("author");
			}
			this.f001e81 = revPr;
			this.f0005be = author;
			this.f001dec = dateTime;
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00038D5C File Offset: 0x00036F5C
		internal c00009f p0005ca
		{
			get
			{
				return this.f001e81;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00038D64 File Offset: 0x00036F64
		internal string p0000a8
		{
			get
			{
				return this.f0005be;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00038D6C File Offset: 0x00036F6C
		internal DateTime p0003a1
		{
			get
			{
				return this.f001dec;
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00038D74 File Offset: 0x00036F74
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00038D78 File Offset: 0x00036F78
		i00026f i00026f.m0000f3()
		{
			c00026c c00026c = (c00026c)base.MemberwiseClone();
			c00026c.f001e81 = (c00009f)this.f001e81.Clone();
			return c00026c;
		}

		// Token: 0x04000B33 RID: 2867
		private c00009f f001e81;

		// Token: 0x04000B34 RID: 2868
		private readonly string f0005be;

		// Token: 0x04000B35 RID: 2869
		private readonly DateTime f001dec;
	}
}
