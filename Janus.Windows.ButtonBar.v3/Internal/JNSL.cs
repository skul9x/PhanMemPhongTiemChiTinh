using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;

namespace Janus.Windows.ButtonBar.Internal
{
	// Token: 0x02000030 RID: 48
	internal class JNSL
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		public static bool a(bool A_0)
		{
			bool result;
			try
			{
				bool flag = VisualStyleInformation.IsEnabledByUser && VisualStyleInformation.IsSupportedByOS;
				if (flag && A_0)
				{
					if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
					{
						result = true;
					}
					else
					{
						IntPtr a_ = JNSO.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSO.a(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSO.a(ref a_);
						a_ = IntPtr.Zero;
						if (color.R == 49 && color.G == 106 && color.B == 197)
						{
							result = true;
						}
						else if (color.R == 147 && color.G == 160 && color.B == 112)
						{
							result = true;
						}
						else if (color.R == 178 && color.G == 180 && color.B == 191)
						{
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
				else
				{
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001AEF4 File Offset: 0x000190F4
		public JNSL(VisualStyle vsStyle, Office2007ColorScheme officeColorScheme, Color officeCustomColor)
		{
			if (vsStyle == VisualStyle.Office2007)
			{
				this.a(officeColorScheme, officeCustomColor);
				return;
			}
			this.E = SystemColors.GrayText;
			IntPtr a_ = JNSO.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
			int oleColor = JNSO.a(a_, 15);
			this.m = ColorTranslator.FromOle(oleColor);
			JNSO.a(a_, 1, 1, 3823, ref oleColor);
			this.r = ColorTranslator.FromOle(oleColor);
			this.p = SystemColors.ControlLightLight;
			this.q = SystemColors.ControlDark;
			JNSO.a(a_, 1, 1, 3822, ref oleColor);
			this.o = ColorTranslator.FromOle(oleColor);
			JNSO.a(ref a_);
			VisualStyleElement normal = VisualStyleElement.Tab.Pane.Normal;
			if (this.a(normal))
			{
				this.n = this.a.GetColor(ColorProperty.BorderColorHint);
			}
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
				{
					if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
					{
						if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
						{
							this.c = Color.FromArgb(225, 226, 236);
							this.d = Color.FromArgb(149, 147, 177);
							this.k = Color.FromArgb(124, 124, 148);
							this.a = Color.FromArgb(227, 227, 236);
							this.b = Color.FromArgb(212, 213, 229);
							this.l = this.k;
						}
					}
					else if (vsStyle == VisualStyle.VS2005)
					{
						this.c = Color.FromArgb(250, 249, 245);
						this.d = Color.FromArgb(192, 192, 168);
						this.k = Color.FromArgb(138, 134, 122);
						this.a = Color.FromArgb(243, 241, 230);
						this.b = Color.FromArgb(228, 224, 207);
						this.l = Color.FromArgb(147, 160, 112);
					}
					else
					{
						this.c = Color.FromArgb(234, 240, 207);
						this.d = Color.FromArgb(177, 192, 140);
						this.k = Color.FromArgb(96, 128, 88);
						this.a = Color.FromArgb(230, 234, 208);
						this.b = Color.FromArgb(217, 227, 187);
						this.l = this.k;
					}
				}
				else if (vsStyle == VisualStyle.VS2005)
				{
					this.c = Color.FromArgb(250, 249, 245);
					this.d = Color.FromArgb(192, 192, 168);
					this.k = Color.FromArgb(138, 134, 122);
					this.a = Color.FromArgb(243, 241, 230);
					this.b = Color.FromArgb(228, 224, 207);
					this.l = Color.FromArgb(49, 106, 197);
				}
				else
				{
					this.c = Color.FromArgb(203, 225, 252);
					this.d = Color.FromArgb(125, 165, 224);
					this.k = Color.FromArgb(0, 45, 150);
					this.a = Color.FromArgb(221, 236, 254);
					this.b = Color.FromArgb(185, 208, 241);
					this.l = this.k;
				}
			}
			if (vsStyle == VisualStyle.Office2003 || VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
			{
				this.e = Color.FromArgb(255, 255, 220);
				this.f = Color.FromArgb(247, 192, 91);
				this.i = Color.FromArgb(232, 127, 8);
				this.j = Color.FromArgb(247, 218, 124);
				this.g = Color.FromArgb(251, 230, 148);
				this.h = Color.FromArgb(238, 149, 21);
				return;
			}
			if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
			{
				this.g = Color.FromArgb(225, 230, 232);
				this.i = Color.FromArgb(152, 180, 226);
				this.e = Color.FromArgb(193, 210, 237);
			}
			else if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
			{
				this.e = Color.FromArgb(182, 198, 141);
				this.i = Color.FromArgb(147, 160, 112);
				this.g = Color.FromArgb(194, 207, 158);
			}
			this.h = this.g;
			this.f = this.e;
			this.j = this.i;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001B488 File Offset: 0x00019688
		public void a(Office2007ColorScheme A_1, Color A_2)
		{
			if (A_1 == Office2007ColorScheme.Default)
			{
				A_1 = JNSJ.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (A_2.IsEmpty)
			{
				A_2 = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.i = Color.FromArgb(255, 189, 105);
			this.y = Color.FromArgb(255, 172, 66);
			this.j = Color.FromArgb(251, 140, 60);
			this.z = Color.FromArgb(254, 217, 105);
			this.g = Color.FromArgb(255, 217, 170);
			this.A = Color.FromArgb(255, 187, 110);
			this.h = Color.FromArgb(255, 171, 63);
			this.B = Color.FromArgb(254, 225, 122);
			this.e = Color.FromArgb(255, 254, 228);
			this.w = Color.FromArgb(255, 232, 167);
			this.f = Color.FromArgb(255, 215, 103);
			this.x = Color.FromArgb(255, 230, 158);
			this.C = Color.FromArgb(251, 140, 60);
			this.D = Color.FromArgb(255, 171, 63);
			this.l = Color.FromArgb(255, 189, 105);
			this.q = SystemColors.ControlDark;
			this.E = Color.FromArgb(141, 141, 141);
			switch (A_1)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.s = Color.FromArgb(227, 239, 255);
				this.t = Color.FromArgb(197, 221, 255);
				this.u = Color.FromArgb(173, 209, 255);
				this.v = Color.FromArgb(192, 219, 255);
				this.k = Color.FromArgb(101, 147, 207);
				this.a = Color.FromArgb(213, 228, 242);
				break;
			case Office2007ColorScheme.Silver:
				this.k = Color.FromArgb(134, 134, 134);
				this.s = Color.FromArgb(235, 238, 250);
				this.t = Color.FromArgb(215, 219, 229);
				this.u = Color.FromArgb(197, 199, 209);
				this.v = Color.FromArgb(212, 215, 225);
				this.a = Color.FromArgb(238, 238, 244);
				break;
			case Office2007ColorScheme.Black:
				this.k = Color.FromArgb(137, 137, 137);
				this.s = Color.FromArgb(248, 248, 249);
				this.t = Color.FromArgb(223, 226, 229);
				this.u = Color.FromArgb(199, 203, 209);
				this.v = Color.FromArgb(219, 222, 225);
				this.a = Color.FromArgb(235, 235, 235);
				break;
			case Office2007ColorScheme.Custom:
				this.a(A_2);
				break;
			}
			this.b = this.a;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001B850 File Offset: 0x00019A50
		private void a(Color A_1)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.b(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.d(A_1);
				return;
			}
			this.c(A_1);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001B898 File Offset: 0x00019A98
		private void b(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSJ.a(A_1, Color.White, 40);
			Color a_2 = A_1;
			Color color = JNSJ.a(a_, Color.White, 25);
			this.k = color;
			this.s = JNSJ.a(a_2, Color.White, 80);
			this.t = JNSJ.a(a_2, Color.White, 60);
			this.u = JNSJ.a(a_2, Color.White, 35);
			this.v = JNSJ.a(a_2, Color.White, 45);
			this.a = JNSJ.a(a_2, Color.White, 80);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001B92C File Offset: 0x00019B2C
		private void c(Color A_1)
		{
			Color a_ = JNSJ.a(A_1, Color.White, 25);
			this.k = A_1;
			this.s = JNSJ.a(a_, Color.White, 80);
			this.t = JNSJ.a(a_, Color.White, 60);
			this.u = JNSJ.a(a_, Color.White, 35);
			this.v = JNSJ.a(a_, Color.White, 45);
			this.a = JNSJ.a(a_, Color.White, 80);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001B9B0 File Offset: 0x00019BB0
		private void d(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSJ.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSJ.a(A_1, Color.Black, 10);
			}
			Color color = JNSJ.a(A_1, Color.Black, 10);
			this.k = color;
			this.s = JNSJ.a(a_, Color.White, 80);
			this.t = JNSJ.a(a_, Color.White, 60);
			this.u = JNSJ.a(a_, Color.White, 35);
			this.v = JNSJ.a(a_, Color.White, 45);
			this.a = JNSJ.a(a_, Color.White, 80);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001BA68 File Offset: 0x00019C68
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
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001BAF7 File Offset: 0x00019CF7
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

		// Token: 0x060003FD RID: 1021 RVA: 0x0001BB28 File Offset: 0x00019D28
		public Brush a(Rectangle A_1, VisualStyle A_2, float A_3)
		{
			if (A_1.Width == 0 || A_1.Height == 0)
			{
				return null;
			}
			Brush result;
			if (A_2 == VisualStyle.Office2003 || A_2 == VisualStyle.VS2005 || A_2 == VisualStyle.Office2007)
			{
				result = new LinearGradientBrush(A_1, this.a, this.b, A_3);
			}
			else
			{
				result = new LinearGradientBrush(A_1, JNSJ.a(this.p, this.m, 0.75f), JNSJ.a(this.m, this.o, 0.95f), A_3);
			}
			return result;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001BBA4 File Offset: 0x00019DA4
		public Brush a(Rectangle A_1, float A_2)
		{
			return new LinearGradientBrush(A_1, this.p, this.m, A_2);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001BBC8 File Offset: 0x00019DC8
		public Brush b(Rectangle A_1, float A_2)
		{
			return new LinearGradientBrush(A_1, this.m, this.p, A_2);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001BBEA File Offset: 0x00019DEA
		public Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.n);
			}
			return this.a;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001BC0B File Offset: 0x00019E0B
		public Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(JNSJ.a(this.m, this.o, 0.75f));
			}
			return this.b;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001BC3C File Offset: 0x00019E3C
		public Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.p);
			}
			return this.c;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001BC5D File Offset: 0x00019E5D
		public Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(JNSJ.a(this.q, this.m, 0.35f));
			}
			return this.d;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001BC8E File Offset: 0x00019E8E
		public Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(JNSJ.a(this.q, this.m, 0.1f));
			}
			return this.e;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001BCC0 File Offset: 0x00019EC0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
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

		// Token: 0x06000406 RID: 1030 RVA: 0x0001BD0C File Offset: 0x00019F0C
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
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

		// Token: 0x06000407 RID: 1031 RVA: 0x0001BD58 File Offset: 0x00019F58
		public void c(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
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

		// Token: 0x06000408 RID: 1032 RVA: 0x0001BDA4 File Offset: 0x00019FA4
		public void d(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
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

		// Token: 0x06000409 RID: 1033 RVA: 0x0001BDF0 File Offset: 0x00019FF0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, Point A_6)
		{
			VisualStyleElement a_;
			if (!A_5)
			{
				a_ = VisualStyleElement.ToolBar.Button.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ToolBar.Button.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ToolBar.Button.Hot;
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

		// Token: 0x0600040A RID: 1034 RVA: 0x0001BE3C File Offset: 0x0001A03C
		public void a(Graphics A_1, VisualStyle A_2, Rectangle A_3, bool A_4, bool A_5)
		{
			if (A_2 == VisualStyle.Office2007)
			{
				this.a(A_1, A_3, A_4, A_5);
				return;
			}
			LinearGradientBrush linearGradientBrush = null;
			if (A_3.Width > 0 && A_3.Height > 0)
			{
				if (A_4 && A_5)
				{
					linearGradientBrush = new LinearGradientBrush(A_3, this.i, this.j, LinearGradientMode.Vertical);
				}
				else if (A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_3, this.e, this.f, LinearGradientMode.Vertical);
				}
				else if (A_5)
				{
					linearGradientBrush = new LinearGradientBrush(A_3, this.g, this.h, LinearGradientMode.Vertical);
				}
				if (linearGradientBrush != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_3);
					linearGradientBrush.Dispose();
					Pen pen = new Pen(this.l);
					JNSJ.a(A_1, pen, A_3);
					pen.Dispose();
				}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001BEF8 File Offset: 0x0001A0F8
		public void a(Graphics A_1, Rectangle A_2, Image A_3, VisualStyle A_4, bool A_5, bool A_6, bool A_7, Color A_8, float A_9, BorderFlags A_10)
		{
			this.a(A_1, A_2, A_4, A_9, A_6, A_5, A_10);
			A_2 = new Rectangle((A_2.Width - 15) / 2 + A_2.Left, (A_2.Height - 15) / 2 + A_2.Top, 15, 15);
			if (A_3 != null)
			{
				if (!A_7)
				{
					this.a(A_1, A_3, A_2, this.E);
					return;
				}
				this.a(A_1, A_3, A_2, A_8);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001BF6C File Offset: 0x0001A16C
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, Rectangle A_4, Font A_5, string A_6, bool A_7, bool A_8, Image A_9, Icon A_10, bool A_11, JNSI A_12, Brush A_13, float A_14, bool A_15, VisualStyle A_16, BorderFlags A_17)
		{
			this.a(A_1, A_2, A_16, A_14, A_7, A_8, A_17);
			if (A_10 != null && A_3.Width > 0)
			{
				if (A_11)
				{
					A_1.DrawIcon(A_10, A_3);
				}
				else
				{
					Bitmap bitmap = new Bitmap(A_10.ToBitmap(), A_3.Size);
					ControlPaint.DrawImageDisabled(A_1, bitmap, A_3.X, A_3.Y, this.m);
					bitmap.Dispose();
				}
			}
			else if (A_9 != null && A_3.Width > 0)
			{
				Region region = new Region(A_3);
				Region clip = A_1.Clip;
				A_1.Clip = region;
				if (A_11)
				{
					A_1.DrawImage(A_9, A_3);
				}
				else
				{
					Bitmap bitmap2 = new Bitmap(A_9, A_3.Size);
					ControlPaint.DrawImageDisabled(A_1, bitmap2, A_3.X, A_3.Y, this.m);
					bitmap2.Dispose();
				}
				A_1.Clip = clip;
				region.Dispose();
			}
			if (A_6 != null && A_6.Length > 0 && A_11 && A_15 && A_4.Width > 0)
			{
				A_12.a(A_1, A_6, A_4, A_5, A_13);
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001C088 File Offset: 0x0001A288
		private void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			Color color3 = Color.Empty;
			Color color4 = Color.Empty;
			Color empty = Color.Empty;
			if (A_3 && A_4)
			{
				color = Color.FromArgb(255, 189, 105);
				color2 = Color.FromArgb(255, 172, 66);
				color3 = Color.FromArgb(251, 140, 60);
				color4 = Color.FromArgb(254, 217, 105);
				empty = this.C;
			}
			else if (A_4)
			{
				color = Color.FromArgb(255, 217, 170);
				color2 = Color.FromArgb(255, 187, 110);
				color3 = Color.FromArgb(255, 171, 63);
				color4 = Color.FromArgb(254, 225, 122);
				empty = this.D;
			}
			else if (A_3)
			{
				color = Color.FromArgb(255, 254, 228);
				color2 = Color.FromArgb(255, 232, 167);
				color3 = Color.FromArgb(255, 215, 103);
				color4 = Color.FromArgb(255, 230, 158);
				empty = this.l;
			}
			int num = (int)((double)A_2.Height * 0.4);
			Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
			Rectangle rect2 = new Rectangle(A_2.X, rect.Bottom, A_2.Width, A_2.Height - num);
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
			using (Pen pen = new Pen(empty))
			{
				JNSJ.a(A_1, pen, A_2);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001C2D0 File Offset: 0x0001A4D0
		private void a(Graphics A_1, Rectangle A_2, float A_3, bool A_4, bool A_5, BorderFlags A_6)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			Color color3 = Color.Empty;
			Color color4 = Color.Empty;
			if (A_5)
			{
				color = Color.FromArgb(255, 189, 105);
				color2 = Color.FromArgb(255, 172, 66);
				color3 = Color.FromArgb(251, 140, 60);
				color4 = Color.FromArgb(254, 217, 105);
			}
			else if (A_4)
			{
				color = Color.FromArgb(255, 254, 228);
				color2 = Color.FromArgb(255, 232, 167);
				color3 = Color.FromArgb(255, 215, 103);
				color4 = Color.FromArgb(255, 230, 158);
			}
			else
			{
				color = this.s;
				color2 = this.t;
				color3 = this.u;
				color4 = this.v;
			}
			Rectangle rect;
			Rectangle rect2;
			if (A_3 > 0f)
			{
				int num = (int)((double)A_2.Height * 0.4);
				rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
				rect2 = new Rectangle(A_2.X, rect.Bottom, A_2.Width, A_2.Height - num);
			}
			else
			{
				int num = (int)((double)A_2.Width * 0.4);
				rect = new Rectangle(A_2.X, A_2.Y, num, A_2.Height);
				rect2 = new Rectangle(rect.Right, A_2.Y, A_2.Width - num, A_2.Height);
			}
			using (Brush brush = new LinearGradientBrush(rect, color, color2, A_3))
			{
				A_1.FillRectangle(brush, rect);
			}
			rect2.Y--;
			using (Brush brush2 = new LinearGradientBrush(rect2, color3, color4, A_3))
			{
				rect2.Y++;
				A_1.FillRectangle(brush2, rect2);
			}
			using (Pen pen = new Pen(this.k))
			{
				A_2 = JNSJ.a(A_1, pen, A_2, A_6);
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001C52C File Offset: 0x0001A72C
		private void a(Graphics A_1, Rectangle A_2, VisualStyle A_3, float A_4, bool A_5, bool A_6, BorderFlags A_7)
		{
			if (A_3 == VisualStyle.Office2007)
			{
				this.a(A_1, A_2, A_4, A_5, A_6, A_7);
				return;
			}
			Brush brush;
			if (A_3 == VisualStyle.Office2003 || A_3 == VisualStyle.VS2005)
			{
				if (A_5)
				{
					brush = new LinearGradientBrush(A_2, this.e, this.f, A_4);
				}
				else if (A_6)
				{
					brush = new LinearGradientBrush(A_2, this.i, this.j, A_4);
				}
				else
				{
					brush = new LinearGradientBrush(A_2, this.c, this.d, A_4);
				}
			}
			else if (A_6)
			{
				brush = this.b(A_2, A_4);
			}
			else
			{
				brush = this.a(A_2, A_4);
			}
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
			if (JNSJ.a(A_3))
			{
				Pen pen = new Pen(this.k);
				A_2 = JNSJ.a(A_1, pen, A_2, A_7);
				pen.Dispose();
				return;
			}
			if (A_6)
			{
				A_1.DrawLine(this.b(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(this.b(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Inflate(-2, -2);
				return;
			}
			if (A_5)
			{
				brush = new LinearGradientBrush(new Rectangle(A_2.X, A_2.Y - 1, A_2.Width, A_2.Height + 1), JNSJ.a(this.p, this.r, 0.5f), JNSJ.a(Color.Red, this.r, 0.35f), 90f);
				Pen pen2 = new Pen(brush);
				A_1.DrawLine(pen2, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				A_1.DrawLine(pen2, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_1.DrawLine(this.b(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(this.b(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Inflate(-1, -1);
				A_1.DrawLine(pen2, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Width--;
				A_2.Height--;
				A_1.DrawLine(pen2, A_2.Left, A_2.Top, A_2.Right - 2, A_2.Top);
				A_1.DrawLine(pen2, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top + 1);
				A_1.DrawLine(pen2, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen2.Dispose();
				brush.Dispose();
				A_2.Width--;
				A_2.Height--;
				return;
			}
			A_1.DrawLine(this.c(), A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_1.DrawLine(this.c(), A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_1.DrawLine(this.b(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(this.b(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			A_1.DrawLine(this.d(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(this.d(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Width--;
			A_2.Height--;
			A_1.DrawLine(this.e(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(this.e(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Width--;
			A_2.Height--;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001CA68 File Offset: 0x0001AC68
		public void a(Graphics A_1, Image A_2, Rectangle A_3, Color A_4)
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			ColorMap[] remapTable = new ColorMap[]
			{
				new ColorMap
				{
					NewColor = A_4,
					OldColor = Color.Black
				}
			};
			imageAttributes.SetRemapTable(remapTable);
			Rectangle destRect = new Rectangle(A_3.Left + (A_3.Width - A_2.Width) / 2, A_3.Top + (A_3.Height - A_2.Height) / 2, A_2.Width, A_2.Height);
			A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel, imageAttributes);
		}

		// Token: 0x040001E4 RID: 484
		internal Color a;

		// Token: 0x040001E5 RID: 485
		internal Color b;

		// Token: 0x040001E6 RID: 486
		internal Color c;

		// Token: 0x040001E7 RID: 487
		internal Color d;

		// Token: 0x040001E8 RID: 488
		internal Color e;

		// Token: 0x040001E9 RID: 489
		internal Color f;

		// Token: 0x040001EA RID: 490
		internal Color g;

		// Token: 0x040001EB RID: 491
		internal Color h;

		// Token: 0x040001EC RID: 492
		internal Color i;

		// Token: 0x040001ED RID: 493
		internal Color j;

		// Token: 0x040001EE RID: 494
		internal Color k;

		// Token: 0x040001EF RID: 495
		internal Color l;

		// Token: 0x040001F0 RID: 496
		internal Color m;

		// Token: 0x040001F1 RID: 497
		internal Color n;

		// Token: 0x040001F2 RID: 498
		internal Color o;

		// Token: 0x040001F3 RID: 499
		internal Color p;

		// Token: 0x040001F4 RID: 500
		internal Color q;

		// Token: 0x040001F5 RID: 501
		internal Color r;

		// Token: 0x040001F6 RID: 502
		internal Color s;

		// Token: 0x040001F7 RID: 503
		internal Color t;

		// Token: 0x040001F8 RID: 504
		internal Color u;

		// Token: 0x040001F9 RID: 505
		internal Color v;

		// Token: 0x040001FA RID: 506
		internal Color w;

		// Token: 0x040001FB RID: 507
		internal Color x;

		// Token: 0x040001FC RID: 508
		internal Color y;

		// Token: 0x040001FD RID: 509
		internal Color z;

		// Token: 0x040001FE RID: 510
		internal Color A;

		// Token: 0x040001FF RID: 511
		internal Color B;

		// Token: 0x04000200 RID: 512
		internal Color C;

		// Token: 0x04000201 RID: 513
		internal Color D;

		// Token: 0x04000202 RID: 514
		internal Color E;

		// Token: 0x04000203 RID: 515
		private VisualStyleRenderer a;

		// Token: 0x04000204 RID: 516
		private Pen a;

		// Token: 0x04000205 RID: 517
		private Pen b;

		// Token: 0x04000206 RID: 518
		private Pen c;

		// Token: 0x04000207 RID: 519
		private Pen d;

		// Token: 0x04000208 RID: 520
		private Pen e;
	}
}
