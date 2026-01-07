using System;
using Aspose.Words.NS013;
using Aspose.Words.NS037;

namespace Aspose.Words.NS056
{
	// Token: 0x02000482 RID: 1154
	internal class c0004f9
	{
		// Token: 0x0600298D RID: 10637 RVA: 0x000E8DE4 File Offset: 0x000E6FE4
		internal void m000006(c0004f0 p0)
		{
			this.f000129 = p0;
			this.f001793 = new c0004ed(p0);
			this.f001789 = new c0004f2(p0);
			this.f000129.p000277.m0007c7();
			this.f000129.p000277.m000cc7("\\stylesheet");
			StyleCollection styles = p0.p00001f.Styles;
			for (int i = 0; i < styles.Count; i++)
			{
				Style style = styles[i];
				if (style.Type != StyleType.List && style.p0002ee != 12 && style.p0002ee != 11)
				{
					this.f000129.p000277.m0007c7();
					this.f000129.p000277.m000cc1();
					this.f000129.p000277.m000cc3(c0004f9.m000d2a(style.Type), style.p0002ee);
					if (style.Type == StyleType.Character)
					{
						this.f000129.p000277.m000cc3("\\additive");
					}
					if (style.p00033c != 4095)
					{
						this.f000129.p000277.m000cc3("\\sbasedon", style.p00033c);
					}
					if (style.Type == StyleType.Paragraph && style.p00033d != 4095)
					{
						this.f000129.p000277.m000cc3("\\snext", style.p00033d);
					}
					if (style.p000340)
					{
						this.f000129.p000277.m000cc3("\\sautoupd");
					}
					if (style.p000341)
					{
						this.f000129.p000277.m000cc3("\\shidden");
					}
					if (style.p00033e != 4095)
					{
						this.f000129.p000277.m000cc3("\\slink", style.p00033e);
					}
					if (style.p0001d1)
					{
						this.f000129.p000277.m000cc3("\\slocked");
					}
					if (style.p000344)
					{
						this.f000129.p000277.m000cc3("\\spersonal");
					}
					if (style.p000342)
					{
						this.f000129.p000277.m000cc3("\\scompose");
					}
					if (style.p000343)
					{
						this.f000129.p000277.m000cc3("\\sreply");
					}
					if (style.p00033f != 0)
					{
						this.f000129.p000277.m000cc3("\\styrsid", style.p00033f);
					}
					if (style.p0001d3)
					{
						this.f000129.p000277.m000cc3("\\ssemihidden");
					}
					if (style.p0001d2)
					{
						this.f000129.p000277.m000cc3("\\sqformat");
					}
					if (style.p0001d4 != 99)
					{
						this.f000129.p000277.m000cc3("\\spriority", style.p0001d4);
					}
					if (style.p0001d5)
					{
						this.f000129.p000277.m000cc3("\\sunhideused");
					}
					switch (style.Type)
					{
					case StyleType.Paragraph:
						this.m000b3f(style);
						break;
					case StyleType.Character:
						this.m000d29(style);
						break;
					case StyleType.Table:
						this.m000b43(style);
						break;
					default:
						throw new InvalidOperationException(string.Intern("Unexpected style type."));
					}
					this.f000129.p000277.m000ccb(c0001b3.m0005e3(style.StyleIdentifier, style.Name));
					string p = style.Styles.m000c6a(style, false);
					if (c0001c3.m00064e(p))
					{
						this.f000129.p000277.m000ccb(",");
						this.f000129.p000277.m000ccb(p);
					}
					this.f000129.p000277.m000cc0();
					this.f000129.p000277.m000cc2();
				}
			}
			this.f000129.p000277.m000cc8();
			this.f000129.p000277.m0007c7();
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000E91A0 File Offset: 0x000E73A0
		private void m000d29(Style p0)
		{
			this.f001789.m000006(p0.m000875(), false, false);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000E91B8 File Offset: 0x000E73B8
		private void m000b3f(Style p0)
		{
			this.f001793.m000006(p0.m000c26(), false, false);
			this.f001789.m000006(p0.m000875(), false, false);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000E91E0 File Offset: 0x000E73E0
		private void m000b43(Style p0)
		{
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000E91E4 File Offset: 0x000E73E4
		private static string m000d2a(StyleType p0)
		{
			switch (p0)
			{
			case StyleType.Paragraph:
				return "\\s";
			case StyleType.Character:
				return "\\*\\cs";
			case StyleType.Table:
				return "\\*\\ts";
			default:
				throw new InvalidOperationException(string.Intern("Unexpected style type."));
			}
		}

		// Token: 0x04002178 RID: 8568
		private c0004f0 f000129;

		// Token: 0x04002179 RID: 8569
		private c0004ed f001793;

		// Token: 0x0400217A RID: 8570
		private c0004f2 f001789;
	}
}
