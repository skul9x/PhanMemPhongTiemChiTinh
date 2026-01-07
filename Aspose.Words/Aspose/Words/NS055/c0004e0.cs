using System;
using System.Collections;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS055
{
	// Token: 0x02000467 RID: 1127
	internal class c0004e0
	{
		// Token: 0x0600286D RID: 10349 RVA: 0x000DEEA0 File Offset: 0x000DD0A0
		internal c0004e0()
		{
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000DEECC File Offset: 0x000DD0CC
		static c0004e0()
		{
			c0001b7.m0005ff(new object[]
			{
				'p',
				enum0001fb.f0008eb,
				'b',
				enum0001fb.f000ab7,
				'h',
				enum0001fb.f000ab8,
				'r',
				enum0001fb.f000ab9,
				't',
				enum0001fb.f000aba,
				'u',
				enum0001fb.f000abb
			}, c0004e0.f000767, c0004e0.f000768);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000DEF7C File Offset: 0x000DD17C
		internal static string m000c9b(OleFormat p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" LINK {0} {1} {2} ", p0.ProgId, c00007f.m00013b(p0.SourceFullName), c00007f.m00013b(p0.SourceItem));
			if (p0.AutoUpdate)
			{
				stringBuilder.Append("\\a ");
			}
			if (p0.p0002ea != 0)
			{
				stringBuilder.AppendFormat("\\f {0} ", p0.p0002ea);
			}
			stringBuilder.AppendFormat("\\{0} ", c0004e0.m000cad(p0.p0002e9));
			return stringBuilder.ToString();
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000DF00C File Offset: 0x000DD20C
		internal static c0004e0 m000171(string p0)
		{
			c0004e0 c0004e = new c0004e0();
			c0004d6 c0004d = new c0004d6(p0);
			c0004e.p00035d = c0004d.m000ca5();
			c0004e.p000386 = c00007f.m00013a(c0004d.m000ca5());
			c0004d.m000ca3();
			if (!c0004d.p000381 && !c0004d.p000382)
			{
				c0004e.p000388 = c00007f.m00013a(c0004d.m000ca4());
				c0004d.m000ca3();
			}
			while (!c0004d.p000381)
			{
				if (c0004d.p000382)
				{
					char c = c0004d.m000ca6();
					if (c != '*')
					{
						switch (c)
						{
						case 'a':
							c0004e.p000389 = true;
							goto IL_FC;
						case 'b':
						case 'h':
							break;
						case 'c':
						case 'd':
						case 'e':
						case 'g':
							goto IL_FC;
						case 'f':
						{
							int p0002ea;
							if (c0001c3.m000657(c0004d.m000ca5(), out p0002ea))
							{
								c0004e.p0002ea = p0002ea;
								goto IL_FC;
							}
							goto IL_FC;
						}
						default:
							switch (c)
							{
							case 'p':
							case 'r':
							case 't':
							case 'u':
								break;
							case 'q':
							case 's':
								goto IL_FC;
							default:
								goto IL_FC;
							}
							break;
						}
						c0004e.p0002e9 = c0004e0.m000cac(c0004d.m000ca6());
					}
				}
				IL_FC:
				c0004d.m000ca3();
			}
			return c0004e;
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000DF128 File Offset: 0x000DD328
		internal static enum0001fb m000cac(char p0)
		{
			return (enum0001fb)c0001b7.m000600(c0004e0.f000767, p0, enum0001fb.f0008eb);
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x000DF148 File Offset: 0x000DD348
		internal static char m000cad(enum0001fb p0)
		{
			return (char)c0001b7.m000600(c0004e0.f000768, p0, 'p');
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x000DF168 File Offset: 0x000DD368
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x000DF170 File Offset: 0x000DD370
		internal string p00035d
		{
			get
			{
				return this.f00172c;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00172c = value;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x000DF184 File Offset: 0x000DD384
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x000DF18C File Offset: 0x000DD38C
		internal string p000386
		{
			get
			{
				return this.f001754;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001754 = value;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x000DF1A0 File Offset: 0x000DD3A0
		// (set) Token: 0x06002878 RID: 10360 RVA: 0x000DF1A8 File Offset: 0x000DD3A8
		internal string p000388
		{
			get
			{
				return this.f001756;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001756 = value;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x000DF1BC File Offset: 0x000DD3BC
		// (set) Token: 0x0600287A RID: 10362 RVA: 0x000DF1C4 File Offset: 0x000DD3C4
		internal bool p000389
		{
			get
			{
				return this.f001757;
			}
			set
			{
				this.f001757 = value;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x000DF1D0 File Offset: 0x000DD3D0
		// (set) Token: 0x0600287C RID: 10364 RVA: 0x000DF1D8 File Offset: 0x000DD3D8
		internal int p0002ea
		{
			get
			{
				return this.f001758;
			}
			set
			{
				this.f001758 = value;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x000DF1E4 File Offset: 0x000DD3E4
		// (set) Token: 0x0600287E RID: 10366 RVA: 0x000DF1EC File Offset: 0x000DD3EC
		internal enum0001fb p0002e9
		{
			get
			{
				return this.f001759;
			}
			set
			{
				this.f001759 = value;
			}
		}

		// Token: 0x040020ED RID: 8429
		private string f00172c = string.Empty;

		// Token: 0x040020EE RID: 8430
		private string f001754 = string.Empty;

		// Token: 0x040020EF RID: 8431
		private string f001756 = string.Empty;

		// Token: 0x040020F0 RID: 8432
		private bool f001757;

		// Token: 0x040020F1 RID: 8433
		private int f001758;

		// Token: 0x040020F2 RID: 8434
		private enum0001fb f001759;

		// Token: 0x040020F3 RID: 8435
		private static Hashtable f000767 = new Hashtable();

		// Token: 0x040020F4 RID: 8436
		private static Hashtable f000768 = new Hashtable();
	}
}
