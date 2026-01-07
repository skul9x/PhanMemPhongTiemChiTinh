using System;
using System.Drawing;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000247 RID: 583
	internal class c00016f
	{
		// Token: 0x060013C9 RID: 5065 RVA: 0x00050910 File Offset: 0x0004EB10
		internal static c00016f m00049a(c00016f p0, string p1)
		{
			if (p0 == null)
			{
				p0 = new c00016f();
			}
			if (p1 == "none")
			{
				p0.p0000e7 = LineStyle.None;
			}
			else
			{
				string[] array = p1.Split(new char[]
				{
					' '
				});
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					string a = text.Substring(text.Length - 2, 2);
					if (text.StartsWith("#"))
					{
						p0.p0000e8 = c000158.m000421(text);
					}
					else if (a == "cm" || a == "in" || a == "mm" || a == "pt")
					{
						p0.p0000e6 = c000158.m000405(text);
					}
					else if (p0.p0000e7 == LineStyle.None)
					{
						p0.p0000e7 = c000159.m000443(text);
					}
				}
			}
			return p0;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x000509F8 File Offset: 0x0004EBF8
		internal static Border m00049b(c00016f p0, double p1)
		{
			Border border = new Border();
			if (p0 != null)
			{
				border.LineStyle = p0.p0000e7;
				border.Color = p0.p0000e8;
				border.p0002ca = (int)Math.Round(p0.p0000e6 * 8.0);
			}
			border.p0002cb = (int)Math.Round((p1 > 31.0) ? 31.0 : p1);
			return border;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00050A68 File Offset: 0x0004EC68
		internal static Border m00049b(c00016f p0)
		{
			return c00016f.m00049b(p0, 0.0);
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x00050A7C File Offset: 0x0004EC7C
		// (set) Token: 0x060013CD RID: 5069 RVA: 0x00050A84 File Offset: 0x0004EC84
		internal double p0000e6
		{
			get
			{
				return this.f00072d;
			}
			set
			{
				this.f00072d = value;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x00050A90 File Offset: 0x0004EC90
		// (set) Token: 0x060013CF RID: 5071 RVA: 0x00050A98 File Offset: 0x0004EC98
		internal LineStyle p0000e7
		{
			get
			{
				return this.f00072e;
			}
			set
			{
				this.f00072e = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x00050AA4 File Offset: 0x0004ECA4
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x00050AAC File Offset: 0x0004ECAC
		internal Color p0000e8
		{
			get
			{
				return this.f000105;
			}
			set
			{
				this.f000105 = value;
			}
		}

		// Token: 0x040014A7 RID: 5287
		private const int f00072c = 31;

		// Token: 0x040014A8 RID: 5288
		private double f00072d;

		// Token: 0x040014A9 RID: 5289
		private LineStyle f00072e;

		// Token: 0x040014AA RID: 5290
		private Color f000105;
	}
}
