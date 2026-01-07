using System;
using System.Drawing;
using Aspose.Words.NS068;

namespace Aspose.Words.NS071
{
	// Token: 0x020005A1 RID: 1441
	internal class c000618 : c0005ed
	{
		// Token: 0x060037A6 RID: 14246 RVA: 0x0012DFBC File Offset: 0x0012C1BC
		internal c0005f1 m001124(c0005f1 p0, bool p1, bool p2)
		{
			this.f001b83 = new c0005f1();
			p0.Accept(this);
			this.f001b83.p000111 = (p1 ? p0.p000111 : null);
			this.f001b83.p000112 = (p2 ? p0.p000112 : null);
			return this.f001b83;
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x0012E010 File Offset: 0x0012C210
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001b84 = new c0005f2();
			this.f001b84.p00048c = pathFigure.p00048c;
			this.f001b83.m000063(this.f001b84);
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x0012E040 File Offset: 0x0012C240
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			c0005f3 c0005f = new c0005f3();
			c0005f.p000101.AddRange(segment.p000101);
			this.f001b84.m000063(c0005f);
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x0012E074 File Offset: 0x0012C274
		public override void VisitBezierSegment(c0005f6 segment)
		{
			c0005f6 p = new c0005f6(new PointF[]
			{
				segment.p00048e.p00048f,
				segment.p00048e.p000490,
				segment.p00048e.p000491,
				segment.p00048e.p000492
			});
			this.f001b84.m000063(p);
		}

		// Token: 0x04002847 RID: 10311
		private c0005f1 f001b83;

		// Token: 0x04002848 RID: 10312
		private c0005f2 f001b84;
	}
}
