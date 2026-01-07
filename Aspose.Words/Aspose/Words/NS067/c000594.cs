using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000519 RID: 1305
	internal class c000594
	{
		// Token: 0x0600311F RID: 12575 RVA: 0x00114000 File Offset: 0x00112200
		private c000594(c000595 font)
		{
			this.f0007c4 = font;
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x00114010 File Offset: 0x00112210
		internal static c000594 m000f62(c000595 p0, c000589 p1)
		{
			c000594 c = p1.f001a4e[p0] as c000594;
			if (c == null)
			{
				c = (p1.f001a4e[p0] = new c000594(p0));
			}
			return c;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x00114048 File Offset: 0x00112248
		internal int m000f63(char p0)
		{
			if ('\0' > p0)
			{
				throw new ArgumentOutOfRangeException("char", p0, string.Intern("Specified character cannot be measured."));
			}
			int num;
			if ('\u0080' > p0)
			{
				num = this.p000413[(int)p0];
				if (0 >= num)
				{
					num = (this.p000413[(int)p0] = this.m000f64(p0));
				}
			}
			else
			{
				int num2 = (int)(p0 - '\u0080');
				if (this.p000414[num2] == null)
				{
					this.p000414[num2] = this.m000f64(p0);
				}
				num = (int)this.p000414[num2];
			}
			return num;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x001140F0 File Offset: 0x001122F0
		private int m000f64(char p0)
		{
			return this.f0007c4.m000f65(p0.ToString())[0];
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x00114108 File Offset: 0x00112308
		private int[] p000413
		{
			get
			{
				if (this.f001a79 == null)
				{
					this.f001a79 = new int[128];
				}
				return this.f001a79;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003124 RID: 12580 RVA: 0x00114128 File Offset: 0x00112328
		private Hashtable p000414
		{
			get
			{
				if (this.f001a7a == null)
				{
					this.f001a7a = new Hashtable();
				}
				return this.f001a7a;
			}
		}

		// Token: 0x04002622 RID: 9762
		private const int f001a77 = 0;

		// Token: 0x04002623 RID: 9763
		private const int f001a78 = 128;

		// Token: 0x04002624 RID: 9764
		private readonly c000595 f0007c4;

		// Token: 0x04002625 RID: 9765
		private int[] f001a79;

		// Token: 0x04002626 RID: 9766
		private Hashtable f001a7a;
	}
}
