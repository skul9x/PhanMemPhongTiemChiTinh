using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS068;

namespace Aspose.Words.NS075
{
	// Token: 0x0200061C RID: 1564
	internal class c000693 : c0005ed
	{
		// Token: 0x06003B96 RID: 15254 RVA: 0x0013E364 File Offset: 0x0013C564
		public override void VisitPathStart(c0005f1 path)
		{
			this.f001dbf = new GraphicsPath(path.p00011b);
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x0013E378 File Offset: 0x0013C578
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001dbf.StartFigure();
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x0013E388 File Offset: 0x0013C588
		public override void VisitPathFigureEnd(c0005f2 pathFigure)
		{
			if (pathFigure.p00048c)
			{
				this.f001dbf.CloseFigure();
			}
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x0013E3A0 File Offset: 0x0013C5A0
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			PointF[] points = segment.p000101.ToArray(typeof(PointF)) as PointF[];
			this.f001dbf.AddLines(points);
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x0013E3D4 File Offset: 0x0013C5D4
		public override void VisitBezierSegment(c0005f6 segment)
		{
			this.f001dbf.AddBezier(segment.p00048e.p00048f, segment.p00048e.p000490, segment.p00048e.p000491, segment.p00048e.p000492);
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x0013E424 File Offset: 0x0013C624
		public GraphicsPath p000552
		{
			get
			{
				return this.f001dbf;
			}
		}

		// Token: 0x04002B5E RID: 11102
		private GraphicsPath f001dbf;
	}
}
