using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200005D RID: 93
	[DefaultMember("Item")]
	internal class JNSDH
	{
		// Token: 0x06000F83 RID: 3971 RVA: 0x00058ED1 File Offset: 0x000570D1
		internal JNSDH(PanelVisualStyle style, bool useThemes, JanusColorScheme colorScheme, Office2007ColorScheme office2007ColorScheme, Color office2007CustomColor)
		{
			this.a = new Color[55];
			this.a = office2007ColorScheme;
			this.a = office2007CustomColor;
			this.a(style, useThemes, colorScheme, office2007ColorScheme, office2007CustomColor);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00058F03 File Offset: 0x00057103
		internal Color a(PanelColors A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00058F16 File Offset: 0x00057116
		internal PanelVisualStyle a()
		{
			return this.a;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00058F1E File Offset: 0x0005711E
		internal void a(PanelVisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00058F36 File Offset: 0x00057136
		private bool a()
		{
			return this.a() == PanelVisualStyle.Office2007 || (this.a && JNSG.a(this.a() == PanelVisualStyle.Office2003 || this.a() == PanelVisualStyle.VS2005));
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00058F67 File Offset: 0x00057167
		internal void a(PanelVisualStyle A_1, bool A_2, JanusColorScheme A_3, Office2007ColorScheme A_4, Color A_5)
		{
			this.a = A_1;
			this.a = A_2;
			this.a = A_3;
			this.a = A_5;
			this.a = A_4;
			this.a();
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00058F94 File Offset: 0x00057194
		internal void a()
		{
			this.b = false;
			if (this.a == PanelVisualStyle.Office2003)
			{
				if (this.a() && this.d())
				{
					return;
				}
			}
			else if (this.a == PanelVisualStyle.VS2005)
			{
				if (this.a() && this.e())
				{
					return;
				}
			}
			else if (this.a == PanelVisualStyle.Office2007)
			{
				this.c();
				return;
			}
			Color color = JNSBD.a(ColorName.Control, this.a());
			Color color2 = JNSBD.a(ColorName.Highlight, this.a());
			Color color3 = JNSBD.a(ColorName.Window, this.a());
			Color color4 = JNSBD.a(ColorName.ControlDark, this.a());
			Color color5 = JNSBD.a(ColorName.ControlText, this.a());
			Color color6 = JNSBD.a(ColorName.HighlightText, this.a());
			Color color7 = JNSBD.a(ColorName.GrayText, this.a());
			Color a_ = JNSBD.a(ColorName.Info, this.a());
			Color color8 = JNSBD.a(color, color2, 0.1f);
			Color color9 = JNSBD.a(color8, color3, 0.33f);
			float num = (float)(color9.R + color9.G + color9.B) / 3f / 255f;
			if (num >= 0.85f)
			{
				float num2 = num - 0.45f;
				color8 = JNSBD.a(JNSBD.a(color8, Color.Black, 1f - num2), color3, 0.33f);
			}
			else
			{
				color8 = color9;
			}
			this.a[26] = color4;
			this.a[2] = color5;
			this.a[5] = color3;
			this.a[11] = color3;
			this.a[8] = color5;
			this.a[25] = color5;
			this.a[14] = color6;
			this.a[17] = Color.Empty;
			this.a[32] = color5;
			this.a[30] = JNSBD.a(color, Color.Black, 0.54f);
			this.a[36] = color2;
			this.a[53] = color2;
			this.a[54] = color2;
			this.a[39] = color5;
			this.a[18] = color8;
			this.a[15] = JNSBD.a(JNSBD.a(color, color2, 0.8f), color3, 0.53f);
			this.a[12] = JNSBD.a(color2, color3, 0.5f);
			this.a[42] = color7;
			if (this.a == PanelVisualStyle.Office2003)
			{
				this.a[27] = color4;
				this.a[31] = color;
				this.a[41] = JNSBD.a(color4, color3, 0.7f);
				this.a[9] = SystemColors.AppWorkspace;
				this.a[37] = color;
				this.a[38] = Color.Empty;
				this.a[21] = color;
				this.a[22] = JNSBD.a(color, color3, 0.21f);
				this.a[0] = JNSBD.a(color, color3, 0.27f);
				this.a[1] = color;
				this.a[3] = color;
				this.a[4] = color4;
				this.a[6] = JNSBD.a(color, color3, 0.21f);
				this.a[7] = JNSBD.a(color, color3, 0.96f);
				this.a[23] = color3;
				this.a[24] = color;
				this.a[28] = JNSBD.a(color, color3, 0.21f);
				this.a[48] = Color.Empty;
				this.a[33] = JNSBD.a(JNSBD.a(color, color2, 0.8f), color3, 0.53f);
				this.a[34] = JNSBD.a(JNSBD.a(color, color2, 0.8f), color3, 0.53f);
				this.a[35] = color5;
				this.a[20] = color5;
				this.a[10] = JNSBD.a(color3, color, 0.5f);
				this.a[19] = color8;
				this.a[13] = JNSBD.a(color2, color3, 0.5f);
				this.a[16] = JNSBD.a(JNSBD.a(color, color2, 0.8f), color3, 0.53f);
				this.a[29] = Color.White;
				this.a[40] = this.a[28];
				this.a[43] = this.a[0];
				this.a[44] = this.a[1];
				this.a[45] = this.a[2];
				this.a[46] = this.a[29];
				this.a[47] = this.a[40];
				this.a[49] = this.a[3];
				this.a[50] = this.a[4];
				return;
			}
			if (this.a == PanelVisualStyle.VS2005)
			{
				this.a[27] = color4;
				this.a[31] = color3;
				this.a[41] = color4;
				this.a[9] = color4;
				this.a[37] = Color.Empty;
				this.a[38] = Color.Empty;
				this.a[21] = color;
				this.a[22] = JNSBD.a(color, color3, 0.2f);
				this.a[0] = color4;
				this.a[1] = Color.Empty;
				this.a[3] = JNSBD.a(color4, Color.Black, 0.5f);
				this.a[4] = this.a[3];
				this.a[6] = JNSBD.a(color, color3, 0.2f);
				this.a[7] = Color.Empty;
				this.a[23] = JNSBD.a(color, color3, 0.25f);
				this.a[24] = color;
				this.a[28] = color;
				this.a[48] = JNSBD.a(color, color3, 0.2f);
				this.a[33] = JNSBD.a(ColorName.ActiveCaption, this.a());
				this.a[34] = this.a[33];
				this.a[35] = color6;
				this.a[20] = color5;
				this.a[10] = JNSBD.a(color3, color, 0.5f);
				this.a[19] = Color.Empty;
				this.a[13] = Color.Empty;
				this.a[16] = Color.Empty;
				this.a[29] = this.a[21];
				this.a[40] = this.a[22];
				this.a[43] = color;
				this.a[44] = color;
				this.a[45] = this.a[2];
				this.a[46] = color;
				this.a[47] = Color.Empty;
				this.a[49] = color;
				this.a[50] = color4;
				return;
			}
			this.a[27] = color;
			this.a[31] = color;
			this.a[41] = JNSBD.a(color4, color3, 0.7f);
			this.a[9] = SystemColors.AppWorkspace;
			this.a[37] = color;
			this.a[38] = Color.Empty;
			this.a[21] = JNSBD.a(color, a_, 0.5f);
			this.a[22] = Color.Empty;
			this.a[0] = color;
			this.a[1] = Color.Empty;
			this.a[3] = color4;
			this.a[4] = Color.Empty;
			this.a[6] = ControlPaint.Light(color, 0f);
			this.a[7] = Color.Empty;
			this.a[23] = color;
			this.a[24] = Color.Empty;
			this.a[28] = color;
			this.a[48] = Color.Empty;
			this.a[33] = JNSBD.a(ColorName.ActiveCaption, this.a());
			this.a[34] = Color.Empty;
			this.a[35] = color6;
			this.a[20] = color5;
			this.a[10] = color;
			this.a[19] = Color.Empty;
			this.a[13] = Color.Empty;
			this.a[16] = Color.Empty;
			this.a[29] = JNSBD.a(color, a_, 0.5f);
			this.a[40] = Color.Empty;
			this.a[43] = Color.Empty;
			this.a[44] = Color.Empty;
			this.a[45] = this.a[2];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			this.a[49] = color4;
			this.a[50] = Color.Empty;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00059CDD File Offset: 0x00057EDD
		internal bool b()
		{
			return VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ");
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00059CF4 File Offset: 0x00057EF4
		private void b()
		{
			this.a[21] = Color.FromArgb(190, 218, 254);
			this.a[22] = Color.FromArgb(101, 145, 205);
			this.a[26] = Color.FromArgb(101, 147, 207);
			this.a[0] = Color.FromArgb(227, 239, 255);
			this.a[1] = Color.FromArgb(175, 210, 255);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = Color.FromArgb(227, 239, 255);
			this.a[50] = Color.FromArgb(182, 214, 255);
			this.a[6] = Color.FromArgb(222, 236, 255);
			this.a[7] = Color.FromArgb(225, 238, 255);
			this.a[28] = Color.FromArgb(190, 218, 254);
			this.a[48] = Color.FromArgb(101, 145, 205);
			this.a[10] = Color.FromArgb(213, 228, 242);
			this.a[23] = Color.FromArgb(227, 239, 255);
			this.a[24] = Color.FromArgb(173, 209, 255);
			this.a[51] = Color.FromArgb(196, 221, 255);
			this.a[52] = Color.FromArgb(192, 219, 255);
			this.a[29] = Color.FromArgb(191, 219, 255);
			this.a[40] = Color.FromArgb(191, 219, 255);
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[42] = Color.FromArgb(141, 141, 141);
			this.a[9] = Color.FromArgb(164, 195, 235);
			this.a[27] = Color.FromArgb(55, 100, 160);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = Color.FromArgb(144, 182, 234);
			this.a[4] = Color.FromArgb(116, 149, 194);
			this.a[41] = Color.FromArgb(154, 198, 255);
			this.a[37] = Color.FromArgb(213, 228, 242);
			this.a[38] = Color.FromArgb(213, 228, 242);
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color = Color.FromArgb(31, 73, 125);
			this.a[5] = Color.White;
			this.a[39] = color;
			this.a[2] = color;
			this.a[8] = color;
			this.a[25] = color;
			this.a[32] = color;
			this.a[30] = color;
			this.a[45] = color;
			this.a[35] = color;
			this.a[14] = color;
			this.a[17] = color;
			this.a[20] = color;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0005A410 File Offset: 0x00058610
		private void c()
		{
			this.a[21] = Color.FromArgb(208, 212, 221);
			this.a[22] = Color.FromArgb(155, 159, 166);
			this.a[26] = Color.FromArgb(134, 134, 134);
			this.a[0] = Color.FromArgb(246, 247, 248);
			this.a[1] = Color.FromArgb(218, 223, 230);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = Color.FromArgb(168, 161, 191);
			this.a[50] = Color.FromArgb(119, 118, 151);
			this.a[28] = Color.FromArgb(208, 212, 221);
			this.a[48] = Color.FromArgb(155, 159, 166);
			this.a[10] = Color.FromArgb(238, 238, 244);
			this.a[23] = Color.FromArgb(235, 238, 250);
			this.a[24] = Color.FromArgb(197, 199, 209);
			this.a[51] = Color.FromArgb(214, 218, 228);
			this.a[52] = Color.FromArgb(212, 216, 226);
			this.a[29] = Color.FromArgb(208, 212, 221);
			this.a[40] = Color.FromArgb(208, 212, 221);
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[42] = Color.FromArgb(141, 141, 141);
			this.a[9] = Color.FromArgb(170, 174, 181);
			this.a[27] = Color.FromArgb(122, 121, 153);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = Color.FromArgb(205, 211, 215);
			this.a[4] = Color.FromArgb(174, 180, 186);
			this.a[6] = Color.FromArgb(243, 243, 245);
			this.a[7] = Color.FromArgb(222, 224, 224);
			this.a[41] = Color.FromArgb(110, 109, 143);
			this.a[37] = Color.FromArgb(238, 238, 244);
			this.a[38] = Color.FromArgb(238, 238, 244);
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color = Color.FromArgb(73, 83, 92);
			this.a[5] = Color.White;
			this.a[39] = color;
			this.a[2] = color;
			this.a[8] = color;
			this.a[25] = color;
			this.a[32] = color;
			this.a[30] = color;
			this.a[45] = color;
			this.a[35] = color;
			this.a[14] = color;
			this.a[17] = color;
			this.a[20] = color;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0005AB2C File Offset: 0x00058D2C
		private void d()
		{
			this.a[21] = Color.FromArgb(83, 83, 83);
			this.a[22] = Color.FromArgb(10, 10, 10);
			this.a[26] = Color.FromArgb(137, 137, 137);
			this.a[0] = Color.FromArgb(240, 241, 242);
			this.a[1] = Color.FromArgb(189, 193, 200);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = Color.FromArgb(255, 255, 255);
			this.a[50] = Color.FromArgb(195, 200, 206);
			this.a[28] = Color.FromArgb(83, 83, 83);
			this.a[48] = Color.FromArgb(10, 10, 10);
			this.a[10] = Color.FromArgb(235, 235, 235);
			this.a[23] = Color.FromArgb(248, 248, 249);
			this.a[24] = Color.FromArgb(199, 203, 209);
			this.a[51] = Color.FromArgb(223, 226, 228);
			this.a[52] = Color.FromArgb(219, 222, 226);
			this.a[29] = Color.FromArgb(83, 83, 83);
			this.a[40] = Color.FromArgb(83, 83, 83);
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[42] = Color.FromArgb(141, 141, 141);
			this.a[9] = Color.FromArgb(70, 70, 70);
			this.a[27] = Color.FromArgb(55, 60, 67);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = Color.FromArgb(117, 118, 118);
			this.a[4] = Color.FromArgb(60, 60, 60);
			this.a[6] = Color.FromArgb(243, 243, 245);
			this.a[7] = Color.FromArgb(200, 201, 202);
			this.a[41] = Color.FromArgb(110, 109, 143);
			this.a[37] = Color.FromArgb(238, 238, 244);
			this.a[38] = Color.FromArgb(238, 238, 244);
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color = Color.FromArgb(73, 83, 92);
			this.a[5] = Color.White;
			this.a[39] = color;
			this.a[2] = color;
			this.a[8] = color;
			this.a[25] = color;
			this.a[32] = color;
			this.a[30] = color;
			this.a[45] = color;
			this.a[35] = color;
			this.a[14] = color;
			this.a[17] = color;
			this.a[20] = color;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0005B1FC File Offset: 0x000593FC
		private void e()
		{
			float brightness = this.a.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.b(this.a);
				this.b = true;
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.a(this.a);
				return;
			}
			this.c(this.a);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0005B25C File Offset: 0x0005945C
		private void a(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSDH.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSDH.a(A_1, Color.Black, 10);
			}
			Color color = JNSDH.a(A_1, Color.Black, 10);
			JNSDH.a(A_1, Color.Black, 25);
			Color color2 = JNSDH.a(A_1, Color.Black, 35);
			Color color3 = JNSDH.a(A_1, Color.White, 25);
			JNSDH.a(A_1, Color.White, 40);
			Color color4 = JNSDH.a(A_1, Color.White, 50);
			this.a[26] = color;
			this.a[0] = JNSDH.a(A_1, Color.White, 40);
			this.a[1] = JNSDH.a(A_1, Color.White, 10);
			this.a[21] = color3;
			this.a[22] = JNSDH.a(a_, Color.Black, 25);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = color4;
			this.a[50] = JNSDH.a(A_1, Color.White, 15);
			this.a[28] = color3;
			this.a[48] = JNSDH.a(a_, Color.Black, 25);
			this.a[10] = JNSDH.a(a_, Color.White, 80);
			this.a[23] = JNSDH.a(a_, Color.White, 40);
			this.a[51] = JNSDH.a(a_, Color.White, 20);
			this.a[24] = JNSDH.a(a_, Color.White, 5);
			this.a[52] = JNSDH.a(a_, Color.White, 15);
			this.a[29] = this.a[21];
			this.a[40] = this.a[21];
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[9] = JNSDH.a(A_1, Color.White, 25);
			this.a[27] = JNSDH.a(A_1, Color.Black, 30);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = JNSDH.a(A_1, Color.White, 55);
			this.a[4] = JNSDH.a(A_1, Color.White, 5);
			this.a[6] = JNSDH.a(A_1, Color.White, 60);
			this.a[7] = JNSDH.a(A_1, Color.White, 35);
			this.a[41] = JNSDH.a(a_, Color.Black, 15);
			this.a[37] = JNSDH.a(a_, Color.White, 65);
			this.a[38] = this.a[37];
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color5 = color2;
			this.a[5] = color2;
			this.a[39] = color5;
			this.a[2] = color5;
			this.a[8] = color5;
			this.a[25] = color5;
			this.a[32] = color5;
			this.a[30] = color5;
			this.a[45] = color5;
			this.a[35] = color5;
			this.a[14] = color5;
			this.a[17] = color5;
			this.a[20] = color5;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0005B91C File Offset: 0x00059B1C
		private void b(Color A_1)
		{
			Color color = A_1;
			A_1 = JNSDH.a(A_1, Color.White, 40);
			Color a_ = A_1;
			Color color2 = JNSDH.a(color, Color.White, 25);
			JNSDH.a(color, Color.White, 10);
			Color color3 = color;
			JNSDH.a(color, Color.White, 65);
			JNSDH.a(color, Color.White, 75);
			Color color4 = JNSDH.a(color, Color.White, 90);
			this.a[26] = color2;
			this.a[0] = JNSDH.a(a_, Color.White, 70);
			this.a[1] = JNSDH.a(a_, Color.White, 40);
			this.a[21] = JNSDH.a(color, Color.White, 35);
			this.a[22] = JNSDH.a(a_, Color.Black, 25);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = color4;
			this.a[50] = JNSDH.a(A_1, Color.White, 15);
			this.a[28] = JNSDH.a(color, Color.White, 35);
			this.a[48] = JNSDH.a(a_, Color.Black, 25);
			this.a[10] = JNSDH.a(a_, Color.White, 80);
			this.a[23] = JNSDH.a(a_, Color.White, 80);
			this.a[51] = JNSDH.a(a_, Color.White, 60);
			this.a[24] = JNSDH.a(a_, Color.White, 35);
			this.a[52] = JNSDH.a(a_, Color.White, 45);
			this.a[29] = this.a[21];
			this.a[40] = this.a[21];
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[9] = JNSDH.a(A_1, Color.White, 25);
			this.a[27] = JNSDH.a(A_1, Color.Black, 30);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = JNSDH.a(A_1, Color.White, 55);
			this.a[4] = JNSDH.a(A_1, Color.White, 5);
			this.a[6] = JNSDH.a(A_1, Color.White, 90);
			this.a[7] = JNSDH.a(A_1, Color.White, 65);
			this.a[41] = JNSDH.a(a_, Color.Black, 15);
			this.a[37] = JNSDH.a(a_, Color.White, 65);
			this.a[38] = this.a[37];
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color5 = color3;
			this.a[5] = color4;
			this.a[39] = color5;
			this.a[2] = color5;
			this.a[8] = color5;
			this.a[25] = color5;
			this.a[32] = color5;
			this.a[30] = color5;
			this.a[45] = color5;
			this.a[35] = color5;
			this.a[14] = color5;
			this.a[17] = color5;
			this.a[20] = color5;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0005BFC8 File Offset: 0x0005A1C8
		private void c(Color A_1)
		{
			Color a_ = JNSDH.a(A_1, Color.White, 25);
			JNSDH.a(A_1, Color.Black, 25);
			Color color = JNSDH.a(A_1, Color.Black, 50);
			JNSDH.a(A_1, Color.White, 50);
			JNSDH.a(A_1, Color.White, 75);
			Color color2 = JNSDH.a(A_1, Color.White, 90);
			this.a[26] = A_1;
			this.a[0] = JNSDH.a(a_, Color.White, 70);
			this.a[1] = JNSDH.a(a_, Color.White, 40);
			this.a[21] = JNSDH.a(A_1, Color.White, 50);
			this.a[22] = JNSDH.a(a_, Color.Black, 25);
			this.a[33] = Color.FromArgb(255, 255, 220);
			this.a[34] = Color.FromArgb(247, 192, 92);
			this.a[49] = color2;
			this.a[50] = JNSDH.a(A_1, Color.White, 15);
			this.a[28] = JNSDH.a(A_1, Color.White, 50);
			this.a[48] = JNSDH.a(a_, Color.Black, 25);
			this.a[10] = JNSDH.a(a_, Color.White, 80);
			this.a[23] = JNSDH.a(a_, Color.White, 80);
			this.a[51] = JNSDH.a(a_, Color.White, 60);
			this.a[24] = JNSDH.a(a_, Color.White, 35);
			this.a[52] = JNSDH.a(a_, Color.White, 45);
			this.a[29] = this.a[21];
			this.a[40] = this.a[21];
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			this.a[9] = JNSDH.a(A_1, Color.White, 50);
			this.a[27] = JNSDH.a(A_1, Color.Black, 30);
			this.a[36] = Color.FromArgb(255, 189, 105);
			this.a[54] = Color.FromArgb(255, 171, 63);
			this.a[53] = Color.FromArgb(251, 140, 60);
			this.a[18] = Color.FromArgb(255, 245, 204);
			this.a[19] = Color.FromArgb(255, 219, 117);
			this.a[12] = Color.FromArgb(252, 151, 61);
			this.a[13] = Color.FromArgb(255, 184, 94);
			this.a[15] = Color.FromArgb(255, 207, 146);
			this.a[16] = Color.FromArgb(255, 175, 73);
			this.a[3] = JNSDH.a(A_1, Color.White, 55);
			this.a[4] = JNSDH.a(A_1, Color.White, 5);
			this.a[6] = JNSDH.a(A_1, Color.White, 90);
			this.a[7] = JNSDH.a(A_1, Color.White, 65);
			this.a[41] = JNSDH.a(a_, Color.Black, 15);
			this.a[37] = JNSDH.a(a_, Color.White, 65);
			this.a[38] = this.a[37];
			this.a[31] = this.a[23];
			this.a[43] = this.a[0];
			this.a[44] = this.a[1];
			this.a[46] = this.a[29];
			this.a[47] = this.a[40];
			Color color3 = color;
			this.a[5] = color2;
			this.a[39] = color3;
			this.a[2] = color3;
			this.a[8] = color3;
			this.a[25] = color3;
			this.a[32] = color3;
			this.a[30] = color3;
			this.a[45] = color3;
			this.a[35] = color3;
			this.a[14] = color3;
			this.a[17] = color3;
			this.a[20] = color3;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0005C66C File Offset: 0x0005A86C
		private static Color a(Color A_0, Color A_1, int A_2)
		{
			if (A_2 > 100)
			{
				A_2 = 100;
			}
			int num = (int)A_0.R * (100 - A_2) / 100 + (int)A_1.R * A_2 / 100;
			int num2 = (int)A_0.G * (100 - A_2) / 100 + (int)A_1.G * A_2 / 100;
			int num3 = (int)A_0.B * (100 - A_2) / 100 + (int)A_1.B * A_2 / 100;
			if (num > 255)
			{
				num = 255;
			}
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num3 > 255)
			{
				num3 = 255;
			}
			return Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0005C70C File Offset: 0x0005A90C
		private bool c()
		{
			Office2007ColorScheme office2007ColorScheme = this.a;
			if (office2007ColorScheme == Office2007ColorScheme.Default)
			{
				office2007ColorScheme = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (this.a.IsEmpty)
			{
				this.a = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (office2007ColorScheme)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.b();
				break;
			case Office2007ColorScheme.Silver:
				this.c();
				break;
			case Office2007ColorScheme.Black:
				this.d();
				this.b = true;
				break;
			case Office2007ColorScheme.Custom:
				this.e();
				break;
			}
			return true;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0005C78C File Offset: 0x0005A98C
		private bool d()
		{
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
				{
					if (!(colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ")))
					{
						if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
						{
							return false;
						}
						this.a[41] = Color.FromArgb(106, 140, 203);
						this.a[21] = Color.FromArgb(158, 190, 245);
						this.a[22] = Color.FromArgb(196, 218, 250);
						this.a[37] = Color.FromArgb(218, 234, 253);
						this.a[38] = Color.FromArgb(123, 164, 224);
						this.a[26] = Color.FromArgb(0, 45, 150);
						this.a[0] = Color.FromArgb(218, 234, 253);
						this.a[1] = Color.FromArgb(123, 164, 224);
						this.a[3] = Color.FromArgb(89, 135, 214);
						this.a[4] = Color.FromArgb(0, 45, 150);
						this.a[27] = Color.FromArgb(42, 102, 201);
						this.a[9] = Color.FromArgb(144, 153, 174);
						this.a[6] = Color.FromArgb(196, 218, 250);
						this.a[7] = Color.FromArgb(160, 191, 245);
						this.a[23] = Color.FromArgb(203, 225, 252);
						this.a[24] = Color.FromArgb(125, 165, 224);
						this.a[28] = Color.FromArgb(196, 218, 250);
						this.a[48] = Color.Empty;
						this.a[10] = this.a[28];
						this.a[31] = this.a[23];
						this.a[40] = Color.FromArgb(196, 218, 250);
						this.a[43] = this.a[0];
						this.a[44] = this.a[1];
						this.a[46] = this.a[29];
						this.a[47] = this.a[40];
						this.a[49] = this.a[3];
						this.a[50] = this.a[4];
					}
					else
					{
						this.a[41] = Color.FromArgb(106, 109, 146);
						this.a[21] = Color.FromArgb(215, 215, 229);
						this.a[22] = Color.FromArgb(243, 243, 247);
						this.a[37] = Color.FromArgb(240, 240, 248);
						this.a[38] = Color.FromArgb(147, 145, 176);
						this.a[26] = Color.FromArgb(124, 124, 148);
						this.a[0] = Color.FromArgb(240, 240, 248);
						this.a[1] = Color.FromArgb(147, 145, 176);
						this.a[3] = Color.FromArgb(168, 167, 191);
						this.a[4] = Color.FromArgb(112, 111, 145);
						this.a[27] = Color.FromArgb(122, 121, 153);
						this.a[9] = Color.FromArgb(155, 154, 179);
						this.a[6] = Color.FromArgb(243, 243, 247);
						this.a[7] = Color.FromArgb(216, 216, 230);
						this.a[23] = Color.FromArgb(225, 226, 236);
						this.a[24] = Color.FromArgb(149, 147, 177);
						this.a[28] = Color.FromArgb(243, 243, 247);
						this.a[48] = Color.Empty;
						this.a[31] = this.a[23];
						this.a[40] = Color.FromArgb(243, 243, 247);
						this.a[10] = JNSBD.a(this.a[21], this.a[22], 0.5f);
						this.a[43] = this.a[0];
						this.a[44] = this.a[1];
						this.a[46] = this.a[29];
						this.a[47] = this.a[40];
						this.a[49] = this.a[3];
						this.a[50] = this.a[4];
					}
				}
				else
				{
					this.a[41] = Color.FromArgb(96, 128, 88);
					this.a[21] = Color.FromArgb(217, 217, 167);
					this.a[22] = Color.FromArgb(242, 241, 228);
					this.a[37] = Color.FromArgb(237, 242, 212);
					this.a[38] = Color.FromArgb(181, 196, 143);
					this.a[26] = Color.FromArgb(96, 128, 88);
					this.a[0] = Color.FromArgb(237, 242, 212);
					this.a[1] = Color.FromArgb(181, 196, 143);
					this.a[3] = Color.FromArgb(175, 192, 130);
					this.a[4] = Color.FromArgb(99, 122, 68);
					this.a[27] = Color.FromArgb(116, 134, 94);
					this.a[9] = Color.FromArgb(151, 160, 123);
					this.a[6] = Color.FromArgb(242, 241, 228);
					this.a[7] = Color.FromArgb(218, 218, 170);
					this.a[23] = Color.FromArgb(234, 240, 207);
					this.a[24] = Color.FromArgb(177, 192, 140);
					this.a[28] = Color.FromArgb(242, 241, 228);
					this.a[48] = Color.Empty;
					this.a[31] = this.a[23];
					this.a[40] = Color.FromArgb(242, 241, 228);
					this.a[10] = JNSBD.a(this.a[21], this.a[22], 0.5f);
					this.a[43] = this.a[0];
					this.a[44] = this.a[1];
					this.a[46] = this.a[29];
					this.a[47] = this.a[40];
					this.a[49] = this.a[3];
					this.a[50] = this.a[4];
				}
				Color color = JNSBD.a(ColorName.ControlText, this.a());
				this.a[5] = Color.White;
				this.a[39] = color;
				this.a[2] = color;
				this.a[8] = color;
				this.a[25] = color;
				this.a[32] = color;
				this.a[30] = color;
				this.a[45] = color;
				this.a[35] = color;
				this.a[14] = color;
				this.a[17] = color;
				this.a[20] = color;
				this.a[42] = JNSBD.a(ColorName.GrayText, this.a());
				this.a[29] = Color.White;
				this.a[33] = Color.FromArgb(255, 213, 140);
				this.a[34] = Color.FromArgb(255, 166, 76);
				this.a[18] = Color.FromArgb(255, 255, 220);
				this.a[19] = Color.FromArgb(247, 192, 91);
				this.a[36] = this.a[26];
				this.a[11] = JNSBD.a(ColorName.Window, this.a());
				this.a[12] = Color.FromArgb(232, 127, 8);
				this.a[13] = Color.FromArgb(247, 218, 124);
				this.a[15] = Color.FromArgb(251, 230, 148);
				this.a[16] = Color.FromArgb(238, 149, 21);
				return true;
			}
			return false;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0005D5E8 File Offset: 0x0005B7E8
		private bool e()
		{
			if (VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
			{
				this.d();
				this.a[33] = Color.FromArgb(211, 212, 221);
				this.a[34] = Color.FromArgb(166, 165, 191);
				this.a[21] = Color.FromArgb(215, 215, 229);
				this.a[22] = Color.FromArgb(243, 243, 247);
				this.a[37] = Color.Empty;
				this.a[38] = Color.Empty;
				this.a[28] = Color.FromArgb(215, 215, 229);
				this.a[48] = Color.FromArgb(243, 243, 247);
				this.a[43] = Color.FromArgb(254, 254, 254);
				this.a[44] = Color.FromArgb(246, 246, 249);
				this.a[46] = Color.FromArgb(238, 238, 238);
				this.a[47] = Color.Empty;
				this.a[31] = Color.FromArgb(255, 255, 255);
				return true;
			}
			this.a[42] = JNSBD.a(ColorName.GrayText, this.a());
			this.a[11] = JNSBD.a(ColorName.Window, this.a());
			Color color = JNSBD.a(ColorName.ControlText, this.a());
			this.a[20] = color;
			this.a[14] = color;
			this.a[17] = color;
			this.a[39] = color;
			this.a[2] = color;
			this.a[8] = color;
			this.a[25] = color;
			this.a[30] = JNSBD.a(SystemColors.Control, Color.Black, 0.54f);
			this.a[32] = color;
			this.a[45] = color;
			if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
			{
				this.a[18] = Color.FromArgb(193, 210, 237);
				this.a[19] = Color.Empty;
				this.a[36] = Color.FromArgb(49, 106, 197);
				this.a[12] = Color.FromArgb(152, 180, 226);
				this.a[13] = Color.Empty;
				this.a[15] = Color.FromArgb(225, 230, 232);
				this.a[16] = Color.Empty;
				this.a[33] = Color.FromArgb(59, 128, 237);
				this.a[34] = Color.FromArgb(49, 106, 197);
				this.a[3] = Color.FromArgb(128, 128, 128);
				this.a[4] = Color.Empty;
			}
			else
			{
				this.a[18] = Color.FromArgb(182, 198, 141);
				this.a[19] = Color.Empty;
				this.a[36] = Color.FromArgb(147, 160, 112);
				this.a[12] = Color.FromArgb(147, 160, 112);
				this.a[13] = Color.Empty;
				this.a[15] = Color.FromArgb(194, 207, 158);
				this.a[16] = Color.Empty;
				this.a[33] = Color.FromArgb(182, 195, 146);
				this.a[34] = Color.FromArgb(145, 160, 117);
				this.a[3] = Color.FromArgb(113, 111, 100);
				this.a[4] = Color.Empty;
			}
			this.a[41] = Color.FromArgb(172, 168, 153);
			this.a[21] = Color.FromArgb(229, 229, 215);
			this.a[22] = Color.FromArgb(244, 244, 232);
			this.a[37] = Color.Empty;
			this.a[38] = Color.Empty;
			this.a[26] = Color.FromArgb(172, 168, 153);
			this.a[0] = Color.FromArgb(204, 199, 186);
			this.a[1] = Color.Empty;
			this.a[35] = Color.White;
			this.a[29] = Color.FromArgb(229, 229, 215);
			this.a[40] = Color.FromArgb(244, 244, 232);
			this.a[5] = Color.White;
			this.a[27] = Color.FromArgb(128, 128, 128);
			this.a[9] = Color.FromArgb(128, 128, 128);
			this.a[6] = ControlPaint.Light(Color.FromArgb(236, 233, 216), 0f);
			this.a[7] = Color.Empty;
			this.a[23] = Color.FromArgb(250, 249, 245);
			this.a[24] = Color.FromArgb(192, 192, 168);
			this.a[28] = Color.FromArgb(229, 229, 215);
			this.a[48] = Color.FromArgb(244, 244, 232);
			this.a[10] = this.a[28];
			this.a[31] = Color.FromArgb(252, 252, 254);
			this.a[43] = Color.FromArgb(254, 253, 253);
			this.a[44] = Color.FromArgb(241, 239, 226);
			this.a[46] = Color.FromArgb(228, 226, 213);
			this.a[47] = Color.Empty;
			this.a[49] = Color.FromArgb(236, 233, 216);
			this.a[50] = Color.FromArgb(172, 168, 153);
			return true;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0005DF79 File Offset: 0x0005C179
		internal bool f()
		{
			return this.b;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0005DF81 File Offset: 0x0005C181
		internal bool g()
		{
			return this.a;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0005DF89 File Offset: 0x0005C189
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0005DFA1 File Offset: 0x0005C1A1
		internal JanusColorScheme a()
		{
			return this.a;
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0005DFA9 File Offset: 0x0005C1A9
		internal void a(JanusColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x04000558 RID: 1368
		private const int _Deleted;

		// Token: 0x04000559 RID: 1369
		private PanelVisualStyle a;

		// Token: 0x0400055A RID: 1370
		private bool a;

		// Token: 0x0400055B RID: 1371
		private Color[] a;

		// Token: 0x0400055C RID: 1372
		private Office2007ColorScheme a;

		// Token: 0x0400055D RID: 1373
		private Color a;

		// Token: 0x0400055E RID: 1374
		private bool b;

		// Token: 0x0400055F RID: 1375
		private JanusColorScheme a;
	}
}
