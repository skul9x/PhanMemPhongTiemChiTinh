using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000039 RID: 57
	internal class JNSAX
	{
		// Token: 0x06000C77 RID: 3191 RVA: 0x00044A28 File Offset: 0x00042C28
		internal JNSAX()
		{
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00044A54 File Offset: 0x00042C54
		internal JNSAX(string className, TabVisualStyle style, Office2007ColorScheme colorScheme, Color customColor)
		{
			this.a = className;
			this.U = customColor;
			this.a = colorScheme;
			if (this.a == Office2007ColorScheme.Default)
			{
				this.a = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (this.U.IsEmpty)
			{
				this.U = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (style)
			{
			case TabVisualStyle.Office2003:
				this.a(VisualStyle.Office2003);
				return;
			case TabVisualStyle.VS2005:
				this.a(VisualStyle.VS2005);
				return;
			case TabVisualStyle.Office2007:
				this.a(VisualStyle.Office2007);
				return;
			}
			this.a(VisualStyle.Standard);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00044B10 File Offset: 0x00042D10
		internal JNSAX(string className, PanelVisualStyle style, Office2007ColorScheme colorScheme, Color customColor)
		{
			this.a = className;
			this.U = customColor;
			this.a = colorScheme;
			if (this.a == Office2007ColorScheme.Default)
			{
				this.a = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (this.U.IsEmpty)
			{
				this.U = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (style)
			{
			case PanelVisualStyle.Office2003:
				this.a(VisualStyle.Office2003);
				return;
			case PanelVisualStyle.VS2005:
				this.a(VisualStyle.VS2005);
				return;
			case PanelVisualStyle.Office2007:
				this.a(VisualStyle.Office2007);
				return;
			default:
				this.a(VisualStyle.Standard);
				return;
			}
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00044BC4 File Offset: 0x00042DC4
		internal JNSAX(string className, VisualStyle style, Office2007ColorScheme colorScheme, Color customColor)
		{
			this.U = customColor;
			this.a = colorScheme;
			if (this.a == Office2007ColorScheme.Default)
			{
				this.a = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (this.U.IsEmpty)
			{
				this.U = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = className;
			this.a(style);
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00044C48 File Offset: 0x00042E48
		private void a(VisualStyle A_1)
		{
			if (A_1 == VisualStyle.Office2007)
			{
				this.a(this.a, this.U);
				return;
			}
			this.a = (A_1 != VisualStyle.Office2003 && A_1 != VisualStyle.VS2005 && A_1 != VisualStyle.Office2007);
			if (string.Compare(this.a, global::a.a("ᒻᓎᓋᓊᓛ"), true) == 0)
			{
				string colorScheme;
				if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
				{
					if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
					{
						if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
						{
							if (!(colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ")))
							{
								return;
							}
							if (this.a)
							{
								this.q = Color.FromArgb(244, 244, 238);
								this.r = Color.FromArgb(224, 225, 235);
								return;
							}
							this.q = Color.FromArgb(215, 215, 229);
							this.r = Color.FromArgb(242, 242, 247);
							return;
						}
						else
						{
							if (this.a)
							{
								this.q = Color.FromArgb(243, 244, 247);
								this.r = Color.FromArgb(233, 230, 207);
								return;
							}
							if (A_1 == VisualStyle.VS2005)
							{
								this.q = Color.FromArgb(229, 229, 215);
								this.r = Color.FromArgb(243, 242, 231);
								return;
							}
							this.q = Color.FromArgb(217, 217, 167);
							this.r = Color.FromArgb(241, 240, 227);
							return;
						}
					}
					else
					{
						if (A_1 == VisualStyle.Office2003)
						{
							this.q = Color.FromArgb(158, 190, 245);
							this.r = Color.FromArgb(195, 218, 249);
							return;
						}
						if (A_1 == VisualStyle.VS2005)
						{
							this.q = Color.FromArgb(229, 229, 215);
							this.r = Color.FromArgb(243, 242, 231);
							return;
						}
						this.q = Color.FromArgb(243, 244, 247);
						this.r = Color.FromArgb(233, 230, 207);
						return;
					}
				}
			}
			else if (!this.a)
			{
				if (A_1 == VisualStyle.VS2005 && VisualStyleInformation.ColorScheme != global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
					{
						this.g = Color.FromArgb(225, 230, 232);
						this.k = Color.FromArgb(152, 180, 226);
						this.i = Color.FromArgb(193, 210, 237);
					}
					else if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
					{
						this.i = Color.FromArgb(182, 198, 141);
						this.k = Color.FromArgb(147, 160, 112);
						this.g = Color.FromArgb(194, 207, 158);
					}
					this.j = this.i;
					this.h = this.g;
					this.l = this.k;
					this.C = this.i;
					this.D = this.g;
					this.E = this.k;
				}
				else
				{
					this.g = Color.FromArgb(255, 213, 140);
					this.h = Color.FromArgb(255, 173, 86);
					this.i = Color.FromArgb(255, 244, 204);
					this.j = Color.FromArgb(255, 208, 145);
					this.k = Color.FromArgb(254, 138, 72);
					this.l = Color.FromArgb(255, 203, 135);
					this.C = Color.FromArgb(255, 238, 194);
					this.D = Color.FromArgb(255, 192, 111);
					this.E = Color.FromArgb(254, 128, 62);
				}
				string colorScheme2;
				if ((colorScheme2 = VisualStyleInformation.ColorScheme) != null)
				{
					if (!(colorScheme2 == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
					{
						if (!(colorScheme2 == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
						{
							if (!(colorScheme2 == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ")))
							{
								return;
							}
							this.b = Color.FromArgb(124, 124, 148);
							this.T = this.b;
							this.c = this.b;
							this.d = this.c;
							this.e = this.c;
							this.F = this.c;
							this.G = this.c;
							this.H = this.c;
							this.s = Color.FromArgb(245, 246, 252);
							this.t = Color.FromArgb(147, 145, 176);
							this.u = Color.FromArgb(124, 124, 148);
							this.v = Color.FromArgb(179, 178, 200);
							this.w = Color.FromArgb(118, 116, 146);
							this.a = Color.FromArgb(214, 211, 231);
							this.x = Color.FromArgb(253, 250, 255);
							this.y = Color.FromArgb(249, 249, 255);
							this.z = Color.FromArgb(159, 157, 185);
							this.A = Color.FromArgb(215, 215, 226);
							this.B = Color.FromArgb(128, 126, 158);
							this.I = Color.FromArgb(192, 192, 211);
							this.J = Color.FromArgb(84, 84, 117);
							this.K = Color.FromArgb(106, 109, 143);
							this.O = Color.FromArgb(165, 172, 178);
							this.f = Color.FromArgb(75, 75, 111);
							this.m = Color.FromArgb(229, 229, 238);
							if (A_1 == VisualStyle.Office2003)
							{
								this.N = Color.FromArgb(243, 243, 247);
							}
							else
							{
								this.N = Color.FromArgb(238, 238, 238);
							}
							this.L = Color.FromArgb(218, 218, 231);
							return;
						}
						else
						{
							if (A_1 == VisualStyle.Office2003)
							{
								this.b = Color.FromArgb(96, 128, 88);
								this.T = this.b;
								this.c = this.b;
								this.d = this.c;
								this.e = this.c;
								this.F = this.c;
								this.G = this.c;
								this.H = this.c;
								this.s = Color.FromArgb(244, 247, 222);
								this.t = Color.FromArgb(181, 196, 143);
								this.u = Color.FromArgb(96, 128, 88);
								this.v = Color.FromArgb(176, 194, 140);
								this.w = Color.FromArgb(96, 119, 107);
								this.a = Color.FromArgb(216, 227, 182);
								this.x = Color.FromArgb(244, 244, 238);
								this.y = Color.FromArgb(255, 255, 237);
								this.z = Color.FromArgb(184, 199, 146);
								this.A = Color.FromArgb(230, 230, 209);
								this.B = Color.FromArgb(164, 180, 120);
								this.I = Color.FromArgb(197, 212, 159);
								this.J = Color.FromArgb(81, 94, 51);
								this.K = Color.FromArgb(96, 128, 88);
								this.L = Color.FromArgb(210, 223, 174);
								this.N = Color.FromArgb(242, 241, 228);
								this.O = Color.FromArgb(164, 185, 127);
								this.f = Color.FromArgb(96, 128, 88);
								this.m = Color.FromArgb(230, 229, 198);
								return;
							}
							this.b = Color.FromArgb(138, 134, 122);
							this.T = this.b;
							this.c = Color.FromArgb(147, 160, 112);
							this.d = this.c;
							this.e = this.c;
							this.F = this.c;
							this.G = this.c;
							this.H = this.c;
							this.s = Color.FromArgb(250, 249, 245);
							this.t = Color.FromArgb(192, 192, 168);
							this.u = Color.FromArgb(163, 163, 124);
							this.v = Color.FromArgb(239, 238, 235);
							this.w = Color.FromArgb(192, 192, 168);
							this.a = Color.FromArgb(239, 237, 222);
							this.x = Color.FromArgb(252, 252, 249);
							this.y = Color.FromArgb(254, 254, 251);
							this.z = Color.FromArgb(196, 195, 172);
							this.n = Color.FromArgb(251, 251, 249);
							this.o = Color.FromArgb(247, 245, 239);
							this.A = Color.FromArgb(242, 240, 228);
							this.B = Color.FromArgb(187, 184, 174);
							this.I = Color.FromArgb(172, 168, 153);
							this.J = Color.FromArgb(193, 190, 179);
							this.K = Color.FromArgb(197, 194, 184);
							this.L = Color.FromArgb(254, 253, 253);
							this.M = Color.FromArgb(241, 239, 226);
							this.N = Color.FromArgb(228, 226, 213);
							this.O = Color.FromArgb(172, 168, 153);
							this.f = this.c;
							this.m = Color.FromArgb(236, 233, 216);
							return;
						}
					}
					else
					{
						if (A_1 == VisualStyle.Office2003)
						{
							this.b = Color.FromArgb(0, 45, 150);
							this.T = this.b;
							this.c = this.b;
							this.d = this.b;
							this.e = this.b;
							this.F = this.c;
							this.G = this.c;
							this.H = this.c;
							this.s = Color.FromArgb(223, 237, 255);
							this.t = Color.FromArgb(123, 164, 224);
							this.u = Color.FromArgb(59, 97, 156);
							this.v = Color.FromArgb(117, 166, 241);
							this.w = Color.FromArgb(0, 53, 145);
							this.n = Color.FromArgb(227, 239, 255);
							this.o = Color.FromArgb(147, 181, 231);
							this.x = Color.FromArgb(246, 246, 246);
							this.y = Color.FromArgb(227, 239, 255);
							this.z = Color.FromArgb(135, 173, 228);
							this.A = Color.FromArgb(203, 221, 246);
							this.B = Color.FromArgb(121, 161, 220);
							this.a = Color.FromArgb(203, 225, 252);
							this.I = Color.FromArgb(169, 199, 240);
							this.J = Color.FromArgb(39, 65, 118);
							this.K = Color.FromArgb(106, 140, 203);
							this.L = Color.FromArgb(166, 195, 246);
							this.N = Color.FromArgb(196, 218, 250);
							this.O = Color.FromArgb(127, 157, 185);
							this.f = Color.FromArgb(0, 0, 128);
							this.m = Color.FromArgb(196, 218, 250);
							return;
						}
						this.b = Color.FromArgb(138, 134, 122);
						this.T = this.b;
						this.c = Color.FromArgb(49, 106, 197);
						this.d = this.c;
						this.e = this.c;
						this.F = this.c;
						this.G = this.c;
						this.H = this.c;
						this.s = Color.FromArgb(250, 249, 245);
						this.t = Color.FromArgb(192, 192, 168);
						this.u = Color.FromArgb(163, 163, 124);
						this.v = Color.FromArgb(239, 238, 235);
						this.w = Color.FromArgb(192, 192, 168);
						this.a = Color.FromArgb(239, 237, 222);
						this.x = Color.FromArgb(252, 252, 249);
						this.y = Color.FromArgb(254, 254, 251);
						this.z = Color.FromArgb(196, 195, 172);
						this.n = Color.FromArgb(251, 251, 249);
						this.o = Color.FromArgb(247, 245, 239);
						this.A = Color.FromArgb(242, 240, 228);
						this.B = Color.FromArgb(187, 184, 174);
						this.I = Color.FromArgb(172, 168, 153);
						this.J = Color.FromArgb(193, 190, 179);
						this.K = Color.FromArgb(197, 194, 184);
						this.L = Color.FromArgb(254, 253, 253);
						this.M = Color.FromArgb(241, 239, 226);
						this.N = Color.FromArgb(228, 226, 213);
						this.O = Color.FromArgb(172, 168, 153);
						this.f = this.c;
						this.m = Color.FromArgb(236, 233, 216);
						return;
					}
				}
			}
			else
			{
				VisualStyleElement normal = VisualStyleElement.ComboBox.DropDownButton.Normal;
				if (this.a(normal))
				{
					this.p = this.a.GetColor(ColorProperty.BorderColor);
				}
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00045D60 File Offset: 0x00043F60
		private void a(Office2007ColorScheme A_1, Color A_2)
		{
			this.a = false;
			if (A_1 == Office2007ColorScheme.Default)
			{
				A_1 = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (A_2.IsEmpty)
			{
				A_2 = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			switch (A_1)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.q = Color.FromArgb(191, 219, 255);
				this.r = Color.FromArgb(191, 219, 255);
				this.C = Color.FromArgb(255, 231, 162);
				this.D = Color.FromArgb(255, 189, 105);
				this.E = Color.FromArgb(255, 171, 63);
				this.i = Color.FromArgb(255, 245, 204);
				this.j = Color.FromArgb(255, 219, 117);
				this.k = Color.FromArgb(252, 151, 61);
				this.l = Color.FromArgb(255, 184, 94);
				this.g = Color.FromArgb(255, 207, 146);
				this.h = Color.FromArgb(255, 175, 73);
				this.b = Color.FromArgb(101, 147, 207);
				this.T = this.b;
				this.c = Color.FromArgb(255, 189, 105);
				this.d = Color.FromArgb(251, 140, 60);
				this.e = Color.FromArgb(255, 171, 63);
				this.F = Color.FromArgb(255, 189, 105);
				this.G = Color.FromArgb(251, 140, 60);
				this.H = Color.FromArgb(255, 171, 63);
				this.s = Color.FromArgb(227, 239, 255);
				this.t = Color.FromArgb(177, 211, 255);
				this.u = Color.FromArgb(111, 157, 217);
				this.v = Color.FromArgb(215, 232, 255);
				this.w = Color.FromArgb(116, 161, 220);
				this.J = Color.FromArgb(111, 157, 217);
				this.y = Color.FromArgb(233, 238, 238);
				this.z = Color.FromArgb(233, 238, 238);
				this.x = Color.FromArgb(246, 246, 246);
				this.a = Color.FromArgb(214, 232, 255);
				this.K = Color.FromArgb(154, 198, 255);
				this.m = Color.FromArgb(213, 228, 242);
				this.f = Color.FromArgb(255, 171, 63);
				this.n = Color.FromArgb(227, 239, 255);
				this.o = Color.FromArgb(147, 181, 231);
				this.P = Color.FromArgb(227, 239, 255);
				this.Q = Color.FromArgb(197, 221, 255);
				this.R = Color.FromArgb(173, 209, 255);
				this.S = Color.FromArgb(192, 219, 255);
				this.N = Color.FromArgb(227, 239, 255);
				this.A = Color.FromArgb(211, 211, 211);
				this.B = this.A;
				this.V = Color.FromArgb(227, 239, 255);
				this.W = Color.FromArgb(198, 222, 255);
				this.X = Color.FromArgb(173, 209, 255);
				this.Y = Color.FromArgb(192, 219, 255);
				this.Z = Color.FromArgb(255, 255, 255);
				this.aa = Color.FromArgb(31, 73, 125);
				return;
			case Office2007ColorScheme.Silver:
				this.q = Color.FromArgb(243, 243, 247);
				this.r = Color.FromArgb(243, 243, 247);
				this.C = Color.FromArgb(255, 238, 194);
				this.D = Color.FromArgb(255, 192, 111);
				this.E = Color.FromArgb(255, 171, 63);
				this.i = Color.FromArgb(255, 245, 204);
				this.j = Color.FromArgb(255, 219, 117);
				this.k = Color.FromArgb(252, 151, 61);
				this.l = Color.FromArgb(255, 184, 94);
				this.g = Color.FromArgb(255, 207, 146);
				this.h = Color.FromArgb(255, 175, 73);
				this.b = Color.FromArgb(134, 134, 134);
				this.T = Color.FromArgb(124, 124, 148);
				this.c = Color.FromArgb(255, 189, 105);
				this.d = Color.FromArgb(251, 140, 60);
				this.e = Color.FromArgb(255, 171, 63);
				this.F = Color.FromArgb(255, 189, 105);
				this.G = Color.FromArgb(251, 140, 60);
				this.H = Color.FromArgb(255, 171, 63);
				this.s = Color.FromArgb(243, 244, 250);
				this.t = Color.FromArgb(153, 151, 148);
				this.u = Color.FromArgb(124, 124, 148);
				this.v = Color.FromArgb(179, 178, 200);
				this.w = Color.FromArgb(121, 119, 148);
				this.J = Color.FromArgb(84, 84, 117);
				this.y = Color.FromArgb(239, 239, 239);
				this.z = Color.FromArgb(239, 239, 239);
				this.x = Color.FromArgb(253, 250, 255);
				this.a = Color.FromArgb(208, 212, 217);
				this.K = Color.FromArgb(110, 109, 143);
				this.m = Color.FromArgb(238, 238, 244);
				this.f = Color.FromArgb(255, 171, 63);
				this.n = Color.FromArgb(232, 233, 241);
				this.o = Color.FromArgb(186, 185, 205);
				this.P = Color.FromArgb(235, 238, 250);
				this.Q = Color.FromArgb(215, 219, 229);
				this.R = Color.FromArgb(197, 199, 209);
				this.S = Color.FromArgb(212, 215, 225);
				this.N = Color.FromArgb(240, 241, 242);
				this.A = Color.FromArgb(211, 211, 211);
				this.B = this.A;
				this.V = Color.FromArgb(235, 238, 250);
				this.W = Color.FromArgb(215, 219, 229);
				this.X = Color.FromArgb(197, 199, 209);
				this.Y = Color.FromArgb(211, 215, 225);
				this.Z = Color.FromArgb(97, 106, 118);
				this.aa = Color.FromArgb(73, 83, 92);
				return;
			case Office2007ColorScheme.Black:
				this.q = Color.FromArgb(83, 83, 83);
				this.r = Color.FromArgb(83, 83, 83);
				this.C = Color.FromArgb(255, 231, 162);
				this.D = Color.FromArgb(255, 189, 105);
				this.E = Color.FromArgb(255, 171, 63);
				this.i = Color.FromArgb(255, 245, 204);
				this.j = Color.FromArgb(255, 219, 117);
				this.k = Color.FromArgb(252, 151, 61);
				this.l = Color.FromArgb(255, 184, 94);
				this.g = Color.FromArgb(255, 207, 146);
				this.h = Color.FromArgb(255, 175, 73);
				this.b = Color.FromArgb(137, 137, 137);
				this.T = Color.FromArgb(145, 153, 164);
				this.c = Color.FromArgb(255, 189, 105);
				this.d = Color.FromArgb(251, 140, 60);
				this.e = Color.FromArgb(255, 171, 63);
				this.F = Color.FromArgb(255, 189, 105);
				this.G = Color.FromArgb(251, 140, 60);
				this.H = Color.FromArgb(255, 171, 63);
				this.s = Color.FromArgb(205, 208, 213);
				this.t = Color.FromArgb(148, 156, 166);
				this.u = Color.FromArgb(76, 84, 92);
				this.v = Color.FromArgb(178, 183, 191);
				this.w = Color.FromArgb(81, 88, 98);
				this.J = Color.FromArgb(55, 60, 67);
				this.y = Color.FromArgb(239, 239, 239);
				this.z = Color.FromArgb(239, 239, 239);
				this.x = Color.FromArgb(246, 246, 246);
				this.a = Color.FromArgb(221, 224, 227);
				this.K = Color.FromArgb(145, 153, 164);
				this.m = Color.FromArgb(235, 235, 235);
				this.f = Color.FromArgb(255, 171, 63);
				this.n = Color.FromArgb(145, 153, 164);
				this.o = Color.FromArgb(108, 117, 128);
				this.P = Color.FromArgb(248, 248, 249);
				this.Q = Color.FromArgb(223, 226, 229);
				this.R = Color.FromArgb(199, 203, 209);
				this.S = Color.FromArgb(219, 222, 225);
				this.N = Color.FromArgb(240, 241, 242);
				this.I = Color.FromArgb(83, 83, 83);
				this.A = Color.FromArgb(211, 211, 211);
				this.B = this.A;
				this.V = Color.FromArgb(76, 83, 92);
				this.W = Color.FromArgb(57, 62, 70);
				this.X = Color.FromArgb(35, 38, 42);
				this.Y = Color.FromArgb(53, 58, 65);
				this.Z = Color.FromArgb(97, 106, 118);
				this.aa = Color.FromArgb(255, 255, 255);
				return;
			case Office2007ColorScheme.Custom:
				this.d(A_2);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00046AC8 File Offset: 0x00044CC8
		private void a(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSAX.a(A_1, Color.White, 40);
			Color a_2 = A_1;
			Color color = JNSAX.a(a_, Color.White, 25);
			JNSAX.a(a_, Color.White, 10);
			JNSAX.a(a_, Color.White, 65);
			JNSAX.a(a_, Color.White, 75);
			JNSAX.a(a_, Color.White, 90);
			this.b = color;
			this.T = color;
			this.s = JNSAX.a(a_2, Color.White, 85);
			this.t = JNSAX.a(a_2, Color.White, 5);
			this.u = JNSAX.a(a_2, Color.Black, 15);
			this.v = JNSAX.a(a_2, Color.White, 25);
			this.w = JNSAX.a(a_2, Color.Black, 15);
			this.J = JNSAX.a(a_2, Color.Black, 35);
			this.y = JNSAX.a(a_2, Color.White, 88);
			this.z = JNSAX.a(a_2, Color.White, 88);
			this.x = JNSAX.a(a_2, Color.White, 95);
			this.a = JNSAX.a(a_2, Color.White, 30);
			this.K = JNSAX.a(a_2, Color.Black, 15);
			this.m = JNSAX.a(a_2, Color.White, 80);
			this.n = JNSAX.a(a_2, Color.White, 70);
			this.o = JNSAX.a(a_2, Color.White, 30);
			this.P = JNSAX.a(a_2, Color.White, 80);
			this.Q = JNSAX.a(a_2, Color.White, 60);
			this.R = JNSAX.a(a_2, Color.White, 35);
			this.S = JNSAX.a(a_2, Color.White, 45);
			this.N = JNSAX.a(a_, Color.White, 90);
			this.q = JNSAX.a(a_, Color.White, 35);
			this.r = JNSAX.a(a_, Color.White, 35);
			this.A = JNSAX.a(a_2, Color.White, 58);
			this.B = this.A;
			this.V = JNSAX.a(a_2, Color.White, 90);
			this.W = JNSAX.a(a_2, Color.White, 80);
			this.X = JNSAX.a(a_2, Color.White, 60);
			this.Y = JNSAX.a(a_2, Color.White, 40);
			this.Z = JNSAX.a(A_1, Color.White, 30);
			this.aa = JNSAX.a(A_1, Color.Black, 35);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00046D5C File Offset: 0x00044F5C
		private void b(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSAX.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSAX.a(A_1, Color.Black, 10);
			}
			Color color = JNSAX.a(A_1, Color.Black, 10);
			JNSAX.a(A_1, Color.Black, 25);
			JNSAX.a(A_1, Color.Black, 35);
			Color color2 = JNSAX.a(A_1, Color.White, 25);
			JNSAX.a(A_1, Color.White, 40);
			JNSAX.a(A_1, Color.White, 50);
			this.b = color;
			this.T = color;
			this.s = JNSAX.a(a_, Color.White, 85);
			this.t = JNSAX.a(a_, Color.White, 5);
			this.u = JNSAX.a(a_, Color.Black, 15);
			this.v = JNSAX.a(a_, Color.White, 25);
			this.w = JNSAX.a(a_, Color.Black, 15);
			this.J = JNSAX.a(a_, Color.Black, 35);
			this.y = JNSAX.a(a_, Color.White, 88);
			this.z = JNSAX.a(a_, Color.White, 88);
			this.x = JNSAX.a(a_, Color.White, 95);
			this.a = JNSAX.a(a_, Color.White, 30);
			this.K = JNSAX.a(a_, Color.Black, 15);
			this.m = JNSAX.a(a_, Color.White, 80);
			this.n = JNSAX.a(a_, Color.White, 70);
			this.o = JNSAX.a(a_, Color.White, 30);
			this.P = JNSAX.a(a_, Color.White, 80);
			this.Q = JNSAX.a(a_, Color.White, 60);
			this.R = JNSAX.a(a_, Color.White, 35);
			this.S = JNSAX.a(a_, Color.White, 45);
			this.N = JNSAX.a(a_, Color.White, 75);
			this.q = color2;
			this.r = color2;
			this.A = JNSAX.a(a_, Color.White, 58);
			this.B = this.A;
			this.V = JNSAX.a(a_, Color.White, 90);
			this.W = JNSAX.a(a_, Color.White, 80);
			this.X = JNSAX.a(a_, Color.White, 60);
			this.Y = JNSAX.a(a_, Color.White, 40);
			this.Z = JNSAX.a(A_1, Color.White, 30);
			this.aa = JNSAX.a(A_1, Color.Black, 50);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00047008 File Offset: 0x00045208
		private void c(Color A_1)
		{
			Color a_ = JNSAX.a(A_1, Color.White, 25);
			JNSAX.a(A_1, Color.Black, 25);
			JNSAX.a(A_1, Color.Black, 50);
			JNSAX.a(A_1, Color.White, 50);
			JNSAX.a(A_1, Color.White, 75);
			JNSAX.a(A_1, Color.White, 90);
			this.b = A_1;
			this.T = A_1;
			this.s = JNSAX.a(a_, Color.White, 85);
			this.t = JNSAX.a(a_, Color.White, 5);
			this.u = JNSAX.a(a_, Color.Black, 15);
			this.v = JNSAX.a(a_, Color.White, 25);
			this.w = JNSAX.a(a_, Color.Black, 15);
			this.J = JNSAX.a(a_, Color.Black, 35);
			this.y = JNSAX.a(a_, Color.White, 88);
			this.z = JNSAX.a(a_, Color.White, 88);
			this.x = JNSAX.a(a_, Color.White, 95);
			this.a = JNSAX.a(a_, Color.White, 30);
			this.K = JNSAX.a(a_, Color.Black, 15);
			this.m = JNSAX.a(a_, Color.White, 80);
			this.n = JNSAX.a(a_, Color.White, 70);
			this.o = JNSAX.a(a_, Color.White, 30);
			this.P = JNSAX.a(a_, Color.White, 80);
			this.Q = JNSAX.a(a_, Color.White, 60);
			this.R = JNSAX.a(a_, Color.White, 35);
			this.S = JNSAX.a(a_, Color.White, 45);
			this.N = JNSAX.a(A_1, Color.White, 90);
			this.q = JNSAX.a(A_1, Color.White, 50);
			this.r = JNSAX.a(A_1, Color.White, 50);
			this.A = JNSAX.a(a_, Color.White, 58);
			this.B = this.A;
			this.V = JNSAX.a(a_, Color.White, 90);
			this.W = JNSAX.a(a_, Color.White, 80);
			this.X = JNSAX.a(a_, Color.White, 60);
			this.Y = JNSAX.a(a_, Color.White, 40);
			this.Z = JNSAX.a(A_1, Color.White, 30);
			this.aa = JNSAX.a(A_1, Color.Black, 50);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00047298 File Offset: 0x00045498
		private void d(Color A_1)
		{
			this.C = Color.FromArgb(255, 231, 162);
			this.D = Color.FromArgb(255, 189, 105);
			this.E = Color.FromArgb(255, 171, 63);
			this.i = Color.FromArgb(255, 245, 204);
			this.j = Color.FromArgb(255, 219, 117);
			this.k = Color.FromArgb(252, 151, 61);
			this.l = Color.FromArgb(255, 184, 94);
			this.g = Color.FromArgb(255, 207, 146);
			this.h = Color.FromArgb(255, 175, 73);
			this.c = Color.FromArgb(255, 189, 105);
			this.d = Color.FromArgb(251, 140, 60);
			this.e = Color.FromArgb(255, 171, 63);
			this.F = Color.FromArgb(255, 189, 105);
			this.G = Color.FromArgb(251, 140, 60);
			this.H = Color.FromArgb(255, 171, 63);
			this.f = Color.FromArgb(255, 171, 63);
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.a(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.b(A_1);
				return;
			}
			this.c(A_1);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00047458 File Offset: 0x00045658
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

		// Token: 0x06000C82 RID: 3202 RVA: 0x000474F7 File Offset: 0x000456F7
		private bool a(VisualStyleElement A_1)
		{
			if (!VisualStyleRenderer.IsElementDefined(A_1))
			{
				return false;
			}
			if (this.a == null)
			{
				this.a = new VisualStyleRenderer(A_1);
			}
			else
			{
				this.a.SetParameters(A_1);
			}
			return true;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00047528 File Offset: 0x00045728
		public static Color a(bool A_0)
		{
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
				{
					if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
					{
						if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
						{
							return Color.FromArgb(218, 218, 231);
						}
					}
					else
					{
						if (!A_0)
						{
							return Color.FromArgb(241, 239, 226);
						}
						return Color.FromArgb(210, 223, 174);
					}
				}
				else
				{
					if (!A_0)
					{
						return Color.FromArgb(241, 239, 226);
					}
					return Color.FromArgb(166, 195, 246);
				}
			}
			return Color.Empty;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000475F0 File Offset: 0x000457F0
		public static Color a()
		{
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
				{
					return Color.FromArgb(106, 140, 203);
				}
				if (colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
				{
					return Color.FromArgb(96, 128, 88);
				}
				if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					return Color.FromArgb(106, 109, 143);
				}
			}
			return Color.Empty;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00047674 File Offset: 0x00045874
		public static Color a(VisualStyle A_0, Office2007ColorScheme A_1, Color A_2)
		{
			if (A_1 == Office2007ColorScheme.Default)
			{
				A_1 = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (A_0 == VisualStyle.Office2007)
			{
				switch (A_1)
				{
				case Office2007ColorScheme.Default:
				case Office2007ColorScheme.Blue:
					return Color.FromArgb(55, 100, 160);
				case Office2007ColorScheme.Black:
					return Color.FromArgb(83, 83, 83);
				}
			}
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
				{
					return Color.FromArgb(42, 102, 201);
				}
				if (colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
				{
					return Color.FromArgb(116, 134, 94);
				}
				if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					return Color.FromArgb(122, 121, 153);
				}
			}
			return Color.Empty;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0004773C File Offset: 0x0004593C
		private void a(Graphics A_1, Rectangle A_2, bool A_3, int A_4, int A_5, bool A_6)
		{
			if (this.a == IntPtr.Zero)
			{
				this.a = JNSBI.a(IntPtr.Zero, global::a.a("ᒽᓊᓋ"));
			}
			else if (string.Compare(this.a, global::a.a("ᒽᓊᓋ"), true) != 0)
			{
				JNSBI.a(ref this.a);
				this.a = IntPtr.Zero;
				this.a = JNSBI.a(IntPtr.Zero, global::a.a("ᒽᓊᓋ"));
			}
			if (A_6)
			{
				if (A_2.Width > 0 && A_2.Height > 0)
				{
					Bitmap bitmap = new Bitmap(A_2.Width, A_2.Height);
					Graphics graphics = Graphics.FromImage(bitmap);
					IntPtr hdc = graphics.GetHdc();
					Rectangle a_ = new Rectangle(0, 0, A_2.Width, A_2.Height);
					JNSBI.i i = JNSBI.i.a(a_);
					JNSBI.a(this.a, hdc, A_4, A_5, i, i);
					JNSBD.a(graphics, hdc);
					using (Pen pen = new Pen(bitmap.GetPixel(A_2.Width - 1, 5)))
					{
						graphics.DrawLine(pen, A_2.Width - 1, A_2.Height - 1, A_2.Width - 1, A_2.Height);
					}
					A_1.DrawImageUnscaled(bitmap, A_2);
					bitmap.Dispose();
					bitmap = null;
					graphics.Dispose();
					graphics = null;
					return;
				}
			}
			else
			{
				IntPtr hdc2 = A_1.GetHdc();
				JNSBI.i i2 = JNSBI.i.a(A_2);
				JNSBI.a(this.a, hdc2, A_4, A_5, i2, i2);
				JNSBD.a(A_1, hdc2);
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x000478E4 File Offset: 0x00045AE4
		public Pen a()
		{
			if (this.a)
			{
				this.a = new Pen(this.p);
			}
			if (this.a == null)
			{
				this.a = new Pen(this.b);
			}
			return this.a;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0004791E File Offset: 0x00045B1E
		public Pen a(bool A_1, bool A_2)
		{
			if (A_2 && A_1)
			{
				return new Pen(this.d);
			}
			if (A_2)
			{
				return new Pen(this.e);
			}
			return new Pen(this.c);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0004794C File Offset: 0x00045B4C
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			if (!A_5)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				int num = (int)((double)A_2.Height * 0.4);
				Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
				Rectangle rect2 = new Rectangle(A_2.X, rect.Bottom, A_2.Width, A_2.Height - num);
				Color color = Color.Empty;
				Color color2 = Color.Empty;
				Color color3 = Color.Empty;
				Color color4 = Color.Empty;
				if (A_3 && A_4)
				{
					color = Color.FromArgb(255, 189, 105);
					color2 = Color.FromArgb(255, 172, 66);
					color3 = Color.FromArgb(251, 140, 60);
					color4 = Color.FromArgb(254, 217, 105);
				}
				else if (A_3)
				{
					color = Color.FromArgb(255, 254, 228);
					color2 = Color.FromArgb(255, 232, 167);
					color3 = Color.FromArgb(255, 215, 103);
					color4 = Color.FromArgb(255, 230, 158);
				}
				else if (A_4)
				{
					color = Color.FromArgb(255, 217, 170);
					color2 = Color.FromArgb(255, 187, 110);
					color3 = Color.FromArgb(255, 171, 63);
					color4 = Color.FromArgb(254, 225, 122);
				}
				else
				{
					color = this.P;
					color2 = this.Q;
					color3 = this.R;
					color4 = this.S;
				}
				using (Brush brush = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
				rect2.Y--;
				using (Brush brush2 = new LinearGradientBrush(rect2, color3, color4, LinearGradientMode.Vertical))
				{
					rect2.Y++;
					A_1.FillRectangle(brush2, rect2);
				}
			}
			if (A_6)
			{
				if (A_5 && (A_3 || A_4))
				{
					using (Pen pen = this.a(A_3, A_4))
					{
						JNSBD.a(A_1, pen, A_2);
						return;
					}
				}
				JNSBD.a(A_1, this.a(), A_2);
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00047BDC File Offset: 0x00045DDC
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7, bool A_8, bool A_9)
		{
			if (A_9)
			{
				this.a(A_1, A_2, A_3, A_4, A_5, A_7);
				return;
			}
			if (!A_5)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
				if (!A_8)
				{
					linearGradientMode = LinearGradientMode.Horizontal;
				}
				LinearGradientBrush linearGradientBrush;
				if (A_3 && A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.k, this.l, linearGradientMode);
				}
				else if (A_3)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.i, this.j, linearGradientMode);
				}
				else if (A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.g, this.h, linearGradientMode);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.s, this.t, linearGradientMode);
					if (A_6)
					{
						Blend blend = new Blend(4);
						blend.Positions = new float[]
						{
							0f,
							0.53f,
							0.53f,
							1f
						};
						if (VisualStyleInformation.ColorScheme != global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
						{
							blend.Factors = new float[]
							{
								0f,
								0.17f,
								0.19f,
								1f
							};
						}
						else
						{
							blend.Factors = new float[]
							{
								0f,
								0.6f,
								0.6f,
								1f
							};
						}
						linearGradientBrush.Blend = blend;
					}
				}
				if (linearGradientBrush != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_2);
					linearGradientBrush.Dispose();
				}
			}
			if (A_7)
			{
				if (A_5 && (A_3 || A_4))
				{
					using (Pen pen = this.a(A_3, A_4))
					{
						JNSBD.a(A_1, pen, A_2);
						return;
					}
				}
				JNSBD.a(A_1, this.a(), A_2);
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00047D64 File Offset: 0x00045F64
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7)
		{
			if (!A_5)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
				if (!A_7)
				{
					linearGradientMode = LinearGradientMode.Horizontal;
				}
				LinearGradientBrush linearGradientBrush;
				Color color;
				if (A_3 && A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.k, this.l, linearGradientMode);
					color = this.d;
				}
				else if (A_3)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.i, this.j, linearGradientMode);
					color = this.c;
				}
				else if (A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.g, this.h, linearGradientMode);
					color = this.e;
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.s, this.t, linearGradientMode);
					color = this.b;
				}
				if (linearGradientBrush != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_2);
					linearGradientBrush.Dispose();
				}
				if (A_6)
				{
					using (Pen pen = new Pen(color))
					{
						JNSBD.a(A_1, pen, A_2);
					}
				}
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00047E60 File Offset: 0x00046060
		public void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			VisualStyleElement normal;
			if (A_3)
			{
				normal = VisualStyleElement.Rebar.Gripper.Normal;
			}
			else
			{
				normal = VisualStyleElement.Rebar.GripperVertical.Normal;
			}
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00047E94 File Offset: 0x00046094
		public void b(Graphics A_1, Rectangle A_2, bool A_3)
		{
			VisualStyleElement normal;
			if (A_3)
			{
				A_2.Height--;
				normal = VisualStyleElement.ToolBar.SeparatorHorizontal.Normal;
			}
			else
			{
				A_2.Width--;
				normal = VisualStyleElement.ToolBar.SeparatorVertical.Normal;
			}
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00047EE8 File Offset: 0x000460E8
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			bool flag = A_4 && A_5;
			VisualStyleElement a_;
			if (!A_3)
			{
				a_ = VisualStyleElement.ToolBar.Button.Disabled;
			}
			else if (flag)
			{
				a_ = VisualStyleElement.ToolBar.Button.Pressed;
			}
			else if (A_4)
			{
				if (A_6)
				{
					a_ = VisualStyleElement.ToolBar.Button.HotChecked;
				}
				else
				{
					a_ = VisualStyleElement.ToolBar.Button.Hot;
				}
			}
			else if (A_6)
			{
				a_ = VisualStyleElement.ToolBar.Button.Checked;
			}
			else
			{
				a_ = VisualStyleElement.ToolBar.Button.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00047F58 File Offset: 0x00046158
		public void c(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			bool flag = A_4 && A_5;
			VisualStyleElement a_;
			if (!A_3)
			{
				a_ = VisualStyleElement.ToolBar.Button.Disabled;
			}
			else if (flag)
			{
				a_ = VisualStyleElement.ToolBar.Button.Pressed;
			}
			else if (A_4)
			{
				if (A_6)
				{
					a_ = VisualStyleElement.ToolBar.Button.HotChecked;
				}
				else
				{
					a_ = VisualStyleElement.ToolBar.Button.Hot;
				}
			}
			else if (A_6)
			{
				a_ = VisualStyleElement.ToolBar.Button.Checked;
			}
			else
			{
				a_ = VisualStyleElement.ToolBar.Button.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00047FC8 File Offset: 0x000461C8
		public static void a(Graphics A_0, Rectangle A_1, bool A_2)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			Brush brush;
			if (A_2)
			{
				if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
				{
					color = Color.FromArgb(221, 236, 254);
					color2 = Color.FromArgb(185, 208, 241);
				}
				else
				{
					IntPtr a_ = JNSBI.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
					int oleColor = JNSBI.b(a_, 13);
					Color color3 = ColorTranslator.FromOle(oleColor);
					if (color3.R == 49 && color3.G == 106 && color3.B == 197)
					{
						color = Color.FromArgb(221, 236, 254);
						color2 = Color.FromArgb(185, 208, 241);
					}
					else if (color3.R == 147 && color3.G == 160 && color3.B == 112)
					{
						color = Color.FromArgb(230, 234, 208);
						color2 = Color.FromArgb(217, 227, 187);
					}
					else if (color3.R == 178 && color3.G == 180 && color3.B == 191)
					{
						color = Color.FromArgb(227, 227, 236);
						color2 = Color.FromArgb(212, 213, 229);
					}
					JNSBI.a(ref a_);
				}
				brush = new LinearGradientBrush(A_1, color, color2, 90f);
			}
			else
			{
				int oleColor2 = 0;
				IntPtr a_2 = JNSBI.a(IntPtr.Zero, global::a.a("ᒮᓁᒹᒵᒸᒻᒮᒻᒫᒪᒻ"));
				JNSBI.a(a_2, 5, 1, 3802, ref oleColor2);
				color = ColorTranslator.FromOle(oleColor2);
				brush = new SolidBrush(JNSBD.a(SystemColors.Window, color, 0.05f));
			}
			if (brush != null)
			{
				A_0.FillRectangle(brush, A_1);
				brush.Dispose();
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x000481C4 File Offset: 0x000463C4
		public static void a(Graphics A_0, Rectangle A_1, Office2007ColorScheme A_2, Color A_3)
		{
			Color color = Color.Empty;
			switch (A_2)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				color = Color.FromArgb(213, 228, 242);
				break;
			case Office2007ColorScheme.Silver:
				color = Color.FromArgb(238, 238, 244);
				break;
			case Office2007ColorScheme.Black:
				color = Color.FromArgb(235, 235, 235);
				break;
			}
			if (!A_3.IsEmpty && A_2 == Office2007ColorScheme.Custom)
			{
				float brightness = A_3.GetBrightness();
				if ((double)brightness <= 0.25)
				{
					Color a_ = JNSAX.a(A_3, Color.White, 40);
					color = JNSAX.a(a_, Color.White, 80);
				}
				else if ((double)brightness >= 0.75)
				{
					color = JNSAX.a(A_3, Color.White, 80);
				}
				else
				{
					Color a_2 = JNSAX.a(A_3, Color.White, 25);
					color = JNSAX.a(a_2, Color.White, 80);
				}
			}
			using (Brush brush = new SolidBrush(color))
			{
				A_0.FillRectangle(brush, A_1);
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000482E0 File Offset: 0x000464E0
		public static void b(Graphics A_0, Rectangle A_1, Office2007ColorScheme A_2, Color A_3)
		{
			Color color = Color.Empty;
			switch (A_2)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				color = Color.FromArgb(118, 153, 199);
				break;
			case Office2007ColorScheme.Silver:
				color = Color.FromArgb(198, 201, 210);
				break;
			case Office2007ColorScheme.Black:
				color = Color.FromArgb(188, 191, 200);
				break;
			}
			if (A_2 == Office2007ColorScheme.Custom && !A_3.IsEmpty)
			{
				float brightness = A_3.GetBrightness();
				if ((double)brightness <= 0.25)
				{
					color = JNSAX.a(A_3, Color.White, 40);
				}
				else if ((double)brightness >= 0.75)
				{
					color = A_3;
				}
				else
				{
					color = JNSAX.a(A_3, Color.White, 25);
				}
			}
			using (Brush brush = new SolidBrush(color))
			{
				A_0.FillRectangle(brush, A_1);
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000483CC File Offset: 0x000465CC
		public static void a(Graphics A_0, Rectangle A_1, bool A_2, PanelVisualStyle A_3)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			int oleColor = 0;
			if (A_2)
			{
				if (A_3 == PanelVisualStyle.VS2005)
				{
					IntPtr a_ = JNSBI.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
					oleColor = JNSBI.b(a_, 15);
					Color a_2 = ColorTranslator.FromOle(oleColor);
					Color controlDark = SystemColors.ControlDark;
					JNSBI.a(ref a_);
					color = JNSBD.a(a_2, Color.White, 0.6f);
					color2 = JNSBD.a(a_2, controlDark, 0.9f);
					using (Brush brush = new LinearGradientBrush(A_1, color, color2, 0f))
					{
						A_0.FillRectangle(brush, A_1);
					}
					return;
				}
				if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
				{
					color = Color.FromArgb(221, 236, 254);
					color2 = Color.FromArgb(74, 122, 201);
				}
				else
				{
					IntPtr a_3 = JNSBI.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
					int oleColor2 = JNSBI.b(a_3, 13);
					Color color3 = ColorTranslator.FromOle(oleColor2);
					if (color3.R == 49 && color3.G == 106 && color3.B == 197)
					{
						color = Color.FromArgb(221, 236, 254);
						color2 = Color.FromArgb(74, 122, 201);
					}
					else if (color3.R == 147 && color3.G == 160 && color3.B == 112)
					{
						color = Color.FromArgb(243, 242, 231);
						color2 = Color.FromArgb(159, 171, 128);
					}
					else if (color3.R == 178 && color3.G == 180 && color3.B == 191)
					{
						color = Color.FromArgb(238, 238, 244);
						color2 = Color.FromArgb(162, 162, 181);
					}
					JNSBI.a(ref a_3);
				}
			}
			else
			{
				IntPtr a_4 = JNSBI.a(IntPtr.Zero, global::a.a("ᒮᓁᒹᒵᒸᒻᒮᒻᒫᒪᒻ"));
				JNSBI.a(a_4, 1, 1, 3810, ref oleColor);
				color = ColorTranslator.FromOle(oleColor);
				JNSBI.a(a_4, 1, 1, 3811, ref oleColor);
				color2 = ColorTranslator.FromOle(oleColor);
				JNSBI.a(ref a_4);
			}
			Brush brush2 = new LinearGradientBrush(A_1, color, color2, 90f);
			A_0.FillRectangle(brush2, A_1);
			brush2.Dispose();
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00048658 File Offset: 0x00046858
		public SolidBrush a(bool A_1)
		{
			if (!A_1)
			{
				return new SolidBrush(SystemColors.GrayText);
			}
			VisualStyleElement normal = VisualStyleElement.Button.GroupBox.Normal;
			if (this.a(normal))
			{
				return new SolidBrush(this.a.GetColor(ColorProperty.TextColor));
			}
			return null;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0004869C File Offset: 0x0004689C
		public Color a(bool A_1, bool A_2)
		{
			if (A_2)
			{
				return this.K;
			}
			VisualStyleElement a_ = VisualStyleElement.Button.GroupBox.Normal;
			if (!A_1)
			{
				a_ = VisualStyleElement.Button.GroupBox.Disabled;
			}
			if (this.a(a_))
			{
				return this.a.GetColor(ColorProperty.BorderColorHint);
			}
			return Color.Empty;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000486E4 File Offset: 0x000468E4
		public void a(Graphics A_1, Rectangle A_2)
		{
			Brush brush = new SolidBrush(this.x);
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00048710 File Offset: 0x00046910
		public Brush a(Rectangle A_1)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, this.y, this.z, LinearGradientMode.Horizontal);
			Blend blend = new Blend(5);
			float num = 12f / (float)A_1.Width;
			float num2 = 24f / (float)A_1.Width;
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			blend.Positions = new float[]
			{
				0f,
				num,
				num,
				num2,
				1f
			};
			if (VisualStyleInformation.ColorScheme != global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
			{
				blend.Factors = new float[]
				{
					0f,
					0.2f,
					0.21f,
					1f,
					1f
				};
			}
			else
			{
				blend.Factors = new float[]
				{
					0f,
					0.7f,
					0.71f,
					1f,
					1f
				};
			}
			linearGradientBrush.Blend = blend;
			return linearGradientBrush;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000487DC File Offset: 0x000469DC
		public Brush b(Rectangle A_1)
		{
			A_1.Width--;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, this.A, this.B, LinearGradientMode.Horizontal);
			Blend blend = new Blend(5);
			float num = 13f / (float)A_1.Width;
			float num2 = 25f / (float)A_1.Width;
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			blend.Positions = new float[]
			{
				0f,
				num,
				num,
				num2,
				1f
			};
			if (VisualStyleInformation.ColorScheme != global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
			{
				blend.Factors = new float[]
				{
					0f,
					0.5f,
					0.51f,
					1f,
					1f
				};
			}
			else
			{
				blend.Factors = new float[]
				{
					0f,
					0.7f,
					0.71f,
					1f,
					1f
				};
			}
			linearGradientBrush.Blend = blend;
			return linearGradientBrush;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000488B8 File Offset: 0x00046AB8
		public void b(Graphics A_1, Rectangle A_2)
		{
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				Brush brush = new LinearGradientBrush(A_2, this.n, this.o, LinearGradientMode.Vertical);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
				}
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00048900 File Offset: 0x00046B00
		public Color b(bool A_1, bool A_2)
		{
			if (A_1 && A_2)
			{
				return this.G;
			}
			if (A_2)
			{
				return this.H;
			}
			return this.F;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00048920 File Offset: 0x00046B20
		public Brush a(bool A_1, bool A_2, bool A_3)
		{
			if (!A_1 && (A_3 || A_2))
			{
				return new SolidBrush(this.x);
			}
			Brush result = null;
			if (A_2)
			{
				if (A_3)
				{
					result = new SolidBrush(this.E);
				}
				else
				{
					result = new SolidBrush(this.D);
				}
			}
			else if (A_3)
			{
				result = new SolidBrush(this.C);
			}
			return result;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00048978 File Offset: 0x00046B78
		public void a(Graphics A_1, Rectangle A_2, JNSE A_3)
		{
			A_2.Inflate(2, 2);
			Pen pen;
			if (A_3.b())
			{
				Brush brush = this.a(A_3.b(), true, A_3.c());
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
				}
				pen = new Pen(this.f);
			}
			else
			{
				pen = new Pen(JNSBD.a(SystemColors.ControlDark, SystemColors.Window, 0.9f));
			}
			JNSBD.a(A_1, pen, A_2);
			pen.Dispose();
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x000489F8 File Offset: 0x00046BF8
		public void a(Graphics A_1, JNSD A_2)
		{
			Rectangle rectangle = A_2.c;
			rectangle.Inflate(-1, -1);
			Brush brush = this.a(true, A_2.d(), A_2.c());
			if (brush == null)
			{
				brush = new SolidBrush(this.I);
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, rectangle);
				brush.Dispose();
			}
			if (A_2.d() || A_2.c())
			{
				using (Pen pen = this.a(A_2.c(), A_2.d()))
				{
					rectangle = JNSBD.a(A_1, pen, rectangle);
				}
			}
			int num = rectangle.Left + (rectangle.Width - rectangle.Width / 2) / 2;
			Brush brush2 = new SolidBrush(this.J);
			Brush window = SystemBrushes.Window;
			for (int i = rectangle.Width / 2; i >= 4; i -= 4)
			{
				Rectangle rect = new Rectangle(num, rectangle.Top + 2, 2, 2);
				A_1.FillRectangle(brush2, rect);
				rect.Offset(1, 1);
				A_1.FillRectangle(window, rect);
				num += 4;
			}
			brush2.Dispose();
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00048B1C File Offset: 0x00046D1C
		private void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, VisualStyle A_5)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
			if (!A_3)
			{
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			LinearGradientBrush linearGradientBrush;
			if (A_5 != VisualStyle.Office2007)
			{
				A_2.Inflate(1, 1);
				linearGradientBrush = new LinearGradientBrush(A_2, this.s, this.t, linearGradientMode);
				A_2.Inflate(-1, -1);
			}
			else
			{
				linearGradientBrush = new LinearGradientBrush(A_2, this.s, this.t, linearGradientMode);
			}
			if (A_5 == VisualStyle.Office2003 || A_5 == VisualStyle.VS2005)
			{
				Blend blend;
				if (A_3)
				{
					blend = JNSBD.a(A_2.Height);
				}
				else
				{
					blend = JNSBD.a(A_2.Width);
				}
				if (VisualStyleInformation.ColorScheme != global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
				{
					blend.Factors = new float[]
					{
						0f,
						0.17f,
						0.19f,
						1f,
						1f
					};
				}
				else
				{
					blend.Factors = new float[]
					{
						0f,
						0.6f,
						0.6f,
						1f,
						1f
					};
				}
				linearGradientBrush.Blend = blend;
			}
			if (!A_4)
			{
				A_1.FillRectangle(linearGradientBrush, A_2);
				linearGradientBrush.Dispose();
				return;
			}
			Pen pen = new Pen(this.u);
			Pen pen2 = new Pen(linearGradientBrush);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			Point[] array = new Point[8];
			graphicsPath.StartFigure();
			if (A_3)
			{
				A_2.Y++;
				A_2.Height -= 2;
				array[0] = new Point(A_2.Left, A_2.Top + 2);
				array[1] = new Point(A_2.Left + 1, A_2.Top);
				array[2] = new Point(A_2.Right - 4, A_2.Top);
				array[3] = new Point(A_2.Right - 2, A_2.Top + 2);
				array[4] = new Point(A_2.Right - 2, A_2.Bottom - 2);
				array[5] = new Point(A_2.Right - 4, A_2.Bottom - 1);
				array[6] = new Point(A_2.Left + 1, A_2.Bottom - 1);
				array[7] = new Point(A_2.Left, A_2.Bottom - 2);
			}
			else
			{
				A_2.X++;
				A_2.Width -= 3;
				array[0] = new Point(A_2.Left + 2, A_2.Top);
				array[1] = new Point(A_2.Left, A_2.Top + 1);
				array[2] = new Point(A_2.Left, A_2.Bottom - 4);
				array[3] = new Point(A_2.X + 2, A_2.Bottom - 2);
				array[4] = new Point(A_2.Right - 2, A_2.Bottom - 2);
				array[5] = new Point(A_2.Right - 1, A_2.Bottom - 4);
				array[6] = new Point(A_2.Right - 1, A_2.Top + 1);
				array[7] = new Point(A_2.Right - 2, A_2.Top);
			}
			graphicsPath.AddPolygon(array);
			graphicsPath.CloseAllFigures();
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawPath(pen2, graphicsPath);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			if (A_3)
			{
				A_1.DrawLine(pen, A_2.X + 2, A_2.Bottom, A_2.Right - 4, A_2.Bottom);
			}
			else
			{
				A_1.DrawLine(pen, A_2.Right, A_2.Y + 2, A_2.Right, A_2.Bottom - 4);
			}
			A_1.SmoothingMode = smoothingMode;
			graphicsPath.Dispose();
			pen2.Dispose();
			linearGradientBrush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00048F6C File Offset: 0x0004716C
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, ArrayList A_6, VisualStyle A_7)
		{
			if (A_5)
			{
				Rectangle a_ = A_2;
				using (IEnumerator enumerator = A_6.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JNSCK jnsck = (JNSCK)obj;
						a_.Height = jnsck.b;
						this.a(A_1, a_, A_3, A_4, A_7);
						a_.Y += jnsck.b;
					}
					return;
				}
			}
			this.a(A_1, A_2, A_3, A_4, A_7);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00048FFC File Offset: 0x000471FC
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			GraphicsPath graphicsPath = new GraphicsPath();
			LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
			graphicsPath.StartFigure();
			if (A_5)
			{
				A_2.Y++;
				graphicsPath.AddPolygon(new Point[]
				{
					new Point(A_2.X, A_2.Top),
					new Point(A_2.Right - 3, A_2.Top),
					new Point(A_2.Right - 1, A_2.Top + 2),
					new Point(A_2.Right - 1, A_2.Bottom - 3),
					new Point(A_2.Right - 3, A_2.Bottom - 1),
					new Point(A_2.X, A_2.Bottom - 1),
					new Point(A_2.X + 2, A_2.Bottom - 2),
					new Point(A_2.X + 2, A_2.Top + 1)
				});
				graphicsPath.CloseAllFigures();
				A_2.Height += 2;
			}
			else
			{
				A_2.X++;
				graphicsPath.AddPolygon(new Point[]
				{
					new Point(A_2.X, A_2.Top),
					new Point(A_2.X, A_2.Bottom - 3),
					new Point(A_2.X + 2, A_2.Bottom - 1),
					new Point(A_2.Right - 3, A_2.Bottom - 1),
					new Point(A_2.Right - 1, A_2.Bottom - 3),
					new Point(A_2.Right, A_2.Top),
					new Point(A_2.Right - 2, A_2.Top + 2),
					new Point(A_2.X + 1, A_2.Top + 2)
				});
				A_2.Width += 2;
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			graphicsPath.CloseAllFigures();
			LinearGradientBrush linearGradientBrush;
			if (A_3 && A_4)
			{
				linearGradientBrush = new LinearGradientBrush(A_2, this.k, this.l, linearGradientMode);
			}
			else if (A_3)
			{
				linearGradientBrush = new LinearGradientBrush(A_2, this.i, this.j, linearGradientMode);
			}
			else if (A_4)
			{
				linearGradientBrush = new LinearGradientBrush(A_2, this.g, this.h, linearGradientMode);
			}
			else
			{
				linearGradientBrush = new LinearGradientBrush(A_2, this.v, this.w, linearGradientMode);
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			JNSBD.a(SystemColors.ControlDark, SystemColors.Window, 0.75f);
			linearGradientBrush.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.5f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.5f,
					1f
				}
			};
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawPath(pen, graphicsPath);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			graphicsPath.Dispose();
			linearGradientBrush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x000493E4 File Offset: 0x000475E4
		public void c(Graphics A_1, Rectangle A_2)
		{
			using (Pen pen = new Pen(this.Z))
			{
				A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
			}
			int height = (int)((float)A_2.Height * 0.4f);
			Rectangle rect = new Rectangle(A_2.X, A_2.Y + 1, A_2.Width, height);
			Rectangle rect2 = new Rectangle(A_2.X, rect.Bottom, A_2.Width, A_2.Height - rect.Bottom);
			if (rect.Height <= 0 || rect.Width <= 0)
			{
				return;
			}
			if (rect2.Height <= 0 || rect.Width <= 0)
			{
				return;
			}
			using (Brush brush = new LinearGradientBrush(rect, this.V, this.W, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush, rect);
			}
			using (Brush brush2 = new LinearGradientBrush(rect2, this.X, this.Y, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush2, rect2);
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00049534 File Offset: 0x00047734
		public void d(Graphics A_1, Rectangle A_2)
		{
			if (!this.a)
			{
				if (A_2.Width > 0 && A_2.Height > 0)
				{
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, this.r, this.q, LinearGradientMode.Vertical);
					A_1.FillRectangle(linearGradientBrush, A_2);
					linearGradientBrush.Dispose();
				}
				return;
			}
			A_1.FillRectangle(SystemBrushes.Control, A_2);
			bool flag = VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ");
			Color color;
			if (!flag)
			{
				color = Color.FromArgb(149, 147, 133);
			}
			else
			{
				color = Color.FromArgb(138, 139, 143);
			}
			Pen pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right, A_2.Y);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(192, 193, 188);
			}
			else
			{
				color = Color.FromArgb(181, 182, 186);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y + 1, A_2.Right, A_2.Y + 1);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(216, 215, 205);
			}
			else
			{
				color = Color.FromArgb(203, 204, 208);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y + 2, A_2.Right, A_2.Y + 2);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(232, 229, 212);
			}
			else
			{
				color = Color.FromArgb(219, 220, 225);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y + 3, A_2.Right, A_2.Y + 3);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(238, 235, 217);
			}
			else
			{
				color = Color.FromArgb(224, 225, 230);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y + 4, A_2.Right, A_2.Y + 4);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(234, 230, 211);
			}
			else
			{
				color = Color.FromArgb(216, 217, 223);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 6, A_2.Right, A_2.Bottom - 6);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(231, 228, 209);
			}
			else
			{
				color = Color.FromArgb(212, 213, 219);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 5, A_2.Right, A_2.Bottom - 5);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(227, 225, 205);
			}
			else
			{
				color = Color.FromArgb(206, 207, 213);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 4, A_2.Right, A_2.Bottom - 4);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(221, 219, 199);
			}
			else
			{
				color = Color.FromArgb(211, 211, 216);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 3, A_2.Right, A_2.Bottom - 3);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(217, 214, 192);
			}
			else
			{
				color = Color.FromArgb(200, 201, 208);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 2, A_2.Right, A_2.Bottom - 2);
			pen.Dispose();
			if (!flag)
			{
				color = Color.FromArgb(223, 220, 202);
			}
			else
			{
				color = Color.FromArgb(209, 210, 215);
			}
			pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right, A_2.Bottom - 1);
			pen.Dispose();
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000499F4 File Offset: 0x00047BF4
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, bool A_4, DockStyle A_5, VisualStyle A_6)
		{
			if (A_3.Width <= 0 || A_3.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = null;
			if (!this.a)
			{
				SolidBrush solidBrush = null;
				switch (A_5)
				{
				case DockStyle.Top:
				case DockStyle.Bottom:
					solidBrush = new SolidBrush(this.r);
					A_1.FillRectangle(solidBrush, A_2);
					A_3.Width = 700;
					linearGradientBrush = new LinearGradientBrush(A_3, this.q, this.r, LinearGradientMode.Horizontal);
					A_1.FillRectangle(linearGradientBrush, A_3);
					break;
				case DockStyle.Left:
					solidBrush = new SolidBrush(this.q);
					A_1.FillRectangle(solidBrush, A_2);
					break;
				case DockStyle.Right:
					solidBrush = new SolidBrush(this.r);
					A_1.FillRectangle(solidBrush, A_2);
					break;
				}
				if (solidBrush != null)
				{
					solidBrush.Dispose();
				}
			}
			else
			{
				if (A_6 == VisualStyle.Office2007)
				{
					using (SolidBrush solidBrush2 = new SolidBrush(this.q))
					{
						A_1.FillRectangle(solidBrush2, A_2);
						goto IL_3D1;
					}
				}
				A_3.Height = A_2.Height;
				A_3.Y = A_2.Y;
				if (VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					linearGradientBrush = new LinearGradientBrush(A_3, this.q, this.r, LinearGradientMode.Horizontal);
					A_1.FillRectangle(linearGradientBrush, A_2);
				}
				else
				{
					LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(A_3, this.q, this.r, LinearGradientMode.ForwardDiagonal);
					linearGradientBrush2.Blend = new Blend(4)
					{
						Positions = new float[]
						{
							0f,
							0.33f,
							0.66f,
							1f
						},
						Factors = new float[]
						{
							0f,
							0.5f,
							0.75f,
							1f
						}
					};
					A_1.FillRectangle(linearGradientBrush2, A_2);
					linearGradientBrush2.Dispose();
					if (A_4)
					{
						if (A_5 == DockStyle.Top)
						{
							A_2.Y = A_2.Bottom - 3;
						}
						Pen pen = new Pen(Color.FromArgb(233, 232, 221));
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						pen.Dispose();
						A_2.Y++;
						pen = new Pen(Color.FromArgb(224, 223, 208));
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						pen.Dispose();
						A_2.Y++;
						pen = new Pen(Color.FromArgb(205, 202, 187));
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						pen.Dispose();
					}
					else
					{
						if (A_5 == DockStyle.Left)
						{
							A_2.X = A_2.Right - 3;
						}
						Pen pen2 = new Pen(Color.FromArgb(233, 232, 221));
						A_1.DrawLine(pen2, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						pen2.Dispose();
						A_2.X++;
						pen2 = new Pen(Color.FromArgb(224, 223, 208));
						A_1.DrawLine(pen2, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						pen2.Dispose();
						A_2.X++;
						pen2 = new Pen(Color.FromArgb(205, 202, 187));
						A_1.DrawLine(pen2, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						pen2.Dispose();
					}
				}
			}
			IL_3D1:
			if (linearGradientBrush != null)
			{
				linearGradientBrush.Dispose();
				linearGradientBrush = null;
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00049DF0 File Offset: 0x00047FF0
		public static void b(Graphics A_0, Rectangle A_1, bool A_2)
		{
			VisualStyleElement element;
			if (A_2)
			{
				element = VisualStyleElement.ToolBar.Button.HotChecked;
			}
			else
			{
				element = VisualStyleElement.ToolBar.Button.Checked;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00049E28 File Offset: 0x00048028
		public void a(Graphics A_1, Rectangle A_2, Orientation A_3, TickStyle A_4, bool A_5, bool A_6, bool A_7, bool A_8)
		{
			int state = VisualStyleElement.TrackBar.ThumbBottom.Normal.State;
			if (!A_5)
			{
				state = VisualStyleElement.TrackBar.ThumbBottom.Disabled.State;
			}
			else if (A_7 && A_6)
			{
				state = VisualStyleElement.TrackBar.ThumbBottom.Pressed.State;
			}
			else if (A_6 || A_7)
			{
				state = VisualStyleElement.TrackBar.ThumbBottom.Hot.State;
			}
			else if (A_8)
			{
				state = VisualStyleElement.TrackBar.ThumbBottom.Focused.State;
			}
			int part = 0;
			switch (A_4)
			{
			case TickStyle.None:
			case TickStyle.BottomRight:
				if (A_3 == Orientation.Horizontal)
				{
					part = VisualStyleElement.TrackBar.ThumbBottom.Normal.Part;
				}
				else
				{
					part = VisualStyleElement.TrackBar.ThumbRight.Normal.Part;
				}
				break;
			case TickStyle.TopLeft:
				if (A_3 == Orientation.Horizontal)
				{
					part = VisualStyleElement.TrackBar.ThumbTop.Normal.Part;
				}
				else
				{
					part = VisualStyleElement.TrackBar.ThumbLeft.Normal.Part;
				}
				break;
			case TickStyle.Both:
				if (A_3 == Orientation.Horizontal)
				{
					part = VisualStyleElement.TrackBar.Thumb.Normal.Part;
				}
				else
				{
					part = VisualStyleElement.TrackBar.ThumbVertical.Normal.Part;
				}
				break;
			}
			VisualStyleElement a_ = VisualStyleElement.CreateElement(global::a.a("ᒽᓛᓊᓌᓔᒫᓊᓛ"), part, state);
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00049F24 File Offset: 0x00048124
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, Rectangle A_4, Orientation A_5, TickStyle A_6, bool A_7, bool A_8, bool A_9, bool A_10)
		{
			if (A_5 == Orientation.Horizontal)
			{
				VisualStyleElement normal = VisualStyleElement.TrackBar.Track.Normal;
				if (this.a(normal))
				{
					this.a.DrawBackground(A_1, A_3);
				}
			}
			else
			{
				VisualStyleElement normal2 = VisualStyleElement.TrackBar.TrackVertical.Normal;
				if (this.a(normal2))
				{
					this.a.DrawBackground(A_1, A_3);
				}
			}
			this.a(A_1, A_4, A_5, A_6, A_7, A_8, A_9, A_10);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00049F84 File Offset: 0x00048184
		public void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			if (A_3 < 0)
			{
				return;
			}
			A_2.Inflate(-2, -2);
			Rectangle bounds = A_2;
			bounds.Inflate(-3, -3);
			bounds.Width++;
			bounds.Width = bounds.Width * A_3 / 100;
			VisualStyleElement normal = VisualStyleElement.ProgressBar.Bar.Normal;
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
			normal = VisualStyleElement.ProgressBar.Chunk.Normal;
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, bounds);
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0004A008 File Offset: 0x00048208
		private void e(Graphics A_1, Rectangle A_2)
		{
			Brush brush = new SolidBrush(Color.FromArgb(40, 50, 71));
			Brush brush2 = new SolidBrush(Color.FromArgb(249, 249, 251));
			Brush brush3 = new SolidBrush(Color.FromArgb(97, 116, 142));
			Rectangle rectangle = A_2;
			rectangle.Width -= 4;
			Rectangle rect;
			for (int i = 0; i < 3; i++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush, rect);
				rect.Offset(1, 1);
				A_1.FillRectangle(brush2, rect);
				rect.Size = new Size(1, 1);
				A_1.FillRectangle(brush3, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = A_2.Width - 4;
			rectangle.Height -= 4;
			for (int j = 0; j < 2; j++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush, rect);
				rect.Offset(1, 1);
				A_1.FillRectangle(brush2, rect);
				rect.Size = new Size(1, 1);
				A_1.FillRectangle(brush3, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = A_2.Width - 4;
			rect = new Rectangle(rectangle.Right, rectangle.Bottom - 8, 2, 2);
			A_1.FillRectangle(brush, rect);
			rect.Offset(1, 1);
			A_1.FillRectangle(brush2, rect);
			rect.Size = new Size(1, 1);
			A_1.FillRectangle(brush3, rect);
			brush.Dispose();
			brush2.Dispose();
			brush3.Dispose();
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0004A1D4 File Offset: 0x000483D4
		private void f(Graphics A_1, Rectangle A_2)
		{
			Brush brush;
			Brush brush2;
			if (this.a == Office2007ColorScheme.Blue)
			{
				brush = new SolidBrush(Color.FromArgb(220, this.b));
				brush2 = new SolidBrush(Color.FromArgb(200, Color.White));
			}
			else
			{
				brush = new SolidBrush(this.K);
				brush2 = new SolidBrush(Color.FromArgb(220, Color.White));
			}
			Rectangle rectangle = A_2;
			rectangle.Width -= 4;
			Rectangle rect;
			for (int i = 0; i < 3; i++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush2, rect);
				rect.Offset(-1, -1);
				A_1.FillRectangle(brush, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = A_2.Width - 4;
			rectangle.Height -= 4;
			for (int j = 0; j < 2; j++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush2, rect);
				rect.Offset(-1, -1);
				A_1.FillRectangle(brush, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = A_2.Width - 4;
			rect = new Rectangle(rectangle.Right, rectangle.Bottom - 8, 2, 2);
			A_1.FillRectangle(brush2, rect);
			rect.Offset(-1, -1);
			A_1.FillRectangle(brush, rect);
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0004A360 File Offset: 0x00048560
		public void a(Graphics A_1, Rectangle A_2, VisualStyle A_3)
		{
			if (A_3 == VisualStyle.Office2007)
			{
				this.f(A_1, A_2);
				return;
			}
			if (!this.a)
			{
				this.e(A_1, A_2);
				return;
			}
			VisualStyleElement normal = VisualStyleElement.Status.Gripper.Normal;
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0004A3A8 File Offset: 0x000485A8
		public void b(Graphics A_1, Rectangle A_2, VisualStyle A_3)
		{
			if (A_3 == VisualStyle.Office2007)
			{
				using (Pen pen = new Pen(this.K))
				{
					A_1.DrawLine(pen, A_2.Right - 2, A_2.Y, A_2.Right - 2, A_2.Bottom - 1);
				}
				A_1.DrawLine(Pens.White, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
				return;
			}
			if (A_3 == VisualStyle.Office2003)
			{
				JNSBD.a(A_1, SystemPens.Highlight, A_2);
				return;
			}
			if (A_3 == VisualStyle.VS2005)
			{
				JNSBD.a(A_1, SystemPens.ControlDark, A_2);
				return;
			}
			VisualStyleElement normal = VisualStyleElement.Status.Pane.Normal;
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0004A478 File Offset: 0x00048678
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, JNSD A_4)
		{
			VisualStyleElement active = VisualStyleElement.Window.SmallCaption.Active;
			if (this.a(active))
			{
				this.a.DrawBackground(A_1, A_3);
			}
			Rectangle bounds = A_2;
			bounds.Y += A_3.Height;
			bounds.Height -= A_3.Height;
			bounds.Width = 3;
			active = VisualStyleElement.Window.SmallFrameLeft.Active;
			if (this.a(active))
			{
				this.a.DrawBackground(A_1, bounds);
			}
			bounds = A_2;
			bounds.Y += A_3.Height;
			bounds.Height -= A_3.Height;
			bounds.X = A_2.Right - 3;
			bounds.Width = 3;
			active = VisualStyleElement.Window.SmallFrameRight.Active;
			if (this.a(active))
			{
				this.a.DrawBackground(A_1, bounds);
			}
			bounds = A_2;
			bounds.Y = A_2.Bottom - 3;
			bounds.Height = 3;
			active = VisualStyleElement.Window.SmallFrameRight.Active;
			if (this.a(active))
			{
				this.a.DrawBackground(A_1, bounds);
			}
			if (A_4 != null)
			{
				Rectangle a_ = A_4.c;
				JNSBD.a(true, A_4.c(), A_4.d());
				a_.Inflate(-2, -2);
				this.f(A_1, a_, A_4.c(), A_4.c() && A_4.d(), true);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0004A5D8 File Offset: 0x000487D8
		public void a(Graphics A_1, Rectangle A_2, TabStripAlignment A_3, int A_4, int A_5, bool A_6)
		{
			if (A_3 == TabStripAlignment.Top)
			{
				this.a(A_1, A_2, true, A_4, A_5, A_6);
				return;
			}
			if (A_2.Height > 0 && A_2.Width > 0)
			{
				Bitmap bitmap;
				Graphics graphics;
				if (A_3 == TabStripAlignment.Bottom)
				{
					Rectangle a_ = new Rectangle(0, 0, A_2.Width, A_2.Height);
					bitmap = new Bitmap(A_2.Width, A_2.Height);
					graphics = Graphics.FromImage(bitmap);
					this.a(graphics, a_, false, A_4, A_5, A_6);
					bitmap.RotateFlip(RotateFlipType.Rotate180FlipX);
				}
				else if (A_3 == TabStripAlignment.Right)
				{
					Rectangle a_2 = new Rectangle(0, 0, A_2.Height, A_2.Width);
					bitmap = new Bitmap(A_2.Height, A_2.Width);
					graphics = Graphics.FromImage(bitmap);
					this.a(graphics, a_2, false, A_4, A_5, A_6);
					bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
				}
				else
				{
					Rectangle a_3 = new Rectangle(0, 0, A_2.Height, A_2.Width);
					bitmap = new Bitmap(A_2.Height, A_2.Width);
					graphics = Graphics.FromImage(bitmap);
					this.a(graphics, a_3, false, A_4, A_5, A_6);
					bitmap.RotateFlip(RotateFlipType.Rotate90FlipX);
				}
				A_1.DrawImageUnscaled(bitmap, A_2);
				bitmap.Dispose();
				graphics.Dispose();
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0004A718 File Offset: 0x00048918
		public static void a(Graphics A_0, Rectangle A_1, VisualStyleElement A_2)
		{
			if (!VisualStyleRenderer.IsElementDefined(A_2))
			{
				return;
			}
			VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(A_2);
			visualStyleRenderer.DrawBackground(A_0, A_1);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0004A740 File Offset: 0x00048940
		public void d(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.Button.PushButton.Disabled;
			}
			else if (A_4 && A_3)
			{
				a_ = VisualStyleElement.Button.PushButton.Pressed;
			}
			else if (A_3 || A_4)
			{
				a_ = VisualStyleElement.Button.PushButton.Hot;
			}
			else if (A_6)
			{
				a_ = VisualStyleElement.Button.PushButton.Default;
			}
			else
			{
				a_ = VisualStyleElement.Button.PushButton.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0004A7A0 File Offset: 0x000489A0
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement element;
			if (!A_4)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Pressed;
			}
			else if (A_2)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Hot;
			}
			else
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Normal;
			}
			if (!VisualStyleRenderer.IsElementDefined(element))
			{
				return false;
			}
			VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
			visualStyleRenderer.DrawBackground(A_0, A_1);
			return true;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0004A7F0 File Offset: 0x000489F0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
			if (this.a(VisualStyleElement.ScrollBar.GripperHorizontal.Normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0004A84C File Offset: 0x00048A4C
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0004A898 File Offset: 0x00048A98
		public void c(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0004A8E4 File Offset: 0x00048AE4
		public void d(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0004A930 File Offset: 0x00048B30
		public void e(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0004A97C File Offset: 0x00048B7C
		public void f(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.Window.CloseButton.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.Window.CloseButton.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Window.CloseButton.Hot;
			}
			else
			{
				a_ = VisualStyleElement.Window.CloseButton.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0004A9C8 File Offset: 0x00048BC8
		public void g(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0004AA14 File Offset: 0x00048C14
		public void h(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0004AA60 File Offset: 0x00048C60
		public void i(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0004AAAC File Offset: 0x00048CAC
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
			if (this.a(VisualStyleElement.ScrollBar.GripperVertical.Normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0004AB08 File Offset: 0x00048D08
		public void j(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0004AB54 File Offset: 0x00048D54
		public void e(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				if (!A_6)
				{
					a_ = VisualStyleElement.Button.RadioButton.CheckedDisabled;
				}
				else if (A_4)
				{
					a_ = VisualStyleElement.Button.RadioButton.CheckedPressed;
				}
				else if (A_3)
				{
					a_ = VisualStyleElement.Button.RadioButton.CheckedHot;
				}
				else
				{
					a_ = VisualStyleElement.Button.RadioButton.CheckedNormal;
				}
			}
			else if (!A_6)
			{
				a_ = VisualStyleElement.Button.RadioButton.UncheckedDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.Button.RadioButton.UncheckedPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Button.RadioButton.UncheckedHot;
			}
			else
			{
				a_ = VisualStyleElement.Button.RadioButton.UncheckedNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0004ABD0 File Offset: 0x00048DD0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, CheckState A_5, bool A_6)
		{
			VisualStyleElement a_;
			if (A_5 == CheckState.Checked)
			{
				if (!A_6)
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedDisabled;
				}
				else if (A_4)
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedPressed;
				}
				else if (A_3)
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedHot;
				}
				else
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedNormal;
				}
			}
			else if (A_5 == CheckState.Unchecked)
			{
				if (!A_6)
				{
					a_ = VisualStyleElement.Button.CheckBox.UncheckedDisabled;
				}
				else if (A_4)
				{
					a_ = VisualStyleElement.Button.CheckBox.UncheckedPressed;
				}
				else if (A_3)
				{
					a_ = VisualStyleElement.Button.CheckBox.UncheckedHot;
				}
				else
				{
					a_ = VisualStyleElement.Button.CheckBox.UncheckedNormal;
				}
			}
			else if (!A_6)
			{
				a_ = VisualStyleElement.Button.CheckBox.MixedDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.Button.CheckBox.MixedPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Button.CheckBox.MixedHot;
			}
			else
			{
				a_ = VisualStyleElement.Button.CheckBox.MixedNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0004AC7C File Offset: 0x00048E7C
		public void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != IntPtr.Zero)
			{
				JNSBI.a(ref this.a);
				this.a = IntPtr.Zero;
			}
		}

		// Token: 0x0400038F RID: 911
		internal Color a;

		// Token: 0x04000390 RID: 912
		internal Color b;

		// Token: 0x04000391 RID: 913
		internal Color c;

		// Token: 0x04000392 RID: 914
		internal Color d;

		// Token: 0x04000393 RID: 915
		internal Color e;

		// Token: 0x04000394 RID: 916
		internal Color f;

		// Token: 0x04000395 RID: 917
		internal Color g;

		// Token: 0x04000396 RID: 918
		internal Color h;

		// Token: 0x04000397 RID: 919
		internal Color i;

		// Token: 0x04000398 RID: 920
		internal Color j;

		// Token: 0x04000399 RID: 921
		internal Color k;

		// Token: 0x0400039A RID: 922
		internal Color l;

		// Token: 0x0400039B RID: 923
		internal Color m;

		// Token: 0x0400039C RID: 924
		internal Color n;

		// Token: 0x0400039D RID: 925
		internal Color o;

		// Token: 0x0400039E RID: 926
		private Color p;

		// Token: 0x0400039F RID: 927
		public bool a = true;

		// Token: 0x040003A0 RID: 928
		private string a = global::a.a("");

		// Token: 0x040003A1 RID: 929
		internal Color q;

		// Token: 0x040003A2 RID: 930
		internal Color r;

		// Token: 0x040003A3 RID: 931
		internal Color s;

		// Token: 0x040003A4 RID: 932
		internal Color t;

		// Token: 0x040003A5 RID: 933
		internal Color u;

		// Token: 0x040003A6 RID: 934
		internal Color v;

		// Token: 0x040003A7 RID: 935
		internal Color w;

		// Token: 0x040003A8 RID: 936
		internal Color x;

		// Token: 0x040003A9 RID: 937
		internal Color y;

		// Token: 0x040003AA RID: 938
		internal Color z;

		// Token: 0x040003AB RID: 939
		internal Color A;

		// Token: 0x040003AC RID: 940
		internal Color B;

		// Token: 0x040003AD RID: 941
		internal Color C;

		// Token: 0x040003AE RID: 942
		internal Color D;

		// Token: 0x040003AF RID: 943
		internal Color E;

		// Token: 0x040003B0 RID: 944
		internal Color F;

		// Token: 0x040003B1 RID: 945
		internal Color G;

		// Token: 0x040003B2 RID: 946
		internal Color H;

		// Token: 0x040003B3 RID: 947
		internal Color I;

		// Token: 0x040003B4 RID: 948
		internal Color J;

		// Token: 0x040003B5 RID: 949
		internal Color K;

		// Token: 0x040003B6 RID: 950
		internal Color L;

		// Token: 0x040003B7 RID: 951
		internal Color M;

		// Token: 0x040003B8 RID: 952
		internal Color N;

		// Token: 0x040003B9 RID: 953
		internal Color O;

		// Token: 0x040003BA RID: 954
		internal Color P;

		// Token: 0x040003BB RID: 955
		internal Color Q;

		// Token: 0x040003BC RID: 956
		internal Color R;

		// Token: 0x040003BD RID: 957
		internal Color S;

		// Token: 0x040003BE RID: 958
		internal Color T;

		// Token: 0x040003BF RID: 959
		private Office2007ColorScheme a;

		// Token: 0x040003C0 RID: 960
		private Color U;

		// Token: 0x040003C1 RID: 961
		internal Color V;

		// Token: 0x040003C2 RID: 962
		internal Color W;

		// Token: 0x040003C3 RID: 963
		internal Color X;

		// Token: 0x040003C4 RID: 964
		internal Color Y;

		// Token: 0x040003C5 RID: 965
		internal Color Z;

		// Token: 0x040003C6 RID: 966
		internal Color aa;

		// Token: 0x040003C7 RID: 967
		private VisualStyleRenderer a;

		// Token: 0x040003C8 RID: 968
		private IntPtr a = IntPtr.Zero;

		// Token: 0x040003C9 RID: 969
		private Pen a;

		// Token: 0x040003CA RID: 970
		private Pen b;
	}
}
