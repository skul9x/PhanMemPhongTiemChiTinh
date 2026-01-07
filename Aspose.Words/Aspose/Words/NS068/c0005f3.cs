using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS068
{
	// Token: 0x0200057B RID: 1403
	internal class c0005f3 : c0005eb, i0005f4
	{
		// Token: 0x060035DD RID: 13789 RVA: 0x001257C4 File Offset: 0x001239C4
		public c0005f3()
		{
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x001257D8 File Offset: 0x001239D8
		public c0005f3(float[] coords)
		{
			int num = coords.Length / 2;
			for (int i = 0; i < num; i++)
			{
				this.f000755.Add(new PointF(coords[i * 2], coords[i * 2 + 1]));
			}
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x0012582C File Offset: 0x00123A2C
		public c0005f3(PointF[] points)
		{
			foreach (PointF pointF in points)
			{
				this.f000755.Add(pointF);
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x0012587C File Offset: 0x00123A7C
		public ArrayList p000101
		{
			get
			{
				return this.f000755;
			}
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x00125884 File Offset: 0x00123A84
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitPolyLineSegment(this);
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x00125890 File Offset: 0x00123A90
		public void m000027(Matrix p0)
		{
			PointF[] array = new PointF[this.f000755.Count];
			for (int i = 0; i < this.f000755.Count; i++)
			{
				array[i] = (PointF)this.f000755[i];
			}
			p0.TransformPoints(array);
			for (int j = 0; j < array.Length; j++)
			{
				this.f000755[j] = array[j];
			}
		}

		// Token: 0x04002774 RID: 10100
		private readonly ArrayList f000755 = new ArrayList();
	}
}
