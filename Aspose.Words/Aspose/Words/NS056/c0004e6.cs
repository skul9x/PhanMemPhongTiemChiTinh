using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS019;

namespace Aspose.Words.NS056
{
	// Token: 0x0200046F RID: 1135
	internal class c0004e6
	{
		// Token: 0x0600289D RID: 10397 RVA: 0x000DFD04 File Offset: 0x000DDF04
		internal c0004e6(c0004ee target, bool isExportPrettyFormat)
		{
			this.f00094a = target;
			this.f001779 = isExportPrettyFormat;
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x000DFD1C File Offset: 0x000DDF1C
		static c0004e6()
		{
			foreach (c0004e3 c0004e in c0004e6.f001778)
			{
				c0004e6.f00177b.Add(c0004e.p00035a, c0004e);
			}
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x000DFE90 File Offset: 0x000DE090
		internal void m0007c7()
		{
			if (this.f001779)
			{
				this.f00094a.m000006("\r\n");
			}
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x000DFEAC File Offset: 0x000DE0AC
		internal void m000cbe()
		{
			if (this.f001779)
			{
				this.f00094a.m000006("\r\n\r\n");
			}
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x000DFEC8 File Offset: 0x000DE0C8
		internal void m000cbf()
		{
			this.f00094a.m000006(' ');
			this.f00177a = false;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000DFEE0 File Offset: 0x000DE0E0
		internal void m000cc0()
		{
			this.f00094a.m000006(';');
			this.f00177a = false;
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000DFEF8 File Offset: 0x000DE0F8
		internal void m000cc1()
		{
			this.f00094a.m000006('{');
			this.f00177a = false;
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000DFF10 File Offset: 0x000DE110
		internal void m000cc2()
		{
			this.f00094a.m000006('}');
			this.f00177a = false;
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000DFF28 File Offset: 0x000DE128
		internal void m000cc3(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			this.f00094a.m000006(p0);
			this.f00177a = true;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x000DFF48 File Offset: 0x000DE148
		internal void m000cc3(string p0, int p1)
		{
			this.f00094a.m000006(p0);
			this.m000006(p1);
			this.f00177a = true;
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x000DFF64 File Offset: 0x000DE164
		internal void m000cc3(string p0, int p1, int p2)
		{
			this.m000cc3(p0, p1, p2, false);
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x000DFF70 File Offset: 0x000DE170
		internal void m000cc3(string p0, int p1, int p2, bool p3)
		{
			if (p1 == p2)
			{
				return;
			}
			if (p3 && p1 == 0)
			{
				return;
			}
			this.m000cc3(p0, p1);
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x000DFF88 File Offset: 0x000DE188
		internal void m000cc3(string p0, string p1)
		{
			this.f00094a.m000006(p0);
			this.f00094a.m000006(p1);
			this.f00177a = true;
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x000DFFAC File Offset: 0x000DE1AC
		internal void m000a41(string p0, string p1, c0001b8 p2)
		{
			if (!p2.p000442)
			{
				this.m000cc3(p0, p2.p0004a5);
			}
			this.m000cc3(p1, Convert.ToInt32(p2.p00000a));
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x000DFFDC File Offset: 0x000DE1DC
		internal void m000cc4(string p0, bool p1)
		{
			if (p1)
			{
				this.m000cc3(p0);
			}
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x000DFFE8 File Offset: 0x000DE1E8
		internal void m000cc5(string p0, bool p1)
		{
			this.f00094a.m000006(p0);
			if (!p1)
			{
				this.f00094a.m000006('0');
			}
			this.f00177a = true;
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x000E0010 File Offset: 0x000DE210
		internal void m000cc6(string p0, bool p1)
		{
			this.m000cc3(p0, p1 ? "1" : "0");
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x000E0028 File Offset: 0x000DE228
		internal void m000cc7(string p0)
		{
			this.m000cc1();
			this.m000cc3(p0);
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x000E0038 File Offset: 0x000DE238
		internal void m000cc8()
		{
			this.m000cc2();
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x000E0040 File Offset: 0x000DE240
		internal void m000cc9(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			this.m000cc7(p0);
			this.m000ccb(p1);
			this.m000cc8();
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x000E0060 File Offset: 0x000DE260
		internal void m000cca(string p0, string p1)
		{
			if (!c0001c3.m00064e(p1))
			{
				return;
			}
			this.m000cc7(p0);
			this.m000ccb(p1);
			this.m000cc0();
			this.m000cc8();
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000E0088 File Offset: 0x000DE288
		internal void m000006(int p0)
		{
			if (p0 == 0)
			{
				this.f00094a.m000006('0');
				return;
			}
			if (p0 == -2147483648)
			{
				this.f00094a.m000006("-2147483648");
				return;
			}
			if (p0 < 0)
			{
				this.f00094a.m000006('-');
				p0 = -p0;
			}
			this.m0000a9(p0);
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000E00DC File Offset: 0x000DE2DC
		private void m0000a9(int p0)
		{
			if (p0 != 0)
			{
				this.m0000a9(p0 / 10);
				this.f00094a.m000006((char)(48 + p0 % 10));
			}
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000E0100 File Offset: 0x000DE300
		internal void m000006(string p0)
		{
			this.m000cd3();
			this.f00094a.m000006(p0);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000E0114 File Offset: 0x000DE314
		internal void m000ccb(string p0)
		{
			this.m000cd3();
			foreach (char c in p0)
			{
				c0004e3 c0004e = null;
				if (!char.IsLetterOrDigit(c))
				{
					c0004e = c0004e6.m000cd4(c);
				}
				if (c0004e != null)
				{
					this.m000006(c0004e.p00038a);
					if (c0004e.p00038b)
					{
						this.m000cbf();
					}
				}
				else
				{
					this.m000ccc(c);
				}
			}
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000E0178 File Offset: 0x000DE378
		private void m000ccc(char p0)
		{
			this.m000cd3();
			if (p0 < ' ')
			{
				this.m000ccd(p0);
				return;
			}
			if (p0 < '\u0080')
			{
				this.f00094a.m000006(p0);
				return;
			}
			if (p0 < 'Ā')
			{
				this.m000ccd(p0);
				return;
			}
			this.m000cc3("\\u", (int)((short)p0));
			this.m000cbf();
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000E01D0 File Offset: 0x000DE3D0
		internal void m000ccd(char p0)
		{
			this.m000cd3();
			this.f00094a.m000006("\\'");
			this.m000cd2((byte)p0);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000E01F0 File Offset: 0x000DE3F0
		internal void m000cce(byte[] p0)
		{
			this.m000cd3();
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000cd2(p0[i]);
			}
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x000E021C File Offset: 0x000DE41C
		internal void m000ccf(short p0)
		{
			this.m000cd3();
			this.m000cd2((byte)(p0 & 255));
			this.m000cd2((byte)(p0 >> 8 & 255));
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x000E0244 File Offset: 0x000DE444
		internal void m000cd0(int p0)
		{
			this.m000cd3();
			this.m000cd2((byte)(p0 & 255));
			this.m000cd2((byte)(p0 >> 8 & 255));
			this.m000cd2((byte)(p0 >> 16 & 255));
			this.m000cd2((byte)(p0 >> 24 & 255));
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000E0298 File Offset: 0x000DE498
		internal void m000cd1(string p0)
		{
			this.m000cd3();
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000cd2((byte)p0[i]);
			}
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000E02CC File Offset: 0x000DE4CC
		internal void m000cd2(byte p0)
		{
			this.f00094a.m000006(c0004e6.f000915[p0 >> 4 & 15]);
			this.f00094a.m000006(c0004e6.f000915[(int)(p0 & 15)]);
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000E02FC File Offset: 0x000DE4FC
		private void m000cd3()
		{
			if (this.f00177a)
			{
				this.m000cbf();
				this.f00177a = false;
			}
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x000E0314 File Offset: 0x000DE514
		internal void m00019d()
		{
			this.f00094a.m00019d();
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000E0324 File Offset: 0x000DE524
		private static c0004e3 m000cd4(char p0)
		{
			return (c0004e3)c0004e6.f00177b[p0];
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x000E033C File Offset: 0x000DE53C
		// (set) Token: 0x060028C1 RID: 10433 RVA: 0x000E0344 File Offset: 0x000DE544
		internal c0004ee p000138
		{
			get
			{
				return this.f00094a;
			}
			set
			{
				this.f00094a = value;
			}
		}

		// Token: 0x04002123 RID: 8483
		private static readonly c0004e3[] f001778 = new c0004e3[]
		{
			new c0004e3('\\', "\\\\", false),
			new c0004e3('{', "\\{", false),
			new c0004e3('}', "\\}", false),
			new c0004e3('\v', "\\line", true),
			new c0004e3('\u000e', "\\column", true),
			new c0004e3('\f', "\\page", true),
			new c0004e3('\t', "\\tab", true),
			new c0004e3('\u2005', "\\qmspace", true),
			new c0004e3('\u00a0', "\\~", false),
			new c0004e3('\u001f', "\\-", false),
			new c0004e3('\u001e', "\\_", false),
			new c0004e3('\u0005', "\\chatn", true),
			new c0004e3('\u0002', "\\chftn", true),
			new c0004e3('\u0003', "\\chftnsep", true),
			new c0004e3('\u0004', "\\chftnsepc", true),
			new c0004e3('\0', "\\chpgn", true)
		};

		// Token: 0x04002124 RID: 8484
		private c0004ee f00094a;

		// Token: 0x04002125 RID: 8485
		private readonly bool f001779;

		// Token: 0x04002126 RID: 8486
		private bool f00177a;

		// Token: 0x04002127 RID: 8487
		private static readonly Hashtable f00177b = new Hashtable();

		// Token: 0x04002128 RID: 8488
		private static readonly char[] f000915 = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'a',
			'b',
			'c',
			'd',
			'e',
			'f'
		};
	}
}
