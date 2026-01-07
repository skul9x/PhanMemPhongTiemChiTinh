using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000017 RID: 23
	internal class JNSY
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x0001FF64 File Offset: 0x0001E164
		public JNSY(VisualStyle vsStyle, Office2007ColorScheme office2007ColorScheme, Color office2007CustomColor)
		{
			if (office2007ColorScheme == Office2007ColorScheme.Default)
			{
				office2007ColorScheme = JNSAP.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (office2007CustomColor.IsEmpty)
			{
				office2007CustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = office2007ColorScheme;
			this.a = office2007CustomColor;
			if (vsStyle == VisualStyle.Office2007)
			{
				this.a();
				return;
			}
			IntPtr a_ = JNSO.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
			int oleColor = JNSO.a(a_, 15);
			this.d = ColorTranslator.FromOle(oleColor);
			JNSO.a(a_, 1, 1, 3823, ref oleColor);
			this.h = ColorTranslator.FromOle(oleColor);
			this.f = SystemColors.ControlLightLight;
			this.g = SystemColors.ControlDark;
			JNSO.a(a_, 1, 1, 3822, ref oleColor);
			this.e = ColorTranslator.FromOle(oleColor);
			JNSO.a(ref a_);
			VisualStyleElement normal = VisualStyleElement.ExplorerBar.HeaderBackground.Normal;
			if (this.a(normal))
			{
				this.c = this.a.GetColor(ColorProperty.GradientColor1);
			}
			normal = VisualStyleElement.ComboBox.DropDownButton.Normal;
			if (this.a(normal))
			{
				this.b = this.a.GetColor(ColorProperty.BorderColor);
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
							this.k = Color.FromArgb(215, 215, 229);
							this.n = Color.FromArgb(240, 240, 248);
							this.o = Color.FromArgb(174, 172, 195);
							this.p = Color.FromArgb(234, 234, 240);
							this.q = Color.FromArgb(194, 192, 210);
							this.l = Color.FromArgb(124, 124, 148);
							this.m = Color.FromArgb(124, 124, 148);
							this.x = this.m;
							this.a = true;
						}
					}
					else if (vsStyle == VisualStyle.VS2005)
					{
						this.n = Color.FromArgb(250, 249, 245);
						this.o = Color.FromArgb(192, 192, 168);
						this.m = Color.FromArgb(138, 134, 122);
						this.x = Color.FromArgb(147, 160, 112);
						this.p = this.n;
						this.q = this.o;
						this.k = Color.FromArgb(197, 194, 184);
						this.l = Color.FromArgb(197, 194, 184);
					}
					else
					{
						this.k = Color.FromArgb(217, 217, 167);
						this.n = Color.FromArgb(242, 241, 228);
						this.o = Color.FromArgb(218, 218, 170);
						this.p = this.n;
						this.q = this.o;
						this.l = Color.FromArgb(157, 173, 129);
						this.m = Color.FromArgb(96, 128, 88);
						this.x = this.m;
					}
				}
				else if (vsStyle == VisualStyle.VS2005)
				{
					this.n = Color.FromArgb(250, 249, 245);
					this.o = Color.FromArgb(192, 192, 168);
					this.m = Color.FromArgb(138, 134, 122);
					this.x = Color.FromArgb(49, 106, 197);
					this.p = this.n;
					this.q = this.o;
					this.k = Color.FromArgb(197, 194, 184);
					this.l = Color.FromArgb(197, 194, 184);
				}
				else
				{
					this.k = Color.FromArgb(158, 190, 245);
					this.n = Color.FromArgb(234, 242, 253);
					this.o = Color.FromArgb(160, 191, 245);
					this.p = Color.FromArgb(196, 218, 250);
					this.q = Color.FromArgb(139, 171, 231);
					this.l = Color.FromArgb(106, 140, 203);
					this.m = Color.FromArgb(0, 45, 150);
					this.x = this.m;
				}
			}
			if (vsStyle == VisualStyle.Office2003 || VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
			{
				this.r = Color.FromArgb(255, 213, 140);
				this.s = Color.FromArgb(255, 173, 86);
				this.t = Color.FromArgb(255, 244, 204);
				this.u = Color.FromArgb(255, 208, 145);
				this.v = Color.FromArgb(254, 138, 72);
				this.w = Color.FromArgb(255, 203, 135);
				this.j = Color.FromArgb(251, 230, 148);
				return;
			}
			if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
			{
				this.r = Color.FromArgb(225, 230, 232);
				this.v = Color.FromArgb(152, 180, 226);
				this.t = Color.FromArgb(193, 210, 237);
			}
			else if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
			{
				this.t = Color.FromArgb(182, 198, 141);
				this.v = Color.FromArgb(147, 160, 112);
				this.r = Color.FromArgb(194, 207, 158);
			}
			this.s = this.r;
			this.u = this.t;
			this.w = this.v;
			this.j = this.t;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0002061C File Offset: 0x0001E81C
		private void a()
		{
			this.f = SystemColors.ControlLightLight;
			this.g = SystemColors.ControlDark;
			this.j = Color.FromArgb(251, 200, 79);
			this.x = Color.FromArgb(255, 189, 105);
			this.y = Color.FromArgb(251, 140, 60);
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.k = Color.FromArgb(191, 219, 255);
				this.n = Color.FromArgb(228, 236, 246);
				this.o = Color.FromArgb(208, 222, 239);
				this.l = Color.FromArgb(165, 191, 225);
				this.m = Color.FromArgb(101, 147, 207);
				this.z = Color.FromArgb(227, 239, 255);
				this.A = Color.FromArgb(197, 221, 255);
				this.B = Color.FromArgb(173, 209, 255);
				this.C = Color.FromArgb(192, 219, 255);
				this.p = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(196, 221, 255), 0.6f);
				this.q = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(196, 221, 255), 0.2f);
				this.i = Color.FromArgb(111, 157, 217);
				break;
			case Office2007ColorScheme.Silver:
				this.k = Color.FromArgb(210, 213, 218);
				this.n = Color.FromArgb(241, 243, 243);
				this.o = Color.FromArgb(200, 201, 202);
				this.l = Color.FromArgb(199, 203, 209);
				this.m = Color.FromArgb(134, 134, 134);
				this.z = Color.FromArgb(235, 238, 250);
				this.A = Color.FromArgb(215, 219, 229);
				this.B = Color.FromArgb(197, 199, 209);
				this.C = Color.FromArgb(212, 215, 225);
				this.p = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(214, 218, 228), 0.6f);
				this.q = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(214, 218, 228), 0.2f);
				this.i = Color.FromArgb(145, 153, 164);
				break;
			case Office2007ColorScheme.Black:
				this.k = Color.FromArgb(210, 213, 218);
				this.n = Color.FromArgb(241, 243, 243);
				this.o = Color.FromArgb(200, 201, 202);
				this.l = Color.FromArgb(199, 203, 209);
				this.m = Color.FromArgb(137, 137, 137);
				this.z = Color.FromArgb(248, 248, 249);
				this.A = Color.FromArgb(223, 226, 229);
				this.B = Color.FromArgb(199, 203, 209);
				this.C = Color.FromArgb(219, 222, 225);
				this.p = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(203, 206, 212), 0.6f);
				this.q = JNSAP.a(Color.FromArgb(255, 255, 255), Color.FromArgb(203, 206, 212), 0.2f);
				break;
			case Office2007ColorScheme.Custom:
				this.a(this.a);
				break;
			}
			this.l = this.m;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00020B0C File Offset: 0x0001ED0C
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

		// Token: 0x06000496 RID: 1174 RVA: 0x00020B54 File Offset: 0x0001ED54
		private void b(Color A_1)
		{
			Color color = A_1;
			A_1 = JNSAP.a(A_1, Color.White, 40);
			if (color.IsEmpty)
			{
				color = A_1;
			}
			Color color2 = JNSAP.a(color, Color.White, 25);
			this.l = JNSAP.a(A_1, Color.White, 65);
			this.m = color2;
			this.k = JNSAP.a(A_1, Color.White, 75);
			this.n = JNSAP.a(A_1, Color.White, 80);
			this.o = JNSAP.a(A_1, Color.White, 0.6f);
			this.p = JNSAP.a(Color.White, color, 0.85f);
			this.q = JNSAP.a(Color.White, color, 0.77f);
			this.z = JNSAP.a(A_1, Color.White, 80);
			this.A = JNSAP.a(A_1, Color.White, 60);
			this.B = JNSAP.a(A_1, Color.White, 35);
			this.C = JNSAP.a(A_1, Color.White, 45);
			this.i = JNSAP.a(A_1, Color.White, 10);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00020C6C File Offset: 0x0001EE6C
		private void c(Color A_1)
		{
			Color a_ = JNSAP.a(A_1, Color.White, 25);
			this.k = JNSAP.a(A_1, Color.White, 75);
			this.n = JNSAP.a(a_, Color.White, 80);
			this.o = JNSAP.a(a_, Color.White, 60);
			this.l = JNSAP.a(A_1, Color.White, 65);
			this.m = A_1;
			this.z = JNSAP.a(a_, Color.White, 80);
			this.A = JNSAP.a(a_, Color.White, 60);
			this.B = JNSAP.a(a_, Color.White, 35);
			this.C = JNSAP.a(a_, Color.White, 45);
			this.p = JNSAP.a(Color.White, A_1, 0.85f);
			this.q = JNSAP.a(Color.White, A_1, 0.77f);
			this.i = JNSAP.a(A_1, Color.White, 10);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00020D68 File Offset: 0x0001EF68
		private void d(Color A_1)
		{
			Color color = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSAP.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSAP.a(A_1, Color.Black, 10);
			}
			this.m = JNSAP.a(A_1, Color.Black, 10);
			this.l = JNSAP.a(A_1, Color.White, 65);
			this.k = JNSAP.a(A_1, Color.White, 75);
			this.n = JNSAP.a(A_1, Color.White, 80);
			this.o = JNSAP.a(A_1, Color.White, 60);
			this.p = JNSAP.a(Color.White, color, 0.85f);
			this.q = JNSAP.a(Color.White, color, 0.77f);
			this.z = JNSAP.a(color, Color.White, 80);
			this.A = JNSAP.a(color, Color.White, 60);
			this.B = JNSAP.a(color, Color.White, 35);
			this.C = JNSAP.a(color, Color.White, 45);
			this.i = JNSAP.a(A_1, Color.White, 10);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00020E94 File Offset: 0x0001F094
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

		// Token: 0x0600049A RID: 1178 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		internal Brush a(Rectangle A_1, VisualStyle A_2)
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (A_2 == VisualStyle.Office2007)
			{
				this.a = new LinearGradientBrush(A_1, this.p, this.q, LinearGradientMode.Vertical);
			}
			else if (JNSAP.a(A_2))
			{
				this.a = new LinearGradientBrush(A_1, this.p, this.q, 0f);
				if (this.a)
				{
					Blend blend = new Blend(4);
					blend.Positions = new float[]
					{
						0f,
						0.35f,
						0.5f,
						1f
					};
					blend.Factors = new float[]
					{
						0f,
						0.17f,
						0.19f,
						1f
					};
					this.a.Blend = blend;
				}
			}
			else
			{
				this.a = new LinearGradientBrush(A_1, JNSAP.a(this.f, this.d, 0.75f), JNSAP.a(this.d, this.e, 0.95f), 0f);
			}
			return this.a;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00020FC4 File Offset: 0x0001F1C4
		public void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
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

		// Token: 0x0600049C RID: 1180 RVA: 0x00021070 File Offset: 0x0001F270
		public Brush a(Rectangle A_1, float A_2)
		{
			if (A_1.Width > 0 && A_1.Height > 0)
			{
				return new LinearGradientBrush(A_1, this.f, this.d, A_2);
			}
			return new SolidBrush(this.d);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000210B4 File Offset: 0x0001F2B4
		public Brush a(Rectangle A_1)
		{
			return new LinearGradientBrush(A_1, this.d, this.f, 90f);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000210DA File Offset: 0x0001F2DA
		public Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.b);
			}
			return this.a;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000210FB File Offset: 0x0001F2FB
		public Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(JNSAP.a(this.d, this.e, 0.75f));
			}
			return this.b;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0002112C File Offset: 0x0001F32C
		public Pen a(VisualStyle A_1)
		{
			if (JNSAP.a(A_1))
			{
				return new Pen(this.l);
			}
			return new Pen(JNSAP.a(this.d, this.e, 0.75f));
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0002115D File Offset: 0x0001F35D
		public Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.f);
			}
			return this.c;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002117E File Offset: 0x0001F37E
		public Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(JNSAP.a(this.g, this.d, 0.35f));
			}
			return this.d;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000211AF File Offset: 0x0001F3AF
		public Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(JNSAP.a(this.g, this.d, 0.1f));
			}
			return this.e;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000211E0 File Offset: 0x0001F3E0
		public void a(Graphics A_1, Image A_2, Rectangle A_3, Color A_4, int A_5, int A_6)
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
			int num = -1;
			if (A_5 > 0)
			{
				num = 3;
			}
			Rectangle destRect = new Rectangle(A_3.Left + (A_3.Width - A_2.Width) / 2 + num, A_3.Top + (A_3.Height - A_2.Height) / 2 + A_6, A_2.Width, A_2.Height);
			A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel, imageAttributes);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00021290 File Offset: 0x0001F490
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7, bool A_8)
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
				if (A_4)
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
				else
				{
					color = this.z;
					color2 = this.A;
					color3 = this.B;
					color4 = this.C;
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
			if (A_7)
			{
				Color color5 = this.m;
				if (A_4)
				{
					color5 = this.y;
				}
				else if (A_3)
				{
					color5 = this.x;
				}
				using (Pen pen = new Pen(color5))
				{
					JNSAP.a(A_1, pen, A_2);
				}
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000214CC File Offset: 0x0001F6CC
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, bool A_4, bool A_5, bool A_6, bool A_7, bool A_8, bool A_9)
		{
			if (!A_6)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				LinearGradientMode linearGradientMode = LinearGradientMode.Vertical;
				LinearGradientBrush linearGradientBrush;
				if (A_4 && A_5)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.v, this.w, linearGradientMode);
				}
				else if (A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.t, this.u, linearGradientMode);
				}
				else if (A_5)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.r, this.s, linearGradientMode);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.n, this.o, linearGradientMode);
					if (A_7)
					{
						Blend blend = new Blend(4);
						blend.Positions = new float[]
						{
							0f,
							0.53f,
							0.53f,
							1f
						};
						if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
						{
							blend.Factors = new float[]
							{
								0f,
								0.6f,
								0.6f,
								1f
							};
						}
						else
						{
							blend.Factors = new float[]
							{
								0f,
								0.17f,
								0.19f,
								1f
							};
						}
						linearGradientBrush.Blend = blend;
					}
				}
				if (linearGradientBrush != null)
				{
					A_1.FillRectangle(linearGradientBrush, A_3);
					linearGradientBrush.Dispose();
				}
			}
			if (A_4 || A_5 || A_8)
			{
				if (A_9)
				{
					A_3.Inflate(1, 1);
				}
				Pen pen;
				if (A_6 && (A_4 || A_5))
				{
					pen = new Pen(this.x);
				}
				else
				{
					pen = new Pen(this.b);
				}
				JNSAP.a(A_1, pen, A_3);
				pen.Dispose();
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00021640 File Offset: 0x0001F840
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, VisualStyle A_5)
		{
			if (JNSAP.a(A_5))
			{
				if (A_2.Width <= 0 || A_2.Height <= 0)
				{
					return A_2;
				}
				A_2.Height++;
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, this.n, this.o, 90f);
				if (this.a)
				{
					linearGradientBrush.Blend = new Blend(4)
					{
						Positions = new float[]
						{
							0f,
							0.35f,
							0.5f,
							1f
						},
						Factors = new float[]
						{
							0f,
							0.17f,
							0.19f,
							1f
						}
					};
				}
				A_2.Height--;
				A_1.FillRectangle(linearGradientBrush, A_2);
				Pen pen = new Pen(this.l);
				A_1.DrawLine(SystemPens.ControlLightLight, A_2.Left, A_2.Top, A_2.Left, A_2.Bottom - 1);
				A_1.DrawLine(SystemPens.ControlLightLight, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen.Dispose();
				linearGradientBrush.Dispose();
			}
			else
			{
				Brush brush;
				if (A_4)
				{
					brush = this.a(A_2);
				}
				else
				{
					brush = this.a(A_2, 90f);
				}
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
				if (A_4)
				{
					A_1.DrawLine(this.b(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(this.b(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
					A_2.Inflate(-2, -2);
				}
				else if (A_3)
				{
					brush = new LinearGradientBrush(new Rectangle(A_2.X, A_2.Y - 1, A_2.Width, A_2.Height + 1), JNSAP.a(this.f, this.h, 0.5f), JNSAP.a(Color.Red, this.h, 0.35f), 90f);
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
				}
				else
				{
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
			}
			return A_2;
		}

		// Token: 0x040001BB RID: 443
		private Office2007ColorScheme a;

		// Token: 0x040001BC RID: 444
		private Color a;

		// Token: 0x040001BD RID: 445
		private VisualStyleRenderer a;

		// Token: 0x040001BE RID: 446
		private LinearGradientBrush a;

		// Token: 0x040001BF RID: 447
		internal Color b;

		// Token: 0x040001C0 RID: 448
		internal Color c;

		// Token: 0x040001C1 RID: 449
		internal Color d;

		// Token: 0x040001C2 RID: 450
		internal Color e;

		// Token: 0x040001C3 RID: 451
		internal Color f;

		// Token: 0x040001C4 RID: 452
		internal Color g;

		// Token: 0x040001C5 RID: 453
		internal Color h;

		// Token: 0x040001C6 RID: 454
		internal Color i;

		// Token: 0x040001C7 RID: 455
		internal Color j;

		// Token: 0x040001C8 RID: 456
		internal Color k;

		// Token: 0x040001C9 RID: 457
		internal Color l;

		// Token: 0x040001CA RID: 458
		internal Color m;

		// Token: 0x040001CB RID: 459
		internal Color n;

		// Token: 0x040001CC RID: 460
		internal Color o;

		// Token: 0x040001CD RID: 461
		internal Color p;

		// Token: 0x040001CE RID: 462
		internal Color q;

		// Token: 0x040001CF RID: 463
		internal Color r;

		// Token: 0x040001D0 RID: 464
		internal Color s;

		// Token: 0x040001D1 RID: 465
		internal Color t;

		// Token: 0x040001D2 RID: 466
		internal Color u;

		// Token: 0x040001D3 RID: 467
		internal Color v;

		// Token: 0x040001D4 RID: 468
		internal Color w;

		// Token: 0x040001D5 RID: 469
		internal Color x;

		// Token: 0x040001D6 RID: 470
		internal Color y;

		// Token: 0x040001D7 RID: 471
		internal Color z;

		// Token: 0x040001D8 RID: 472
		internal Color A;

		// Token: 0x040001D9 RID: 473
		internal Color B;

		// Token: 0x040001DA RID: 474
		internal Color C;

		// Token: 0x040001DB RID: 475
		private bool a;

		// Token: 0x040001DC RID: 476
		private Pen a;

		// Token: 0x040001DD RID: 477
		private Pen b;

		// Token: 0x040001DE RID: 478
		private Pen c;

		// Token: 0x040001DF RID: 479
		private Pen d;

		// Token: 0x040001E0 RID: 480
		private Pen e;
	}
}
