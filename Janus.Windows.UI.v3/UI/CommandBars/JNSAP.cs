using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000D2 RID: 210
	internal class JNSAP
	{
		// Token: 0x0600189A RID: 6298 RVA: 0x0009E0BC File Offset: 0x0009C2BC
		internal JNSAP()
		{
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0009E174 File Offset: 0x0009C374
		public void a(VisualStyle A_1)
		{
			this.a(A_1, null);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0009E180 File Offset: 0x0009C380
		public void a(VisualStyle A_1, JanusColorScheme A_2)
		{
			Color color = JNSBD.a(ColorName.Control, A_2);
			Color a_ = JNSBD.a(ColorName.Window, A_2);
			Color color2 = JNSBD.a(ColorName.Highlight, A_2);
			Color a_2 = JNSBD.a(ColorName.ControlDark, A_2);
			Color a_3 = ControlPaint.DarkDark(color);
			this.a = Color.Empty;
			this.b = Color.Empty;
			this.c = Color.Empty;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.g = Color.Empty;
			this.h = Color.Empty;
			this.i = Color.Empty;
			this.j = Color.Empty;
			this.k = Color.Empty;
			this.l = Color.Empty;
			this.m = Color.Empty;
			this.n = Color.Empty;
			this.o = Color.Empty;
			switch (A_1)
			{
			case VisualStyle.OfficeXP:
				this.k = color;
				this.i = JNSBD.a(color, a_, 0.15f);
				this.g = JNSBD.a(color, a_3, 0.95f);
				this.e = JNSBD.a(color, a_, 0.85f);
				this.a = JNSBD.a(color, a_, 0.85f);
				break;
			case VisualStyle.Standard:
				this.g = JNSBD.a(color, a_, 0.6f);
				this.a = color;
				this.i = color;
				this.k = color;
				this.e = color;
				break;
			case VisualStyle.VS2005:
			case VisualStyle.Office2003:
				this.k = color;
				this.l = JNSBD.a(color, a_, 0.2f);
				this.a = JNSBD.a(color, a_, 0.25f);
				this.b = color;
				this.i = JNSBD.a(color, a_, 0.23f);
				this.e = JNSBD.a(color, a_, 0.15f);
				this.f = JNSBD.a(color, a_, 0.95f);
				this.g = JNSBD.a(color, a_, 0.6f);
				this.h = JNSBD.a(color, a_2, 0.94f);
				break;
			}
			if (A_1 != VisualStyle.Standard)
			{
				Color a_4 = JNSBD.a(color, color2, 0.1f);
				Color color3 = JNSBD.a(a_4, a_, 0.33f);
				float num = (float)(color3.R + color3.G + color3.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					this.m = JNSBD.a(JNSBD.a(a_4, Color.Black, 1f - num2), a_, 0.33f);
				}
				else
				{
					this.m = color3;
				}
				this.o = JNSBD.a(JNSBD.a(color, color2, 0.8f), a_, 0.53f);
				this.n = JNSBD.a(color2, a_, 0.5f);
			}
		}

		// Token: 0x040009AA RID: 2474
		public Color a = Color.Empty;

		// Token: 0x040009AB RID: 2475
		public Color b = Color.Empty;

		// Token: 0x040009AC RID: 2476
		public Color c = Color.Empty;

		// Token: 0x040009AD RID: 2477
		public Color d = Color.Empty;

		// Token: 0x040009AE RID: 2478
		public Color e = Color.Empty;

		// Token: 0x040009AF RID: 2479
		public Color f = Color.Empty;

		// Token: 0x040009B0 RID: 2480
		public Color g = Color.Empty;

		// Token: 0x040009B1 RID: 2481
		public Color h = Color.Empty;

		// Token: 0x040009B2 RID: 2482
		public Color i = Color.Empty;

		// Token: 0x040009B3 RID: 2483
		public Color j = Color.Empty;

		// Token: 0x040009B4 RID: 2484
		public Color k = Color.Empty;

		// Token: 0x040009B5 RID: 2485
		public Color l = Color.Empty;

		// Token: 0x040009B6 RID: 2486
		public Color m = Color.Empty;

		// Token: 0x040009B7 RID: 2487
		public Color n = Color.Empty;

		// Token: 0x040009B8 RID: 2488
		public Color o = Color.Empty;
	}
}
