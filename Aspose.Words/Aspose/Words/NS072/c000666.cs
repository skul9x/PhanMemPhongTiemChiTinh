using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E4 RID: 1508
	internal class c000666 : c000652
	{
		// Token: 0x06003A32 RID: 14898 RVA: 0x001378A8 File Offset: 0x00135AA8
		internal c000666(c000624 context, c000653 hostPage, c000600 source, c00062a resources) : base(context, source, hostPage, resources)
		{
			this.f000a82 = source.p000158;
			this.f0001e8 = source.p00049d;
			this.f001b0d = source.p00049b;
			this.m0011c9();
			this.m0011c5();
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x0013791C File Offset: 0x00135B1C
		protected override enum00064a GetFieldType()
		{
			return enum00064a.f001c4d;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x00137920 File Offset: 0x00135B20
		protected override int GetFieldSpecificBitFlag()
		{
			int num = 1 << (int)c000666.f001cb8;
			return num | base.GetFieldSpecificBitFlag();
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x00137940 File Offset: 0x00135B40
		protected override void WriteFieldSpecificDictionaryEntries(c000621 writer)
		{
			writer.m00113a(c000666.f001cb7, this.m0011c8());
			writer.m00113a(c000652.f001c64, c000622.m00113e((string)this.f0001e8[this.f000a82]));
			writer.m00113a(c000652.f001c68, c000622.m001147(base.m00119d(this.f001b0d, this.f001ca5)));
			writer.m000006(c000652.f001c65);
			writer.m001138();
			writer.m001137(c000652.f001c67);
			writer.m000006(this.f001ca6.p0004e4);
			writer.m001139();
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x001379DC File Offset: 0x00135BDC
		protected override void WriteFieldSpecificObjects(c000621 writer)
		{
			this.f001ca6.WriteToPdf(writer);
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x001379EC File Offset: 0x00135BEC
		private string m0011c8()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.f0001e8.Count; i++)
			{
				stringBuilder.Append(c000622.m00113e((string)this.f0001e8[i]));
				if (i != this.f0001e8.Count - 1)
				{
					stringBuilder.Append(c000652.f001c71);
				}
			}
			return c000622.m001148(stringBuilder.ToString());
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x00137A5C File Offset: 0x00135C5C
		private void m0011c9()
		{
			RectangleF p = base.p000496;
			p.Width += (float)c000666.f001cb9;
			p.Height += (float)c000666.f001cba;
			if (p.Top > this.f001c5c.p0000b3)
			{
				p.Height -= p.Top - this.f001c5c.p0000b3;
			}
			if (p.Right > this.f001c5c.p0000e9)
			{
				p.Width -= p.Right - this.f001c5c.p0000e9;
			}
			base.p000496 = p;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x00137B0C File Offset: 0x00135D0C
		private void m0011c5()
		{
			this.f001ca6 = new c000664(this.f000129);
			this.f001ca6.p000496 = new RectangleF(0f, 0f, base.p000496.Width, base.p000496.Height);
			this.f001ca6.p000127 = c000652.m00119b();
			this.f001ca6.p0004df = base.p0004df;
			this.f001ca6.p000526 = c000652.m00119e(this.f001ca6.p000496);
			c00063d c00063d = base.m00119c(this.f001b0d);
			c00063d.m001183();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(c000652.f001c6e);
			stringBuilder.Append(c000622.m001146(this.f001ca5));
			stringBuilder.Append(c000652.f001c70);
			stringBuilder.Append("/");
			stringBuilder.Append(c00063d.m001149());
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(this.f001b0d.p00013c));
			stringBuilder.Append(c000652.f001c72);
			stringBuilder.Append("1 0 0 1 2 " + c000622.m001144(base.p000496.Height - this.f001b0d.p00013c - 1f) + " Tm ");
			stringBuilder.Append(" 0 0 Td ");
			stringBuilder.Append(c000622.m00113e((string)this.f0001e8[this.f000a82]) + " Tj ");
			stringBuilder.Append(c000652.f001c6f);
			c000664 c = this.f001ca6;
			c.p000526 += stringBuilder.ToString();
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003A3B RID: 14907 RVA: 0x00137CC4 File Offset: 0x00135EC4
		internal override bool p000520
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040029AC RID: 10668
		private int f000a82;

		// Token: 0x040029AD RID: 10669
		private ArrayList f0001e8;

		// Token: 0x040029AE RID: 10670
		private c000664 f001ca6;

		// Token: 0x040029AF RID: 10671
		private c0001d4 f001b0d;

		// Token: 0x040029B0 RID: 10672
		private Color f001ca5 = Color.Black;

		// Token: 0x040029B1 RID: 10673
		private static readonly string f001cb7 = "/Opt";

		// Token: 0x040029B2 RID: 10674
		private static readonly byte f001cb8 = 17;

		// Token: 0x040029B3 RID: 10675
		private static readonly int f001cb9 = 10;

		// Token: 0x040029B4 RID: 10676
		private static readonly int f001cba = 2;
	}
}
