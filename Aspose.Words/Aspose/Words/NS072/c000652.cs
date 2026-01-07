using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D2 RID: 1490
	internal abstract class c000652 : c000623
	{
		// Token: 0x06003998 RID: 14744 RVA: 0x00134984 File Offset: 0x00132B84
		protected c000652(c000624 context, c0005fd source, c000653 hostPage, c00062a resources) : base(context)
		{
			this.f00055e = source.p0000a1;
			this.f001c5a = source.p0001ed;
			this.f001b08 = source.p000497;
			this.f001c5b = source.p000496;
			this.f001c5c = hostPage;
			this.f001c15 = resources;
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x00134AF4 File Offset: 0x00132CF4
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113a("/Type", "/Annot");
			writer.m00113a("/Subtype", "/Widget");
			writer.m00113a(c000652.f001c61, this.f001c5c.p0004e4);
			writer.m00113a(c000652.f001c5e, c000649.m001192(this.GetFieldType()));
			this.f001c5b.Y = this.f001c5c.p0000b3 - this.f001c5b.Y;
			writer.m00113a(c000652.f001c62, this.f001c5b);
			this.f001c5d |= this.GetFieldSpecificBitFlag();
			if (this.m00119f())
			{
				writer.m00113a(c000652.f001c60, this.f001c5d);
			}
			writer.m00113a(c000652.f001c5f, c000622.m00113e(this.f00055e));
			this.WriteFieldSpecificDictionaryEntries(writer);
			writer.m001139();
			writer.m0013e5();
			this.WriteFieldSpecificObjects(writer);
		}

		// Token: 0x0600399B RID: 14747
		protected abstract enum00064a GetFieldType();

		// Token: 0x0600399C RID: 14748 RVA: 0x00134BEC File Offset: 0x00132DEC
		protected virtual int GetFieldSpecificBitFlag()
		{
			if (!this.f001b08)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600399D RID: 14749
		protected abstract void WriteFieldSpecificDictionaryEntries(c000621 writer);

		// Token: 0x0600399E RID: 14750
		protected abstract void WriteFieldSpecificObjects(c000621 writer);

		// Token: 0x0600399F RID: 14751 RVA: 0x00134BFC File Offset: 0x00132DFC
		internal static Matrix m00119b()
		{
			return c000652.f001c73;
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x00134C04 File Offset: 0x00132E04
		protected c00063d m00119c(c0001d4 p0)
		{
			return (c00063d)this.f001c15.m000694(p0.p0000a1, p0.p0000ce, false);
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x00134C24 File Offset: 0x00132E24
		protected string m00119d(c0001d4 p0, Color p1)
		{
			c000628 c = this.m00119c(p0);
			return string.Concat(new string[]
			{
				"/",
				c.m001149(),
				c000652.f001c71,
				p0.p00013c.ToString(),
				c000652.f001c72,
				c000622.m001146(p1),
				c000652.f001c70
			});
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x00134C8C File Offset: 0x00132E8C
		protected static string m00119e(RectangleF p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(c000652.f001c6a);
			stringBuilder.Append(c000622.m001144(p0.Left));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Top));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Right));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Bottom));
			stringBuilder.Append(c000652.f001c6b);
			stringBuilder.Append(c000652.f001c69);
			stringBuilder.Append(c000622.m001144(p0.Left + 1f));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Top + 1f));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Right - 2f));
			stringBuilder.Append(c000652.f001c71);
			stringBuilder.Append(c000622.m001144(p0.Bottom - 2f));
			stringBuilder.Append(c000652.f001c6b);
			return stringBuilder.ToString();
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x00134DD0 File Offset: 0x00132FD0
		private bool m00119f()
		{
			return this.f001c5d != 0;
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x00134DE0 File Offset: 0x00132FE0
		internal PointF p0001ed
		{
			get
			{
				return this.f001c5a;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x060039A5 RID: 14757 RVA: 0x00134DE8 File Offset: 0x00132FE8
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x00134DF0 File Offset: 0x00132FF0
		internal virtual bool p000520
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x00134DF4 File Offset: 0x00132FF4
		internal c00062a p0004df
		{
			get
			{
				return this.f001c15;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x00134DFC File Offset: 0x00132FFC
		// (set) Token: 0x060039A9 RID: 14761 RVA: 0x00134E04 File Offset: 0x00133004
		internal RectangleF p000496
		{
			get
			{
				return this.f001c5b;
			}
			set
			{
				this.f001c5b = value;
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x060039AA RID: 14762 RVA: 0x00134E10 File Offset: 0x00133010
		internal c000653 p000521
		{
			get
			{
				return this.f001c5c;
			}
		}

		// Token: 0x0400292F RID: 10543
		private c00062a f001c15;

		// Token: 0x04002930 RID: 10544
		private string f00055e;

		// Token: 0x04002931 RID: 10545
		private PointF f001c5a;

		// Token: 0x04002932 RID: 10546
		private bool f001b08 = c000652.f001c74;

		// Token: 0x04002933 RID: 10547
		private RectangleF f001c5b;

		// Token: 0x04002934 RID: 10548
		protected readonly c000653 f001c5c;

		// Token: 0x04002935 RID: 10549
		private int f001c5d;

		// Token: 0x04002936 RID: 10550
		private static readonly string f001c5e = "/FT";

		// Token: 0x04002937 RID: 10551
		private static readonly string f001c5f = "/T";

		// Token: 0x04002938 RID: 10552
		private static readonly string f001c60 = "/Ff";

		// Token: 0x04002939 RID: 10553
		private static readonly string f001c61 = "/P";

		// Token: 0x0400293A RID: 10554
		protected static readonly string f001c62 = "/Rect";

		// Token: 0x0400293B RID: 10555
		protected static readonly string f001c63 = "/DV";

		// Token: 0x0400293C RID: 10556
		protected static readonly string f001c64 = "/V";

		// Token: 0x0400293D RID: 10557
		protected static readonly string f001c65 = "/AP";

		// Token: 0x0400293E RID: 10558
		protected static readonly string f001c66 = "/AS";

		// Token: 0x0400293F RID: 10559
		protected static readonly string f001c67 = "/N";

		// Token: 0x04002940 RID: 10560
		protected static readonly string f001c68 = "/DA";

		// Token: 0x04002941 RID: 10561
		protected static readonly string f001c69 = "1 g ";

		// Token: 0x04002942 RID: 10562
		protected static readonly string f001c6a = "0 g ";

		// Token: 0x04002943 RID: 10563
		protected static readonly string f001c6b = " re f ";

		// Token: 0x04002944 RID: 10564
		protected static readonly string f001c6c = " m ";

		// Token: 0x04002945 RID: 10565
		protected static readonly string f001c6d = " l s ";

		// Token: 0x04002946 RID: 10566
		protected static readonly string f001c6e = "/Tx BMC q BT ";

		// Token: 0x04002947 RID: 10567
		protected static readonly string f001c6f = "  ET Q  EMC ";

		// Token: 0x04002948 RID: 10568
		protected static readonly string f001c70 = " rg ";

		// Token: 0x04002949 RID: 10569
		protected static readonly string f001c71 = " ";

		// Token: 0x0400294A RID: 10570
		protected static readonly string f001c72 = " Tf ";

		// Token: 0x0400294B RID: 10571
		private static readonly Matrix f001c73 = new Matrix(1f, 0f, 0f, 1f, 0f, 0f);

		// Token: 0x0400294C RID: 10572
		private static readonly bool f001c74 = true;
	}
}
