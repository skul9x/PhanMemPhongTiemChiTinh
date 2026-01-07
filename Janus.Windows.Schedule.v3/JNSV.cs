using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000068 RID: 104
	internal class JNSV
	{
		// Token: 0x06000A5C RID: 2652 RVA: 0x0004FA98 File Offset: 0x0004DC98
		public JNSV(VisualStyle vsStyle, Office2007ColorScheme officeColorScheme, Color officeCustomColor)
		{
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = JNSW.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (officeCustomColor.IsEmpty)
			{
				officeCustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = officeColorScheme;
			this.x = officeCustomColor;
			this.a = vsStyle;
			if (vsStyle == VisualStyle.Office2007)
			{
				this.a();
				return;
			}
			this.q = Color.Black;
			IntPtr a_ = JNSC.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
			int oleColor = JNSC.a(a_, 15);
			this.d = ColorTranslator.FromOle(oleColor);
			JNSC.a(a_, 1, 1, 3823, ref oleColor);
			this.b = ColorTranslator.FromOle(oleColor);
			this.f = SystemColors.ControlLightLight;
			this.e = SystemColors.ControlDark;
			JNSC.a(a_, 1, 1, 3822, ref oleColor);
			this.a = ColorTranslator.FromOle(oleColor);
			JNSC.a(ref a_);
			VisualStyleElement normal = VisualStyleElement.ComboBox.DropDownButton.Normal;
			if (this.a(normal))
			{
				this.c = this.a.GetColor(ColorProperty.BorderColor);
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
							this.h = Color.FromArgb(215, 215, 229);
							this.n = Color.FromArgb(240, 240, 248);
							this.o = Color.FromArgb(174, 172, 195);
							this.p = Color.FromArgb(155, 154, 179);
							this.l = Color.FromArgb(124, 124, 148);
							this.m = Color.FromArgb(124, 124, 148);
						}
					}
					else if (vsStyle == VisualStyle.VS2005)
					{
						this.h = Color.FromArgb(197, 194, 184);
						this.m = Color.FromArgb(138, 134, 122);
						this.n = Color.FromArgb(250, 249, 245);
						this.o = Color.FromArgb(192, 192, 168);
						this.p = this.m;
						this.l = Color.FromArgb(197, 194, 184);
					}
					else
					{
						this.h = Color.FromArgb(217, 217, 167);
						this.n = Color.FromArgb(242, 241, 228);
						this.o = Color.FromArgb(218, 218, 170);
						this.p = Color.FromArgb(151, 160, 123);
						this.l = Color.FromArgb(187, 195, 149);
						this.m = Color.FromArgb(96, 128, 88);
					}
				}
				else if (vsStyle == VisualStyle.VS2005)
				{
					this.m = Color.FromArgb(138, 134, 122);
					this.n = Color.FromArgb(250, 249, 245);
					this.o = Color.FromArgb(192, 192, 168);
					this.p = this.m;
					this.l = Color.FromArgb(197, 194, 184);
					this.h = Color.FromArgb(197, 194, 184);
				}
				else
				{
					this.h = Color.FromArgb(158, 190, 245);
					this.n = Color.FromArgb(234, 242, 253);
					this.o = Color.FromArgb(160, 191, 245);
					this.p = Color.FromArgb(144, 153, 174);
					this.l = Color.FromArgb(123, 164, 224);
					this.m = Color.FromArgb(0, 45, 150);
				}
			}
			if (vsStyle != VisualStyle.VS2005 || VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
			{
				this.r = Color.FromArgb(255, 213, 140);
				this.s = Color.FromArgb(255, 173, 86);
				this.t = Color.FromArgb(255, 244, 204);
				this.u = Color.FromArgb(255, 208, 145);
				this.v = Color.FromArgb(254, 138, 72);
				this.w = Color.FromArgb(255, 203, 135);
				this.g = Color.FromArgb(251, 230, 148);
				return;
			}
			this.r = Color.FromArgb(225, 230, 232);
			this.v = Color.FromArgb(152, 180, 226);
			this.t = Color.FromArgb(193, 210, 237);
			this.s = this.r;
			this.u = this.t;
			this.v = this.w;
			this.g = this.t;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00050064 File Offset: 0x0004E264
		private void a()
		{
			this.f = SystemColors.ControlLightLight;
			this.e = SystemColors.ControlDark;
			this.g = Color.FromArgb(251, 200, 79);
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.h = Color.FromArgb(191, 219, 255);
				this.m = Color.FromArgb(101, 147, 207);
				this.q = Color.FromArgb(111, 157, 217);
				this.l = Color.FromArgb(154, 198, 255);
				return;
			case Office2007ColorScheme.Silver:
				this.h = Color.FromArgb(210, 213, 218);
				this.m = Color.FromArgb(134, 134, 134);
				this.q = Color.FromArgb(145, 153, 164);
				this.l = Color.FromArgb(110, 109, 143);
				return;
			case Office2007ColorScheme.Black:
				this.h = Color.FromArgb(210, 213, 218);
				this.m = Color.FromArgb(137, 137, 137);
				this.q = Color.FromArgb(145, 153, 164);
				this.l = Color.FromArgb(145, 153, 164);
				return;
			case Office2007ColorScheme.Custom:
				this.a(this.x);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x000501FC File Offset: 0x0004E3FC
		private void a(Color A_1)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.c(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.d(A_1);
				return;
			}
			this.b(A_1);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00050244 File Offset: 0x0004E444
		private void b(Color A_1)
		{
			this.h = JNSW.a(A_1, Color.White, 75);
			this.m = A_1;
			this.q = JNSW.a(A_1, Color.White, 10);
			Color a_ = JNSW.a(A_1, Color.White, 25);
			this.l = JNSW.a(a_, Color.Black, 15);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000502A0 File Offset: 0x0004E4A0
		private void c(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSW.a(A_1, Color.White, 40);
			this.m = JNSW.a(a_, Color.White, 25);
			this.h = JNSW.a(A_1, Color.White, 75);
			this.q = JNSW.a(A_1, Color.White, 10);
			this.l = JNSW.a(A_1, Color.Black, 15);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0005030C File Offset: 0x0004E50C
		private void d(Color A_1)
		{
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSW.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSW.a(A_1, Color.Black, 10);
			}
			this.l = JNSW.a(A_1, Color.Black, 15);
			this.m = JNSW.a(A_1, Color.Black, 10);
			this.h = JNSW.a(A_1, Color.White, 75);
			this.q = JNSW.a(A_1, Color.White, 10);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00050398 File Offset: 0x0004E598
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

		// Token: 0x06000A63 RID: 2659 RVA: 0x000503C8 File Offset: 0x0004E5C8
		public static Color a(VisualStyle A_0)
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
							return Color.FromArgb(165, 164, 189);
						}
					}
					else
					{
						if (A_0 == VisualStyle.Office2003)
						{
							return Color.FromArgb(181, 196, 143);
						}
						return Color.FromArgb(197, 194, 184);
					}
				}
				else
				{
					if (A_0 == VisualStyle.Office2003)
					{
						return Color.FromArgb(123, 164, 224);
					}
					return Color.FromArgb(197, 194, 184);
				}
			}
			return SystemColors.ControlDark;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0005048C File Offset: 0x0004E68C
		public void b()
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

		// Token: 0x06000A65 RID: 2661 RVA: 0x0005051C File Offset: 0x0004E71C
		public Brush a(Rectangle A_1, float A_2)
		{
			if (A_1.Width > 0 && A_1.Height > 0)
			{
				return new LinearGradientBrush(A_1, this.f, this.d, A_2);
			}
			return new SolidBrush(this.d);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00050560 File Offset: 0x0004E760
		public Brush a(Rectangle A_1)
		{
			Brush result;
			if (A_1.Width > 0 && A_1.Height > 0)
			{
				result = new LinearGradientBrush(A_1, this.d, this.f, 90f);
			}
			else
			{
				result = new SolidBrush(this.d);
			}
			return result;
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000505A8 File Offset: 0x0004E7A8
		public Brush b(Rectangle A_1)
		{
			Brush result;
			if (A_1.Width > 0 && A_1.Height > 0)
			{
				result = new LinearGradientBrush(A_1, JNSW.a(this.d, this.e, 0.5f), SystemColors.ControlDark, 90f);
			}
			else
			{
				result = new SolidBrush(this.d);
			}
			return result;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000505FF File Offset: 0x0004E7FF
		public Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.c);
			}
			return this.a;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00050620 File Offset: 0x0004E820
		public Pen b()
		{
			if (this.b == null)
			{
				if (this.a == VisualStyle.VS2005)
				{
					this.b = new Pen(this.m);
				}
				else
				{
					this.b = new Pen(JNSW.a(this.d, this.a, 0.75f));
				}
			}
			return this.b;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00050678 File Offset: 0x0004E878
		public Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.f);
			}
			return this.c;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00050699 File Offset: 0x0004E899
		public Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(JNSW.a(this.e, this.d, 0.35f));
			}
			return this.d;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000506CA File Offset: 0x0004E8CA
		public Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(JNSW.a(this.e, this.d, 0.1f));
			}
			return this.e;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000506FC File Offset: 0x0004E8FC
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
			imageAttributes.Dispose();
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000507A4 File Offset: 0x0004E9A4
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, VisualStyle A_5, BorderFlags A_6, bool A_7)
		{
			if (JNSW.a(A_5))
			{
				A_2.Height++;
				Brush brush;
				if (A_3 && A_4)
				{
					brush = new LinearGradientBrush(A_2, this.v, this.w, 90f);
				}
				else if (A_3)
				{
					brush = new LinearGradientBrush(A_2, this.t, this.u, 90f);
				}
				else if (A_4)
				{
					brush = new LinearGradientBrush(A_2, this.r, this.s, 90f);
				}
				else
				{
					brush = new LinearGradientBrush(A_2, this.n, this.o, 90f);
				}
				A_2.Height--;
				A_1.FillRectangle(brush, A_2);
				if (A_3 || A_4)
				{
					Pen pen = new Pen(this.m);
					JNSW.a(A_1, pen, A_2);
					pen.Dispose();
				}
				else
				{
					Pen pen2 = new Pen(this.l);
					if ((A_6 & BorderFlags.Left) != BorderFlags.None)
					{
						A_1.DrawLine(this.c(), A_2.Left, A_2.Top + 4, A_2.Left, A_2.Bottom - 4);
					}
					if ((A_6 & BorderFlags.Top) != BorderFlags.None)
					{
						A_1.DrawLine(this.c(), A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
					}
					if ((A_6 & BorderFlags.Bottom) != BorderFlags.None)
					{
						A_1.DrawLine(pen2, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					}
					if ((A_6 & BorderFlags.Right) != BorderFlags.None)
					{
						A_1.DrawLine(pen2, A_2.Right - 1, A_2.Top + 3, A_2.Right - 1, A_2.Bottom - 5);
					}
					pen2.Dispose();
				}
				brush.Dispose();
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
					brush = new LinearGradientBrush(new Rectangle(A_2.X, A_2.Y - 1, A_2.Width, A_2.Height + 1), JNSW.a(this.f, this.b, 0.5f), JNSW.a(Color.Red, this.b, 0.35f), 90f);
					Pen pen3 = new Pen(brush);
					A_1.DrawLine(pen3, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
					A_1.DrawLine(pen3, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
					A_1.DrawLine(this.b(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(this.b(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
					A_2.Inflate(-1, -1);
					A_1.DrawLine(pen3, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
					A_2.Width--;
					A_2.Height--;
					A_1.DrawLine(pen3, A_2.Left, A_2.Top, A_2.Right - 2, A_2.Top);
					A_1.DrawLine(pen3, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top + 1);
					A_1.DrawLine(pen3, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
					pen3.Dispose();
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
			if (A_7)
			{
				A_2.Height++;
				Brush brush = new LinearGradientBrush(A_2, this.i, this.j, 90f);
				A_2.Height--;
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
				Pen pen4 = new Pen(this.k);
				A_1.DrawLine(pen4, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				pen4.Dispose();
			}
			return A_2;
		}

		// Token: 0x040004D6 RID: 1238
		internal Color a;

		// Token: 0x040004D7 RID: 1239
		internal Color b;

		// Token: 0x040004D8 RID: 1240
		internal Color c;

		// Token: 0x040004D9 RID: 1241
		internal Color d;

		// Token: 0x040004DA RID: 1242
		internal Color e;

		// Token: 0x040004DB RID: 1243
		internal Color f;

		// Token: 0x040004DC RID: 1244
		internal Color g;

		// Token: 0x040004DD RID: 1245
		internal Color h;

		// Token: 0x040004DE RID: 1246
		private Color i = Color.FromArgb(239, 226, 188);

		// Token: 0x040004DF RID: 1247
		private Color j = Color.FromArgb(248, 206, 106);

		// Token: 0x040004E0 RID: 1248
		internal Color k = Color.FromArgb(187, 85, 3);

		// Token: 0x040004E1 RID: 1249
		internal Color l;

		// Token: 0x040004E2 RID: 1250
		internal Color m;

		// Token: 0x040004E3 RID: 1251
		internal Color n;

		// Token: 0x040004E4 RID: 1252
		internal Color o;

		// Token: 0x040004E5 RID: 1253
		internal Color p;

		// Token: 0x040004E6 RID: 1254
		internal Color q;

		// Token: 0x040004E7 RID: 1255
		internal Color r;

		// Token: 0x040004E8 RID: 1256
		internal Color s;

		// Token: 0x040004E9 RID: 1257
		internal Color t;

		// Token: 0x040004EA RID: 1258
		internal Color u;

		// Token: 0x040004EB RID: 1259
		internal Color v;

		// Token: 0x040004EC RID: 1260
		internal Color w;

		// Token: 0x040004ED RID: 1261
		internal VisualStyle a;

		// Token: 0x040004EE RID: 1262
		private Office2007ColorScheme a;

		// Token: 0x040004EF RID: 1263
		private Color x;

		// Token: 0x040004F0 RID: 1264
		private VisualStyleRenderer a;

		// Token: 0x040004F1 RID: 1265
		private Pen a;

		// Token: 0x040004F2 RID: 1266
		private Pen b;

		// Token: 0x040004F3 RID: 1267
		private Pen c;

		// Token: 0x040004F4 RID: 1268
		private Pen d;

		// Token: 0x040004F5 RID: 1269
		private Pen e;
	}
}
