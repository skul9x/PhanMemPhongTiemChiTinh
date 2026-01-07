using System;
using System.IO;
using Aspose.Words.NS012;
using Aspose.Words.NS016;

namespace Aspose.Words.NS046
{
	// Token: 0x020003EE RID: 1006
	internal class c000396
	{
		// Token: 0x060023D3 RID: 9171 RVA: 0x000C1880 File Offset: 0x000BFA80
		internal c000396(Stream stream, Document doc) : this(new c00038b(stream), doc)
		{
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000C1890 File Offset: 0x000BFA90
		internal c000396(string rtf, Document doc) : this(new c00038b(rtf), doc)
		{
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000C18A0 File Offset: 0x000BFAA0
		private c000396(c00038b tokenizer, Document doc)
		{
			this.f0013e1 = tokenizer;
			this.f000129 = new c000395(doc);
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000C18C8 File Offset: 0x000BFAC8
		static c000396()
		{
			c000396.f0013e6.m0000a5(92);
			c000396.f0013e6.m0000a5(42);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000C18F0 File Offset: 0x000BFAF0
		internal void m00001a()
		{
			c000396.m000aa6(this.f000129.p00001f);
			this.f0013e1.m000a82();
			if (this.f0013e1.p000285.p00027e != enum000381.f0013ba)
			{
				throw new InvalidOperationException(string.Intern("The input is not a valid RTF document."));
			}
			this.f0013e1.m000a82();
			if (this.f0013e1.p000285.p00027e != enum000381.f0013b9 || this.f0013e1.p000285.m000a76() != "\\rtf")
			{
				throw new InvalidOperationException(string.Intern("The input is not a valid RTF document."));
			}
			this.f000129.p000277.m0005b9();
			this.p000287.m000152();
			this.p000261.p00060a.m000a49(this.f0013e1.p000285);
			bool flag = false;
			while (this.p000287.p000006 > 0 && !flag)
			{
				this.f0013e1.m000a92(this.p000275.m001343());
				this.f0013e1.m000a82();
				switch (this.f0013e1.p000285.p00027e)
				{
				case enum000381.f0013b9:
					this.m000a4d(this.f0013e1.p000285);
					break;
				case enum000381.f0013ba:
					this.m000a9b();
					break;
				case enum000381.f0013bb:
					this.m000a9c();
					break;
				case enum000381.f0013bc:
					this.m000a4e(this.f0013e1.p000285);
					break;
				case enum000381.f0013bd:
					flag = true;
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown token type."));
				}
			}
			this.f000129.p000277.m0005ba();
			StyleCollection styles = this.f000129.p00001f.Styles;
			styles.m000c60();
			c00023a.m000770(this.f000129.p00001f.Styles);
			c000388 c = new c000388(styles);
			c.m000a73();
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000C1AC0 File Offset: 0x000BFCC0
		private void m000a9b()
		{
			if (this.f0013e2)
			{
				this.m000aa1();
			}
			this.f0013e2 = true;
			this.f0013e3 = false;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000C1AE0 File Offset: 0x000BFCE0
		private void m000a9c()
		{
			if (this.f0013e2)
			{
				this.m000aa1();
			}
			bool p00060b = this.p000261.p00060b;
			if (p00060b && !this.f0013e4)
			{
				if (!this.p000278)
				{
					this.m000aa4();
				}
				this.p000261.p00060a.m000a4a();
			}
			this.p000287.m000742();
			if (!p00060b && !this.f0013e4)
			{
				this.p000261.p00060a.m000a4c();
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000C1B58 File Offset: 0x000BFD58
		private void m000a4d(c000389 p0)
		{
			if (!this.f0013e2)
			{
				if (p0.m000a76() == "\\f")
				{
					this.m000aa4();
				}
				if (!this.f0013e4)
				{
					this.p000261.p00060a.m000a4d(p0);
				}
				return;
			}
			if (p0.m000a76() == "\\*")
			{
				if (this.f0013e3)
				{
					this.m000aa0(p0);
					return;
				}
				this.f0013e3 = true;
				return;
			}
			else
			{
				if (c000396.m000aa5(p0.m000a76()))
				{
					this.m000aa2();
					return;
				}
				this.m000a9d(p0);
				return;
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000C1BE4 File Offset: 0x000BFDE4
		private void m000a4e(c000389 p0)
		{
			if (this.f0013e2)
			{
				this.m000aa1();
			}
			if (!this.f0013e4)
			{
				if (this.p000278)
				{
					this.p000261.p00060a.m000a4e(p0);
					return;
				}
				this.f0013e5.m000a7e(p0.m000a80());
				if (p0.p000283)
				{
					this.m000aa4();
				}
			}
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000C1C40 File Offset: 0x000BFE40
		private void m000a9d(c000389 p0)
		{
			c00039e c00039e = c000379.m000a66(p0.m000a76());
			if (c00039e == null)
			{
				this.m000a9f(p0);
				return;
			}
			this.m000aa4();
			this.p000287.m000152(c00039e);
			if (this.p000261.p00060a != null)
			{
				if (!this.m000a9e(c00039e) && !this.f0013e4)
				{
					this.p000261.p00060a.m000a49(p0);
				}
				this.f0013e2 = false;
				return;
			}
			this.p000287.m000742();
			this.m000a9f(p0);
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000C1CC0 File Offset: 0x000BFEC0
		private bool m000a9e(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f001434:
				this.f0013e4 = true;
				return true;
			case enum00039f.f001435:
				this.f0013e4 = false;
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000C1CFC File Offset: 0x000BFEFC
		private void m000a9f(c000389 p0)
		{
			if (this.f0013e3)
			{
				this.m000aa2();
				return;
			}
			this.m000aa0(p0);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000C1D14 File Offset: 0x000BFF14
		private void m000aa0(c000389 p0)
		{
			this.m000aa1();
			if (!this.f0013e4)
			{
				this.p000261.p00060a.m000a4d(p0);
			}
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000C1D38 File Offset: 0x000BFF38
		private void m000aa1()
		{
			if (!this.f0013e4)
			{
				this.p000261.p00060a.m000a4b();
			}
			this.p000287.m000152(null);
			if (this.f0013e3 && !this.f0013e4)
			{
				this.p000261.p00060a.m000a4d(c000396.f0013e6);
			}
			this.f0013e2 = false;
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000C1D98 File Offset: 0x000BFF98
		internal void m000aa2()
		{
			int i = 1;
			while (i > 0)
			{
				this.f0013e1.m000a82();
				switch (this.f0013e1.p000285.p00027e)
				{
				case enum000381.f0013b9:
				case enum000381.f0013bc:
					break;
				case enum000381.f0013ba:
					i++;
					break;
				case enum000381.f0013bb:
					i--;
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unexpected token type."));
				}
			}
			this.f0013e2 = false;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000C1E08 File Offset: 0x000C0008
		private void m000aa3()
		{
			this.f0013e5.m0000c3(enum000381.f0013bc);
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000C1E18 File Offset: 0x000C0018
		private void m000aa4()
		{
			if (this.f0013e5.p000284 > 0)
			{
				this.p000261.p00060a.m000a4e(this.f0013e5);
				this.m000aa3();
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000C1E44 File Offset: 0x000C0044
		private static bool m000aa5(string p0)
		{
			return p0 != null && (p0 == "\\pntext" || p0 == "\\listtext" || p0 == "\\nonshppict" || p0 == "\\nonesttables" || p0 == "\\shprslt");
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000C1E9C File Offset: 0x000C009C
		private static void m000aa6(Document p0)
		{
			c0001d1 p = p0.p000619;
			p.f0009d6 = true;
			p.f0009a8 = true;
			p.f0009a9 = true;
			p.f0009d5 = true;
			p.f0009fa = false;
			CompatibilityOptions f0009f = p.f0009f2;
			f0009f.AlignTablesRowByRow = true;
			f0009f.GrowAutofit = true;
			f0009f.LayoutTableRowsApart = true;
			f0009f.BalanceSingleByteDoubleByteWidth = true;
			f0009f.DoNotWrapTextWithPunct = true;
			f0009f.DoNotBreakWrappedTables = true;
			f0009f.DoNotUseEastAsianBreakRules = true;
			f0009f.DoNotUseHTMLParagraphAutoSpacing = true;
			f0009f.ForgetLastTabAlignment = true;
			f0009f.p0002d1 = true;
			f0009f.p0002d2 = true;
			f0009f.LayoutRawTableWidth = true;
			f0009f.SelectFldWithFirstOrLastChar = true;
			f0009f.p0002d5 = true;
			f0009f.p0002d4 = true;
			f0009f.DoNotLeaveBackslashAlone = true;
			f0009f.DoNotExpandShiftReturn = true;
			f0009f.DoNotSnapToGridInCell = true;
			f0009f.SpaceForUL = true;
			f0009f.AdjustLineHeightInTable = true;
			f0009f.UlTrailSpace = true;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x000C1F70 File Offset: 0x000C0170
		private bool p000278
		{
			get
			{
				return this.p000261.p00060a.p000278;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060023E7 RID: 9191 RVA: 0x000C1F84 File Offset: 0x000C0184
		private c00039c p000261
		{
			get
			{
				return this.p000287.p000261;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060023E8 RID: 9192 RVA: 0x000C1F94 File Offset: 0x000C0194
		private c000380 p000287
		{
			get
			{
				return this.f000129.p000287;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x000C1FA4 File Offset: 0x000C01A4
		internal c000395 p000275
		{
			get
			{
				return this.f000129;
			}
		}

		// Token: 0x04001E2E RID: 7726
		private readonly c000395 f000129;

		// Token: 0x04001E2F RID: 7727
		private readonly c00038b f0013e1;

		// Token: 0x04001E30 RID: 7728
		private bool f0013e2;

		// Token: 0x04001E31 RID: 7729
		private bool f0013e3;

		// Token: 0x04001E32 RID: 7730
		private bool f0013e4;

		// Token: 0x04001E33 RID: 7731
		private readonly c000389 f0013e5 = new c000389(enum000381.f0013bc);

		// Token: 0x04001E34 RID: 7732
		private static readonly c000389 f0013e6 = new c000389(enum000381.f0013b9);
	}
}
