using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS020
{
	// Token: 0x0200028D RID: 653
	internal class c000073 : IDisposable
	{
		// Token: 0x06001662 RID: 5730 RVA: 0x00061564 File Offset: 0x0005F764
		public void Dispose()
		{
			if (this.f000160 != null)
			{
				this.f000160.Dispose();
				this.f000160 = null;
			}
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00061580 File Offset: 0x0005F780
		internal c00006a m000116(Paragraph p0)
		{
			c00006a c00006a = new c00006a();
			for (int i = 0; i < p0.ChildNodes.Count; i++)
			{
				Node node = p0.ChildNodes[i];
				switch (node.NodeType)
				{
				case NodeType.GroupShape:
				case NodeType.Shape:
				{
					ShapeBase shapeBase = (ShapeBase)node;
					if (shapeBase.IsInline)
					{
						c00006a.p000023 = Math.Max(c00006a.p000023, shapeBase.Width);
						c00006a.p000024 += shapeBase.Width;
					}
					break;
				}
				case NodeType.Run:
				{
					Run run = (Run)node;
					this.m000117(run, c00006a);
					c00006a.p000024 += this.m00011a(run.Text, run.Font);
					break;
				}
				}
				if (this.f00015e)
				{
					this.m000119(c00006a);
				}
			}
			ParagraphFormat paragraphFormat = p0.ParagraphFormat;
			double num = paragraphFormat.LeftIndent + paragraphFormat.RightIndent;
			if (paragraphFormat.FirstLineIndent < 0.0)
			{
				num -= paragraphFormat.FirstLineIndent;
			}
			c00006a.m000063(num);
			return c00006a;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000616A4 File Offset: 0x0005F8A4
		private void m000117(Run p0, c00006a p1)
		{
			int p2 = 0;
			int num = 0;
			for (int i = 0; i < p0.Text.Length; i++)
			{
				char c = p0.Text[i];
				if (char.IsWhiteSpace(c) || c == '-')
				{
					if (this.f00015e)
					{
						this.m000118(p0, p2, num);
						this.m000119(p1);
						num = 0;
					}
				}
				else
				{
					if (!this.f00015e)
					{
						this.f00015e = true;
						p2 = i;
					}
					num++;
				}
			}
			if (this.f00015e)
			{
				this.m000118(p0, p2, num);
			}
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00061728 File Offset: 0x0005F928
		private void m000118(Run p0, int p1, int p2)
		{
			string p3 = p0.Text.Substring(p1, p2);
			this.f00015f += this.m00011a(p3, p0.Font);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00061760 File Offset: 0x0005F960
		private void m000119(c00006a p0)
		{
			p0.p000023 = Math.Max(p0.p000023, this.f00015f);
			this.f00015f = 0.0;
			this.f00015e = false;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00061790 File Offset: 0x0005F990
		private double m00011a(string p0, Font p1)
		{
			c0001d4 c0001d = c0001d4.m000694(p1.Name, (float)p1.Size, p1.Bold, p1.Italic);
			return (double)this.f000160.m000559(p0, c0001d.p000142).Width;
		}

		// Token: 0x040015DA RID: 5594
		private bool f00015e;

		// Token: 0x040015DB RID: 5595
		private double f00015f;

		// Token: 0x040015DC RID: 5596
		private c0001d5 f000160 = new c0001d5();
	}
}
