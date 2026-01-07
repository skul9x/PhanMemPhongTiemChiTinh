using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200001A RID: 26
	internal class JNSL
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		public JNSL(VisualStyle style)
		{
			this.a(style);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000F0DC File Offset: 0x0000D2DC
		private void a(VisualStyle A_1)
		{
			if (A_1 == VisualStyle.Office2007)
			{
				return;
			}
			IntPtr a_ = JNSG.a(IntPtr.Zero, global::a.a("ᒫᒾᒽᒽᒸᒷ"));
			int oleColor = JNSG.a(a_, 15);
			this.c = ColorTranslator.FromOle(oleColor);
			JNSG.a(a_, 1, 1, 3823, ref oleColor);
			this.r = ColorTranslator.FromOle(oleColor);
			this.d = SystemColors.ControlLightLight;
			this.b = SystemColors.ControlDark;
			JNSG.a(a_, 1, 1, 3822, ref oleColor);
			this.q = ColorTranslator.FromOle(oleColor);
			JNSG.a(ref a_);
			string colorScheme;
			if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
			{
				if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
				{
					if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
					{
						if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
						{
							this.g = Color.FromArgb(245, 246, 252);
							this.h = Color.FromArgb(147, 145, 176);
							this.f = Color.FromArgb(124, 124, 148);
							this.o = Color.FromArgb(215, 215, 229);
							this.p = Color.FromArgb(106, 109, 143);
							this.a = this.f;
						}
					}
					else if (A_1 == VisualStyle.Office2003)
					{
						this.g = Color.FromArgb(244, 247, 222);
						this.h = Color.FromArgb(181, 196, 143);
						this.f = Color.FromArgb(96, 128, 88);
						this.o = Color.FromArgb(217, 217, 167);
						this.p = Color.FromArgb(96, 128, 88);
						this.a = this.f;
					}
					else if (A_1 == VisualStyle.VS2005)
					{
						this.f = Color.FromArgb(138, 134, 122);
						this.g = Color.FromArgb(250, 249, 245);
						this.h = Color.FromArgb(192, 192, 168);
						this.a = Color.FromArgb(147, 160, 112);
						this.o = Color.FromArgb(197, 194, 184);
					}
				}
				else if (A_1 == VisualStyle.Office2003)
				{
					this.g = Color.FromArgb(223, 237, 255);
					this.h = Color.FromArgb(123, 164, 224);
					this.f = Color.FromArgb(0, 45, 150);
					this.o = Color.FromArgb(158, 190, 245);
					this.p = Color.FromArgb(106, 140, 203);
					this.a = this.f;
				}
				else if (A_1 == VisualStyle.VS2005)
				{
					this.f = Color.FromArgb(138, 134, 122);
					this.g = Color.FromArgb(250, 249, 245);
					this.h = Color.FromArgb(192, 192, 168);
					this.a = Color.FromArgb(49, 106, 197);
					this.o = Color.FromArgb(197, 194, 184);
				}
			}
			if (A_1 == VisualStyle.Office2003 || VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
			{
				this.i = Color.FromArgb(255, 213, 140);
				this.j = Color.FromArgb(255, 173, 86);
				this.k = Color.FromArgb(255, 244, 204);
				this.l = Color.FromArgb(255, 208, 145);
				this.m = Color.FromArgb(254, 138, 72);
				this.n = Color.FromArgb(255, 203, 135);
				this.e = Color.FromArgb(251, 230, 148);
				return;
			}
			if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
			{
				this.i = Color.FromArgb(225, 230, 232);
				this.m = Color.FromArgb(152, 180, 226);
				this.k = Color.FromArgb(193, 210, 237);
			}
			else if (VisualStyleInformation.ColorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ"))
			{
				this.k = Color.FromArgb(182, 198, 141);
				this.m = Color.FromArgb(147, 160, 112);
				this.i = Color.FromArgb(194, 207, 158);
			}
			this.j = this.i;
			this.l = this.k;
			this.n = this.m;
			this.e = this.k;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000F62C File Offset: 0x0000D82C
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
						IntPtr a_ = JNSG.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSG.a(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSG.a(ref a_);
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

		// Token: 0x0600028B RID: 651 RVA: 0x0000F74C File Offset: 0x0000D94C
		public void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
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

		// Token: 0x0600028C RID: 652 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
		public Brush a(Rectangle A_1, float A_2)
		{
			return new LinearGradientBrush(A_1, this.d, this.c, A_2);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000F7E8 File Offset: 0x0000D9E8
		public Brush a(Rectangle A_1)
		{
			return new LinearGradientBrush(A_1, this.c, this.d, 90f);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000F80E File Offset: 0x0000DA0E
		public Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(JNSN.a(this.c, this.q, 0.75f));
			}
			return this.a;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000F83F File Offset: 0x0000DA3F
		public Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(JNSN.a(this.c, this.q, 0.5f));
			}
			return this.b;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000F870 File Offset: 0x0000DA70
		public Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.d);
			}
			return this.c;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000F891 File Offset: 0x0000DA91
		public Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(JNSN.a(this.b, this.c, 0.35f));
			}
			return this.d;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000F8C2 File Offset: 0x0000DAC2
		public Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(JNSN.a(this.b, this.c, 0.1f));
			}
			return this.e;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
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

		// Token: 0x06000294 RID: 660 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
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
				A_1.DrawLine(this.a(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(this.a(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Inflate(-2, -2);
				return;
			}
			if (A_3)
			{
				brush = new LinearGradientBrush(new Rectangle(A_2.X, A_2.Y - 1, A_2.Width, A_2.Height + 1), JNSN.a(this.d, this.r, 0.5f), JNSN.a(Color.Red, this.r, 0.35f), 90f);
				Pen pen = new Pen(brush);
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_1.DrawLine(this.a(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(this.a(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Inflate(-1, -1);
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_2.Width--;
				A_2.Height--;
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 2, A_2.Top);
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top + 1);
				A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen.Dispose();
				brush.Dispose();
				A_2.Width--;
				A_2.Height--;
				return;
			}
			A_1.DrawLine(this.c(), A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_1.DrawLine(this.c(), A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_1.DrawLine(this.a(), A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(this.a(), A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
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

		// Token: 0x06000295 RID: 661 RVA: 0x0000FE44 File Offset: 0x0000E044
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
					linearGradientBrush = new LinearGradientBrush(A_2, this.m, this.n, linearGradientMode);
				}
				else if (A_4)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.k, this.l, linearGradientMode);
				}
				else if (A_5)
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.i, this.j, linearGradientMode);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(A_2, this.g, this.h, linearGradientMode);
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
					pen = new Pen(this.a);
				}
				else
				{
					pen = new Pen(this.f);
				}
				JNSN.a(A_1, pen, A_3);
				pen.Dispose();
			}
		}

		// Token: 0x0400010C RID: 268
		internal Color a;

		// Token: 0x0400010D RID: 269
		internal Color b;

		// Token: 0x0400010E RID: 270
		internal Color c;

		// Token: 0x0400010F RID: 271
		internal Color d;

		// Token: 0x04000110 RID: 272
		internal Color e;

		// Token: 0x04000111 RID: 273
		internal Color f;

		// Token: 0x04000112 RID: 274
		internal Color g;

		// Token: 0x04000113 RID: 275
		internal Color h;

		// Token: 0x04000114 RID: 276
		internal Color i;

		// Token: 0x04000115 RID: 277
		internal Color j;

		// Token: 0x04000116 RID: 278
		internal Color k;

		// Token: 0x04000117 RID: 279
		internal Color l;

		// Token: 0x04000118 RID: 280
		internal Color m;

		// Token: 0x04000119 RID: 281
		internal Color n;

		// Token: 0x0400011A RID: 282
		internal Color o;

		// Token: 0x0400011B RID: 283
		internal Color p;

		// Token: 0x0400011C RID: 284
		internal Color q;

		// Token: 0x0400011D RID: 285
		internal Color r;

		// Token: 0x0400011E RID: 286
		private Pen a;

		// Token: 0x0400011F RID: 287
		private Pen b;

		// Token: 0x04000120 RID: 288
		private Pen c;

		// Token: 0x04000121 RID: 289
		private Pen d;

		// Token: 0x04000122 RID: 290
		private Pen e;
	}
}
