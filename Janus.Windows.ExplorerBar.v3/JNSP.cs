using System;
using System.Drawing;
using Janus.Windows.Common;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000007 RID: 7
	internal class JNSP
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000EAD7 File Offset: 0x0000CCD7
		internal JNSP(VisualStyle visualStyle) : this(visualStyle, Office2007ColorScheme.Default, Color.Empty)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000EAE8 File Offset: 0x0000CCE8
		internal JNSP(VisualStyle visualStyle, Office2007ColorScheme officeColorScheme, Color officeCustomColor)
		{
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = JNSE.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (officeCustomColor.IsEmpty)
			{
				officeCustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = visualStyle;
			this.a = officeColorScheme;
			this.a = officeCustomColor;
			this.a(null);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000EBDC File Offset: 0x0000CDDC
		public void a(JanusColorScheme A_1)
		{
			Color a_;
			Color color;
			Color a_2;
			Color color2;
			Color color3;
			Color color4;
			if (A_1 != null)
			{
				a_ = A_1.ControlColor;
				color = A_1.ControlDarkColor;
				a_2 = A_1.WindowColor;
				color2 = A_1.HighlightColor;
				Color controlTextColor = A_1.ControlTextColor;
				color3 = A_1.HighlightTextColor;
				color4 = A_1.GrayTextColor;
			}
			else
			{
				a_ = SystemColors.Control;
				color = SystemColors.ControlDark;
				a_2 = SystemColors.Window;
				color2 = SystemColors.Highlight;
				Color controlText = SystemColors.ControlText;
				color3 = SystemColors.HighlightText;
				color4 = SystemColors.GrayText;
			}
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
			this.b = Color.Empty;
			this.m = Color.Empty;
			this.n = Color.Empty;
			this.o = Color.Empty;
			this.e = BackgroundGradientMode.Empty;
			this.d = BackgroundGradientMode.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.b = BackgroundGradientMode.Empty;
			this.c = BackgroundGradientMode.Empty;
			switch (this.a)
			{
			case VisualStyle.Standard:
				this.k = a_2;
				this.e = a_;
				this.j = SystemColors.ActiveCaptionText;
				this.h = SystemColors.ActiveCaption;
				break;
			case VisualStyle.Office2003:
				this.c = JNSE.a(a_, a_2, 0.15f);
				this.d = JNSE.a(a_, a_2, 0.2f);
				this.d = BackgroundGradientMode.Vertical;
				this.b = Color.Blue;
				this.e = JNSE.a(a_, a_2, 0.42f);
				this.f = JNSE.a(a_, a_2, 0.7f);
				this.a = BackgroundGradientMode.Horizontal;
				this.h = a_;
				this.i = color;
				this.j = color3;
				this.b = BackgroundGradientMode.Horizontal;
				this.k = JNSE.a(a_, a_2, 0.5f);
				this.l = a_;
				this.c = BackgroundGradientMode.Vertical;
				break;
			case VisualStyle.VS2005:
				this.k = a_;
				this.e = a_;
				this.j = color3;
				this.h = color;
				break;
			case VisualStyle.Office2007:
				this.a();
				break;
			}
			this.p = color4;
			if (this.a != VisualStyle.Standard)
			{
				Color a_3 = JNSE.a(a_, color2, 0.1f);
				Color color5 = JNSE.a(a_3, a_2, 0.33f);
				float num = (float)(color5.R + color5.G + color5.B) / 3f / 255f;
				if (num >= 0.85f)
				{
					float num2 = num - 0.45f;
					this.m = JNSE.a(JNSE.a(a_3, Color.Black, 1f - num2), a_2, 0.33f);
				}
				else
				{
					this.m = color5;
				}
				this.o = JNSE.a(JNSE.a(a_, color2, 0.8f), a_2, 0.53f);
				this.n = JNSE.a(color2, a_2, 0.5f);
				this.e = BackgroundGradientMode.Solid;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000EEF0 File Offset: 0x0000D0F0
		private void a()
		{
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.b = Color.FromArgb(31, 73, 125);
				this.j = Color.FromArgb(31, 73, 125);
				this.g = Color.FromArgb(31, 73, 125);
				return;
			case Office2007ColorScheme.Silver:
				this.b = Color.FromArgb(73, 83, 92);
				this.g = Color.FromArgb(73, 83, 92);
				this.j = Color.FromArgb(255, 255, 255);
				return;
			case Office2007ColorScheme.Black:
				this.b = Color.FromArgb(73, 83, 92);
				this.g = Color.FromArgb(73, 83, 92);
				this.j = Color.FromArgb(255, 255, 255);
				return;
			case Office2007ColorScheme.Custom:
				this.a(this.a);
				return;
			default:
				return;
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000EFDC File Offset: 0x0000D1DC
		private void a(Color A_1)
		{
			float brightness = this.a.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.b = A_1;
				this.g = A_1;
				this.j = Color.White;
				return;
			}
			if ((double)brightness >= 0.75)
			{
				if ((double)A_1.GetBrightness() > 0.95)
				{
					A_1 = JNSE.a(A_1, Color.Black, 30);
				}
				Color color = JNSE.a(A_1, Color.Black, 35);
				this.b = color;
				this.g = color;
				this.j = JNSE.a(A_1, Color.Black, 45);
				return;
			}
			Color color2 = JNSE.a(A_1, Color.Black, 50);
			this.b = color2;
			this.g = color2;
			this.j = color2;
		}

		// Token: 0x04000098 RID: 152
		private Office2007ColorScheme a;

		// Token: 0x04000099 RID: 153
		private Color a;

		// Token: 0x0400009A RID: 154
		private VisualStyle a;

		// Token: 0x0400009B RID: 155
		public Color b = Color.Empty;

		// Token: 0x0400009C RID: 156
		public Color c = Color.Empty;

		// Token: 0x0400009D RID: 157
		public Color d = Color.Empty;

		// Token: 0x0400009E RID: 158
		public Color e = Color.Empty;

		// Token: 0x0400009F RID: 159
		public Color f = Color.Empty;

		// Token: 0x040000A0 RID: 160
		public Color g = Color.Empty;

		// Token: 0x040000A1 RID: 161
		public Color h = Color.Empty;

		// Token: 0x040000A2 RID: 162
		public Color i = Color.Empty;

		// Token: 0x040000A3 RID: 163
		public Color j = Color.Empty;

		// Token: 0x040000A4 RID: 164
		public Color k = Color.Empty;

		// Token: 0x040000A5 RID: 165
		public Color l = Color.Empty;

		// Token: 0x040000A6 RID: 166
		public Color m = Color.Empty;

		// Token: 0x040000A7 RID: 167
		public Color n = Color.Empty;

		// Token: 0x040000A8 RID: 168
		public Color o = Color.Empty;

		// Token: 0x040000A9 RID: 169
		public Color p = Color.Empty;

		// Token: 0x040000AA RID: 170
		public BackgroundGradientMode a;

		// Token: 0x040000AB RID: 171
		public BackgroundGradientMode b;

		// Token: 0x040000AC RID: 172
		public BackgroundGradientMode c;

		// Token: 0x040000AD RID: 173
		public BackgroundGradientMode d;

		// Token: 0x040000AE RID: 174
		public BackgroundGradientMode e;
	}
}
