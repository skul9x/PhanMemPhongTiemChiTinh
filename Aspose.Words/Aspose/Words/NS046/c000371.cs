using System;
using System.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CA RID: 970
	internal class c000371 : c00036c
	{
		// Token: 0x0600229D RID: 8861 RVA: 0x000BA9E8 File Offset: 0x000B8BE8
		internal c000371(c000395 context) : base(context)
		{
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x000BA9F4 File Offset: 0x000B8BF4
		internal override void m000a49(c000389 p0)
		{
			this.f00139e = true;
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x000BAA00 File Offset: 0x000B8C00
		internal override void m000a4d(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (!(a == "\\red"))
				{
					if (!(a == "\\green"))
					{
						if (a == "\\blue")
						{
							this.f0007d0 = p0.m000a81();
						}
					}
					else
					{
						this.f0007cf = p0.m000a81();
					}
				}
				else
				{
					this.f0007ce = p0.m000a81();
				}
			}
			this.f00139e = false;
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000BAA70 File Offset: 0x000B8C70
		internal override void m000a4e(c000389 p0)
		{
			if (p0.p000281)
			{
				Color p = this.f00139e ? c00019b.f00009e : Color.FromArgb(this.f0007ce, this.f0007cf, this.f0007d0);
				base.p000275.p00038c.m000063(p);
				this.m000a5d();
			}
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000BAAC4 File Offset: 0x000B8CC4
		private void m000a5d()
		{
			this.f00139e = true;
			this.f0007ce = 0;
			this.f0007cf = 0;
			this.f0007d0 = 0;
		}

		// Token: 0x04001DA8 RID: 7592
		private bool f00139e;

		// Token: 0x04001DA9 RID: 7593
		private int f0007ce;

		// Token: 0x04001DAA RID: 7594
		private int f0007cf;

		// Token: 0x04001DAB RID: 7595
		private int f0007d0;
	}
}
