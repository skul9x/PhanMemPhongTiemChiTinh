using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200003E RID: 62
	public class TextPath
	{
		// Token: 0x0600044F RID: 1103 RVA: 0x0000AE38 File Offset: 0x00009038
		internal TextPath(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000AE48 File Offset: 0x00009048
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000AE5C File Offset: 0x0000905C
		public bool On
		{
			get
			{
				return (bool)this.m0006a1(241);
			}
			set
			{
				this.m0006a2(241, value);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000AE70 File Offset: 0x00009070
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0000AE84 File Offset: 0x00009084
		public bool FitPath
		{
			get
			{
				return (bool)this.m0006a1(247);
			}
			set
			{
				this.m0006a2(247, value);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000AE98 File Offset: 0x00009098
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0000AEAC File Offset: 0x000090AC
		public bool FitShape
		{
			get
			{
				return (bool)this.m0006a1(245);
			}
			set
			{
				this.m0006a2(245, value);
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000AEC0 File Offset: 0x000090C0
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0000AED4 File Offset: 0x000090D4
		public string FontFamily
		{
			get
			{
				return (string)this.m0006a1(197);
			}
			set
			{
				this.m0006a2(197, value);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000AEE4 File Offset: 0x000090E4
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0000AEFC File Offset: 0x000090FC
		public double Size
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(195));
			}
			set
			{
				this.m0006a2(195, c00026e.m000812(value));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000AF14 File Offset: 0x00009114
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0000AF28 File Offset: 0x00009128
		public bool Bold
		{
			get
			{
				return (bool)this.m0006a1(250);
			}
			set
			{
				this.m0006a2(250, value);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000AF3C File Offset: 0x0000913C
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0000AF50 File Offset: 0x00009150
		public bool Italic
		{
			get
			{
				return (bool)this.m0006a1(251);
			}
			set
			{
				this.m0006a2(251, value);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000AF64 File Offset: 0x00009164
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000AF78 File Offset: 0x00009178
		public bool SmallCaps
		{
			get
			{
				return (bool)this.m0006a1(254);
			}
			set
			{
				this.m0006a2(254, value);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000AF8C File Offset: 0x0000918C
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0000AFA0 File Offset: 0x000091A0
		public bool RotateLetters
		{
			get
			{
				return (bool)this.m0006a1(242);
			}
			set
			{
				this.m0006a2(242, value);
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000AFB4 File Offset: 0x000091B4
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0000AFC8 File Offset: 0x000091C8
		public bool Trim
		{
			get
			{
				return (bool)this.m0006a1(246);
			}
			set
			{
				this.m0006a2(246, value);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000AFDC File Offset: 0x000091DC
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public bool Kerning
		{
			get
			{
				return (bool)this.m0006a1(243);
			}
			set
			{
				this.m0006a2(243, value);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0000B004 File Offset: 0x00009204
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0000B018 File Offset: 0x00009218
		public bool Shadow
		{
			get
			{
				return (bool)this.m0006a1(253);
			}
			set
			{
				this.m0006a2(253, value);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000B02C File Offset: 0x0000922C
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0000B040 File Offset: 0x00009240
		public bool Underline
		{
			get
			{
				return (bool)this.m0006a1(252);
			}
			set
			{
				this.m0006a2(252, value);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0000B054 File Offset: 0x00009254
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0000B068 File Offset: 0x00009268
		public bool StrikeThrough
		{
			get
			{
				return (bool)this.m0006a1(255);
			}
			set
			{
				this.m0006a2(255, value);
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0000B07C File Offset: 0x0000927C
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x0000B090 File Offset: 0x00009290
		public bool SameLetterHeights
		{
			get
			{
				return (bool)this.m0006a1(248);
			}
			set
			{
				this.m0006a2(248, value);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000B0A4 File Offset: 0x000092A4
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0000B0B8 File Offset: 0x000092B8
		public string Text
		{
			get
			{
				return (string)this.m0006a1(192);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m0006a2(192, value);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000B0D4 File Offset: 0x000092D4
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0000B0E8 File Offset: 0x000092E8
		public TextPathAlignment TextPathAlignment
		{
			get
			{
				return (TextPathAlignment)this.m0006a1(194);
			}
			set
			{
				this.m0006a2(194, value);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000B0FC File Offset: 0x000092FC
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000B110 File Offset: 0x00009310
		public bool ReverseRows
		{
			get
			{
				return (bool)this.m0006a1(240);
			}
			set
			{
				this.m0006a2(240, value);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000B124 File Offset: 0x00009324
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000B13C File Offset: 0x0000933C
		public double Spacing
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(196));
			}
			set
			{
				this.m0006a2(196, c00026e.m000812(value));
				this.m0006a2(244, true);
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000B168 File Offset: 0x00009368
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0000B17C File Offset: 0x0000937C
		public bool XScale
		{
			get
			{
				return (bool)this.m0006a1(249);
			}
			set
			{
				this.m0006a2(249, value);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000B190 File Offset: 0x00009390
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000B1A0 File Offset: 0x000093A0
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x04000282 RID: 642
		private readonly i00019a f000a4c;
	}
}
