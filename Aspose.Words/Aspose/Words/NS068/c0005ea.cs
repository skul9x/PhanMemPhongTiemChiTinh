using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS068
{
	// Token: 0x02000573 RID: 1395
	internal class c0005ea
	{
		// Token: 0x06003564 RID: 13668 RVA: 0x001248CC File Offset: 0x00122ACC
		public c0005ea()
		{
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x001248D4 File Offset: 0x00122AD4
		public c0005ea(RectangleF bounds, float startAngle, float sweepAngle)
		{
			this.f001af7 = bounds.Location;
			this.f00010d = bounds.Size;
			this.f001af8 = startAngle;
			this.f001af9 = sweepAngle;
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x00124904 File Offset: 0x00122B04
		public c0005ea(RectangleF bounds, PointF start, PointF end)
		{
			SizeF sizeF = new SizeF(bounds.Width / 2f, bounds.Height / 2f);
			PointF pointF = new PointF(bounds.X + sizeF.Width, bounds.Y + sizeF.Height);
			float num = (float)Math.Atan2((double)(start.Y - pointF.Y), (double)(start.X - pointF.X));
			float num2 = (float)Math.Atan2((double)(end.Y - pointF.Y), (double)(end.X - pointF.X));
			this.f001af7 = bounds.Location;
			this.f00010d = bounds.Size;
			this.f001af8 = (float)c0002c8.m0008f2((double)num);
			float num3 = num2 - num;
			if (num3 == 0f)
			{
				this.f001af9 = 360f;
				return;
			}
			if ((double)num3 > 3.141592653589793)
			{
				num3 -= 6.2831855f;
			}
			else if ((double)num3 < -3.141592653589793)
			{
				num3 += 6.2831855f;
			}
			this.f001af9 = (float)c0002c8.m0008f2((double)num3);
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x00124A30 File Offset: 0x00122C30
		public PointF m00106d()
		{
			return this.m001071((float)c0002c8.m0008f1((double)this.p000483));
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x00124A48 File Offset: 0x00122C48
		public PointF m00106e()
		{
			return this.m001071((float)c0002c8.m0008f1((double)(this.p000483 + this.p000484)));
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x00124A64 File Offset: 0x00122C64
		public c0005f7[] m00106f()
		{
			int num = (int)(Math.Abs(this.p000484) / 45f) + 1;
			num = Math.Min(num, 8);
			c0005f7[] array = new c0005f7[num];
			float num2 = this.p000483;
			int num3 = Math.Sign(this.p000484);
			for (int i = 0; i < num; i++)
			{
				float num4 = Math.Min(45f, Math.Abs(this.p000483 + this.p000484 - num2));
				num4 *= (float)num3;
				array[i] = this.m001070(num2, num4);
				num2 += num4;
			}
			return array;
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x00124AFC File Offset: 0x00122CFC
		private c0005f7 m001070(float p0, float p1)
		{
			p0 = (float)c0002c8.m0008f1((double)p0);
			p1 = (float)c0002c8.m0008f1((double)p1);
			float num = this.m001072(p0);
			float num2 = this.m001072(p0 + p1);
			float num3 = num2 - num;
			float num4 = num3 / 2f;
			float num5 = (float)(Math.Sin((double)num3) * (Math.Sqrt(4.0 + 3.0 * Math.Pow(Math.Tan((double)num4), 2.0)) - 1.0) / 3.0);
			c0005f7 result = default(c0005f7);
			result.p00048f = this.m001071(p0);
			result.p000492 = this.m001071(p0 + p1);
			result.p000490 = new PointF(result.p00048f.X - num5 * this.p000485.Width * (float)Math.Sin((double)num), result.p00048f.Y + num5 * this.p000485.Height * (float)Math.Cos((double)num));
			result.p000491 = new PointF(result.p000492.X + num5 * this.p000485.Width * (float)Math.Sin((double)num2), result.p000492.Y - num5 * this.p000485.Height * (float)Math.Cos((double)num2));
			return result;
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x00124C78 File Offset: 0x00122E78
		private PointF m001071(float p0)
		{
			float num = this.m001072(p0);
			return new PointF(this.p000486.X + this.p000485.Width * (float)Math.Cos((double)num), this.p000486.Y + this.p000485.Height * (float)Math.Sin((double)num));
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x00124CE0 File Offset: 0x00122EE0
		private float m001072(float p0)
		{
			return (float)Math.Atan2((double)(1f / this.p000485.Height) * Math.Sin((double)p0), (double)(1f / this.p000485.Width) * Math.Cos((double)p0));
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x0600356D RID: 13677 RVA: 0x00124D30 File Offset: 0x00122F30
		// (set) Token: 0x0600356E RID: 13678 RVA: 0x00124D38 File Offset: 0x00122F38
		public PointF p0003f1
		{
			get
			{
				return this.f001af7;
			}
			set
			{
				this.f001af7 = value;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x0600356F RID: 13679 RVA: 0x00124D44 File Offset: 0x00122F44
		// (set) Token: 0x06003570 RID: 13680 RVA: 0x00124D4C File Offset: 0x00122F4C
		public SizeF p00013c
		{
			get
			{
				return this.f00010d;
			}
			set
			{
				this.f00010d = value;
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06003571 RID: 13681 RVA: 0x00124D58 File Offset: 0x00122F58
		// (set) Token: 0x06003572 RID: 13682 RVA: 0x00124D60 File Offset: 0x00122F60
		public float p000483
		{
			get
			{
				return this.f001af8;
			}
			set
			{
				this.f001af8 = value;
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06003573 RID: 13683 RVA: 0x00124D6C File Offset: 0x00122F6C
		// (set) Token: 0x06003574 RID: 13684 RVA: 0x00124D74 File Offset: 0x00122F74
		public float p000484
		{
			get
			{
				return this.f001af9;
			}
			set
			{
				this.f001af9 = value;
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x00124D80 File Offset: 0x00122F80
		public SizeF p000485
		{
			get
			{
				return new SizeF(this.p00013c.Width / 2f, this.p00013c.Height / 2f);
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06003576 RID: 13686 RVA: 0x00124DBC File Offset: 0x00122FBC
		public PointF p000486
		{
			get
			{
				return new PointF(this.p0003f1.X + this.p000485.Width, this.p0003f1.Y + this.p000485.Height);
			}
		}

		// Token: 0x0400275B RID: 10075
		private const float f001af6 = 45f;

		// Token: 0x0400275C RID: 10076
		private PointF f001af7;

		// Token: 0x0400275D RID: 10077
		private SizeF f00010d;

		// Token: 0x0400275E RID: 10078
		private float f001af8;

		// Token: 0x0400275F RID: 10079
		private float f001af9;
	}
}
