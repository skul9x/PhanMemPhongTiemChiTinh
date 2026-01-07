using System;
using System.Drawing;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E1 RID: 1505
	internal class c000663 : c000652
	{
		// Token: 0x06003A16 RID: 14870 RVA: 0x00137004 File Offset: 0x00135204
		internal c000663(c000624 context, c000653 hostPage, c0005fe source, c00062a resources) : base(context, source, hostPage, resources)
		{
			this.f001b0a = source.p000498;
			this.f001ca4 = source.p000158;
			this.f001b0d = source.p00049b;
			this.f001ca5 = source.p00049c;
			this.f001b0b = source.p000499;
			this.f0013c9 = source.p00049a;
			this.m0011c5();
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x001370BC File Offset: 0x001352BC
		protected override enum00064a GetFieldType()
		{
			return enum00064a.f001c4c;
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x001370C0 File Offset: 0x001352C0
		protected override int GetFieldSpecificBitFlag()
		{
			int num = c000663.f001caa << (int)c000663.f001cab;
			num |= (this.f001b0a ? 1 : 0) << (int)c000663.f001cac;
			return num | base.GetFieldSpecificBitFlag();
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x001370FC File Offset: 0x001352FC
		protected override void WriteFieldSpecificDictionaryEntries(c000621 writer)
		{
			if (this.f001b0b != c000663.f001cad)
			{
				writer.m00113a(c000663.f001cae, this.f001b0b);
			}
			if (this.f001b0a)
			{
				if (this.f001ca4 != "")
				{
					writer.m00113b(c000663.f001ca7, this.f001ca4);
					writer.m00113a(c000663.f001ca8, c000663.f001ca9);
				}
			}
			else
			{
				writer.m00113a(c000652.f001c68, c000622.m001147(base.m00119d(this.f001b0d, this.f001ca5)));
				if (this.f001ca4 != "")
				{
					writer.m00113b(c000652.f001c63, this.f001ca4);
				}
			}
			writer.m00113b(c000652.f001c64, this.p00049a);
			writer.m000006(c000652.f001c65);
			writer.m001138();
			writer.m001137(c000652.f001c67);
			writer.m000006(this.f001ca6.p0004e4);
			writer.m001139();
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x001371F0 File Offset: 0x001353F0
		protected override void WriteFieldSpecificObjects(c000621 writer)
		{
			this.f001ca6.WriteToPdf(writer);
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x00137200 File Offset: 0x00135400
		private void m0011c5()
		{
			this.f001ca6 = new c000664(this.f000129);
			this.f001ca6.p000496 = new RectangleF(0f, 0f, base.p000496.Width, base.p000496.Height);
			this.f001ca6.p000127 = c000652.m00119b();
			this.f001ca6.p0004df = base.p0004df;
			this.f001ca6.p000526 = c000652.m00119e(this.f001ca6.p000496);
			c000664 c = this.f001ca6;
			c.p000526 += this.m0011c6();
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x001372AC File Offset: 0x001354AC
		private string m0011c6()
		{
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
			float num = 0f;
			string[] array = this.f0013c9.Split(new char[]
			{
				'\n',
				'\r'
			});
			int num2 = 0;
			while (num2 < array.Length && num <= base.p000496.Height)
			{
				if (!(array[num2] == ""))
				{
					stringBuilder.Append(" 0 " + c000622.m001144(num) + " Td ");
					stringBuilder.Append(c000622.m00113e(array[num2]) + " Tj ");
					num -= this.f001b0d.p00013c;
				}
				num2++;
			}
			stringBuilder.Append(c000652.f001c6f);
			return stringBuilder.ToString();
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06003A1E RID: 14878 RVA: 0x00137438 File Offset: 0x00135638
		internal string p00049a
		{
			get
			{
				if (this.f001b0a)
				{
					return this.f0013c9;
				}
				return this.f001ca4;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06003A1F RID: 14879 RVA: 0x00137450 File Offset: 0x00135650
		internal override bool p000520
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04002992 RID: 10642
		private string f0013c9;

		// Token: 0x04002993 RID: 10643
		private bool f001b0a;

		// Token: 0x04002994 RID: 10644
		private string f001ca4;

		// Token: 0x04002995 RID: 10645
		private c0001d4 f001b0d;

		// Token: 0x04002996 RID: 10646
		private Color f001ca5;

		// Token: 0x04002997 RID: 10647
		private int f001b0b;

		// Token: 0x04002998 RID: 10648
		private c000664 f001ca6;

		// Token: 0x04002999 RID: 10649
		private static readonly string f001ca7 = "/RV";

		// Token: 0x0400299A RID: 10650
		private static readonly string f001ca8 = "/DS";

		// Token: 0x0400299B RID: 10651
		private static readonly string f001ca9 = "(font: 12pt Arial)";

		// Token: 0x0400299C RID: 10652
		private static readonly int f001caa = 1;

		// Token: 0x0400299D RID: 10653
		private static readonly byte f001cab = 12;

		// Token: 0x0400299E RID: 10654
		private static readonly byte f001cac = 25;

		// Token: 0x0400299F RID: 10655
		private static readonly int f001cad = 0;

		// Token: 0x040029A0 RID: 10656
		private static readonly string f001cae = "/MaxLen";
	}
}
