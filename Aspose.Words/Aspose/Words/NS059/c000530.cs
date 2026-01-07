using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.Tables;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B9 RID: 1209
	internal struct c000530
	{
		// Token: 0x06002BB6 RID: 11190 RVA: 0x000F9F98 File Offset: 0x000F8198
		internal c000530(c000068 cellPr)
		{
			this.f000144 = null;
			this.f001909 = null;
			this.f00190a = null;
			this.f0018ea = null;
			this.f0018eb = null;
			this.f0018ec = null;
			this.f0018ed = null;
			this.f00190b = null;
			this.f00190c = null;
			this.f00190d = null;
			this.f00190e = null;
			this.f000117 = null;
			this.f00190f = null;
			this.f0006de = null;
			this.f000712 = null;
			this.f0006df = null;
			this.f000713 = null;
			this.f001910 = null;
			this.f001911 = null;
			this.f001912 = null;
			this.f000127 = null;
			this.m000dd0(cellPr);
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000FA040 File Offset: 0x000F8240
		internal void m000dd0(c00009f p0)
		{
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 3110)
				{
					if (num2 <= 3060)
					{
						if (num2 <= 3030)
						{
							if (num2 != 3020)
							{
								if (num2 == 3030)
								{
									this.f00190a = c0000bd.m0001e7((CellMerge)obj);
								}
							}
							else
							{
								this.f000144 = (c0001b8)obj;
							}
						}
						else if (num2 != 3040)
						{
							if (num2 != 3050)
							{
								if (num2 == 3060)
								{
									if ((CellVerticalAlignment)obj != CellVerticalAlignment.Top)
									{
										this.f001912 = c0000bd.m0001e5((CellVerticalAlignment)obj);
									}
								}
							}
							else if ((TextOrientation)obj != TextOrientation.Horizontal)
							{
								this.f001910 = c0001b3.m0005ed((TextOrientation)obj, false);
							}
						}
						else
						{
							this.f001909 = c0000bd.m0001e7((CellMerge)obj);
						}
					}
					else if (num2 <= 3080)
					{
						if (num2 != 3070)
						{
							if (num2 == 3080)
							{
								this.f0006df = c000239.m00076b((int)obj);
							}
						}
						else
						{
							this.f0006de = c000239.m00076b((int)obj);
						}
					}
					else if (num2 != 3090)
					{
						if (num2 != 3100)
						{
							if (num2 == 3110)
							{
								this.f0018ea = (Border)obj;
							}
						}
						else
						{
							this.f000713 = c000239.m00076b((int)obj);
						}
					}
					else
					{
						this.f000712 = c000239.m00076b((int)obj);
					}
				}
				else if (num2 <= 3160)
				{
					if (num2 <= 3130)
					{
						if (num2 != 3120)
						{
							if (num2 == 3130)
							{
								this.f0018ec = (Border)obj;
							}
						}
						else
						{
							this.f0018eb = (Border)obj;
						}
					}
					else if (num2 != 3140)
					{
						if (num2 != 3150)
						{
							if (num2 == 3160)
							{
								this.f00190c = (Border)obj;
							}
						}
						else
						{
							this.f00190b = (Border)obj;
						}
					}
					else
					{
						this.f0018ed = (Border)obj;
					}
				}
				else if (num2 <= 3190)
				{
					if (num2 != 3170)
					{
						if (num2 != 3180)
						{
							if (num2 == 3190)
							{
								if ((bool)obj)
								{
									this.f001911 = true;
								}
							}
						}
						else if (!(bool)obj)
						{
							this.f00190f = true;
						}
					}
					else
					{
						this.f000117 = (Shading)obj;
					}
				}
				else if (num2 != 3200)
				{
					if (num2 != 3210)
					{
						if (num2 == 10010)
						{
							this.f000127 = (c00026c)obj;
						}
					}
					else
					{
						this.f00190e = (Border)obj;
					}
				}
				else
				{
					this.f00190d = (Border)obj;
				}
			}
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000FA360 File Offset: 0x000F8560
		internal void m0000e0(int p0, c000529 p1)
		{
			p1.m000a41("w:tcW", this.f000144);
			if (p0 > 1 && !c0001c3.m00064e(this.f001909))
			{
				p1.m000a33("w:gridSpan", p0);
			}
			if (this.f001909 == "continue")
			{
				p1.m00070c("w:hmerge");
			}
			else
			{
				p1.m000a33("w:hmerge", this.f001909);
			}
			p1.m000a33("w:vmerge", this.f00190a);
			p1.m000a3e("w:tcBorders", new object[]
			{
				"w:top",
				this.f0018ea,
				"w:left",
				this.f0018eb,
				"w:bottom",
				this.f0018ec,
				"w:right",
				this.f0018ed,
				"w:insideH",
				this.f00190d,
				"w:insideV",
				this.f00190e,
				"w:tl2br",
				this.f00190b,
				"w:tr2bl",
				this.f00190c
			});
			p1.m000a40(this.f000117);
			p1.m000a33("w:noWrap", this.f00190f);
			p1.m000a42("w:tcMar", this.f0006de, this.f000712, this.f0006df, this.f000713);
			p1.m000a33("w:textFlow", this.f001910);
			p1.m000a33("w:tcFitText", this.f001911);
			p1.m000a33("w:vAlign", this.f001912);
		}

		// Token: 0x0400236F RID: 9071
		private c0001b8 f000144;

		// Token: 0x04002370 RID: 9072
		private string f001909;

		// Token: 0x04002371 RID: 9073
		private string f00190a;

		// Token: 0x04002372 RID: 9074
		private Border f0018ea;

		// Token: 0x04002373 RID: 9075
		private Border f0018eb;

		// Token: 0x04002374 RID: 9076
		private Border f0018ec;

		// Token: 0x04002375 RID: 9077
		private Border f0018ed;

		// Token: 0x04002376 RID: 9078
		private Border f00190b;

		// Token: 0x04002377 RID: 9079
		private Border f00190c;

		// Token: 0x04002378 RID: 9080
		private Border f00190d;

		// Token: 0x04002379 RID: 9081
		private Border f00190e;

		// Token: 0x0400237A RID: 9082
		private Shading f000117;

		// Token: 0x0400237B RID: 9083
		private object f00190f;

		// Token: 0x0400237C RID: 9084
		private string f0006de;

		// Token: 0x0400237D RID: 9085
		private string f000712;

		// Token: 0x0400237E RID: 9086
		private string f0006df;

		// Token: 0x0400237F RID: 9087
		private string f000713;

		// Token: 0x04002380 RID: 9088
		private string f001910;

		// Token: 0x04002381 RID: 9089
		private object f001911;

		// Token: 0x04002382 RID: 9090
		private string f001912;

		// Token: 0x04002383 RID: 9091
		internal c00026c f000127;
	}
}
