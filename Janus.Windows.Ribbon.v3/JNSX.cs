using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000073 RID: 115
	internal class JNSX : JNSD
	{
		// Token: 0x06000ACF RID: 2767 RVA: 0x0004A34C File Offset: 0x0004854C
		public JNSX(RibbonContextualTab tab, JNSAG owner) : base(null, owner, null)
		{
			this.a = tab;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0004A35E File Offset: 0x0004855E
		public new RibbonContextualTab a()
		{
			return this.a;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0004A368 File Offset: 0x00048568
		public override void CalculateFullItemWidth(Graphics g, JNSF textRender, Font font)
		{
			this.a = JNSDL.a(this.a.Icon, this.a.Image, base.a().GetImageList(base.a()), this.a.ImageIndex, this.a.ImageKey);
			this.a = (int)textRender.a(g, this.a.Text, this.a.ForegroundStyle, font, 0, 0).Width + 1;
			if (this.a)
			{
				this.a += base.a().SmallImageSize.Width + 4;
			}
			this.a += 6;
			this.b = this.a;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0004A434 File Offset: 0x00048634
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
			int num = 0;
			this.a = JNSDL.a(this.a().Icon, this.a().Image, base.a().GetImageList(base.a()), this.a().ImageIndex, this.a().ImageKey);
			if (this.a)
			{
				this.c = new Rectangle(left + 4, top + (itemHeight - 5 - base.a().SmallImageSize.Height) / 2 + 5, base.a().SmallImageSize.Width, base.a().SmallImageSize.Height);
				num += base.a().SmallImageSize.Width + 8;
			}
			else
			{
				num = 8;
				this.c = Rectangle.Empty;
			}
			this.b = new Rectangle(left + num, top + 5, this.a.Width - num, itemHeight - 5);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0004A544 File Offset: 0x00048744
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			textRenderer.a(StringAlignment.Near);
			if (this.a)
			{
				JNSDL.a(g, this.a.Icon, this.a.Image, this.a.ImageIndex, this.a.ImageKey, base.a().GetImageList(base.a()), this.c, this.a.d(), false);
			}
			Ribbon b = this.a.a;
			if (this.a.e())
			{
				b = this.a.b;
			}
			if (b != null && b.j() && b.k())
			{
				JNSDL.a(g, this.a.Text, font, this.b, 10, b.n());
				this.a(g, this.a, this.a.BackColor, colorScheme.aw);
				return;
			}
			this.a(g, this.a, this.a.BackColor, colorScheme.dC);
			textRenderer.a(StringTrimming.EllipsisCharacter);
			textRenderer.a(g, this.a.Text, this.b, font, foreColor);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0004A670 File Offset: 0x00048870
		private new void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, Color.Transparent, Color.FromArgb(192, this.a(A_3, 1f)), LinearGradientMode.Vertical);
			linearGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.25f,
					0.75f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.1f,
					0.3f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, A_2);
			linearGradientBrush.Dispose();
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 0), Color.FromArgb(62, A_3), Color.FromArgb(255, A_3), LinearGradientMode.Horizontal);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			linearGradientBrush.Dispose();
			linearGradientBrush = new LinearGradientBrush(A_2, Color.Transparent, Color.FromArgb(127, A_4), LinearGradientMode.Vertical);
			pen = new Pen(linearGradientBrush);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom);
			A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom);
			pen.Dispose();
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0004A7DC File Offset: 0x000489DC
		private new Color a(Color A_1, float A_2)
		{
			int num = (int)(255f * (1f - A_2));
			return Color.FromArgb((int)((float)A_1.R * A_2) + num, (int)((float)A_1.G * A_2) + num, (int)((float)A_1.B * A_2) + num);
		}

		// Token: 0x040005F2 RID: 1522
		internal new Rectangle a;

		// Token: 0x040005F3 RID: 1523
		private new RibbonContextualTab a;

		// Token: 0x040005F4 RID: 1524
		internal new bool a;
	}
}
