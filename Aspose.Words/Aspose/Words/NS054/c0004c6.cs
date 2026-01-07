using System;
using System.Collections;
using System.IO;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS037;
using Aspose.Words.NS055;

namespace Aspose.Words.NS054
{
	// Token: 0x0200044E RID: 1102
	internal class c0004c6 : c00029c
	{
		// Token: 0x06002792 RID: 10130 RVA: 0x000DD0C4 File Offset: 0x000DB2C4
		internal c0004c6(Stream stream) : base(stream)
		{
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000DD0E4 File Offset: 0x000DB2E4
		internal c0004c6(string xml, Hashtable namespaces) : base(xml, namespaces)
		{
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000DD104 File Offset: 0x000DB304
		internal string m000c92()
		{
			return base.m00087e("val", null);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000DD114 File Offset: 0x000DB314
		internal int m000c93()
		{
			string p = this.m000c92();
			if (c0001c3.m00064e(p))
			{
				return c000239.m00076c(p);
			}
			return 0;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000DD138 File Offset: 0x000DB338
		internal bool m000c94()
		{
			string p = this.m000c92();
			return !c0001c3.m00064e(p) || c0001b6.m0005f1(p);
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000DD15C File Offset: 0x000DB35C
		internal enum000165 m000c95()
		{
			string p = this.m000c92();
			if (c0001c3.m00064e(p))
			{
				return c0001b6.m0005f2(p);
			}
			return enum000165.f000724;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000DD180 File Offset: 0x000DB380
		internal bool m000c96(bool p0)
		{
			string a;
			if ((a = base.m000545()) != null)
			{
				if (a == "true" || a == "t")
				{
					return true;
				}
				if (a == "false" || a == "f")
				{
					return false;
				}
			}
			return p0;
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000DD1D4 File Offset: 0x000DB3D4
		internal char m000246(c0001fe p0)
		{
			char result = '';
			string text = "Symbol";
			while (base.m000881())
			{
				string p0001e;
				if ((p0001e = base.p0001e3) != null)
				{
					if (!(p0001e == "font"))
					{
						if (p0001e == "char")
						{
							result = (char)c0001b6.m0005f6(base.p000158);
						}
					}
					else
					{
						text = base.p000158;
					}
				}
			}
			p0.p0005a6 = text;
			p0.p0005a8 = text;
			return result;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000DD244 File Offset: 0x000DB444
		internal Border m00058f()
		{
			Border border = new Border();
			while (base.m000881())
			{
				string p0001e;
				switch (p0001e = base.p0001e3)
				{
				case "val":
					border.LineStyle = this.ReadLineStyle();
					break;
				case "sz":
					border.p0002ca = c000239.m00076c(base.p000158);
					break;
				case "space":
					border.p0002cb = c000239.m00076c(base.p000158);
					break;
				case "color":
					border.Color = c0001b6.m0005fa(base.p000158);
					break;
				case "shadow":
					border.Shadow = c0001b6.m0005f1(base.p000158);
					break;
				case "frame":
					border.p0002c6 = c0001b6.m0005f1(base.p000158);
					break;
				case "themeColor":
					border.p0002c7 = base.p000158;
					break;
				case "themeShade":
					border.p0002c8 = base.p000158;
					break;
				case "themeTint":
					border.p0002c9 = base.p000158;
					break;
				}
			}
			return border;
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000DD3D8 File Offset: 0x000DB5D8
		internal Shading m000c97()
		{
			Shading shading = new Shading();
			while (base.m000881())
			{
				string p0001e;
				switch (p0001e = base.p0001e3)
				{
				case "val":
					shading.Texture = c0001b3.m0005ea(base.p000158);
					break;
				case "color":
					shading.ForegroundPatternColor = c0001b6.m0005fa(base.p000158);
					break;
				case "fill":
					shading.BackgroundPatternColor = c0001b6.m0005fa(base.p000158);
					break;
				case "themeColor":
					shading.p0002c7 = base.p000158;
					break;
				case "themeShade":
					shading.p0002c8 = base.p000158;
					break;
				case "themeTint":
					shading.p0002c9 = base.p000158;
					break;
				case "themeFill":
					shading.p000339 = base.p000158;
					break;
				case "themeFillShade":
					shading.p00033a = base.p000158;
					break;
				case "themeFillTint":
					shading.p00033b = base.p000158;
					break;
				}
			}
			return shading;
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000DD560 File Offset: 0x000DB760
		internal int m000c98()
		{
			return this.m000c99().p0004a5;
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000DD570 File Offset: 0x000DB770
		internal c0001b8 m000c99()
		{
			int p = 0;
			enum0001bb p2 = enum0001bb.f0000e3;
			while (base.m000881())
			{
				string p0001e;
				if ((p0001e = base.p0001e3) != null)
				{
					if (!(p0001e == "w"))
					{
						if (p0001e == "type")
						{
							p2 = c0001b3.m0005e8(base.p000158);
						}
					}
					else
					{
						p = c000239.m00076c(base.p000158);
					}
				}
			}
			return c0001b8.m001087(p, p2);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000DD5D4 File Offset: 0x000DB7D4
		protected internal virtual LineStyle ReadLineStyle()
		{
			return LineStyle.None;
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x000DD5D8 File Offset: 0x000DB7D8
		internal StringBuilder p000355
		{
			get
			{
				return this.f001728;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x000DD5E0 File Offset: 0x000DB7E0
		internal Stack p000356
		{
			get
			{
				return this.f0013e9;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x000DD5E8 File Offset: 0x000DB7E8
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x000DD5F0 File Offset: 0x000DB7F0
		internal int p000357
		{
			get
			{
				return this.f001729;
			}
			set
			{
				this.f001729 = value;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x000DD5FC File Offset: 0x000DB7FC
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x000DD604 File Offset: 0x000DB804
		internal c0004d2 p000358
		{
			get
			{
				return this.f0013b2;
			}
			set
			{
				this.f0013b2 = value;
			}
		}

		// Token: 0x040020AB RID: 8363
		internal byte[] f001727;

		// Token: 0x040020AC RID: 8364
		private readonly StringBuilder f001728 = new StringBuilder();

		// Token: 0x040020AD RID: 8365
		private readonly Stack f0013e9 = new Stack();

		// Token: 0x040020AE RID: 8366
		private int f001729;

		// Token: 0x040020AF RID: 8367
		private c0004d2 f0013b2;
	}
}
