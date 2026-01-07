using System;
using System.Drawing;
using System.Text;
using Aspose.Words.NS068;

namespace Aspose.Words.NS074
{
	// Token: 0x02000610 RID: 1552
	internal class c000687 : c0005ed
	{
		// Token: 0x06003B5D RID: 15197 RVA: 0x0013D058 File Offset: 0x0013B258
		internal string m001221(c0005f1 p0)
		{
			this.f001c76 = new StringBuilder();
			p0.Accept(this);
			return this.f001c76.ToString();
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x0013D078 File Offset: 0x0013B278
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001c79 = true;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x0013D084 File Offset: 0x0013B284
		public override void VisitPathFigureEnd(c0005f2 pathFigure)
		{
			if (pathFigure.p00048c)
			{
				this.f001c76.Append("Z");
			}
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x0013D0A0 File Offset: 0x0013B2A0
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			if (this.f001c79)
			{
				this.m00072e((PointF)segment.p000101[0]);
				this.f001c79 = false;
			}
			for (int i = 0; i < segment.p000101.Count; i++)
			{
				PointF p = (PointF)segment.p000101[i];
				this.m0004ba(p);
			}
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x0013D104 File Offset: 0x0013B304
		public override void VisitBezierSegment(c0005f6 segment)
		{
			if (this.f001c79)
			{
				this.m00072e(segment.p00048e.p00048f);
				this.f001c79 = false;
			}
			else
			{
				this.m0004ba(segment.p00048e.p00048f);
			}
			this.m0011b0(new PointF[]
			{
				segment.p00048e.p000490,
				segment.p00048e.p000491,
				segment.p00048e.p000492
			});
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x0013D1A8 File Offset: 0x0013B3A8
		private void m00072e(PointF p0)
		{
			this.f001c76.AppendFormat("M{0} ", c000686.m001141(p0));
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x0013D1C4 File Offset: 0x0013B3C4
		private void m0004ba(PointF p0)
		{
			this.f001c76.AppendFormat("L{0} ", c000686.m001141(p0));
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x0013D1E0 File Offset: 0x0013B3E0
		private void m0011b0(PointF[] p0)
		{
			this.f001c76.AppendFormat("C{0} ", c000686.m001142(p0));
		}

		// Token: 0x04002B1D RID: 11037
		private StringBuilder f001c76;

		// Token: 0x04002B1E RID: 11038
		private bool f001c79;
	}
}
