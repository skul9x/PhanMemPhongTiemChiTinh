using System;
using System.Drawing;
using System.Text;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E3 RID: 1507
	internal class c000665 : c000652
	{
		// Token: 0x06003A2B RID: 14891 RVA: 0x00137560 File Offset: 0x00135760
		internal c000665(c000624 context, c000653 hostPage, c0005ff source, c00062a resources) : base(context, source, hostPage, resources)
		{
			this.f0013b5 = source.p000158;
			this.m0011c5();
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x001375B4 File Offset: 0x001357B4
		protected override enum00064a GetFieldType()
		{
			return enum00064a.f001c4b;
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x001375B8 File Offset: 0x001357B8
		protected override void WriteFieldSpecificDictionaryEntries(c000621 writer)
		{
			if (this.f0013b5 != c000665.f001cb3)
			{
				writer.m00113a(c000652.f001c63, this.f0013b5);
			}
			writer.m000006(c000652.f001c65);
			writer.m001138();
			writer.m000006(c000652.f001c67);
			writer.m001138();
			writer.m001137(c000665.f001cb5);
			writer.m001137(this.f001cb2.p0004e4);
			writer.m001137(c000665.f001cb4);
			writer.m001137(this.f001cb1.p0004e4);
			writer.m001139();
			writer.m001139();
			writer.m00113a(c000652.f001c66, this.f0013b5 ? c000665.f001cb4 : c000665.f001cb5);
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x00137668 File Offset: 0x00135868
		protected override void WriteFieldSpecificObjects(c000621 writer)
		{
			this.f001cb1.WriteToPdf(writer);
			this.f001cb2.WriteToPdf(writer);
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x00137684 File Offset: 0x00135884
		private void m0011c5()
		{
			this.f001cb2 = new c000664(this.f000129);
			this.f001cb2.p000496 = new RectangleF(0f, 0f, base.p000496.Width, base.p000496.Height);
			this.f001cb2.p000127 = c000652.m00119b();
			this.f001cb2.p000526 = c000652.m00119e(this.f001cb2.p000496);
			this.f001cb1 = new c000664(this.f000129);
			this.f001cb1.p000496 = new RectangleF(0f, 0f, base.p000496.Width, base.p000496.Height);
			this.f001cb1.p000127 = c000652.m00119b();
			this.f001cb1.p000526 = this.f001cb2.p000526 + c000665.m0011c7(this.f001cb1.p000496);
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x00137788 File Offset: 0x00135988
		private static string m0011c7(RectangleF p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(c000665.f001cb6);
			stringBuilder.Append(c000622.m001144(p0.Left));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Top));
			stringBuilder.Append(c000652.f001c6c);
			stringBuilder.Append(c000622.m001144(p0.Right));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Bottom));
			stringBuilder.Append(c000652.f001c6d);
			stringBuilder.Append(c000622.m001144(p0.Left));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Bottom));
			stringBuilder.Append(c000652.f001c6c);
			stringBuilder.Append(c000622.m001144(p0.Right));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Top));
			stringBuilder.Append(c000652.f001c6d);
			return stringBuilder.ToString();
		}

		// Token: 0x040029A5 RID: 10661
		private bool f0013b5 = c000665.f001cb3;

		// Token: 0x040029A6 RID: 10662
		private c000664 f001cb1;

		// Token: 0x040029A7 RID: 10663
		private c000664 f001cb2;

		// Token: 0x040029A8 RID: 10664
		private static readonly bool f001cb3 = false;

		// Token: 0x040029A9 RID: 10665
		private static readonly string f001cb4 = "/On";

		// Token: 0x040029AA RID: 10666
		private static readonly string f001cb5 = "/Off";

		// Token: 0x040029AB RID: 10667
		private static readonly string f001cb6 = "0 G ";
	}
}
