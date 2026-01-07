using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x02000018 RID: 24
	public class Office2007ControlRenderer
	{
		// Token: 0x0600018F RID: 399 RVA: 0x000129C0 File Offset: 0x000119C0
		internal Office2007ControlRenderer(Office2007ColorScheme colorScheme, Color customColor)
		{
			this.a = colorScheme;
			this.a = customColor;
			this.a();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000129DC File Offset: 0x000119DC
		private void a()
		{
			switch (this.a)
			{
			case Office2007ColorScheme.Silver:
				this.c();
				return;
			case Office2007ColorScheme.Black:
				this.b();
				return;
			case Office2007ColorScheme.Custom:
			{
				float brightness = this.a.GetBrightness();
				if (brightness <= 0.25f)
				{
					this.d();
					return;
				}
				if (brightness >= 0.75f)
				{
					this.f();
					return;
				}
				this.e();
				return;
			}
			default:
				this.g();
				return;
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00012A4C File Offset: 0x00011A4C
		private void b()
		{
			this.ControlColor = Color.FromArgb(240, 241, 242);
			this.ControlTextColor = Color.FromArgb(0, 0, 0);
			this.BorderColor = Color.FromArgb(137, 137, 137);
			this.BorderRibbonEditColor = Color.FromArgb(137, 137, 137);
			this.BackgroundRibbonEditColor = Color.FromArgb(232, 232, 232);
			this.EditButtonColor1 = Color.FromArgb(236, 240, 245);
			this.EditButtonColor2 = Color.FromArgb(228, 233, 239);
			this.EditButtonColor3 = Color.FromArgb(223, 228, 235);
			this.EditButtonColor4 = Color.FromArgb(239, 242, 246);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Color.FromArgb(202, 207, 213);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Color.FromArgb(162, 172, 185);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxBackground = Color.FromArgb(244, 244, 244);
			this.CheckBoxHotBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(244, 244, 244);
			this.CheckBoxPressedBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(229, 236, 247);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Color.FromArgb(174, 177, 181);
			this.CheckBoxDisabledInnerBorder1 = Color.FromArgb(224, 226, 229);
			this.CheckBoxDisabledInnerBorder2 = Color.FromArgb(242, 243, 243);
			this.CheckBoxDisabledInnerColor1 = Color.FromArgb(238, 240, 242);
			this.CheckBoxDisabledInnerColor2 = Color.FromArgb(252, 252, 252);
			this.CheckMarkColor = Color.FromArgb(72, 105, 148);
			this.CheckMarkDisabled = Color.FromArgb(176, 190, 208);
			this.GlyphColor = Color.FromArgb(124, 124, 124);
			this.DisabledGlyphColor = Color.FromArgb(183, 183, 183);
			this.BorderDisabledColor = Color.FromArgb(204, 204, 204);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Color.FromArgb(172, 168, 153);
			this.DisabledTextColor = Color.FromArgb(141, 141, 141);
			this.SelectedBackColor = Color.FromArgb(195, 195, 195);
			this.SelectedForeColor = Color.Black;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00012F8C File Offset: 0x00011F8C
		private void c()
		{
			this.ControlColor = Color.FromArgb(240, 241, 242);
			this.ControlTextColor = Color.FromArgb(0, 0, 0);
			this.BorderColor = Color.FromArgb(134, 134, 134);
			this.BorderRibbonEditColor = Color.FromArgb(169, 177, 184);
			this.BackgroundRibbonEditColor = Color.FromArgb(232, 234, 236);
			this.EditButtonColor1 = Color.FromArgb(236, 240, 245);
			this.EditButtonColor2 = Color.FromArgb(228, 233, 239);
			this.EditButtonColor3 = Color.FromArgb(223, 228, 235);
			this.EditButtonColor4 = Color.FromArgb(239, 242, 246);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Color.FromArgb(202, 207, 213);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Color.FromArgb(162, 172, 185);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxBackground = Color.FromArgb(244, 244, 244);
			this.CheckBoxHotBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(244, 244, 244);
			this.CheckBoxPressedBorder = Color.FromArgb(132, 132, 132);
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(229, 236, 247);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Color.FromArgb(174, 177, 181);
			this.CheckBoxDisabledInnerBorder1 = Color.FromArgb(224, 226, 229);
			this.CheckBoxDisabledInnerBorder2 = Color.FromArgb(242, 243, 243);
			this.CheckBoxDisabledInnerColor1 = Color.FromArgb(238, 240, 242);
			this.CheckBoxDisabledInnerColor2 = Color.FromArgb(252, 252, 252);
			this.CheckMarkColor = Color.FromArgb(72, 105, 148);
			this.CheckMarkDisabled = Color.FromArgb(176, 190, 208);
			this.GlyphColor = Color.FromArgb(124, 124, 124);
			this.DisabledGlyphColor = Color.FromArgb(183, 183, 183);
			this.BorderDisabledColor = Color.FromArgb(204, 204, 204);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Color.FromArgb(141, 141, 141);
			this.SelectedBackColor = Color.FromArgb(195, 195, 195);
			this.SelectedForeColor = Color.Black;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000134B0 File Offset: 0x000124B0
		private void d()
		{
			Color color = Office2007ControlRenderer.a(this.a, Color.White, 50);
			Color checkBoxBorder = color;
			Color color2 = Office2007ControlRenderer.a(this.a, Color.White, 25);
			Color color3 = Office2007ControlRenderer.a(this.a, Color.White, 10);
			Color glyphColor = this.a;
			Office2007ControlRenderer.a(this.a, Color.White, 65);
			Office2007ControlRenderer.a(this.a, Color.White, 75);
			Color controlColor = Office2007ControlRenderer.a(this.a, Color.White, 90);
			this.BorderColor = Office2007ControlRenderer.a(this.a, Color.White, 35);
			this.BorderRibbonEditColor = Office2007ControlRenderer.a(this.a, Color.White, 45);
			this.BackgroundRibbonEditColor = Office2007ControlRenderer.a(this.a, Color.White, 87);
			this.EditButtonColor1 = Office2007ControlRenderer.a(this.a, Color.White, 95);
			this.EditButtonColor2 = Office2007ControlRenderer.a(this.a, Color.White, 85);
			this.EditButtonColor3 = Office2007ControlRenderer.a(this.a, Color.White, 75);
			this.EditButtonColor4 = Office2007ControlRenderer.a(this.a, Color.White, 90);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Office2007ControlRenderer.a(color, Color.FromArgb(224, 224, 224), 60);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Office2007ControlRenderer.a(color, Color.FromArgb(192, 192, 192), 60);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = checkBoxBorder;
			this.CheckBoxBackground = Color.White;
			this.CheckBoxHotBorder = color2;
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(222, 234, 250);
			this.CheckBoxPressedBorder = color2;
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(193, 216, 245);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Office2007ControlRenderer.a(color, Color.FromArgb(228, 228, 228), 85);
			this.CheckBoxDisabledInnerBorder1 = Office2007ControlRenderer.a(color, Color.FromArgb(236, 236, 236), 90);
			this.CheckBoxDisabledInnerBorder2 = Office2007ControlRenderer.a(color, Color.White, 95);
			this.CheckBoxDisabledInnerColor1 = Office2007ControlRenderer.a(color, Color.White, 90);
			this.CheckBoxDisabledInnerColor2 = Office2007ControlRenderer.a(color, Color.White, 95);
			this.CheckMarkColor = color3;
			this.CheckMarkDisabled = Office2007ControlRenderer.a(color, Color.FromArgb(160, 160, 160), 75);
			this.GlyphColor = glyphColor;
			this.DisabledGlyphColor = Office2007ControlRenderer.a(color, Color.FromArgb(160, 160, 160), 75);
			this.BorderDisabledColor = Color.FromArgb(174, 177, 181);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Office2007ControlRenderer.a(this.a, Color.FromArgb(144, 144, 144), 75);
			this.ControlColor = controlColor;
			this.ControlTextColor = color3;
			this.SelectedBackColor = Office2007ControlRenderer.a(this.a, Color.White, 65);
			this.SelectedForeColor = this.ControlTextColor;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x000139F4 File Offset: 0x000129F4
		private void e()
		{
			Color color = this.a;
			Color checkBoxBorder = Office2007ControlRenderer.a(color, Color.White, 25);
			Color color2 = color;
			Color color3 = Office2007ControlRenderer.a(color, Color.Black, 25);
			Color color4 = Office2007ControlRenderer.a(color, Color.Black, 50);
			Office2007ControlRenderer.a(color, Color.White, 50);
			Office2007ControlRenderer.a(color, Color.White, 75);
			Color controlColor = Office2007ControlRenderer.a(color, Color.White, 90);
			this.BorderColor = color2;
			this.BorderRibbonEditColor = Office2007ControlRenderer.a(color, Color.White, 10);
			this.BackgroundRibbonEditColor = Office2007ControlRenderer.a(color, Color.White, 80);
			this.EditButtonColor1 = Office2007ControlRenderer.a(this.a, Color.White, 95);
			this.EditButtonColor2 = Office2007ControlRenderer.a(this.a, Color.White, 85);
			this.EditButtonColor3 = Office2007ControlRenderer.a(this.a, Color.White, 75);
			this.EditButtonColor4 = Office2007ControlRenderer.a(this.a, Color.White, 90);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Office2007ControlRenderer.a(color, Color.FromArgb(224, 224, 224), 60);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Office2007ControlRenderer.a(color, Color.FromArgb(192, 192, 192), 60);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = checkBoxBorder;
			this.CheckBoxBackground = Color.White;
			this.CheckBoxHotBorder = color2;
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(222, 234, 250);
			this.CheckBoxPressedBorder = color2;
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(193, 216, 245);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Office2007ControlRenderer.a(color, Color.FromArgb(228, 228, 228), 85);
			this.CheckBoxDisabledInnerBorder1 = Office2007ControlRenderer.a(color, Color.FromArgb(236, 236, 236), 90);
			this.CheckBoxDisabledInnerBorder2 = Office2007ControlRenderer.a(color, Color.White, 95);
			this.CheckBoxDisabledInnerColor1 = Office2007ControlRenderer.a(color, Color.White, 90);
			this.CheckBoxDisabledInnerColor2 = Office2007ControlRenderer.a(color, Color.White, 95);
			this.CheckMarkColor = color3;
			this.CheckMarkDisabled = Office2007ControlRenderer.a(color, Color.FromArgb(160, 160, 160), 75);
			this.GlyphColor = color4;
			this.DisabledGlyphColor = color3;
			this.BorderDisabledColor = Color.FromArgb(174, 177, 181);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Office2007ControlRenderer.a(this.a, Color.FromArgb(144, 144, 144), 75);
			this.ControlColor = controlColor;
			this.ControlTextColor = color4;
			this.SelectedBackColor = Office2007ControlRenderer.a(this.a, Color.White, 65);
			this.SelectedForeColor = this.ControlTextColor;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00013EE4 File Offset: 0x00012EE4
		private void f()
		{
			Color a_ = this.a;
			Color borderColor = Office2007ControlRenderer.a(a_, Color.Black, 20);
			Color color = Office2007ControlRenderer.a(a_, Color.Black, 35);
			Color color2 = Office2007ControlRenderer.a(a_, Color.Black, 50);
			Office2007ControlRenderer.a(a_, Color.White, 50);
			Color controlColor = Office2007ControlRenderer.a(a_, Color.White, 75);
			Office2007ControlRenderer.a(a_, Color.White, 90);
			this.BorderColor = borderColor;
			this.BorderRibbonEditColor = this.BorderColor;
			this.BackgroundRibbonEditColor = Office2007ControlRenderer.a(this.a, Color.White, 70);
			this.EditButtonColor1 = Office2007ControlRenderer.a(this.a, Color.White, 90);
			this.EditButtonColor2 = Office2007ControlRenderer.a(this.a, Color.White, 70);
			this.EditButtonColor3 = Office2007ControlRenderer.a(this.a, Color.White, 40);
			this.EditButtonColor4 = Office2007ControlRenderer.a(this.a, Color.White, 70);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Office2007ControlRenderer.a(a_, Color.FromArgb(224, 224, 224), 60);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Office2007ControlRenderer.a(a_, Color.FromArgb(192, 192, 192), 60);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = this.BorderColor;
			this.CheckBoxBackground = Color.White;
			this.CheckBoxHotBorder = color;
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(222, 234, 250);
			this.CheckBoxPressedBorder = color;
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(193, 216, 245);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Office2007ControlRenderer.a(a_, Color.FromArgb(228, 228, 228), 85);
			this.CheckBoxDisabledInnerBorder1 = Office2007ControlRenderer.a(a_, Color.FromArgb(236, 236, 236), 90);
			this.CheckBoxDisabledInnerBorder2 = Office2007ControlRenderer.a(a_, Color.White, 95);
			this.CheckBoxDisabledInnerColor1 = Office2007ControlRenderer.a(a_, Color.White, 90);
			this.CheckBoxDisabledInnerColor2 = Office2007ControlRenderer.a(a_, Color.White, 95);
			this.CheckMarkColor = color;
			this.CheckMarkDisabled = Office2007ControlRenderer.a(a_, Color.FromArgb(160, 160, 160), 75);
			this.GlyphColor = color2;
			this.DisabledGlyphColor = color;
			this.BorderDisabledColor = Color.FromArgb(174, 177, 181);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Office2007ControlRenderer.a(this.a, Color.FromArgb(144, 144, 144), 75);
			this.ControlColor = controlColor;
			this.ControlTextColor = color2;
			this.SelectedBackColor = Office2007ControlRenderer.a(this.a, Color.White, 55);
			this.SelectedForeColor = Color.Black;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000143D0 File Offset: 0x000133D0
		internal static Color a(Color A_0, Color A_1, int A_2)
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

		// Token: 0x06000197 RID: 407 RVA: 0x00014470 File Offset: 0x00013470
		private void g()
		{
			this.ControlColor = Color.FromArgb(227, 239, 255);
			this.ControlTextColor = Color.FromArgb(21, 74, 147);
			this.BorderColor = Color.FromArgb(101, 147, 207);
			this.BorderRibbonEditColor = Color.FromArgb(171, 193, 222);
			this.BackgroundRibbonEditColor = Color.FromArgb(234, 242, 251);
			this.b = Color.FromArgb(162, 190, 225);
			this.c = Color.FromArgb(194, 215, 242);
			this.d = Color.FromArgb(164, 194, 234);
			this.e = Color.FromArgb(136, 170, 214);
			this.f = Color.FromArgb(86, 125, 176);
			this.g = Color.FromArgb(101, 145, 205);
			this.EditButtonColor1 = Color.FromArgb(228, 240, 254);
			this.EditButtonColor2 = Color.FromArgb(213, 227, 246);
			this.EditButtonColor3 = Color.FromArgb(207, 223, 243);
			this.EditButtonColor4 = Color.FromArgb(232, 241, 253);
			this.BorderHotColor = Color.FromArgb(219, 206, 153);
			this.BorderPressedColor1 = Color.FromArgb(154, 143, 99);
			this.BorderPressedColor2 = Color.FromArgb(177, 165, 114);
			this.EditButtonHot1 = Color.FromArgb(255, 252, 226);
			this.EditButtonHot2 = Color.FromArgb(255, 232, 150);
			this.EditButtonHot3 = Color.FromArgb(255, 217, 117);
			this.EditButtonHot4 = Color.FromArgb(255, 231, 165);
			this.EditButtonHotInnerBorder = Color.FromArgb(224, 255, 255, 255);
			this.EditButtonPressed1 = Color.FromArgb(239, 189, 119);
			this.EditButtonPressed2 = Color.FromArgb(228, 213, 174);
			this.EditButtonPressed3 = Color.FromArgb(255, 168, 56);
			this.EditButtonPressed4 = Color.FromArgb(255, 212, 86);
			this.EditButtonPressedInnerBorder = Color.FromArgb(96, 255, 255, 255);
			this.CheckBoxInnerColor1 = Color.FromArgb(202, 207, 213);
			this.CheckBoxInnerColor2 = Color.White;
			this.CheckBoxInnerBorder1 = Color.FromArgb(162, 172, 185);
			this.CheckBoxInnerBorder2 = Color.White;
			this.CheckBoxBorder = Color.FromArgb(171, 193, 222);
			this.CheckBoxBackground = Color.White;
			this.CheckBoxHotBorder = Color.FromArgb(85, 119, 163);
			this.CheckBoxHotInnerBorder1 = Color.FromArgb(250, 211, 114);
			this.CheckBoxHotInnerBorder2 = Color.White;
			this.CheckBoxHotInnerColor1 = Color.FromArgb(252, 227, 170);
			this.CheckBoxHotInnerColor2 = Color.White;
			this.CheckBoxHotBackground = Color.FromArgb(222, 234, 250);
			this.CheckBoxPressedBorder = Color.FromArgb(85, 119, 163);
			this.CheckBoxPressedInnerBorder1 = Color.FromArgb(242, 137, 38);
			this.CheckBoxPressedInnerBorder2 = Color.FromArgb(250, 219, 186);
			this.CheckBoxPressedInnerColor1 = Color.FromArgb(255, 208, 103);
			this.CheckBoxPressedInnerColor2 = Color.White;
			this.CheckBoxPressedBackground = Color.FromArgb(193, 216, 245);
			this.CheckBoxDisabledBackground = Color.White;
			this.CheckBoxDisabledBorder = Color.FromArgb(174, 177, 181);
			this.CheckBoxDisabledInnerBorder1 = Color.FromArgb(224, 226, 229);
			this.CheckBoxDisabledInnerBorder2 = Color.FromArgb(242, 243, 243);
			this.CheckBoxDisabledInnerColor1 = Color.FromArgb(238, 240, 242);
			this.CheckBoxDisabledInnerColor2 = Color.FromArgb(252, 252, 252);
			this.CheckMarkColor = Color.FromArgb(72, 105, 148);
			this.CheckMarkDisabled = Color.FromArgb(176, 190, 208);
			this.GlyphColor = Color.FromArgb(86, 125, 177);
			this.DisabledGlyphColor = Color.FromArgb(141, 141, 141);
			this.BorderDisabledColor = Color.FromArgb(177, 187, 198);
			this.DisabledBackgroundColor = Color.FromArgb(239, 239, 239);
			this.DisabledForegroundColor = Color.FromArgb(172, 168, 153);
			this.SelectedBackColor = Color.FromArgb(174, 196, 232);
			this.SelectedForeColor = Color.Black;
			this.SelectedInactiveBackColor = this.ControlColor;
			this.SelectedInactiveForeColor = this.ControlTextColor;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00014A14 File Offset: 0x00013A14
		public void DrawBorder(Graphics g, Rectangle r, bool hot, bool pressed, bool disabled, bool isRibbonControl)
		{
			if (disabled)
			{
				this.DrawBorderDisabled(g, r);
				return;
			}
			if (pressed)
			{
				this.DrawBorderPressed(g, r);
				return;
			}
			if (hot)
			{
				this.DrawBorderHot(g, r);
				return;
			}
			Pen pen;
			if (isRibbonControl)
			{
				pen = new Pen(this.BorderRibbonEditColor);
			}
			else
			{
				pen = new Pen(this.BorderColor);
			}
			g.DrawLines(pen, new Point[]
			{
				new Point(r.X, r.Y),
				new Point(r.Right - 1, r.Y),
				new Point(r.Right - 1, r.Bottom - 1),
				new Point(r.X, r.Bottom - 1),
				new Point(r.X, r.Y)
			});
			pen.Dispose();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00014B20 File Offset: 0x00013B20
		public void DrawBorderDisabled(Graphics g, Rectangle r)
		{
			Pen pen = new Pen(this.BorderDisabledColor);
			g.DrawLines(pen, new Point[]
			{
				new Point(r.X, r.Y),
				new Point(r.Right - 1, r.Y),
				new Point(r.Right - 1, r.Bottom - 1),
				new Point(r.X, r.Bottom - 1),
				new Point(r.X, r.Y)
			});
			pen.Dispose();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00014BF4 File Offset: 0x00013BF4
		public void DrawBorderHot(Graphics g, Rectangle r)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			Pen pen = new Pen(this.BorderHotColor);
			g.DrawLines(pen, new Point[]
			{
				new Point(r.X, r.Y),
				new Point(r.Right - 1, r.Y),
				new Point(r.Right - 1, r.Bottom - 1),
				new Point(r.X, r.Bottom - 1),
				new Point(r.X, r.Y)
			});
			pen.Dispose();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00014CD8 File Offset: 0x00013CD8
		private void a(Graphics A_1, Rectangle A_2, bool A_3, Color A_4)
		{
			int num = A_2.Width / 4;
			int num2 = num * 2 - 1;
			int num3 = A_2.X + (A_2.Width - num2) / 2;
			int num4 = A_2.Y + (A_2.Height - num) / 2;
			Brush brush = new SolidBrush(A_4);
			Brush brush2 = null;
			if (A_3)
			{
				brush2 = new SolidBrush(Color.White);
			}
			for (int i = 0; i < num; i++)
			{
				A_1.FillRectangle(brush, num3, num4, num2, 1);
				num4++;
				if (A_3)
				{
					A_1.FillRectangle(brush2, num3, num4, num2, 1);
				}
				num3++;
				num2 -= 2;
			}
			brush.Dispose();
			if (A_3)
			{
				brush2.Dispose();
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00014D80 File Offset: 0x00013D80
		private void b(Graphics A_1, Rectangle A_2, bool A_3, Color A_4)
		{
			int num = A_2.Width / 4;
			int num2 = num * 2 - 1;
			int num3 = A_2.X + (A_2.Width - num2) / 2;
			int num4 = A_2.Y + (A_2.Height - num) / 2 + num - 1;
			Brush brush = new SolidBrush(A_4);
			Brush brush2 = null;
			if (A_3)
			{
				brush2 = new SolidBrush(Color.White);
			}
			for (int i = 0; i < num; i++)
			{
				A_1.FillRectangle(brush, num3, num4, num2, 1);
				num4--;
				if (A_3)
				{
					A_1.FillRectangle(brush2, num3, num4, num2, 1);
				}
				num3++;
				num2 -= 2;
			}
			brush.Dispose();
			if (A_3)
			{
				brush2.Dispose();
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00014E2C File Offset: 0x00013E2C
		public void DrawBorderPressed(Graphics g, Rectangle r)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(r, 0, 1), this.BorderPressedColor1, this.BorderPressedColor2, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			g.DrawLines(pen, new Point[]
			{
				new Point(r.X, r.Y),
				new Point(r.Right - 1, r.Y),
				new Point(r.Right - 1, r.Bottom - 1),
				new Point(r.X, r.Bottom - 1),
				new Point(r.X, r.Y)
			});
			linearGradientBrush.Dispose();
			pen.Dispose();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00014F2C File Offset: 0x00013F2C
		public void DrawDropDownButton(Graphics g, Rectangle r, bool hot, bool pressed, bool disabled)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			this.DrawEditButtonBackground(g, r, hot, pressed, disabled);
			this.DrawButtonArrow(g, r, 1, hot, pressed, disabled);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00014F5C File Offset: 0x00013F5C
		public void DrawButtonArrow(Graphics g, Rectangle r, int direction, bool hot, bool pressed, bool disabled)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			if (direction > 0)
			{
				if (disabled)
				{
					this.a(g, r, true, this.DisabledGlyphColor);
					return;
				}
				this.a(g, r, true, this.GlyphColor);
				return;
			}
			else
			{
				if (disabled)
				{
					this.b(g, r, true, this.DisabledGlyphColor);
					return;
				}
				this.b(g, r, true, this.GlyphColor);
				return;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00014FC8 File Offset: 0x00013FC8
		public void DrawEditButtonDisabled(Graphics g, Rectangle r)
		{
			SolidBrush solidBrush = new SolidBrush(this.DisabledBackgroundColor);
			r.Width--;
			r.Inflate(0, -1);
			g.FillRectangle(solidBrush, r);
			solidBrush.Dispose();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00015008 File Offset: 0x00014008
		public void DrawEditButtonBackground(Graphics g, Rectangle r, bool hot, bool pressed, bool disabled)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			if (disabled)
			{
				this.DrawEditButtonDisabled(g, r);
				return;
			}
			if (pressed)
			{
				this.c(g, r);
				return;
			}
			if (hot)
			{
				this.b(g, r);
				return;
			}
			this.a(g, r);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00015058 File Offset: 0x00014058
		private Rectangle a(Rectangle A_1)
		{
			int num = (A_1.Y + A_1.Bottom) / 2;
			if (A_1.Height % 2 != 0)
			{
				num++;
			}
			return Rectangle.FromLTRB(A_1.X, A_1.Y, A_1.Right, num);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000150A4 File Offset: 0x000140A4
		private Rectangle b(Rectangle A_1)
		{
			int num = (A_1.Y + A_1.Bottom) / 2;
			if (A_1.Height % 2 != 0)
			{
				num++;
			}
			return Rectangle.FromLTRB(A_1.X, num, A_1.Right, A_1.Bottom);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000150F0 File Offset: 0x000140F0
		private void a(Graphics A_1, Rectangle A_2)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 0, 1), Color.White, Color.White, LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.EditButtonColor1,
					this.EditButtonColor2,
					this.EditButtonColor3,
					this.EditButtonColor4
				},
				Positions = new float[]
				{
					0f,
					0.48f,
					0.48f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, A_2);
			linearGradientBrush.Dispose();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000151A0 File Offset: 0x000141A0
		private void b(Graphics A_1, Rectangle A_2)
		{
			Rectangle rectangle = A_2;
			Rectangle rect = this.a(rectangle);
			Rectangle rect2 = Rectangle.FromLTRB(rect.X, rect.Y - 1, rect.Right, rect.Bottom);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect2, this.EditButtonHot1, this.EditButtonHot2, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			rect = this.b(rectangle);
			rect2 = Rectangle.FromLTRB(rect.X, rect.Y - 1, rect.Right, rect.Bottom);
			linearGradientBrush = new LinearGradientBrush(rect2, this.EditButtonHot3, this.EditButtonHot4, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(this.EditButtonHotInnerBorder);
			rectangle.Width--;
			rectangle.Height--;
			A_1.DrawRectangle(pen, rectangle);
			pen.Dispose();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00015288 File Offset: 0x00014288
		private void c(Graphics A_1, Rectangle A_2)
		{
			Rectangle rectangle = A_2;
			Rectangle rect = this.a(rectangle);
			Rectangle rect2 = Rectangle.FromLTRB(rect.X, rect.Y - 1, rect.Right, rect.Bottom);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect2, this.EditButtonPressed1, this.EditButtonPressed2, LinearGradientMode.Vertical);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			rect = this.b(rectangle);
			rect2 = Rectangle.FromLTRB(rect.X, rect.Y - 1, rect.Right, rect.Bottom);
			linearGradientBrush = new LinearGradientBrush(rect2, this.EditButtonPressed3, this.EditButtonPressed4, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(this.EditButtonPressedInnerBorder);
			rectangle.Width--;
			rectangle.Height--;
			A_1.DrawRectangle(pen, rectangle);
			pen.Dispose();
			rectangle.Width++;
			rectangle.Height++;
			SolidBrush solidBrush = new SolidBrush(Color.FromArgb(24, Color.Black));
			A_1.FillRectangle(solidBrush, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 2));
			A_1.FillRectangle(solidBrush, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1));
			A_1.FillRectangle(solidBrush, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1));
			solidBrush.Dispose();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001541C File Offset: 0x0001441C
		public void PaintCheckBox(Graphics g, Rectangle rect, CheckState checkState, bool hot, bool pressed, bool disabled)
		{
			Rectangle rectangle = Rectangle.Inflate(rect, -2, -2);
			bool flag = false;
			Brush brush;
			Color color;
			Color color2;
			Color color3;
			LinearGradientBrush linearGradientBrush;
			Color a_;
			if (disabled)
			{
				brush = new SolidBrush(this.CheckBoxDisabledBackground);
				color = this.CheckBoxDisabledBorder;
				if (checkState == CheckState.Indeterminate)
				{
					flag = true;
					color2 = Office2007ControlRenderer.a(this.CheckBoxPressedBorder, this.CheckBoxDisabledInnerBorder2, 75);
					color3 = Office2007ControlRenderer.a(this.CheckBoxPressedBorder, this.CheckBoxDisabledInnerBorder1, 75);
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 80), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 50), LinearGradientMode.ForwardDiagonal);
				}
				else
				{
					color2 = this.CheckBoxDisabledInnerBorder1;
					color3 = this.CheckBoxDisabledInnerBorder2;
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), this.CheckBoxDisabledInnerColor1, this.CheckBoxDisabledInnerColor2, LinearGradientMode.ForwardDiagonal);
				}
				a_ = this.CheckMarkDisabled;
			}
			else if (pressed)
			{
				brush = new SolidBrush(this.CheckBoxPressedBackground);
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), this.CheckBoxPressedInnerColor1, this.CheckBoxPressedInnerColor2, LinearGradientMode.ForwardDiagonal);
				color = this.CheckBoxPressedBorder;
				if (checkState == CheckState.Indeterminate)
				{
					color2 = Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.Black, 50);
					color3 = this.CheckBoxPressedBorder;
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 0), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 40), LinearGradientMode.ForwardDiagonal);
				}
				else
				{
					color2 = this.CheckBoxPressedInnerBorder1;
					color3 = this.CheckBoxPressedInnerBorder2;
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), this.CheckBoxPressedInnerColor1, this.CheckBoxPressedInnerColor2, LinearGradientMode.ForwardDiagonal);
				}
				a_ = this.CheckMarkColor;
			}
			else if (hot)
			{
				brush = new SolidBrush(this.CheckBoxHotBackground);
				color = this.CheckBoxHotBorder;
				if (checkState == CheckState.Indeterminate)
				{
					flag = true;
					color2 = this.CheckBoxPressedBorder;
					color3 = Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.Black, 50);
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 60), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 20), LinearGradientMode.ForwardDiagonal);
				}
				else
				{
					color2 = this.CheckBoxHotInnerBorder1;
					color3 = this.CheckBoxHotInnerBorder2;
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), this.CheckBoxHotInnerColor1, this.CheckBoxHotInnerColor2, LinearGradientMode.ForwardDiagonal);
				}
				a_ = this.CheckMarkColor;
			}
			else
			{
				brush = new SolidBrush(this.CheckBoxBackground);
				color = this.CheckBoxBorder;
				if (checkState == CheckState.Indeterminate)
				{
					flag = true;
					color2 = this.CheckBoxPressedBorder;
					color3 = Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.Black, 50);
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 40), Office2007ControlRenderer.a(this.CheckBoxPressedBorder, Color.White, 0), LinearGradientMode.ForwardDiagonal);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), this.CheckBoxInnerColor1, this.CheckBoxInnerColor2, LinearGradientMode.ForwardDiagonal);
					color2 = this.CheckBoxInnerBorder1;
					color3 = this.CheckBoxInnerBorder2;
				}
				a_ = this.CheckMarkColor;
			}
			linearGradientBrush.Blend = new Blend(4)
			{
				Positions = new float[]
				{
					0f,
					0.3f,
					0.6f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0f,
					0.9f,
					1f
				}
			};
			g.FillRectangle(brush, rect);
			g.FillRectangle(linearGradientBrush, rectangle);
			linearGradientBrush.Dispose();
			brush.Dispose();
			rectangle.Width--;
			rectangle.Height--;
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), color2, color3, LinearGradientMode.ForwardDiagonal);
			Blend blend = new Blend(3);
			if (flag)
			{
				blend.Positions = new float[]
				{
					0f,
					0.3f,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					0.7f,
					1f
				};
			}
			else
			{
				blend.Positions = new float[]
				{
					0f,
					0.7f,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					0.3f,
					1f
				};
			}
			linearGradientBrush.Blend = blend;
			Pen pen = new Pen(linearGradientBrush);
			g.DrawRectangle(pen, rectangle);
			pen.Dispose();
			linearGradientBrush.Dispose();
			pen = new Pen(color);
			rectangle = rect;
			rectangle.Width--;
			rectangle.Height--;
			g.DrawRectangle(pen, rectangle);
			pen.Dispose();
			if (checkState == CheckState.Checked)
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				rectangle = new Rectangle(rect.X + 2, rect.Y + 1, 9, 9);
				this.a(g, rectangle, a_);
				pen.Dispose();
				g.SmoothingMode = SmoothingMode.None;
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000158D4 File Offset: 0x000148D4
		private void a(Graphics A_1, Rectangle A_2, Color A_3)
		{
			Pen pen = new Pen(Color.White, 3f);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 5, A_2.X + 4, A_2.Y + 9);
			A_1.DrawLine(pen, A_2.X + 4, A_2.Y + 8, A_2.X + 7, A_2.Y + 1);
			pen.Dispose();
			pen = new Pen(A_3, 2f);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 5, A_2.X + 4, A_2.Y + 9);
			A_1.DrawLine(pen, A_2.X + 4, A_2.Y + 8, A_2.X + 7, A_2.Y + 1);
			pen.Dispose();
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000159B8 File Offset: 0x000149B8
		public void DrawFormBackground(Graphics g, Rectangle r)
		{
			if (r.Width == 0 || r.Height == 0)
			{
				return;
			}
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rectangle = new Rectangle(0, 0, 500, 250);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, this.b, this.c, 315f);
			rectangle = new Rectangle(0, 0, 465, 160);
			Rectangle rect = Rectangle.Intersect(r, rectangle);
			rect.Inflate(1, 1);
			g.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			GraphicsPath graphicsPath = new GraphicsPath();
			Rectangle rect2 = new Rectangle(r.X - 230, r.Y - 25, 2000, 1000);
			Rectangle rect3 = new Rectangle(r.X - 330, r.Y, 2000, 1000);
			Rectangle rect4 = new Rectangle(r.X - 200, r.Y - 35, 2000, 1000);
			Brush brush = new SolidBrush(Color.FromArgb(96, this.e));
			graphicsPath.AddEllipse(rect3);
			graphicsPath.AddEllipse(rect2);
			graphicsPath.FillMode = FillMode.Alternate;
			g.FillPath(brush, graphicsPath);
			graphicsPath.Dispose();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(rect4);
			graphicsPath.AddEllipse(rect2);
			g.FillPath(brush, graphicsPath);
			brush.Dispose();
			rect2.Inflate(-1, -1);
			GraphicsPath graphicsPath2 = new GraphicsPath();
			graphicsPath2.AddLine(rectangle.Right - 1, r.Y, r.Right, r.Y);
			graphicsPath2.AddLine(r.Right, r.Y, r.Right, r.Bottom);
			graphicsPath2.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
			graphicsPath2.AddLine(r.X, r.Bottom, r.X, rectangle.Bottom - 1);
			graphicsPath2.AddEllipse(rect2);
			graphicsPath2.FillMode = FillMode.Winding;
			Rectangle rect5;
			if (r.Height > rectangle.Height)
			{
				rect5 = r;
			}
			else
			{
				rect5 = rectangle;
			}
			linearGradientBrush = new LinearGradientBrush(rect5, this.d, this.e, LinearGradientMode.Vertical);
			Blend blend = new Blend();
			float num = (float)rectangle.Height / (float)rect5.Height;
			if (num > 1f)
			{
				num = 1f;
			}
			blend.Positions = new float[]
			{
				0f,
				num,
				1f
			};
			blend.Factors = new float[]
			{
				0f,
				1f,
				1f
			};
			linearGradientBrush.Blend = blend;
			g.FillPath(linearGradientBrush, graphicsPath2);
			linearGradientBrush.Dispose();
			if (r.Height > rectangle.Height)
			{
				rect5 = new Rectangle(r.X, rectangle.Bottom, r.Width, r.Height - rectangle.Height);
				if (rect5.Height < 45)
				{
					rect5.Height = 45;
				}
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect5, 0, 1), Color.Transparent, this.f, LinearGradientMode.Vertical);
				ColorBlend colorBlend = new ColorBlend();
				colorBlend.Colors = new Color[]
				{
					Color.Transparent,
					this.f,
					this.g
				};
				num = (float)rect5.Height * 0.65f;
				if (num < 45f)
				{
					num = 45f;
				}
				num /= (float)rect5.Height;
				if (num > 1f)
				{
					num = 1f;
				}
				colorBlend.Positions = new float[]
				{
					0f,
					num,
					1f
				};
				linearGradientBrush.InterpolationColors = colorBlend;
				g.FillRectangle(linearGradientBrush, rect5);
				linearGradientBrush.Dispose();
			}
			g.SmoothingMode = smoothingMode;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00015DC4 File Offset: 0x00014DC4
		public void PaintRadioButton(Graphics g, Rectangle rect, bool isChecked, bool hot, bool pressed, bool disabled)
		{
			Rectangle rect2 = rect;
			Rectangle rect3 = Rectangle.Inflate(rect, -2, -2);
			bool flag = false;
			rect.Inflate(-2, -2);
			Brush brush;
			Color color;
			Color color2;
			Color color3;
			LinearGradientBrush linearGradientBrush;
			Color color4;
			if (disabled)
			{
				brush = new SolidBrush(this.CheckBoxDisabledBackground);
				color = this.CheckBoxDisabledBorder;
				color2 = this.CheckBoxDisabledInnerBorder1;
				color3 = this.CheckBoxDisabledInnerBorder2;
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect3, 1, 1), this.CheckBoxDisabledInnerColor1, this.CheckBoxDisabledInnerColor2, LinearGradientMode.ForwardDiagonal);
				color4 = this.CheckMarkDisabled;
			}
			else if (pressed)
			{
				brush = new SolidBrush(this.CheckBoxPressedInnerBorder1);
				color = this.CheckBoxPressedBorder;
				color2 = this.CheckBoxPressedInnerBorder1;
				color3 = this.CheckBoxPressedInnerBorder2;
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect3, 1, 1), this.CheckBoxPressedInnerColor1, this.CheckBoxPressedInnerColor2, LinearGradientMode.ForwardDiagonal);
				color4 = this.CheckMarkColor;
			}
			else if (hot)
			{
				brush = new SolidBrush(this.CheckBoxHotInnerBorder1);
				color = this.CheckBoxHotBorder;
				color2 = this.CheckBoxHotInnerBorder1;
				color3 = this.CheckBoxHotInnerBorder2;
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect3, 1, 1), this.CheckBoxHotInnerColor1, this.CheckBoxHotInnerColor2, LinearGradientMode.ForwardDiagonal);
				color4 = this.CheckMarkColor;
			}
			else
			{
				brush = new SolidBrush(this.CheckBoxBackground);
				color = this.CheckBoxBorder;
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), this.CheckBoxInnerColor1, this.CheckBoxInnerColor2, LinearGradientMode.ForwardDiagonal);
				color2 = this.CheckBoxInnerBorder1;
				color3 = this.CheckBoxInnerBorder2;
				color4 = this.CheckMarkColor;
			}
			linearGradientBrush.Blend = new Blend(4)
			{
				Positions = new float[]
				{
					0f,
					0.45f,
					0.65f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0f,
					0.9f,
					1f
				}
			};
			g.FillEllipse(brush, rect2);
			brush.Dispose();
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.FillEllipse(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			rect3.Width--;
			rect3.Height--;
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), color2, color3, LinearGradientMode.ForwardDiagonal);
			Blend blend = new Blend(3);
			if (flag)
			{
				blend.Positions = new float[]
				{
					0f,
					0.3f,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					0.7f,
					1f
				};
			}
			else
			{
				blend.Positions = new float[]
				{
					0f,
					0.7f,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					0.3f,
					1f
				};
			}
			linearGradientBrush.Blend = blend;
			if (isChecked)
			{
				rect.Inflate(-1, -1);
				Brush brush2 = new SolidBrush(color4);
				g.FillEllipse(brush2, rect);
				brush2.Dispose();
				rect.Inflate(1, 1);
			}
			Pen pen = new Pen(linearGradientBrush);
			g.DrawEllipse(pen, rect);
			pen.Dispose();
			linearGradientBrush.Dispose();
			pen = new Pen(color);
			rect3 = rect;
			rect3.Width--;
			rect3.Height--;
			g.DrawEllipse(pen, rect2);
			pen.Dispose();
			g.SmoothingMode = smoothingMode;
		}

		// Token: 0x040001C9 RID: 457
		private Color a;

		// Token: 0x040001CA RID: 458
		private Office2007ColorScheme a;

		// Token: 0x040001CB RID: 459
		private Color b;

		// Token: 0x040001CC RID: 460
		private Color c;

		// Token: 0x040001CD RID: 461
		public Color BorderColor;

		// Token: 0x040001CE RID: 462
		private Color d;

		// Token: 0x040001CF RID: 463
		private Color e;

		// Token: 0x040001D0 RID: 464
		private Color f;

		// Token: 0x040001D1 RID: 465
		private Color g;

		// Token: 0x040001D2 RID: 466
		public Color EditButtonColor1;

		// Token: 0x040001D3 RID: 467
		public Color EditButtonColor2;

		// Token: 0x040001D4 RID: 468
		public Color EditButtonColor3;

		// Token: 0x040001D5 RID: 469
		public Color EditButtonColor4;

		// Token: 0x040001D6 RID: 470
		public Color EditButtonHot1;

		// Token: 0x040001D7 RID: 471
		public Color EditButtonHot2;

		// Token: 0x040001D8 RID: 472
		public Color EditButtonHot3;

		// Token: 0x040001D9 RID: 473
		public Color EditButtonHot4;

		// Token: 0x040001DA RID: 474
		public Color EditButtonHotInnerBorder;

		// Token: 0x040001DB RID: 475
		public Color EditButtonPressed1;

		// Token: 0x040001DC RID: 476
		public Color EditButtonPressed2;

		// Token: 0x040001DD RID: 477
		public Color EditButtonPressed3;

		// Token: 0x040001DE RID: 478
		public Color EditButtonPressed4;

		// Token: 0x040001DF RID: 479
		public Color EditButtonPressedInnerBorder;

		// Token: 0x040001E0 RID: 480
		public Color BorderDisabledColor;

		// Token: 0x040001E1 RID: 481
		public Color BorderHotColor;

		// Token: 0x040001E2 RID: 482
		public Color BorderPressedColor1;

		// Token: 0x040001E3 RID: 483
		public Color BorderPressedColor2;

		// Token: 0x040001E4 RID: 484
		public Color BorderRibbonEditColor;

		// Token: 0x040001E5 RID: 485
		public Color BackgroundRibbonEditColor;

		// Token: 0x040001E6 RID: 486
		public Color CheckBoxBackground;

		// Token: 0x040001E7 RID: 487
		public Color CheckBoxInnerColor1;

		// Token: 0x040001E8 RID: 488
		public Color CheckBoxInnerColor2;

		// Token: 0x040001E9 RID: 489
		public Color CheckBoxInnerBorder1;

		// Token: 0x040001EA RID: 490
		public Color CheckBoxInnerBorder2;

		// Token: 0x040001EB RID: 491
		public Color CheckBoxBorder;

		// Token: 0x040001EC RID: 492
		public Color CheckBoxHotBorder;

		// Token: 0x040001ED RID: 493
		public Color CheckBoxHotBackground;

		// Token: 0x040001EE RID: 494
		public Color CheckBoxHotInnerColor1;

		// Token: 0x040001EF RID: 495
		public Color CheckBoxHotInnerColor2;

		// Token: 0x040001F0 RID: 496
		public Color CheckBoxHotInnerBorder1;

		// Token: 0x040001F1 RID: 497
		public Color CheckBoxHotInnerBorder2;

		// Token: 0x040001F2 RID: 498
		public Color CheckBoxPressedBorder;

		// Token: 0x040001F3 RID: 499
		public Color CheckBoxPressedBackground;

		// Token: 0x040001F4 RID: 500
		public Color CheckBoxPressedInnerColor1;

		// Token: 0x040001F5 RID: 501
		public Color CheckBoxPressedInnerColor2;

		// Token: 0x040001F6 RID: 502
		public Color CheckBoxPressedInnerBorder1;

		// Token: 0x040001F7 RID: 503
		public Color CheckBoxPressedInnerBorder2;

		// Token: 0x040001F8 RID: 504
		public Color CheckBoxDisabledBorder;

		// Token: 0x040001F9 RID: 505
		public Color CheckBoxDisabledBackground;

		// Token: 0x040001FA RID: 506
		public Color CheckBoxDisabledInnerColor1;

		// Token: 0x040001FB RID: 507
		public Color CheckBoxDisabledInnerColor2;

		// Token: 0x040001FC RID: 508
		public Color CheckBoxDisabledInnerBorder1;

		// Token: 0x040001FD RID: 509
		public Color CheckBoxDisabledInnerBorder2;

		// Token: 0x040001FE RID: 510
		public Color CheckMarkColor;

		// Token: 0x040001FF RID: 511
		public Color CheckMarkDisabled;

		// Token: 0x04000200 RID: 512
		public Color GlyphColor;

		// Token: 0x04000201 RID: 513
		public Color DisabledGlyphColor;

		// Token: 0x04000202 RID: 514
		public Color DisabledBackgroundColor;

		// Token: 0x04000203 RID: 515
		public Color DisabledForegroundColor;

		// Token: 0x04000204 RID: 516
		public Color ControlColor;

		// Token: 0x04000205 RID: 517
		public Color ControlTextColor;

		// Token: 0x04000206 RID: 518
		public Color DisabledTextColor;

		// Token: 0x04000207 RID: 519
		public Color SelectedBackColor;

		// Token: 0x04000208 RID: 520
		public Color SelectedForeColor;

		// Token: 0x04000209 RID: 521
		public Color SelectedInactiveBackColor;

		// Token: 0x0400020A RID: 522
		public Color SelectedInactiveForeColor;
	}
}
