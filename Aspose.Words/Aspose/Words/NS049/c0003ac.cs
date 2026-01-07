using System;
using System.Collections;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS016;
using Aspose.Words.NS026;
using Aspose.Words.NS047;

namespace Aspose.Words.NS049
{
	// Token: 0x02000414 RID: 1044
	internal class c0003ac
	{
		// Token: 0x06002573 RID: 9587 RVA: 0x000CCC9C File Offset: 0x000CAE9C
		internal c0003ac(c0003c0 htmlWriter)
		{
			if (htmlWriter == null)
			{
				throw new ArgumentNullException("htmlWriter");
			}
			this.f001462 = htmlWriter;
			this.f00012d = this.f001462.p00029a;
			this.f000f92 = new c000217(this.f001462.p00001f);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000CCCF8 File Offset: 0x000CAEF8
		internal bool m000ae7(Paragraph p0)
		{
			return this.f000f92.m000ae7(p0);
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000CCD08 File Offset: 0x000CAF08
		private bool m000ae8(Paragraph p0, bool p1)
		{
			bool result = false;
			if (!p0.p000640.IsHeading)
			{
				bool p2 = this.f001462.p00001f.SaveOptions.p000337;
				ListLevel listLevel = p0.ListFormat.ListLevel;
				result = ((listLevel.NumberStyle == NumberStyle.None || listLevel.NumberStyle == NumberStyle.Bullet || !p2 || !p1 || this.f000f92.p0005bb == 1) && c0003bf.m000ae8(p0.ListFormat.ListLevel, p2));
			}
			return result;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000CCD88 File Offset: 0x000CAF88
		internal void m000ae9(Paragraph p0, c00028a p1)
		{
			this.f000f92.m000a0a(p1);
			ParagraphFormat paragraphFormat = p0.ParagraphFormat;
			int i = paragraphFormat.p000093;
			int num = i - this.p000297;
			bool p2 = num > 0 || paragraphFormat.p0002f2 != this.p000296;
			if (this.m000ae8(p0, p2))
			{
				while (--num >= 0)
				{
					this.m000aeb(p0);
				}
				while (i < this.p000297)
				{
					this.m000aec();
				}
				if (paragraphFormat.p0002f2 != this.p000296)
				{
					this.m000aec();
					this.m000aeb(p0);
				}
				this.f00012d.m000708("li");
				this.f001462.m001366(true, p0);
				this.f001462.p000610.m000b3f(p0, true);
				return;
			}
			this.m000aea();
			this.f00012d.m000708(c0003c0.m001364(p1.p0002ee));
			this.f001462.m001366(true, p0);
			this.f001462.p000610.m000b3f(p0, false);
			i000219 i2 = this.f001462;
			i2.m0006fb(p0.ParagraphBreakFont, this.p000298, enum0001bd.f000930);
			this.f00012d.m00070b("<span style=\"font:7.0pt 'Times New Roman'\">&#xa0;&#xa0;&#xa0;&#xa0;&#xa0; </span>");
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000CCEB0 File Offset: 0x000CB0B0
		internal void m000aea()
		{
			while (this.p000297 >= 0)
			{
				this.m000aec();
			}
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x000CCEC4 File Offset: 0x000CB0C4
		private void m000aeb(Paragraph p0)
		{
			ListFormat listFormat = p0.ListFormat;
			this.f001463.Push(listFormat.p0002f2);
			ListLevel listLevel = listFormat.ListLevel;
			if (listLevel.NumberStyle == NumberStyle.None || listLevel.NumberStyle == NumberStyle.Bullet)
			{
				this.f00012d.m000708("ul");
			}
			else
			{
				this.f00012d.m000708("ol");
				int p0005bb = this.f000f92.p0005bb;
				if (!this.f001462.p00001f.SaveOptions.p000337 && p0005bb != 1)
				{
					this.f00012d.m000b2c("start", p0005bb);
				}
			}
			if (!this.f001462.p00001f.SaveOptions.p000337)
			{
				this.f00012d.m000710("type", c0003bf.m000b3b(listLevel));
			}
			this.f001462.p000610.m000b41(listLevel, p0.p000644);
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x000CCFAC File Offset: 0x000CB1AC
		private void m000aec()
		{
			if (this.p000297 < 0)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a list because not in a list."));
			}
			this.f00012d.m00070a();
			this.f001463.Pop();
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600257A RID: 9594 RVA: 0x000CCFE0 File Offset: 0x000CB1E0
		private int p000296
		{
			get
			{
				return (int)this.f001463.Peek();
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x000CCFF4 File Offset: 0x000CB1F4
		private int p000297
		{
			get
			{
				return this.f001463.Count - 1;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600257C RID: 9596 RVA: 0x000CD004 File Offset: 0x000CB204
		internal string p000298
		{
			get
			{
				return this.f000f92.p0005bc;
			}
		}

		// Token: 0x04001F5C RID: 8028
		private readonly c0003c0 f001462;

		// Token: 0x04001F5D RID: 8029
		private readonly c0003bd f00012d;

		// Token: 0x04001F5E RID: 8030
		private readonly Stack f001463 = new Stack();

		// Token: 0x04001F5F RID: 8031
		private readonly c000217 f000f92;
	}
}
