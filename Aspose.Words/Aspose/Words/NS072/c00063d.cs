using System;
using System.Drawing;
using System.Text;
using Aspose.Words.NS073;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C1 RID: 1473
	internal class c00063d : c000628
	{
		// Token: 0x0600390F RID: 14607 RVA: 0x00132AEC File Offset: 0x00130CEC
		internal c00063d(c000624 context, string familyName, FontStyle requestedStyle) : base(context, familyName, requestedStyle)
		{
			this.f001bdb = new c00062e(context, this);
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x00132B1C File Offset: 0x00130D1C
		internal void m001182(string p0)
		{
			foreach (char c in p0)
			{
				this.f001c10[(int)c] = true;
				if (c < this.f001c11)
				{
					this.f001c11 = c;
				}
				if (c > this.f001c12)
				{
					this.f001c12 = c;
				}
			}
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x00132B70 File Offset: 0x00130D70
		internal void m001183()
		{
			this.f001c11 = '\0';
			this.f001c12 = '\u007f';
			for (int i = 0; i <= (int)this.f001c12; i++)
			{
				this.f001c10[i] = true;
			}
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x00132BA8 File Offset: 0x00130DA8
		public override void WriteToPdf(c000621 writer)
		{
			this.m001169(writer);
			this.f001c13.WriteToPdf(writer);
			this.f001bdb.WriteToPdf(writer);
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x00132BCC File Offset: 0x00130DCC
		private void m001169(c000621 p0)
		{
			p0.m0013e4(this);
			p0.m001138();
			p0.m00113a("/Type", "/Font");
			p0.m00113a("/Subtype", "/TrueType");
			p0.m00113a("/BaseFont", string.Format("/{0}", this.f001bce));
			p0.m00113a("/FirstChar", (int)this.f001c11);
			p0.m00113a("/LastChar", (int)this.f001c12);
			this.f001c13 = new c00063e(this.f000129, this.m00115a());
			p0.m00113a("/Widths", this.f001c13.p0004e4);
			p0.m00113a("/FontDescriptor", this.f001bdb.p0004e4);
			p0.m00113a("/Encoding", "/WinAnsiEncoding");
			p0.m001139();
			p0.m0013e5();
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x00132CA4 File Offset: 0x00130EA4
		protected override void BuildBaseFontName()
		{
			StringBuilder stringBuilder = new StringBuilder(this.m001184());
			if (base.p000504 && base.p000503)
			{
				stringBuilder.Append(",BoldItalic");
			}
			else if (base.p000504)
			{
				stringBuilder.Append(",Bold");
			}
			else if (base.p000503)
			{
				stringBuilder.Append(",Italic");
			}
			this.f001bce = stringBuilder.ToString();
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x00132D14 File Offset: 0x00130F14
		internal override string m00115a()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (char c = this.f001c11; c <= this.f001c12; c += '\u0001')
			{
				if (this.f001c10[(int)c])
				{
					c00066f c00066f = this.f001bcd.p000530.m0011d3(c);
					stringBuilder.Append(base.m00115c(c00066f.p00053e));
				}
				else
				{
					stringBuilder.Append("0");
				}
				if (c < this.f001c12)
				{
					stringBuilder.Append(" ");
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x00132DB0 File Offset: 0x00130FB0
		private string m001184()
		{
			string text = this.f001bcd.p00052e;
			if (text == null)
			{
				text = this.f001bcd.p00052d.Replace(" ", "#20");
			}
			return text;
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x00132DE8 File Offset: 0x00130FE8
		internal override bool p000509
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028E3 RID: 10467
		private const int f001c0f = 127;

		// Token: 0x040028E4 RID: 10468
		private readonly bool[] f001c10 = new bool[128];

		// Token: 0x040028E5 RID: 10469
		private char f001c11 = '\u007f';

		// Token: 0x040028E6 RID: 10470
		private char f001c12;

		// Token: 0x040028E7 RID: 10471
		private readonly c00062e f001bdb;

		// Token: 0x040028E8 RID: 10472
		private c00063e f001c13;
	}
}
