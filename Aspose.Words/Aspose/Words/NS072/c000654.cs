using System;
using System.Drawing;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D4 RID: 1492
	internal class c000654 : c0005ed
	{
		// Token: 0x060039C3 RID: 14787 RVA: 0x00135450 File Offset: 0x00133650
		public c000654(c00062f stream)
		{
			this.f000560 = stream;
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x00135460 File Offset: 0x00133660
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001c79 = true;
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x0013546C File Offset: 0x0013366C
		public override void VisitPathFigureEnd(c0005f2 pathFigure)
		{
			if (pathFigure.p00048c)
			{
				this.f000560.m001137("h");
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x00135488 File Offset: 0x00133688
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

		// Token: 0x060039C7 RID: 14791 RVA: 0x001354EC File Offset: 0x001336EC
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

		// Token: 0x060039C8 RID: 14792 RVA: 0x00135590 File Offset: 0x00133790
		private void m00072e(PointF p0)
		{
			this.f000560.m001137("{0} m", c000622.m001141(p0));
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x001355A8 File Offset: 0x001337A8
		private void m0004ba(PointF p0)
		{
			this.f000560.m001137("{0} l", c000622.m001141(p0));
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x001355C0 File Offset: 0x001337C0
		private void m0011b0(PointF[] p0)
		{
			this.f000560.m001137("{0} c", c000622.m001142(p0));
		}

		// Token: 0x04002954 RID: 10580
		private readonly c00062f f000560;

		// Token: 0x04002955 RID: 10581
		private bool f001c79;
	}
}
