using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200001A RID: 26
	internal class JNSD
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00017004 File Offset: 0x00015204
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
						IntPtr a_ = JNSC.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSC.a(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSC.a(ref a_);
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

		// Token: 0x060003C8 RID: 968 RVA: 0x00017124 File Offset: 0x00015324
		public JNSD()
		{
			IntPtr a_ = JNSC.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
			int oleColor = JNSC.a(a_, 15);
			this.m = ColorTranslator.FromOle(oleColor);
			this.n = SystemColors.ControlDark;
			this.o = SystemColors.ControlDarkDark;
			JNSC.a(ref a_);
			VisualStyleElement normal = VisualStyleElement.ExplorerBar.NormalGroupHead.Normal;
			if (this.a(normal))
			{
				this.u = this.a.GetColor(ColorProperty.TextColor);
			}
			normal = VisualStyleElement.ExplorerBar.NormalGroupBackground.Normal;
			if (this.a(normal))
			{
				this.h = this.a.GetColor(ColorProperty.FillColor);
			}
			normal = VisualStyleElement.ExplorerBar.SpecialGroupHead.Normal;
			if (this.a(normal))
			{
				this.t = this.a.GetColor(ColorProperty.TextColor);
				this.q = this.a.GetColor(ColorProperty.FillColor);
			}
			normal = VisualStyleElement.ExplorerBar.HeaderBackground.Normal;
			if (this.a(normal))
			{
				this.l = this.a.GetColor(ColorProperty.GradientColor1);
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
							this.p = Color.FromArgb(238, 238, 244);
							this.k = Color.FromArgb(162, 162, 181);
							this.i = Color.FromArgb(227, 227, 236);
							this.j = Color.FromArgb(212, 213, 229);
							this.v = Color.FromArgb(208, 208, 223);
							this.w = Color.FromArgb(169, 168, 191);
							this.r = Color.FromArgb(168, 167, 191);
							this.s = Color.FromArgb(112, 111, 145);
							this.y = Color.FromArgb(92, 91, 121);
							this.x = Color.FromArgb(0, 61, 178);
							this.g = Color.FromArgb(124, 124, 148);
						}
					}
					else
					{
						this.p = Color.FromArgb(243, 242, 231);
						this.k = Color.FromArgb(159, 171, 128);
						this.i = Color.FromArgb(230, 234, 208);
						this.j = Color.FromArgb(217, 227, 187);
						this.v = Color.FromArgb(210, 223, 174);
						this.w = Color.FromArgb(161, 176, 128);
						this.r = Color.FromArgb(175, 192, 130);
						this.s = Color.FromArgb(99, 122, 68);
						this.y = Color.FromArgb(90, 107, 70);
						this.x = Color.FromArgb(0, 61, 178);
						this.g = Color.FromArgb(96, 128, 88);
					}
				}
				else
				{
					this.p = Color.FromArgb(221, 236, 254);
					this.k = Color.FromArgb(74, 122, 201);
					this.i = Color.FromArgb(221, 236, 254);
					this.j = Color.FromArgb(185, 208, 241);
					this.v = Color.FromArgb(196, 219, 249);
					this.w = Color.FromArgb(101, 143, 224);
					this.r = Color.FromArgb(89, 135, 214);
					this.s = Color.FromArgb(0, 45, 150);
					this.x = Color.FromArgb(0, 61, 178);
					this.y = Color.FromArgb(0, 45, 134);
					this.g = Color.FromArgb(0, 45, 150);
				}
			}
			this.e = Color.FromArgb(255, 244, 204);
			this.f = Color.FromArgb(255, 208, 145);
			this.c = Color.FromArgb(232, 127, 8);
			this.d = Color.FromArgb(247, 218, 124);
			this.a = Color.FromArgb(251, 230, 148);
			this.b = Color.FromArgb(238, 149, 21);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00017608 File Offset: 0x00015808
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
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00017663 File Offset: 0x00015863
		public Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.h);
			}
			return this.a;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00017684 File Offset: 0x00015884
		public Brush a(bool A_1)
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (A_1)
			{
				this.b = new SolidBrush(JNSE.a(ControlPaint.Light(this.q, 0.75f), Color.White, 0.9f));
			}
			else
			{
				this.b = new SolidBrush(this.t);
			}
			return this.b;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000176F1 File Offset: 0x000158F1
		public Brush b(bool A_1)
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			this.c = new SolidBrush(this.y);
			return this.c;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00017724 File Offset: 0x00015924
		public Brush c(bool A_1)
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (A_1)
			{
				this.d = new SolidBrush(JNSE.a(ControlPaint.Light(this.q, 0.75f), Color.White, 0.9f));
			}
			else
			{
				this.d = new SolidBrush(this.u);
			}
			return this.d;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00017794 File Offset: 0x00015994
		public Pen a()
		{
			if (this.a == null)
			{
				VisualStyleElement normal = VisualStyleElement.ComboBox.DropDownButton.Normal;
				if (this.a(normal))
				{
					this.a = new Pen(this.a.GetColor(ColorProperty.BorderColor));
				}
				else
				{
					this.a = new Pen(SystemColors.Highlight);
				}
			}
			return this.a;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000177EC File Offset: 0x000159EC
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, VisualStyle A_4, bool A_5, bool A_6)
		{
			if (A_3.Height <= 0 || A_3.Width <= 0)
			{
				return;
			}
			if (A_4 == VisualStyle.Office2003)
			{
				Brush brush;
				if (A_5 && A_6)
				{
					brush = new LinearGradientBrush(A_3, this.c, this.d, 90f);
				}
				else if (A_5)
				{
					brush = new LinearGradientBrush(A_3, this.e, this.f, 90f);
				}
				else if (A_6)
				{
					brush = new LinearGradientBrush(A_3, this.a, this.b, 90f);
				}
				else
				{
					if (A_2.Height <= 0 || A_2.Width <= 0)
					{
						return;
					}
					brush = new LinearGradientBrush(A_2, this.i, this.j, 90f);
				}
				A_1.FillRectangle(brush, A_3);
				brush.Dispose();
				if (A_5 || A_6)
				{
					Pen pen = new Pen(this.g);
					JNSE.a(A_1, pen, A_3);
					pen.Dispose();
					return;
				}
			}
			else if (A_4 == VisualStyle.Standard)
			{
				VisualStyleElement normal;
				if (A_6)
				{
					normal = VisualStyleElement.ExplorerBar.SpecialGroupBackground.Normal;
				}
				else
				{
					normal = VisualStyleElement.ExplorerBar.NormalGroupBackground.Normal;
				}
				if (this.a(normal))
				{
					A_2.X--;
					A_2.Width += 2;
					A_2.Height++;
					this.a.DrawBackground(A_1, A_2, A_3);
				}
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00017934 File Offset: 0x00015B34
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, VisualStyle A_4)
		{
			if (A_4 == VisualStyle.Office2003 || A_4 == VisualStyle.Office2007)
			{
				Brush brush = new LinearGradientBrush(A_2, this.p, this.k, 90f);
				A_1.FillRectangle(brush, A_3);
				brush.Dispose();
				return;
			}
			if (A_4 == VisualStyle.VS2005)
			{
				Color color = JNSE.a(this.m, Color.White, 0.6f);
				Color color2 = JNSE.a(this.m, this.n, 0.9f);
				Brush brush2 = new LinearGradientBrush(A_2, color, color2, 0f);
				A_1.FillRectangle(brush2, A_3);
				brush2.Dispose();
				return;
			}
			VisualStyleElement normal = VisualStyleElement.ExplorerBar.HeaderBackground.Normal;
			if (this.a(normal))
			{
				this.a.DrawBackground(A_1, A_2, A_3);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000179E4 File Offset: 0x00015BE4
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

		// Token: 0x060003D2 RID: 978 RVA: 0x00017A14 File Offset: 0x00015C14
		internal void a(Graphics A_1, Rectangle A_2, Rectangle A_3, int A_4, VisualStyle A_5, BackgroundThemeStyle A_6)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			LinearGradientMode linearGradientMode = LinearGradientMode.Horizontal;
			switch (A_6)
			{
			case BackgroundThemeStyle.ControlBackground:
				if (A_5 == VisualStyle.Office2003)
				{
					color = this.p;
					color2 = this.k;
					linearGradientMode = LinearGradientMode.Vertical;
				}
				else if (A_5 == VisualStyle.VS2005)
				{
					color = JNSE.a(this.m, Color.White, 0.6f);
					color2 = JNSE.a(this.m, this.n, 0.9f);
				}
				else
				{
					VisualStyleElement normal = VisualStyleElement.ExplorerBar.HeaderBackground.Normal;
					if (this.a(normal))
					{
						color = this.a.GetColor(ColorProperty.GradientColor1);
						color2 = this.a.GetColor(ColorProperty.GradientColor1);
					}
					linearGradientMode = LinearGradientMode.Vertical;
				}
				break;
			case BackgroundThemeStyle.GroupHeader:
				if (A_5 == VisualStyle.Office2003)
				{
					color = this.v;
					color2 = this.w;
				}
				else if (A_5 == VisualStyle.VS2005)
				{
					color = this.n;
					color2 = this.o;
				}
				else
				{
					VisualStyleElement normal2 = VisualStyleElement.ExplorerBar.NormalGroupHead.Normal;
					if (this.a(normal2))
					{
						color = this.a.GetColor(ColorProperty.FillColorHint);
					}
				}
				break;
			case BackgroundThemeStyle.GroupHeaderInverted:
				if (A_5 == VisualStyle.Office2003)
				{
					color = this.w;
					color2 = this.v;
				}
				else if (A_5 == VisualStyle.VS2005)
				{
					color2 = JNSE.a(this.m, this.n, 0.83f);
					color = JNSE.a(this.m, this.n, 0.35f);
				}
				else
				{
					VisualStyleElement normal3 = VisualStyleElement.ExplorerBar.NormalGroupHead.Normal;
					if (this.a(normal3))
					{
						color = this.a.GetColor(ColorProperty.FillColorHint);
					}
				}
				break;
			case BackgroundThemeStyle.SpecialGroupHeader:
				if (A_5 == VisualStyle.Office2003)
				{
					color = this.r;
					color2 = this.s;
				}
				else if (A_5 == VisualStyle.VS2005)
				{
					color = this.n;
					color2 = this.o;
				}
				else
				{
					VisualStyleElement normal4 = VisualStyleElement.ExplorerBar.SpecialGroupHead.Normal;
					if (this.a(normal4))
					{
						color = this.a.GetColor(ColorProperty.FillColor);
					}
				}
				break;
			case BackgroundThemeStyle.Items:
				if (A_5 == VisualStyle.Office2003)
				{
					color = this.i;
					color2 = this.j;
					linearGradientMode = LinearGradientMode.Vertical;
				}
				else if (A_5 == VisualStyle.VS2005)
				{
					color = JNSE.a(this.m, Color.White, 0.6f);
					color2 = JNSE.a(this.m, this.n, 0.9f);
				}
				else
				{
					color = this.h;
				}
				break;
			}
			Brush brush = null;
			if (!color.IsEmpty)
			{
				color = Color.FromArgb(A_4, color);
				if (!color2.IsEmpty)
				{
					color2 = Color.FromArgb(A_4, color2);
					brush = new LinearGradientBrush(A_3, color, color2, linearGradientMode);
				}
				else
				{
					brush = new SolidBrush(color);
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00017CA0 File Offset: 0x00015EA0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, VisualStyle A_4, HeaderRoundCorners A_5)
		{
			if (A_4 == VisualStyle.Standard)
			{
				VisualStyleElement normal;
				if (A_3)
				{
					normal = VisualStyleElement.ExplorerBar.SpecialGroupHead.Normal;
				}
				else
				{
					normal = VisualStyleElement.ExplorerBar.NormalGroupHead.Normal;
				}
				if (this.a(normal))
				{
					this.a.DrawBackground(A_1, A_2);
				}
				return;
			}
			int num = 4;
			GraphicsPath graphicsPath = JNSE.a(A_2, A_5, num);
			RectangleF bounds = graphicsPath.GetBounds();
			Rectangle rect = new Rectangle((int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height);
			if (rect.Height == 0 || rect.Width == 0)
			{
				return;
			}
			rect.Y--;
			rect.Height++;
			rect.X--;
			rect.Width++;
			Brush brush;
			if (A_4 == VisualStyle.Office2003)
			{
				if (!A_3)
				{
					brush = new LinearGradientBrush(rect, this.v, this.w, 0f);
				}
				else
				{
					brush = new LinearGradientBrush(rect, this.r, this.s, 0f);
				}
			}
			else
			{
				Color color;
				Color color2;
				if (!A_3)
				{
					color = JNSE.a(this.m, this.n, 0.83f);
					color2 = JNSE.a(this.m, this.n, 0.35f);
				}
				else
				{
					color = this.n;
					color2 = this.o;
				}
				brush = new LinearGradientBrush(rect, color, color2, 90f);
			}
			if (A_5 == HeaderRoundCorners.None)
			{
				A_1.FillRectangle(brush, A_2);
			}
			else
			{
				SmoothingMode smoothingMode = A_1.SmoothingMode;
				A_1.SmoothingMode = SmoothingMode.AntiAlias;
				Pen pen = new Pen(brush);
				A_1.FillPath(brush, graphicsPath);
				A_1.DrawPath(pen, graphicsPath);
				pen.Width = 4f;
				if (A_5 == HeaderRoundCorners.Left || A_5 == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + num, A_2.Left + num, A_2.Top + 1);
				}
				if (A_5 == HeaderRoundCorners.Right || A_5 == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Right - num - 1, A_2.Top + 1, A_2.Right - 2, A_2.Top + num);
				}
				A_1.SmoothingMode = smoothingMode;
				pen.Dispose();
				graphicsPath.Dispose();
			}
			brush.Dispose();
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00017ED4 File Offset: 0x000160D4
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			if (!A_4 || !A_3)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, this.e, this.f, linearGradientMode);
				if (linearGradientBrush != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_2);
					linearGradientBrush.Dispose();
				}
				Pen pen = new Pen(this.g);
				JNSE.a(A_1, pen, A_2);
				pen.Dispose();
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00017F44 File Offset: 0x00016144
		public void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			Bitmap bitmap = new Bitmap(A_2.Width, A_2.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			this.a(graphics, new Rectangle(0, 0, A_2.Width, A_2.Height), A_3, VisualStyle.Standard, HeaderRoundCorners.UseDefault);
			bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
			graphics.Dispose();
			A_1.DrawImageUnscaled(bitmap, A_2);
			bitmap.Dispose();
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00017FA8 File Offset: 0x000161A8
		public void a(Graphics A_1, Font A_2, string A_3, VisualStyle A_4, bool A_5, Rectangle A_6, JNSB A_7, bool A_8, bool A_9)
		{
			if (A_3 != null && A_3.Length > 0)
			{
				if (A_9)
				{
					Brush a_;
					if (A_4 == VisualStyle.Office2003)
					{
						if (A_5)
						{
							a_ = this.a(false);
						}
						else
						{
							a_ = this.b(A_8);
						}
					}
					else if (A_5)
					{
						a_ = this.a(A_8);
					}
					else
					{
						a_ = this.c(A_8);
					}
					if (A_6.Width > 0)
					{
						A_7.a(A_1, A_3, A_6, A_2, a_);
						return;
					}
				}
				else if (A_6.Width > 0)
				{
					A_7.a(A_1, A_3, A_6, A_2, SystemColors.GrayText);
				}
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00018030 File Offset: 0x00016230
		public bool a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_4 && A_3 && A_5)
			{
				a_ = VisualStyleElement.ExplorerBar.HeaderClose.Pressed;
			}
			else if (A_4 && A_5)
			{
				a_ = VisualStyleElement.ExplorerBar.HeaderClose.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ExplorerBar.HeaderClose.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
				return true;
			}
			return false;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00018080 File Offset: 0x00016280
		public bool a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			VisualStyleElement a_;
			if (A_3)
			{
				if (A_4)
				{
					if (A_5)
					{
						a_ = VisualStyleElement.ExplorerBar.SpecialGroupCollapse.Hot;
					}
					else
					{
						a_ = VisualStyleElement.ExplorerBar.SpecialGroupCollapse.Normal;
					}
				}
				else if (A_5)
				{
					a_ = VisualStyleElement.ExplorerBar.SpecialGroupExpand.Hot;
				}
				else
				{
					a_ = VisualStyleElement.ExplorerBar.SpecialGroupExpand.Normal;
				}
			}
			else if (A_4)
			{
				if (A_5)
				{
					a_ = VisualStyleElement.ExplorerBar.NormalGroupCollapse.Hot;
				}
				else
				{
					a_ = VisualStyleElement.ExplorerBar.NormalGroupCollapse.Normal;
				}
			}
			else if (A_5)
			{
				a_ = VisualStyleElement.ExplorerBar.NormalGroupExpand.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ExplorerBar.NormalGroupExpand.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
				return true;
			}
			return false;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00018100 File Offset: 0x00016300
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

		// Token: 0x04000191 RID: 401
		internal Color a;

		// Token: 0x04000192 RID: 402
		internal Color b;

		// Token: 0x04000193 RID: 403
		internal Color c;

		// Token: 0x04000194 RID: 404
		internal Color d;

		// Token: 0x04000195 RID: 405
		internal Color e;

		// Token: 0x04000196 RID: 406
		internal Color f;

		// Token: 0x04000197 RID: 407
		internal Color g;

		// Token: 0x04000198 RID: 408
		internal Color h;

		// Token: 0x04000199 RID: 409
		internal Color i;

		// Token: 0x0400019A RID: 410
		internal Color j;

		// Token: 0x0400019B RID: 411
		internal Color k;

		// Token: 0x0400019C RID: 412
		internal Color l;

		// Token: 0x0400019D RID: 413
		internal Color m;

		// Token: 0x0400019E RID: 414
		internal Color n;

		// Token: 0x0400019F RID: 415
		internal Color o;

		// Token: 0x040001A0 RID: 416
		internal Color p;

		// Token: 0x040001A1 RID: 417
		internal Color q;

		// Token: 0x040001A2 RID: 418
		internal Color r;

		// Token: 0x040001A3 RID: 419
		internal Color s;

		// Token: 0x040001A4 RID: 420
		internal Color t;

		// Token: 0x040001A5 RID: 421
		internal Color u;

		// Token: 0x040001A6 RID: 422
		internal Color v;

		// Token: 0x040001A7 RID: 423
		internal Color w;

		// Token: 0x040001A8 RID: 424
		internal Color x;

		// Token: 0x040001A9 RID: 425
		internal Color y;

		// Token: 0x040001AA RID: 426
		private Brush a;

		// Token: 0x040001AB RID: 427
		private Brush b;

		// Token: 0x040001AC RID: 428
		private Brush c;

		// Token: 0x040001AD RID: 429
		private Brush d;

		// Token: 0x040001AE RID: 430
		private Pen a;

		// Token: 0x040001AF RID: 431
		private VisualStyleRenderer a;
	}
}
