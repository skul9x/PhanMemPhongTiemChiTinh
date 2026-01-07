using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C3 RID: 1475
	internal abstract class c00063f : c00062f
	{
		// Token: 0x0600391A RID: 14618 RVA: 0x00132E18 File Offset: 0x00131018
		internal c00063f(c000624 context) : base(context, false)
		{
			this.f001c15 = new c00062a(context);
			this.f001c16 = new c000640(this.f000129, this.f001c15, this);
			this.f001c17 = this.f000129.p0004e9.p0004eb.p0004ed.Clone();
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x00132E74 File Offset: 0x00131074
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Type", "/Pattern");
			p0.m00113a("/PatternType", this.PatternType);
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x00132E98 File Offset: 0x00131098
		internal static c00063f m001185(Brush p0, c000624 p1)
		{
			TextureBrush textureBrush = p0 as TextureBrush;
			if (textureBrush != null)
			{
				return new c000667(p1, textureBrush);
			}
			HatchBrush hatchBrush = p0 as HatchBrush;
			if (hatchBrush != null)
			{
				return new c000667(p1, hatchBrush);
			}
			LinearGradientBrush linearGradientBrush = p0 as LinearGradientBrush;
			if (linearGradientBrush != null)
			{
				return new c000669(p1, linearGradientBrush);
			}
			throw new NotSupportedException(string.Intern("Unsupported brush type."));
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x00132EEC File Offset: 0x001310EC
		protected void m0007c1(c000621 p0)
		{
			Matrix matrix;
			if (this.BrushTransform == null)
			{
				float num = (float)c00026e.m0007f8(1.0);
				matrix = new Matrix(num, 0f, 0f, num, 0f, 0f);
			}
			else
			{
				matrix = this.BrushTransform.Clone();
				matrix.Multiply(this.f001c17, MatrixOrder.Append);
			}
			p0.m000006("/Matrix[{0}]", c000622.m001145(matrix.Elements));
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x0600391E RID: 14622
		protected abstract int PatternType { get; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x0600391F RID: 14623
		protected abstract Matrix BrushTransform { get; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06003920 RID: 14624 RVA: 0x00132F60 File Offset: 0x00131160
		internal override enum000629 p0004e7
		{
			get
			{
				return enum000629.f0008e9;
			}
		}

		// Token: 0x040028EA RID: 10474
		protected c00062a f001c15;

		// Token: 0x040028EB RID: 10475
		protected c000640 f001c16;

		// Token: 0x040028EC RID: 10476
		private readonly Matrix f001c17;
	}
}
