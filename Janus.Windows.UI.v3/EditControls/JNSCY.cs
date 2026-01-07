using System;
using System.Drawing;
using Janus.Windows.Common;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000D6 RID: 214
	internal class JNSCY
	{
		// Token: 0x060018D0 RID: 6352 RVA: 0x0009FFFC File Offset: 0x0009E1FC
		public void a(Janus.Windows.UI.VisualStyle A_1, JanusColorScheme A_2)
		{
			this.a = Color.Empty;
			this.b = Color.Empty;
			this.c = Color.Empty;
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.g = Color.Empty;
			Color a_ = JNSBD.a(ColorName.Control, A_2);
			Color a_2 = JNSBD.a(ColorName.Window, A_2);
			Color color = JNSBD.a(ColorName.Highlight, A_2);
			switch (A_1)
			{
			case Janus.Windows.UI.VisualStyle.OfficeXP:
				this.a = JNSBD.a(a_, a_2, 0.85f);
				break;
			case Janus.Windows.UI.VisualStyle.Standard:
				this.a = a_;
				break;
			case Janus.Windows.UI.VisualStyle.VS2005:
			case Janus.Windows.UI.VisualStyle.Office2003:
				this.a = JNSBD.a(a_, a_2, 0.25f);
				this.b = a_;
				this.g = JNSBD.a(ColorName.DisabledColor, A_2);
				break;
			}
			this.f = JNSBD.a(ColorName.GrayText, A_2);
			if (A_1 != Janus.Windows.UI.VisualStyle.Standard)
			{
				Color a_3 = JNSBD.a(a_, color, 0.1f);
				Color color2 = JNSBD.a(a_3, a_2, 0.33f);
				float num = (float)(color2.R + color2.G + color2.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					this.c = JNSBD.a(JNSBD.a(a_3, Color.Black, 1f - num2), a_2, 0.33f);
				}
				else
				{
					this.c = color2;
				}
				this.e = JNSBD.a(JNSBD.a(a_, color, 0.8f), a_2, 0.53f);
				this.d = JNSBD.a(color, a_2, 0.5f);
			}
		}

		// Token: 0x040009CB RID: 2507
		public Color a = Color.Empty;

		// Token: 0x040009CC RID: 2508
		public Color b = Color.Empty;

		// Token: 0x040009CD RID: 2509
		public Color c = Color.Empty;

		// Token: 0x040009CE RID: 2510
		public Color d = Color.Empty;

		// Token: 0x040009CF RID: 2511
		public Color e = Color.Empty;

		// Token: 0x040009D0 RID: 2512
		public Color f = Color.Empty;

		// Token: 0x040009D1 RID: 2513
		public Color g = Color.Empty;
	}
}
