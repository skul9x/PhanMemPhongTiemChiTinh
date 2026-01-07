using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS068
{
	// Token: 0x0200057D RID: 1405
	internal class c0005f6 : c0005eb, i0005f4
	{
		// Token: 0x060035E8 RID: 13800 RVA: 0x00125948 File Offset: 0x00123B48
		public c0005f6()
		{
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x00125950 File Offset: 0x00123B50
		public c0005f6(c0005f7 bezier)
		{
			this.f001aff = bezier;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x00125960 File Offset: 0x00123B60
		public c0005f6(PointF[] values)
		{
			this.f001aff.p00048f = values[0];
			this.f001aff.p000490 = values[1];
			this.f001aff.p000491 = values[2];
			this.f001aff.p000492 = values[3];
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x001259D0 File Offset: 0x00123BD0
		public static c0005f6 m00107e(PointF[] p0)
		{
			return new c0005f6(p0);
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x001259D8 File Offset: 0x00123BD8
		public static c0005f6 m00107f(PointF[] p0)
		{
			PointF[] array = new PointF[4];
			array[0] = p0[0];
			array[1].X = p0[0].X / 3f + 2f * p0[1].X / 3f;
			array[1].Y = p0[0].Y / 3f + 2f * p0[1].Y / 3f;
			array[2].X = p0[2].X / 3f + 2f * p0[1].X / 3f;
			array[2].Y = p0[2].Y / 3f + 2f * p0[1].Y / 3f;
			array[3] = p0[2];
			return new c0005f6(array);
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x00125B00 File Offset: 0x00123D00
		// (set) Token: 0x060035EE RID: 13806 RVA: 0x00125B08 File Offset: 0x00123D08
		public c0005f7 p00048e
		{
			get
			{
				return this.f001aff;
			}
			set
			{
				this.f001aff = value;
			}
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x00125B14 File Offset: 0x00123D14
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitBezierSegment(this);
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x00125B20 File Offset: 0x00123D20
		public void m000027(Matrix p0)
		{
			PointF[] array = new PointF[]
			{
				this.f001aff.p00048f,
				this.f001aff.p000490,
				this.f001aff.p000491,
				this.f001aff.p000492
			};
			p0.TransformPoints(array);
			this.f001aff.p00048f = array[0];
			this.f001aff.p000490 = array[1];
			this.f001aff.p000491 = array[2];
			this.f001aff.p000492 = array[3];
		}

		// Token: 0x04002776 RID: 10102
		private c0005f7 f001aff;
	}
}
