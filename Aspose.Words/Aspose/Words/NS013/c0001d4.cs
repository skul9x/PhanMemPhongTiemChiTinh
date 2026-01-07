using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS050;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B6 RID: 438
	internal class c0001d4
	{
		// Token: 0x0600100E RID: 4110 RVA: 0x0003D17C File Offset: 0x0003B37C
		public c0001d4(string name, float sizeInPoints, FontStyle style)
		{
			this.f000a0a = new c0003c7(new Font(name, sizeInPoints, style));
			FontFamily fontFamily = this.f000a0a.p00029d.FontFamily;
			float num = (float)fontFamily.GetEmHeight(style);
			float num2 = num / sizeInPoints;
			this.f000a0b = (float)fontFamily.GetLineSpacing(style) / num2;
			this.f000a0c = (float)fontFamily.GetCellAscent(style) / num2;
			this.f000a0d = (float)fontFamily.GetCellDescent(style) / num2;
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0003D1FC File Offset: 0x0003B3FC
		public static float m000693(string p0, FontStyle p1, float p2, float p3)
		{
			FontFamily fontFamily = new FontFamily(p0);
			float num = (float)fontFamily.GetEmHeight(p1);
			float num2 = (float)fontFamily.GetLineSpacing(p1);
			return num2 * (p2 / num) * p3;
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0003D22C File Offset: 0x0003B42C
		public string p0000a1
		{
			get
			{
				return this.f000a0a.p00029d.Name;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x0003D240 File Offset: 0x0003B440
		public float p00013c
		{
			get
			{
				return this.f000a0a.p00029d.Size;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0003D254 File Offset: 0x0003B454
		public FontStyle p0000ce
		{
			get
			{
				return this.f000a0a.p00029d.Style;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x0003D268 File Offset: 0x0003B468
		public bool p00013d
		{
			get
			{
				return (this.p0000ce & FontStyle.Bold) != FontStyle.Regular;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0003D278 File Offset: 0x0003B478
		public bool p00013e
		{
			get
			{
				return (this.p0000ce & FontStyle.Italic) != FontStyle.Regular;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x0003D288 File Offset: 0x0003B488
		public float p00013f
		{
			get
			{
				return this.f000a0b;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0003D290 File Offset: 0x0003B490
		public float p000140
		{
			get
			{
				return this.f000a0c;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x0003D298 File Offset: 0x0003B498
		public float p000141
		{
			get
			{
				return this.f000a0d;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0003D2A0 File Offset: 0x0003B4A0
		public Font p000142
		{
			get
			{
				return this.f000a0a.p00029d;
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0003D2B0 File Offset: 0x0003B4B0
		public static c0001d4 m000694(string p0, float p1, FontStyle p2)
		{
			int num = c0001d4.m000695(p0, p1, p2);
			c0001d4 c0001d;
			lock (c0001d4.f000a0e.SyncRoot)
			{
				c0001d = (c0001d4)c0001d4.f000a0e[num];
			}
			if (c0001d == null)
			{
				lock (c0001d4.f000a0e.SyncRoot)
				{
					c0001d = (c0001d4)c0001d4.f000a0e[num];
					if (c0001d == null)
					{
						c0001d = new c0001d4(p0, p1, p2);
						c0001d4.f000a0e[num] = c0001d;
					}
				}
			}
			return c0001d;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0003D364 File Offset: 0x0003B564
		public static c0001d4 m000694(string p0, float p1, bool p2, bool p3)
		{
			FontStyle fontStyle = FontStyle.Regular;
			if (p2)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (p3)
			{
				fontStyle |= FontStyle.Italic;
			}
			return c0001d4.m000694(p0, p1, fontStyle);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0003D38C File Offset: 0x0003B58C
		private static int m000695(string p0, float p1, FontStyle p2)
		{
			return p0.GetHashCode() ^ p1.GetHashCode() ^ (int)p2;
		}

		// Token: 0x04000ED4 RID: 3796
		private readonly c0003c7 f000a0a;

		// Token: 0x04000ED5 RID: 3797
		private readonly float f000a0b;

		// Token: 0x04000ED6 RID: 3798
		private readonly float f000a0c;

		// Token: 0x04000ED7 RID: 3799
		private readonly float f000a0d;

		// Token: 0x04000ED8 RID: 3800
		private static readonly Hashtable f000a0e = new Hashtable();
	}
}
