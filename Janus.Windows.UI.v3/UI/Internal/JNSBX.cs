using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x020000B3 RID: 179
	internal class JNSBX
	{
		// Token: 0x060015A3 RID: 5539 RVA: 0x00087D34 File Offset: 0x00085F34
		internal JNSBX(UICommandManager commandManager)
		{
			this.a(commandManager);
			this.a = this.a().o();
			if (this.a != null && !this.a)
			{
				this.a = JNSBD.a(ColorName.Control, this.a);
			}
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00087D8C File Offset: 0x00085F8C
		private Image a(UICommand A_1)
		{
			if (A_1.r() != null)
			{
				return A_1.r();
			}
			ImageList imageList = this.a.a(Janus.Windows.UI.CommandBars.View.SmallIcons, A_1);
			if (imageList != null)
			{
				try
				{
					if (A_1.F().Length > 0 && imageList.Images.ContainsKey(A_1.F()))
					{
						return imageList.Images[A_1.F()];
					}
					if (A_1.w() >= 0 && A_1.w() < imageList.Images.Count)
					{
						return imageList.Images[A_1.w()];
					}
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00087E38 File Offset: 0x00086038
		public int a(UICommand A_1, Font A_2)
		{
			if (this.a == null)
			{
				this.a = new JNSBW(!this.a.UseCompatibleTextRendering);
				this.a.a(false);
				this.a.a(StringAlignment.Near);
				this.a.b(StringAlignment.Center);
				if (this.a.UseMnemonic)
				{
					this.a.c(true);
				}
			}
			this.a = A_2;
			int num = (int)A_2.GetHeight() + 6;
			int num2 = 8;
			if (this.a == VisualStyle.Standard)
			{
				num2 = 6;
			}
			int num3 = 0;
			if (this.a.SmallImageSize.IsEmpty)
			{
				if (A_1.q() != null)
				{
					num3 = A_1.q().Width + num2;
					if (A_1.q().Height + 2 > num)
					{
						num = A_1.q().Height + 2;
					}
				}
				else
				{
					Image image = this.a(A_1);
					if (image != null)
					{
						num3 = image.Width + num2;
						if (image.Height + 2 > num)
						{
							num = image.Height + 2;
						}
					}
				}
			}
			else
			{
				num = this.a.SmallImageSize.Height + 2;
			}
			if (A_1.Control != null && A_1.CommandType == CommandType.ControlPopup && A_1.CommandType == CommandType.ColorPickerCommand)
			{
				return 0;
			}
			if (this.a < num3)
			{
				this.a = num3;
			}
			return num + 4;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00087F82 File Offset: 0x00086182
		public UICommandManager a()
		{
			return this.a;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00087F8C File Offset: 0x0008618C
		public void a(UICommandManager A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a = this.a.VisualStyle;
					bool flag = this.a == VisualStyle.Office2003 || this.a == VisualStyle.VS2005 || this.a == VisualStyle.Office2007;
					this.a = (this.a == VisualStyle.Office2007 || (this.a.UseThemes && JNSG.a(flag)));
					this.a = this.a.a(this.a);
					this.a.StateStyles.FormatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.a);
					if (this.a)
					{
						if (flag)
						{
							JNSAX jnsax = new JNSAX(global::a.a("ᒽᓘᓘᓕᒫᓊᓛ"), this.a, this.a.Office2007ColorScheme, this.a.Office2007CustomColor);
							this.a.ImageAreaFormatStyle.BackColor = jnsax.y;
							this.a.ImageAreaFormatStyle.BackColorGradient = jnsax.z;
							this.a.ImageAreaFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
							this.a.StateStyles.HotFormatStyle.BackColor = jnsax.C;
							this.a.StateStyles.HotFormatStyle.Blend = 0f;
							this.a = jnsax.t;
							this.a = new UIFormatStyle(this.a.StateStyles.FormatStyle);
							this.a = new Pen(jnsax.c);
							jnsax.a();
							return;
						}
						this.a = new UIFormatStyle();
						this.a.BackColor = SystemColors.Menu;
						this.a.ForeColor = JNSBD.a(ColorName.ControlText, this.a);
						return;
					}
					else
					{
						if (flag)
						{
							this.a.ImageAreaFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
						}
						this.a = new UIFormatStyle(this.a.StateStyles.FormatStyle);
						this.a = new Pen(JNSBD.a(ColorName.Highlight, this.a));
					}
				}
			}
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x000881B0 File Offset: 0x000863B0
		private UIFormatStyle a(JNSE A_1)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(this.a);
			if (!A_1.a.ac().FormatStyle.a())
			{
				uiformatStyle = uiformatStyle.a(A_1.a.ac().FormatStyle);
			}
			if (A_1.d())
			{
				if (this.a && this.a != VisualStyle.Office2003)
				{
					uiformatStyle.BackColor = JNSBD.a(ColorName.Highlight, this.a);
					uiformatStyle.Blend = 0f;
					uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Solid;
					uiformatStyle.ForeColor = JNSBD.a(ColorName.HighlightText, this.a);
				}
				else
				{
					uiformatStyle = uiformatStyle.a(this.a.StateStyles.HotFormatStyle);
				}
			}
			return uiformatStyle;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00088260 File Offset: 0x00086460
		public void a(Graphics A_1, JNSE A_2, Rectangle A_3)
		{
			Brush brush = this.a.a(A_3);
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_3);
			}
			UIFormatStyle uiformatStyle = this.a(A_2);
			bool a_ = false;
			if (this.a != VisualStyle.Standard && (!this.a || this.a == VisualStyle.Office2003 || this.a == VisualStyle.Office2007))
			{
				Rectangle rectangle = new Rectangle(A_3.X, A_3.Y, this.a, A_3.Height);
				Brush brush2 = this.a.ImageAreaFormatStyle.a(rectangle);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, rectangle);
				}
				this.a.ImageAreaFormatStyle.b();
				a_ = true;
			}
			this.b(A_1, A_2, A_3);
			this.a(A_1, A_2, a_, uiformatStyle, Rectangle.Empty);
			if (A_2.a != null && A_2.a.ag())
			{
				this.a(A_1, A_2);
			}
			else
			{
				this.a(A_1, A_2, uiformatStyle.a(), uiformatStyle.BackColor, uiformatStyle.ForeColor);
			}
			uiformatStyle.b();
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00088360 File Offset: 0x00086560
		private void a(Graphics A_1, JNSE A_2)
		{
			if (this.a && this.a != VisualStyle.Office2003 && this.a != VisualStyle.Office2007)
			{
				Pen pen = new Pen(JNSBD.a(JNSBD.a(ColorName.ControlDark, this.a), JNSBD.a(ColorName.Window, this.a), 0.7f));
				A_1.DrawLine(pen, A_2.c.X + 1, A_2.c.Y + 3, A_2.c.Right - 2, A_2.c.Y + 3);
				pen.Dispose();
				return;
			}
			if (this.a == VisualStyle.Standard)
			{
				Pen pen2 = new Pen(JNSBD.a(ColorName.ControlDark, this.a));
				Pen pen3 = new Pen(ControlPaint.LightLight(JNSBD.a(ColorName.Control, this.a)));
				A_1.DrawLine(pen2, A_2.c.X + 13, A_2.c.Y + 5, A_2.c.Right - 13, A_2.c.Y + 5);
				A_1.DrawLine(pen3, A_2.c.X + 13, A_2.c.Y + 6, A_2.c.Right - 13, A_2.c.Y + 6);
				pen2.Dispose();
				pen3.Dispose();
				return;
			}
			Pen pen4;
			if (this.a)
			{
				pen4 = new Pen(JNSAX.a());
			}
			else
			{
				pen4 = new Pen(JNSBD.a(JNSBD.a(ColorName.ControlDark, this.a), JNSBD.a(ColorName.Window, this.a), 0.7f));
			}
			A_1.DrawLine(pen4, A_2.c.X + A_2.a.Width + 8, A_2.c.Y + 1, A_2.c.Right, A_2.c.Y + 1);
			pen4.Dispose();
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00088540 File Offset: 0x00086740
		private void b(Graphics A_1, JNSE A_2, Rectangle A_3)
		{
			int num = 0;
			int num2 = this.a + num;
			A_2.c = A_3;
			A_2.a = new Rectangle(A_3.X + num, A_3.Y, this.a, A_3.Height);
			if (A_2.a.Y())
			{
				int width = (int)this.a.a(A_1, A_2.a, this.a, 0).Width + 4;
				A_2.b = new Rectangle(A_3.X + num2 + 6, A_3.Y, width, A_3.Height);
				int num3 = A_2.c.Width - A_2.b.Right - 1;
				if (num3 < 35)
				{
					A_2.b.Width = A_2.b.Width - (35 - num3);
					num3 = 35;
				}
				A_2.a = new Rectangle(A_2.b.Right, A_3.Y + 1, num3, A_3.Height - 2);
				return;
			}
			A_2.b = new Rectangle(A_3.X + num2 + 6, A_3.Y, A_3.Width - num2 - 2, A_3.Height);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00088674 File Offset: 0x00086874
		public void a()
		{
			if (this.a != null)
			{
				this.a.b();
			}
			if (this.a != null)
			{
				this.a.c();
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x000886C4 File Offset: 0x000868C4
		private void a(Graphics A_1, JNSE A_2, bool A_3, UIFormatStyle A_4, Rectangle A_5)
		{
			Rectangle rectangle = A_2.c;
			if (!A_3 || A_2.d())
			{
				if (this.a != VisualStyle.Standard || this.a)
				{
					rectangle.Inflate(-1, -1);
				}
				else
				{
					rectangle.Inflate(-1, 0);
					if (A_2.d())
					{
						ImageList a_ = this.a.a(Janus.Windows.UI.CommandBars.View.SmallIcons, A_2.a);
						Image image = JNSBD.a(a_, A_2, Janus.Windows.UI.CommandBars.View.SmallIcons);
						if (image != null)
						{
							rectangle.X += A_2.a.Width;
							rectangle.Width -= A_2.a.Width;
						}
					}
				}
				Brush brush = A_4.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
				if (this.a != VisualStyle.Standard && A_2.d() && this.a != null)
				{
					JNSBD.a(A_1, this.a, rectangle);
				}
			}
			else
			{
				rectangle = A_2.b;
				rectangle.Width += A_2.c.Right - A_2.b.Right;
				rectangle.Inflate(-1, -1);
				Brush brush2 = A_4.a(rectangle);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, rectangle);
				}
			}
			if (!A_2.a.IsEmpty)
			{
				this.a(A_1, A_2, A_4);
			}
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00088804 File Offset: 0x00086A04
		private void a(Graphics A_1, JNSE A_2, UIFormatStyle A_3)
		{
			A_1.FillRectangle(SystemBrushes.Window, A_2.a);
			if (this.a && this.a != VisualStyle.Office2003)
			{
				JNSG.a(A_1, A_2.a, true, true);
				if (A_2.a.CommandType == CommandType.ComboBoxCommand || A_2.a.CommandType == CommandType.FontPickerCommand)
				{
					int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
					Rectangle a_ = new Rectangle(A_2.a.Right - verticalScrollBarWidth - 1, A_2.a.Y + 1, verticalScrollBarWidth, A_2.a.Height - 2);
					JNSAX.a(A_1, a_, A_2.d(), false, true);
				}
				return;
			}
			if (!A_2.d())
			{
				Pen pen = new Pen(this.a);
				JNSBD.a(A_1, pen, A_2.a);
				pen.Dispose();
			}
			else if (this.a != VisualStyle.Standard)
			{
				Rectangle a_2 = A_2.a;
				a_2.Inflate(0, 1);
				JNSBD.a(A_1, this.a, a_2, BorderStyle.SunkenLight3D);
			}
			else if (this.a != null)
			{
				JNSBD.a(A_1, this.a, A_2.a);
			}
			if (A_2.a.CommandType == CommandType.ComboBoxCommand || A_2.a.CommandType == CommandType.FontPickerCommand)
			{
				Rectangle rectangle = new Rectangle(A_2.a.Right - 13, A_2.a.Y + 2, 11, A_2.a.Height - 4);
				Brush brush;
				if (A_2.d())
				{
					if (this.a != VisualStyle.Standard)
					{
						brush = new SolidBrush(A_3.a());
						rectangle.Inflate(2, 2);
					}
					else
					{
						brush = new SolidBrush(this.a);
						rectangle.Inflate(1, 1);
					}
				}
				else
				{
					brush = new SolidBrush(this.a);
				}
				A_1.FillRectangle(brush, rectangle);
				if (A_2.d() && this.a != null)
				{
					if (this.a == VisualStyle.Standard)
					{
						JNSBD.a(A_1, this.a, rectangle, BorderStyle.RaisedLight3D);
					}
					else
					{
						JNSBD.a(A_1, this.a, rectangle);
					}
				}
				brush.Dispose();
				using (Pen pen2 = new Pen(JNSBD.a(ColorName.ControlText, this.a)))
				{
					JNSBD.b(A_1, 11, rectangle, 1, pen2);
				}
			}
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00088A44 File Offset: 0x00086C44
		private void a(Graphics A_1, JNSE A_2, Brush A_3, Color A_4, Color A_5)
		{
			Rectangle rectangle = A_2.a;
			Size size = Size.Empty;
			bool isChecked = A_2.a.IsChecked;
			if (A_4.IsEmpty)
			{
				A_4 = JNSBD.a(ColorName.Control, this.a);
			}
			if (A_5.IsEmpty)
			{
				A_5 = JNSBD.a(ColorName.ControlText, this.a);
			}
			if (A_2.a.q() != null)
			{
				if (this.a.SmallImageSize.IsEmpty)
				{
					size = A_2.a.q().Size;
				}
				else
				{
					size = this.a.SmallImageSize;
				}
				rectangle.X += (rectangle.Width - size.Width) / 2;
				rectangle.Y += (rectangle.Height - size.Height) / 2;
				rectangle.Size = size;
				if (A_2.d() && this.a == VisualStyle.Standard && !this.a)
				{
					rectangle.Inflate(2, 2);
					JNSBD.a(A_1, this.a.BackColor, rectangle, BorderStyle.RaisedLight3D);
					rectangle.Inflate(-2, -2);
				}
				JNSBD.a(A_1, A_2.a.q(), null, -1, null, rectangle, A_2.b(), A_2.d(), false, A_4, this.a, this.a, null);
			}
			else
			{
				ImageList imageList = this.a.a(Janus.Windows.UI.CommandBars.View.SmallIcons, A_2.a);
				Image image = JNSBD.a(imageList, A_2, Janus.Windows.UI.CommandBars.View.SmallIcons);
				int a_ = JNSBD.a(imageList, A_2, Janus.Windows.UI.CommandBars.View.SmallIcons);
				if (image != null)
				{
					if (this.a.SmallImageSize.IsEmpty)
					{
						size = image.Size;
					}
					else
					{
						size = this.a.SmallImageSize;
					}
					rectangle.X += (rectangle.Width - size.Width) / 2;
					rectangle.Y += (rectangle.Height - size.Height) / 2;
					rectangle.Size = size;
					if (A_2.d() && this.a == VisualStyle.Standard && !this.a)
					{
						rectangle.Inflate(2, 2);
						JNSBD.a(A_1, this.a.BackColor, rectangle, BorderStyle.RaisedLight3D);
						rectangle.Inflate(-2, -2);
					}
					JNSBD.a(A_1, null, image, a_, imageList, rectangle, A_2.b(), A_2.d(), false, A_4, this.a, this.a, null);
				}
			}
			if (A_3 != null)
			{
				this.a.a(A_1, A_2.a, A_2.b, this.a, A_3);
				if (A_2.a() != global::a.a(""))
				{
					this.a.a(StringAlignment.Far);
					this.a.a(A_1, A_2.a(), A_2.b, this.a, A_3);
					this.a.a(StringAlignment.Near);
				}
			}
			if (A_2.a.IsParent)
			{
				Rectangle a_2 = new Rectangle(A_2.c.Right - 19, A_2.c.Y, 17, A_2.c.Height);
				Pen pen = new Pen(A_5);
				JNSBD.a(A_1, 17, a_2, 1, pen);
				pen.Dispose();
			}
		}

		// Token: 0x04000837 RID: 2103
		private UIPopupSettings a;

		// Token: 0x04000838 RID: 2104
		private UIFormatStyle a;

		// Token: 0x04000839 RID: 2105
		private JNSBW a;

		// Token: 0x0400083A RID: 2106
		private UICommandManager a;

		// Token: 0x0400083B RID: 2107
		private Font a;

		// Token: 0x0400083C RID: 2108
		private VisualStyle a;

		// Token: 0x0400083D RID: 2109
		private int a = 24;

		// Token: 0x0400083E RID: 2110
		private JanusColorScheme a;

		// Token: 0x0400083F RID: 2111
		private bool a;

		// Token: 0x04000840 RID: 2112
		private Color a;

		// Token: 0x04000841 RID: 2113
		private Pen a;
	}
}
