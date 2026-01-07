using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E5 RID: 997
	internal class c00038c : c00038a
	{
		// Token: 0x0600236C RID: 9068 RVA: 0x000BFB24 File Offset: 0x000BDD24
		internal c00038c(Stream stream) : base(stream)
		{
			this.m000a92(1252);
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000BFB38 File Offset: 0x000BDD38
		internal void m000a92(int p0)
		{
			if (p0 != this.f0013d4)
			{
				this.f0013d5 = Encoding.GetEncoding(p0);
				this.f0013d4 = p0;
			}
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x000BFB58 File Offset: 0x000BDD58
		internal override void m000a82()
		{
			base.m000a82();
			enum000381 p00027e = base.p000285.p00027e;
			if (p00027e == enum000381.f0013b9)
			{
				this.m000a93();
				return;
			}
			if (p00027e != enum000381.f0013bc)
			{
				return;
			}
			base.p000285.m000a7d(this.f0013d5);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000BFB98 File Offset: 0x000BDD98
		private void m000a93()
		{
			string key;
			switch (key = base.p000285.m000a76())
			{
			case "\\u":
				base.p000285.m000a7b((char)base.p000285.m000a81());
				return;
			case "\\page":
				this.m000a94('\f');
				return;
			case "\\column":
				this.m000a94('\u000e');
				return;
			case "\\line":
				this.m000a94('\v');
				return;
			case "\\tab":
				this.m000a94('\t');
				return;
			case "\\emdash":
				this.m000a94('—');
				return;
			case "\\endash":
				this.m000a94('–');
				return;
			case "\\emspace":
				this.m000a94('\u2003');
				return;
			case "\\enspace":
				this.m000a94('\u2002');
				return;
			case "\\qmspace":
				this.m000a94('\u2005');
				return;
			case "\\bullet":
				this.m000a94('•');
				return;
			case "\\lquote":
				this.m000a94('‘');
				return;
			case "\\rquote":
				this.m000a94('’');
				return;
			case "\\ldblquote":
				this.m000a94('“');
				return;
			case "\\rdblquote":
				this.m000a94('”');
				return;
			case "\\'":
				break;
			case "\\~":
				this.m000a94('\u00a0');
				return;
			case "\\-":
				this.m000a94('\u001f');
				return;
			case "\\_":
				this.m000a94('\u001e');
				return;
			case "\\\\":
				this.m000a94('\\');
				return;
			case "\\{":
				this.m000a94('{');
				return;
			case "\\}":
				this.m000a94('}');
				return;
			case "\\ltrmark":
				this.m000a94('‎');
				return;
			case "\\rtlmark":
				this.m000a94('‏');
				return;
			case "\\zwbo":
				this.m000a94('‌');
				return;
			case "\\zwnbo":
				this.m000a94('‍');
				return;
			case "\\zwj":
				this.m000a94('﻿');
				return;
			case "\\zwnj":
				this.m000a94('​');
				return;
			case "\\chdate":
				this.m000a94('\u001e');
				return;
			case "\\chdpl":
				this.m000a94('\'');
				return;
			case "\\chdpa":
				this.m000a94('\n');
				return;
			case "\\chtime":
				this.m000a94('\v');
				return;
			case "\\chpgn":
				this.m000a94('\0');
				return;
			case "\\sectnum":
				this.m000a94('\f');
				return;
			case "\\chftn":
				this.m000a94('\u0002');
				return;
			case "\\chatn":
				this.m000a94('\u0005');
				return;
			case "\\chftnsep":
				this.m000a94('\u0003');
				return;
			case "\\chftnsepc":
				this.m000a94('\u0004');
				break;

				return;
			}
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000BFFF4 File Offset: 0x000BE1F4
		private void m000a94(char p0)
		{
			base.p000285.m000a7b(p0);
		}

		// Token: 0x04001DFD RID: 7677
		private int f0013d4;

		// Token: 0x04001DFE RID: 7678
		private Encoding f0013d5;
	}
}
