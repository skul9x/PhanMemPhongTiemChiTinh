using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E5 RID: 1509
	internal class c000667 : c00063f
	{
		// Token: 0x06003A3C RID: 14908 RVA: 0x00137CC8 File Offset: 0x00135EC8
		internal c000667(c000624 context, TextureBrush brush) : base(context)
		{
			MemoryStream memoryStream = new MemoryStream();
			brush.Image.Save(memoryStream, ImageFormat.Png);
			this.f001cbd = new c000658(c0001c3.m000647(memoryStream));
			this.f00072f = brush.Image.Width;
			this.f0006b6 = brush.Image.Height;
			this.f001cbe = brush.Transform;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x00137D34 File Offset: 0x00135F34
		internal c000667(c000624 context, HatchBrush brush) : base(context)
		{
			this.f001cbd = new c000668(brush);
			this.f00072f = c000668.f001cc0;
			this.f0006b6 = c000668.f001cc0;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x00137D60 File Offset: 0x00135F60
		internal override void m001162(c000621 p0)
		{
			base.m001162(p0);
			p0.m00113a("/PaintType", 1);
			p0.m00113a("/TilingType", 3);
			p0.m00113a("/BBox", new RectangleF(0f, 0f, (float)this.f00072f, (float)this.f0006b6));
			p0.m00113a("/XStep", this.f00072f);
			p0.m00113a("/YStep", this.f0006b6);
			p0.m000006("/Resources");
			p0.m001138();
			this.f001c15.m001162(p0);
			p0.m001139();
			base.m0007c1(p0);
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x00137E00 File Offset: 0x00136000
		public override void WriteToPdf(c000621 writer)
		{
			this.f001c16.m0007c5(this.f001cbd, PointF.Empty, new SizeF((float)this.f00072f, (float)this.f0006b6));
			base.WriteToPdf(writer);
			this.f001c15.m001163(writer);
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003A40 RID: 14912 RVA: 0x00137E40 File Offset: 0x00136040
		protected override int PatternType
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06003A41 RID: 14913 RVA: 0x00137E44 File Offset: 0x00136044
		protected override Matrix BrushTransform
		{
			get
			{
				return this.f001cbe;
			}
		}

		// Token: 0x040029B5 RID: 10677
		private const int f001cbb = 1;

		// Token: 0x040029B6 RID: 10678
		private const int f001cbc = 3;

		// Token: 0x040029B7 RID: 10679
		private readonly c000659 f001cbd;

		// Token: 0x040029B8 RID: 10680
		private readonly int f00072f;

		// Token: 0x040029B9 RID: 10681
		private readonly int f0006b6;

		// Token: 0x040029BA RID: 10682
		private readonly Matrix f001cbe;
	}
}
