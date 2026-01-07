using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS016
{
	// Token: 0x0200025B RID: 603
	internal class c00023a
	{
		// Token: 0x06001433 RID: 5171 RVA: 0x000532E0 File Offset: 0x000514E0
		private c00023a(i0001dc pr)
		{
			this.f0000c0 = pr;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000532F0 File Offset: 0x000514F0
		internal static void m000770(StyleCollection p0)
		{
			foreach (object obj in p0)
			{
				Style style = (Style)obj;
				if (style.Type == StyleType.Paragraph)
				{
					c00023a.m000770(style);
				}
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0005334C File Offset: 0x0005154C
		internal static void m000770(i0001dc p0)
		{
			c00023a c00023a = new c00023a(p0);
			c00023a.m000771(1620, 1160, 1150);
			c00023a.m000771(1630, 1150, 1160);
			c00023a.m000772();
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00053390 File Offset: 0x00051590
		private void m000771(int p0, int p1, int p2)
		{
			object obj = this.f0000c0.m0006a3(p0);
			if (obj != null)
			{
				int p3 = this.p0001aa ? p2 : p1;
				if (this.f0000c0.m0006a3(p3) == null)
				{
					this.f0000c0.m0006a7(p3, obj);
				}
				this.f0000c0.m0006a8(p0);
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000533E4 File Offset: 0x000515E4
		private void m000772()
		{
			object obj = this.f0000c0.m0006a3(1610);
			if (obj != null)
			{
				if (this.p0001aa)
				{
					obj = c00028a.m0012ff((ParagraphAlignment)obj);
				}
				if (this.f0000c0.m0006a3(1020) == null)
				{
					this.f0000c0.m0006a7(1020, obj);
				}
				this.f0000c0.m0006a8(1610);
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00053454 File Offset: 0x00051654
		internal static void m000773(c000066 p0)
		{
			object obj = p0.m0006ed(4810);
			if (obj != null)
			{
				if (p0.p000590)
				{
					obj = c000066.m0012ff((RowAlignment)obj);
				}
				if (p0.m0006ed(4010) == null)
				{
					p0.SetAttr(4010, obj);
				}
				p0.m000071(4810);
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x000534B0 File Offset: 0x000516B0
		private bool p0001aa
		{
			get
			{
				if (!this.f000b5d)
				{
					this.f000b5e = (bool)this.f0000c0.m0006a6(1560);
					this.f000b5d = true;
				}
				return this.f000b5e;
			}
		}

		// Token: 0x040014E9 RID: 5353
		private readonly i0001dc f0000c0;

		// Token: 0x040014EA RID: 5354
		private bool f000b5d;

		// Token: 0x040014EB RID: 5355
		private bool f000b5e;
	}
}
