using System;
using System.Drawing;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200000C RID: 12
	[DefaultMember("Item")]
	internal class JNSDC
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0002B484 File Offset: 0x00029684
		internal JNSDC(JanusColorScheme baseScheme)
		{
			this.a = baseScheme;
			this.a = JNSDI.a(baseScheme.VisualStyle);
			if (!baseScheme.UseThemes)
			{
				this.a = false;
			}
			else
			{
				this.a = JNSEF.a();
			}
			this.a = JNSDI.a(baseScheme.Office2007ColorScheme);
			this.a = baseScheme.Office2007CustomColor;
			this.a = new Color[42];
			this.a();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0002B508 File Offset: 0x00029708
		internal JNSDC(VisualStyle style, bool useThemes, Office2007ColorScheme office2007ColorScheme, Color office2007CustomColor)
		{
			this.a = office2007ColorScheme;
			this.a = office2007CustomColor;
			this.a = (useThemes && JNSEF.a());
			this.a = style;
			this.a = new Color[42];
			this.a();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0002B560 File Offset: 0x00029760
		internal Color a(Office2007Colors A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002B573 File Offset: 0x00029773
		internal Color a(GridColors A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002B586 File Offset: 0x00029786
		internal VisualStyle a()
		{
			return this.a;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0002B58E File Offset: 0x0002978E
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0002B5A6 File Offset: 0x000297A6
		internal Office2007ColorScheme a()
		{
			return this.a;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0002B5AE File Offset: 0x000297AE
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a() == VisualStyle.Office2007)
				{
					this.a();
				}
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0002B5CF File Offset: 0x000297CF
		internal Color a()
		{
			return this.a;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0002B5D7 File Offset: 0x000297D7
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a() == VisualStyle.Office2007)
				{
					this.a();
				}
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0002B600 File Offset: 0x00029800
		internal void a()
		{
			if (this.a == VisualStyle.Office2007)
			{
				this.d();
				return;
			}
			if (this.a == VisualStyle.Office2003)
			{
				if (this.a && this.j())
				{
					return;
				}
				this.c();
				return;
			}
			else if (this.a == VisualStyle.VS2005)
			{
				if (this.a && this.i())
				{
					return;
				}
				this.c();
				return;
			}
			else
			{
				if (this.a && this.b())
				{
					return;
				}
				this.h();
				return;
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002B67A File Offset: 0x0002987A
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0002B684 File Offset: 0x00029884
		private bool b()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				int oleColor = 0;
				if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
				{
					this.a = global::a.a("ᒸᒵᒲᒿᒮ");
				}
				else if (VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					this.a = global::a.a("ᒼᒲᒵᒿᒮᒻ");
				}
				else
				{
					this.a = global::a.a("ᒭᒮᒯᒪᒾᒵᒽ");
				}
				JanusColorScheme janusColorScheme = this.a;
				if (janusColorScheme == null)
				{
					janusColorScheme = new JanusColorScheme();
				}
				IntPtr a_ = JNSDB.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
				oleColor = JNSDB.a(a_, 15);
				Color color = ColorTranslator.FromOle(oleColor);
				JNSEF.a(VisualStyleElement.Button.PushButton.Normal);
				Color color2 = JNSEF.a.GetColor(ColorProperty.BorderColor);
				JNSDB.a(a_, 1, 1, 3823, ref oleColor);
				Color color3 = ColorTranslator.FromOle(oleColor);
				this.a[20] = color;
				this.a[28] = SystemColors.ControlLightLight;
				this.a[29] = color;
				this.a[30] = janusColorScheme.ControlTextColor;
				this.a[0] = JNSDI.a(color, SystemColors.ControlDark, 0.5f);
				this.a[1] = SystemColors.ControlDark;
				this.a[2] = JNSDI.a(SystemColors.ControlLightLight, color, 0.75f);
				this.a[3] = JNSDI.a(color, color2, 0.95f);
				this.a[4] = SystemColors.ControlDark;
				this.a[5] = SystemColors.ControlLightLight;
				this.a[6] = color;
				this.a[7] = janusColorScheme.ControlTextColor;
				this.a[20] = JNSDI.a(SystemColors.ControlLightLight, color, 0.5f);
				this.a[18] = janusColorScheme.WindowColor;
				this.a[19] = janusColorScheme.WindowTextColor;
				this.a[10] = JNSDI.a(SystemColors.ControlLightLight, color, 0.75f);
				this.a[11] = JNSDI.a(color, color2, 0.95f);
				this.a[12] = janusColorScheme.ControlTextColor;
				this.a[9] = JNSDI.a(color, color2, 0.75f);
				this.a[8] = this.a[9];
				this.a[16] = this.a[6];
				this.a[17] = this.a[5];
				this.a[13] = JNSDI.a(SystemColors.ControlLightLight, color3, 0.75f);
				this.a[14] = color3;
				this.a[31] = JNSDI.a(color2, color, 0.75f);
				this.a[32] = color;
				this.a[33] = color;
				this.a[35] = janusColorScheme.WindowColor;
				this.a[36] = janusColorScheme.WindowTextColor;
				this.a[38] = janusColorScheme.HighlightTextColor;
				this.a[37] = janusColorScheme.HighlightColor;
				JNSDB.a(ref a_);
				a_ = JNSDB.a(IntPtr.Zero, global::a.a("ᒮᓁᒹᒵᒸᒻᒮᒻᒫᒪᒻ"));
				JNSDB.a(a_, 12, 1, 3803, ref oleColor);
				Color color4 = ColorTranslator.FromOle(oleColor);
				JNSDB.a(a_, 8, 1, 3810, ref oleColor);
				Color a_2 = ColorTranslator.FromOle(oleColor);
				this.a[22] = JNSDI.a(SystemColors.ControlLightLight, a_2, 0.95f);
				this.a[23] = JNSDI.a(SystemColors.ControlLightLight, a_2, 0.5f);
				JNSDB.a(a_, 12, 1, 3802, ref oleColor);
				Color color5 = ColorTranslator.FromOle(oleColor);
				this.a[24] = color5;
				this.a[25] = color5;
				this.a[26] = JNSDI.a(SystemColors.ControlLightLight, color5, 0.25f);
				this.a[27] = color4;
				this.a[39] = SystemColors.ControlDark;
				JNSDB.a(ref a_);
				a_ = JNSDB.a(IntPtr.Zero, global::a.a("ᒬᒸᒶᒫᒸᒫᒸᓁ"));
				JNSDB.a(a_, 1, 1, 3801, ref oleColor);
				this.a[31] = ColorTranslator.FromOle(oleColor);
				JNSDB.a(a_, 1, 4, 3801, ref oleColor);
				this.a[34] = ColorTranslator.FromOle(oleColor);
				JNSDB.a(ref a_);
				this.a[41] = this.a[9];
				result = true;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002BC8C File Offset: 0x00029E8C
		private bool c()
		{
			this.a = global::a.a("ᒷᒸᒽᒱᒮᒶᒮᒼ");
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.a[37] = janusColorScheme.HighlightColor;
			this.a[38] = janusColorScheme.HighlightTextColor;
			this.a[35] = janusColorScheme.WindowColor;
			this.a[36] = janusColorScheme.WindowTextColor;
			this.a[20] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.5f);
			this.a[21] = janusColorScheme.WindowTextColor;
			this.a[18] = janusColorScheme.WindowColor;
			this.a[19] = janusColorScheme.WindowTextColor;
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[32] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.21f);
			this.a[31] = janusColorScheme.ControlDarkColor;
			this.a[9] = janusColorScheme.ControlDarkColor;
			this.a[8] = janusColorScheme.ControlDarkColor;
			this.a[0] = janusColorScheme.ControlDarkColor;
			this.a[1] = janusColorScheme.ControlDarkColor;
			this.a[2] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.ControlDarkColor, 0.75f);
			this.a[3] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.75f);
			this.a[4] = JNSDI.a(janusColorScheme.ControlDarkColor, janusColorScheme.ControlTextColor, 0.5f);
			this.a[5] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[6] = janusColorScheme.ControlColor;
			this.a[7] = janusColorScheme.ControlTextColor;
			this.a[10] = this.a[5];
			this.a[11] = this.a[6];
			this.a[12] = janusColorScheme.ControlTextColor;
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			Color color = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.HighlightColor, 0.1f);
			Color color2 = JNSDI.a(color, janusColorScheme.WindowColor, 0.33f);
			float num = (float)(color2.R + color2.G + color2.B) / 3f / 255f;
			if (num >= 0.85f)
			{
				float num2 = num - 0.45f;
				color = JNSDI.a(JNSDI.a(color, Color.Black, 1f - num2), janusColorScheme.WindowColor, 0.33f);
			}
			else
			{
				color = color2;
			}
			this.a[13] = color;
			this.a[16] = JNSDI.a(janusColorScheme.HighlightColor, janusColorScheme.WindowColor, 0.5f);
			this.a[14] = color;
			this.a[17] = JNSDI.a(janusColorScheme.HighlightColor, janusColorScheme.WindowColor, 0.5f);
			this.a[15] = janusColorScheme.HighlightColor;
			this.a[33] = janusColorScheme.ControlColor;
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = this.a[7];
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = this.a[7];
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			this.a[41] = this.a[9];
			return true;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002C278 File Offset: 0x0002A478
		private bool d()
		{
			this.b = new Color[24];
			Office2007ColorScheme office2007ColorScheme = this.a();
			if (office2007ColorScheme == Office2007ColorScheme.Default)
			{
				office2007ColorScheme = JNSDI.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			switch (office2007ColorScheme)
			{
			case Office2007ColorScheme.Silver:
				this.f();
				break;
			case Office2007ColorScheme.Black:
				this.e();
				break;
			case Office2007ColorScheme.Custom:
			{
				Color color = this.a();
				if (color == Color.Empty)
				{
					color = VisualStyleManager.DefaultOffice2007CustomColor;
				}
				float brightness = color.GetBrightness();
				if (brightness <= 0.25f)
				{
					this.c(color);
				}
				else if (brightness >= 0.75f)
				{
					this.b(color);
				}
				else
				{
					this.a(color);
				}
				break;
			}
			default:
				this.g();
				break;
			}
			return true;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0002C32C File Offset: 0x0002A52C
		private void b()
		{
			this.a = global::a.a("ᒷᒸᒽᒱᒮᒶᒮᒼ");
			Office2007ControlRenderer controlRenderer = Office2007SchemeInformation.GetControlRenderer(JNSDI.a(this.a), this.a);
			this.a[35] = Color.White;
			this.a[36] = Color.Black;
			this.a[18] = Color.White;
			this.a[19] = Color.Black;
			this.a[31] = controlRenderer.BorderColor;
			this.a[0] = controlRenderer.ControlColor;
			this.a[1] = controlRenderer.ControlColor;
			this.a[2] = controlRenderer.ControlColor;
			this.a[3] = controlRenderer.ControlColor;
			this.a[4] = controlRenderer.ControlTextColor;
			this.a[7] = controlRenderer.ControlTextColor;
			this.a[20] = JNSDI.a(controlRenderer.ControlColor, Color.White, 0.66f);
			this.a[21] = Color.Black;
			this.a[33] = controlRenderer.SelectedInactiveBackColor;
			this.a[32] = controlRenderer.ControlColor;
			this.a[8] = controlRenderer.BorderColor;
			this.a[37] = controlRenderer.SelectedBackColor;
			this.a[38] = controlRenderer.SelectedForeColor;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0002C514 File Offset: 0x0002A714
		private bool a(Color A_1)
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[1] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[2] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[3] = JNSDI.a(A_1, Color.White, 0.35f);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[9] = JNSDI.a(A_1, Color.White, 0.1f);
			this.b[10] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[11] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[12] = JNSDI.a(A_1, Color.White, 0.1f);
			this.b[13] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[14] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[15] = JNSDI.a(A_1, Color.White, 0.2f);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = JNSDI.a(A_1, Color.White, 0.5f);
			this.a[1] = JNSDI.a(A_1, Color.White, 0.5f);
			this.a[2] = Color.White;
			this.a[3] = JNSDI.a(A_1, Color.White, 0.15f);
			this.a[8] = JNSDI.a(A_1, Color.White, 0.75f);
			this.a[5] = Color.White;
			this.a[6] = JNSDI.a(A_1, Color.White, 0.15f);
			this.a[9] = JNSDI.a(A_1, Color.White, 0.3f);
			this.a[10] = JNSDI.a(Color.White, A_1, 0.85f);
			this.a[11] = JNSDI.a(Color.White, A_1, 0.77f);
			this.a[12] = this.a[7];
			this.a[41] = JNSDI.a(A_1, Color.White, 0.5f);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002CC10 File Offset: 0x0002AE10
		private bool b(Color A_1)
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[1] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[2] = JNSDI.a(A_1, Color.White, 0.35f);
			this.b[3] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[9] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[10] = JNSDI.a(A_1, Color.White, 0.3f);
			this.b[11] = JNSDI.a(A_1, Color.White, 0.2f);
			this.b[12] = JNSDI.a(A_1, Color.White, 0.1f);
			this.b[13] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[14] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[15] = JNSDI.a(A_1, Color.White, 0.2f);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = A_1;
			this.a[1] = A_1;
			this.a[2] = Color.White;
			this.a[3] = JNSDI.a(A_1, Color.White, 0.2f);
			this.a[5] = Color.White;
			this.a[6] = JNSDI.a(A_1, Color.White, 0.5f);
			this.a[9] = JNSDI.a(A_1, Color.Black, 0.9f);
			this.a[10] = JNSDI.a(Color.White, A_1, 0.85f);
			this.a[11] = JNSDI.a(Color.White, A_1, 0.77f);
			this.a[12] = this.a[7];
			this.a[41] = JNSDI.a(A_1, Color.Black, 0.8f);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0002D2CC File Offset: 0x0002B4CC
		private bool c(Color A_1)
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[1] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[2] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[3] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = JNSDI.a(A_1, Color.White, 0.05f);
			this.b[9] = JNSDI.a(A_1, Color.White, 0.1f);
			this.b[10] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[11] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[12] = JNSDI.a(A_1, Color.White, 0.1f);
			this.b[13] = JNSDI.a(A_1, Color.White, 0.15f);
			this.b[14] = JNSDI.a(A_1, Color.White, 0.25f);
			this.b[15] = JNSDI.a(A_1, Color.White, 0.2f);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = JNSDI.a(A_1, Color.White, 0.35f);
			this.a[1] = JNSDI.a(A_1, Color.White, 0.35f);
			this.a[2] = Color.White;
			this.a[3] = JNSDI.a(A_1, Color.White, 0.15f);
			this.a[8] = JNSDI.a(A_1, Color.White, 0.65f);
			this.a[5] = Color.White;
			this.a[6] = JNSDI.a(A_1, Color.White, 0.15f);
			this.a[9] = JNSDI.a(A_1, Color.White, 0.3f);
			this.a[10] = JNSDI.a(Color.White, A_1, 0.85f);
			this.a[11] = JNSDI.a(Color.White, A_1, 0.77f);
			this.a[12] = this.a[7];
			this.a[41] = JNSDI.a(A_1, Color.White, 0.5f);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002D9C8 File Offset: 0x0002BBC8
		private bool e()
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = Color.FromArgb(248, 248, 249);
			this.b[1] = Color.FromArgb(216, 220, 230);
			this.b[2] = Color.FromArgb(199, 203, 209);
			this.b[3] = Color.FromArgb(218, 221, 225);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = Color.FromArgb(221, 224, 227);
			this.b[9] = Color.FromArgb(221, 224, 227);
			this.b[10] = Color.FromArgb(199, 203, 209);
			this.b[11] = Color.FromArgb(199, 203, 209);
			this.b[12] = Color.FromArgb(241, 243, 243);
			this.b[13] = Color.FromArgb(220, 222, 222);
			this.b[14] = Color.FromArgb(220, 222, 222);
			this.b[15] = Color.FromArgb(200, 201, 202);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = Color.FromArgb(199, 203, 209);
			this.a[1] = Color.FromArgb(199, 203, 209);
			this.a[2] = Color.White;
			this.a[3] = Color.FromArgb(222, 225, 228);
			this.a[8] = Color.FromArgb(182, 182, 182);
			this.a[5] = Color.White;
			this.a[6] = Color.FromArgb(203, 206, 212);
			this.a[9] = Color.FromArgb(199, 203, 209);
			this.a[10] = JNSDI.a(this.a[5], this.a[6], 0.6f);
			this.a[11] = JNSDI.a(this.a[5], this.a[6], 0.2f);
			this.a[12] = this.a[7];
			this.a[41] = Color.FromArgb(145, 153, 164);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0002E148 File Offset: 0x0002C348
		private bool f()
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = Color.FromArgb(248, 248, 249);
			this.b[1] = Color.FromArgb(216, 220, 230);
			this.b[2] = Color.FromArgb(199, 203, 209);
			this.b[3] = Color.FromArgb(218, 221, 225);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = Color.FromArgb(249, 249, 249);
			this.b[9] = Color.FromArgb(243, 245, 246);
			this.b[10] = Color.FromArgb(231, 232, 235);
			this.b[11] = Color.FromArgb(231, 232, 235);
			this.b[12] = Color.FromArgb(241, 243, 243);
			this.b[13] = Color.FromArgb(220, 222, 222);
			this.b[14] = Color.FromArgb(220, 222, 222);
			this.b[15] = Color.FromArgb(200, 201, 202);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = Color.FromArgb(199, 203, 209);
			this.a[1] = Color.FromArgb(199, 203, 209);
			this.a[2] = Color.White;
			this.a[3] = Color.FromArgb(222, 225, 228);
			this.a[8] = Color.FromArgb(144, 145, 146);
			this.a[5] = Color.White;
			this.a[6] = Color.FromArgb(203, 206, 212);
			this.a[9] = Color.FromArgb(199, 203, 209);
			this.a[10] = JNSDI.a(this.a[5], this.a[6], 0.6f);
			this.a[11] = JNSDI.a(this.a[5], this.a[6], 0.2f);
			this.a[12] = this.a[7];
			this.a[41] = Color.FromArgb(110, 109, 143);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0002E8C0 File Offset: 0x0002CAC0
		private bool g()
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.b();
			this.b[0] = Color.FromArgb(227, 239, 255);
			this.b[1] = Color.FromArgb(199, 223, 255);
			this.b[2] = Color.FromArgb(173, 209, 255);
			this.b[3] = Color.FromArgb(191, 218, 255);
			this.b[4] = Color.FromArgb(255, 217, 170);
			this.b[5] = Color.FromArgb(255, 190, 115);
			this.b[6] = Color.FromArgb(255, 171, 63);
			this.b[7] = Color.FromArgb(254, 222, 119);
			this.b[8] = Color.FromArgb(227, 239, 255);
			this.b[9] = Color.FromArgb(232, 242, 255);
			this.b[10] = Color.FromArgb(214, 232, 255);
			this.b[11] = Color.FromArgb(214, 232, 255);
			this.b[12] = Color.FromArgb(228, 236, 246);
			this.b[13] = Color.FromArgb(214, 226, 241);
			this.b[14] = Color.FromArgb(194, 212, 235);
			this.b[15] = Color.FromArgb(208, 222, 239);
			this.b[16] = Color.FromArgb(255, 254, 228);
			this.b[17] = Color.FromArgb(255, 233, 138);
			this.b[18] = Color.FromArgb(255, 215, 103);
			this.b[19] = Color.FromArgb(255, 230, 158);
			this.b[20] = Color.FromArgb(255, 189, 105);
			this.b[21] = Color.FromArgb(255, 172, 67);
			this.b[22] = Color.FromArgb(251, 140, 60);
			this.b[23] = Color.FromArgb(254, 185, 102);
			this.a[0] = Color.FromArgb(165, 191, 225);
			this.a[1] = Color.FromArgb(165, 191, 225);
			this.a[2] = Color.White;
			this.a[3] = Color.FromArgb(205, 220, 239);
			this.a[8] = Color.FromArgb(101, 147, 207);
			this.a[5] = Color.White;
			this.a[6] = Color.FromArgb(196, 221, 255);
			this.a[9] = Color.FromArgb(165, 191, 225);
			this.a[10] = JNSDI.a(this.a[5], this.a[6], 0.6f);
			this.a[11] = JNSDI.a(this.a[5], this.a[6], 0.2f);
			this.a[12] = this.a[7];
			this.a[41] = Color.FromArgb(153, 198, 255);
			this.a[28] = JNSDI.a(janusColorScheme.ControlColor, janusColorScheme.WindowColor, 0.27f);
			this.a[29] = janusColorScheme.ControlColor;
			this.a[30] = janusColorScheme.ControlTextColor;
			this.a[15] = this.a[8];
			this.a[13] = Color.FromArgb(249, 217, 159);
			this.a[16] = Color.FromArgb(255, 213, 141);
			this.a[14] = Color.FromArgb(241, 193, 95);
			this.a[17] = Color.FromArgb(242, 149, 54);
			this.a[34] = janusColorScheme.ControlDarkColor;
			this.a[22] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[23] = janusColorScheme.ControlColor;
			this.a[24] = Color.Black;
			this.a[25] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlDarkColor, 0f);
			this.a[26] = JNSDI.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.67f);
			this.a[27] = Color.Black;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			return true;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002F03C File Offset: 0x0002D23C
		private bool h()
		{
			JanusColorScheme janusColorScheme;
			if (this.a != null)
			{
				janusColorScheme = this.a;
			}
			else
			{
				janusColorScheme = new JanusColorScheme();
			}
			this.a[37] = janusColorScheme.HighlightColor;
			this.a[38] = janusColorScheme.HighlightTextColor;
			this.a[35] = janusColorScheme.WindowColor;
			this.a[36] = janusColorScheme.WindowTextColor;
			this.a[0] = janusColorScheme.ControlDarkColor;
			this.a[1] = Color.Empty;
			this.a[3] = Color.Empty;
			this.a[2] = janusColorScheme.ControlColor;
			this.a[4] = janusColorScheme.ControlDarkColor;
			this.a[5] = janusColorScheme.ControlColor;
			this.a[6] = Color.Empty;
			this.a[7] = janusColorScheme.ControlTextColor;
			this.a[9] = janusColorScheme.ControlDarkColor;
			this.a[8] = janusColorScheme.ControlDarkColor;
			this.a[10] = janusColorScheme.ControlColor;
			this.a[11] = Color.Empty;
			this.a[12] = janusColorScheme.ControlTextColor;
			this.a[15] = janusColorScheme.HighlightColor;
			this.a[39] = janusColorScheme.ControlDarkColor;
			this.a[40] = janusColorScheme.DisabledColor;
			this.a[41] = this.a[9];
			return true;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0002F258 File Offset: 0x0002D458
		internal string a()
		{
			return this.a;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0002F260 File Offset: 0x0002D460
		private bool i()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				if (this.a == null)
				{
					JanusColorScheme janusColorScheme = new JanusColorScheme();
				}
				IntPtr a_ = JNSDB.a(IntPtr.Zero, global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ"));
				int oleColor = JNSDB.a(a_, 13);
				Color color = ColorTranslator.FromOle(oleColor);
				JNSDB.a(ref a_);
				Color color2 = Color.Empty;
				Color color3 = Color.Empty;
				Color color4 = SystemColors.Highlight;
				Color color5 = Color.Empty;
				Color color6 = Color.Empty;
				if (color.R == 147 && color.G == 160 && color.B == 112)
				{
					this.a = global::a.a("ᒸᒵᒲᒿᒮ");
					this.b = true;
					color4 = Color.FromArgb(147, 160, 112);
					color5 = Color.FromArgb(182, 198, 141);
					color6 = Color.FromArgb(147, 160, 112);
				}
				else
				{
					if (color.R == 178 && color.G == 180 && color.B == 191)
					{
						this.a = global::a.a("ᒼᒲᒵᒿᒮᒻ");
						this.j();
						return true;
					}
					if (color.R != 49 || color.G != 106 || color.B != 197)
					{
						return false;
					}
					this.a = global::a.a("ᒭᒮᒯᒪᒾᒵᒽ");
					color4 = Color.FromArgb(49, 106, 197);
					color5 = Color.FromArgb(193, 210, 237);
					color6 = Color.FromArgb(152, 180, 226);
				}
				color2 = Color.FromArgb(236, 233, 216);
				color3 = Color.FromArgb(197, 194, 184);
				this.a[5] = Color.FromArgb(250, 249, 245);
				this.a[6] = Color.FromArgb(192, 192, 168);
				this.a[28] = Color.FromArgb(250, 249, 245);
				this.a[29] = Color.FromArgb(192, 192, 168);
				this.a[37] = color4;
				this.a[38] = Color.White;
				this.a[35] = SystemColors.Window;
				this.a[36] = SystemColors.WindowText;
				this.a[20] = JNSDI.a(color2, SystemColors.Window, 0.5f);
				this.a[21] = SystemColors.WindowText;
				this.a[18] = SystemColors.Window;
				this.a[19] = SystemColors.WindowText;
				this.a[30] = Color.Black;
				this.a[32] = color2;
				this.a[31] = Color.FromArgb(138, 134, 122);
				this.a[9] = color3;
				this.a[8] = color3;
				this.a[0] = color3;
				this.a[1] = color3;
				this.a[2] = JNSDI.a(color2, color3, 0.75f);
				this.a[3] = JNSDI.a(color2, SystemColors.Window, 0.75f);
				this.a[4] = JNSDI.a(color3, SystemColors.ControlText, 0.5f);
				this.a[7] = SystemColors.ControlText;
				this.a[10] = this.a[5];
				this.a[11] = this.a[6];
				this.a[12] = SystemColors.ControlText;
				this.a[13] = color5;
				this.a[16] = color6;
				this.a[14] = color5;
				this.a[17] = color6;
				this.a[15] = color4;
				this.a[33] = color2;
				this.a[34] = color3;
				this.a[22] = color2;
				this.a[23] = color3;
				this.a[24] = SystemColors.ControlText;
				this.a[25] = color4;
				this.a[26] = color4;
				this.a[27] = Color.White;
				this.a[39] = color3;
				this.a[40] = color2;
				this.a[41] = JNSDI.a(color3, Color.Black, 0.75f);
				result = true;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0002F890 File Offset: 0x0002DA90
		private bool j()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				JanusColorScheme janusColorScheme = this.a;
				if (janusColorScheme == null)
				{
					janusColorScheme = new JanusColorScheme();
				}
				bool flag = false;
				string colorScheme = VisualStyleInformation.ColorScheme;
				if (colorScheme != null && colorScheme.ToUpper() == global::a.a("ᒷᒸᒻᒶᒪᒵᒬᒸᒵᒸᒻ"))
				{
					flag = true;
				}
				IntPtr a_ = JNSDB.a(IntPtr.Zero, global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ"));
				int oleColor = JNSDB.a(a_, 13);
				Color color = ColorTranslator.FromOle(oleColor);
				if (color.R == 147 && color.G == 160 && color.B == 112)
				{
					this.a = global::a.a("ᒸᒵᒲᒿᒮ");
					this.b = true;
					this.a[32] = Color.FromArgb(242, 241, 228);
					this.a[31] = Color.FromArgb(96, 128, 88);
					this.a[5] = Color.FromArgb(242, 241, 228);
					this.a[6] = Color.FromArgb(218, 218, 170);
					this.a[7] = janusColorScheme.ControlTextColor;
					this.a[33] = Color.FromArgb(230, 229, 199);
					this.a[20] = JNSDI.a(Color.White, this.a[6], 0.5f);
					this.a[22] = JNSDI.a(Color.White, Color.FromArgb(210, 223, 174), 0.5f);
					this.a[23] = Color.FromArgb(210, 223, 174);
					this.a[24] = Color.FromArgb(90, 107, 70);
					this.a[25] = Color.FromArgb(175, 192, 130);
					this.a[26] = Color.FromArgb(99, 122, 68);
					this.a[27] = Color.White;
					this.a[9] = Color.FromArgb(187, 195, 149);
					this.a[8] = JNSDI.a(Color.FromArgb(218, 218, 170), Color.FromArgb(96, 128, 88), 0.5f);
					this.a[28] = Color.FromArgb(244, 247, 222);
					this.a[29] = Color.FromArgb(181, 196, 143);
					this.a[30] = janusColorScheme.ControlTextColor;
					this.a[0] = Color.FromArgb(151, 160, 123);
					this.a[1] = Color.FromArgb(151, 160, 123);
					this.a[3] = Color.FromArgb(242, 241, 228);
					this.a[2] = Color.FromArgb(218, 218, 170);
					this.a[4] = Color.FromArgb(96, 128, 88);
					this.a[10] = this.a[5];
					this.a[11] = this.a[6];
					this.a[12] = janusColorScheme.ControlTextColor;
					this.a[15] = Color.FromArgb(96, 128, 88);
				}
				else if (color.R == 178 && color.G == 180 && color.B == 191)
				{
					this.a = global::a.a("ᒼᒲᒵᒿᒮᒻ");
					this.a[32] = Color.FromArgb(243, 243, 247);
					this.a[31] = Color.FromArgb(124, 124, 148);
					this.a[5] = Color.FromArgb(240, 240, 248);
					this.a[6] = JNSDI.a(Color.White, Color.FromArgb(147, 145, 176), 0.25f);
					this.a[7] = janusColorScheme.ControlTextColor;
					this.a[33] = Color.FromArgb(217, 216, 229);
					this.a[20] = JNSDI.a(Color.White, this.a[6], 0.75f);
					this.a[28] = Color.FromArgb(245, 246, 252);
					this.a[29] = Color.FromArgb(147, 145, 176);
					this.a[30] = Color.Black;
					this.a[22] = JNSDI.a(Color.White, Color.FromArgb(208, 208, 223), 0.5f);
					this.a[23] = JNSDI.a(Color.White, Color.FromArgb(169, 168, 191), 0f);
					this.a[25] = Color.FromArgb(168, 167, 191);
					this.a[26] = Color.FromArgb(112, 111, 145);
					this.a[27] = Color.White;
					this.a[24] = Color.FromArgb(92, 91, 121);
					this.a[9] = Color.FromArgb(124, 124, 148);
					this.a[8] = Color.FromArgb(124, 124, 148);
					this.a[0] = Color.FromArgb(155, 154, 179);
					this.a[1] = Color.FromArgb(155, 154, 179);
					this.a[3] = Color.FromArgb(243, 243, 247);
					this.a[2] = Color.FromArgb(216, 216, 230);
					this.a[4] = Color.FromArgb(155, 154, 179);
					this.a[5] = Color.FromArgb(240, 240, 248);
					this.a[6] = JNSDI.a(Color.White, Color.FromArgb(147, 145, 176), 0.25f);
					this.a[7] = Color.Black;
					this.a[10] = Color.FromArgb(234, 234, 240);
					this.a[11] = Color.FromArgb(194, 192, 210);
					this.a[12] = SystemColors.ControlText;
					this.a[15] = Color.FromArgb(124, 124, 148);
				}
				else
				{
					if (!flag && (color.R != 49 || color.G != 106 || color.B != 197))
					{
						JNSDB.a(ref a_);
						return false;
					}
					this.a = global::a.a("ᒭᒮᒯᒪᒾᒵᒽ");
					this.a[32] = Color.FromArgb(196, 218, 250);
					this.a[33] = this.a[32];
					this.a[20] = JNSDI.a(Color.White, this.a[32], 0.5f);
					this.a[5] = Color.FromArgb(234, 242, 253);
					this.a[6] = Color.FromArgb(160, 191, 245);
					this.a[7] = Color.Black;
					this.a[0] = Color.FromArgb(144, 153, 174);
					this.a[1] = Color.FromArgb(144, 153, 174);
					JNSDB.a(a_, 13);
					Color controlLight = SystemColors.ControlLight;
					this.a[2] = JNSDI.a(Color.FromArgb(196, 218, 250), this.a[0], 0.75f);
					this.a[3] = JNSDI.a(Color.FromArgb(196, 218, 250), controlLight, 0.5f);
					this.a[4] = JNSDI.a(Color.Black, Color.FromArgb(144, 153, 174), 0.25f);
					this.a[9] = Color.FromArgb(106, 140, 203);
					this.a[8] = Color.FromArgb(106, 140, 203);
					this.a[10] = this.a[32];
					this.a[11] = Color.FromArgb(139, 171, 231);
					this.a[12] = SystemColors.ControlText;
					this.a[15] = Color.FromArgb(0, 45, 150);
					this.a[25] = Color.FromArgb(89, 135, 214);
					this.a[26] = Color.FromArgb(0, 45, 150);
					this.a[27] = Color.White;
					this.a[22] = JNSDI.a(Color.White, Color.FromArgb(196, 219, 249), 0.5f);
					this.a[23] = JNSDI.a(Color.White, Color.FromArgb(101, 143, 224), 0.25f);
					this.a[24] = Color.FromArgb(0, 45, 134);
					this.a[28] = Color.FromArgb(223, 237, 255);
					this.a[29] = Color.FromArgb(123, 164, 224);
					this.a[30] = Color.Black;
					this.a[31] = Color.FromArgb(0, 45, 150);
				}
				this.a[40] = SystemColors.Control;
				this.a[38] = janusColorScheme.HighlightTextColor;
				this.a[37] = janusColorScheme.HighlightColor;
				this.a[35] = janusColorScheme.WindowColor;
				this.a[36] = janusColorScheme.WindowTextColor;
				this.a[13] = Color.FromArgb(255, 244, 204);
				this.a[14] = Color.FromArgb(255, 208, 145);
				this.a[16] = Color.FromArgb(254, 138, 72);
				this.a[17] = Color.FromArgb(255, 203, 135);
				this.a[18] = janusColorScheme.WindowColor;
				this.a[19] = janusColorScheme.WindowTextColor;
				this.a[34] = SystemColors.GrayText;
				this.a[39] = SystemColors.ControlDark;
				this.a[30] = janusColorScheme.ControlTextColor;
				this.a[12] = janusColorScheme.ControlTextColor;
				this.a[7] = janusColorScheme.ControlTextColor;
				this.a[41] = this.a[9];
				JNSDB.a(ref a_);
				result = true;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000307F8 File Offset: 0x0002E9F8
		internal bool k()
		{
			return this.a;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00030800 File Offset: 0x0002EA00
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x040001D1 RID: 465
		private const string _Deleted;

		// Token: 0x040001D2 RID: 466
		private const string $FD$A05;

		// Token: 0x040001D3 RID: 467
		private const int _Deleted;

		// Token: 0x040001D4 RID: 468
		private const int $FD$A07;

		// Token: 0x040001D5 RID: 469
		private VisualStyle a;

		// Token: 0x040001D6 RID: 470
		private bool a;

		// Token: 0x040001D7 RID: 471
		private Color[] a;

		// Token: 0x040001D8 RID: 472
		private Color[] b;

		// Token: 0x040001D9 RID: 473
		private JanusColorScheme a;

		// Token: 0x040001DA RID: 474
		private Office2007ColorScheme a;

		// Token: 0x040001DB RID: 475
		private Color a = Color.Empty;

		// Token: 0x040001DC RID: 476
		private bool b;

		// Token: 0x040001DD RID: 477
		private string a;
	}
}
