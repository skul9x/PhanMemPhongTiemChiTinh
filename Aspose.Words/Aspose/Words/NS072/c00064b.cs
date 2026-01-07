using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005CB RID: 1483
	internal class c00064b
	{
		// Token: 0x0600396A RID: 14698 RVA: 0x00133ED8 File Offset: 0x001320D8
		internal c00064b(c000624 context)
		{
			this.f000129 = context;
			this.f000ab4 = new c00064c(this.f000129, "Root", -1, null);
			this.f001c4f = this.f000ab4;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x00133F0C File Offset: 0x0013210C
		internal void m001197(string p0, int p1, c00064d p2)
		{
			c00064c c00064c = new c00064c(this.f000129, p0, p1, p2);
			if (c00064c.f001465 > this.f001c4f.f001465)
			{
				this.f001c4f.m000b8d(c00064c);
			}
			else if (c00064c.f001465 < this.f001c4f.f001465)
			{
				while (this.f001c4f.f001465 >= c00064c.f001465)
				{
					this.f001c4f = this.f001c4f.f000a35;
				}
				this.f001c4f.m000b8d(c00064c);
			}
			else
			{
				this.f001c4f.f000a35.m000b8d(c00064c);
			}
			this.f001c4f = c00064c;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x00133FA8 File Offset: 0x001321A8
		internal void m00118e(c000621 p0)
		{
			p0.m0013e4(this.f000ab4);
			p0.m001138();
			p0.m00113a("/Type", "/Outlines");
			if (this.f000ab4.f001ac2 != null)
			{
				p0.m00113a("/First", this.f000ab4.f001ac2.p0004e4);
			}
			if (this.f000ab4.f001ac3 != null)
			{
				p0.m00113a("/Last", this.f000ab4.f001ac3.p0004e4);
			}
			p0.m001139();
			p0.m0013e5();
			for (c00064c c00064c = this.f000ab4.f001ac2; c00064c != null; c00064c = c00064c.f001725)
			{
				c00064c.WriteToPdf(p0);
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x0600396D RID: 14701 RVA: 0x00134054 File Offset: 0x00132254
		internal bool p00003f
		{
			get
			{
				return this.f000ab4.f001ac2 == null;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x00134064 File Offset: 0x00132264
		internal string p0004e4
		{
			get
			{
				return this.f000ab4.p0004e4;
			}
		}

		// Token: 0x04002916 RID: 10518
		private c000624 f000129;

		// Token: 0x04002917 RID: 10519
		private c00064c f000ab4;

		// Token: 0x04002918 RID: 10520
		private c00064c f001c4f;
	}
}
