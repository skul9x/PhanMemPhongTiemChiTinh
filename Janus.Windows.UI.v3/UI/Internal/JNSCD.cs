using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x020000FD RID: 253
	internal class JNSCD : JNSD
	{
		// Token: 0x06001A4D RID: 6733 RVA: 0x000AA430 File Offset: 0x000A8630
		public JNSCD()
		{
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x000AA44D File Offset: 0x000A864D
		public JNSCD(Control parentControl)
		{
			this.a = parentControl;
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x000AA471 File Offset: 0x000A8671
		public JNSCD(string text, UITabPage tabPage, TabStripAlignment tabAlignment)
		{
			this.a = text;
			this.a(tabPage);
			this.a = tabAlignment;
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x000AA4A3 File Offset: 0x000A86A3
		public new UITabPage a()
		{
			return this.a;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000AA4AB File Offset: 0x000A86AB
		public new void a(UITabPage A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x000AA4B4 File Offset: 0x000A86B4
		public new AccessibleObject a()
		{
			if (this.a == null)
			{
				this.a = new JNSAF(this);
			}
			return this.a;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x000AA4D0 File Offset: 0x000A86D0
		public new bool a(int A_1, int A_2, bool A_3)
		{
			if (A_3)
			{
				Rectangle empty = Rectangle.Empty;
				switch (this.a)
				{
				case TabStripAlignment.Top:
				case TabStripAlignment.Bottom:
				{
					int num = this.c.Height;
					if (!this.b())
					{
						num = 5;
					}
					Rectangle rectangle;
					if (!this.b || (this.a && A_3))
					{
						rectangle = new Rectangle(this.c.X, this.c.Y, num, this.c.Height);
						empty = new Rectangle(this.c.X + num, this.c.Y, this.c.Width - num, this.c.Height);
					}
					else
					{
						rectangle = new Rectangle(this.c.X - num, this.c.Y, num, this.c.Height);
						empty = this.c;
					}
					if (!this.b())
					{
						if (rectangle.Contains(A_1, A_2))
						{
							return true;
						}
					}
					else if (A_1 >= rectangle.Left && A_1 <= rectangle.Right)
					{
						if (this.a == TabStripAlignment.Top)
						{
							if (A_1 - rectangle.X + (A_2 - this.c.Y) >= rectangle.Height)
							{
								return true;
							}
						}
						else if (A_1 - rectangle.X + (this.c.Bottom - A_2) >= this.c.Height)
						{
							return true;
						}
					}
					break;
				}
				case TabStripAlignment.Left:
				case TabStripAlignment.Right:
				{
					int num = this.c.Width;
					if (!this.b())
					{
						num = 5;
					}
					Rectangle rectangle;
					if (!this.b || (this.a && A_3))
					{
						rectangle = new Rectangle(this.c.X, this.c.Y, this.c.Width, num);
						empty = new Rectangle(this.c.X, this.c.Y + num, this.c.Width, this.c.Height - num);
					}
					else
					{
						rectangle = new Rectangle(this.c.X, this.c.Y - num, this.c.Width, num);
						empty = this.c;
					}
					if (!this.b())
					{
						if (rectangle.Contains(A_1, A_2))
						{
							return true;
						}
					}
					else if (A_2 >= rectangle.Top && A_2 <= rectangle.Bottom && A_2 - rectangle.Top + (this.c.Right - A_1) >= this.c.Width)
					{
						return true;
					}
					break;
				}
				}
				if (empty.Contains(A_1, A_2))
				{
					return true;
				}
			}
			else if (this.c.Contains(A_1, A_2))
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000AA77D File Offset: 0x000A897D
		public new bool a()
		{
			return this.c;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000AA785 File Offset: 0x000A8985
		public new void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000AA78E File Offset: 0x000A898E
		public new bool b()
		{
			return this.d;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x000AA796 File Offset: 0x000A8996
		public new void b(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x000AA7A0 File Offset: 0x000A89A0
		public new void a(Graphics A_1, TabStripAlignment A_2, Color A_3, UIFormatStyle A_4, TabVisualStyle A_5, Color A_6, JNSAX A_7, bool A_8, bool A_9)
		{
			if (this.c.Width > 0 && this.c.Height > 0)
			{
				Color color = A_4.a();
				Color color2;
				Color color3;
				if (A_5 == TabVisualStyle.VS2005)
				{
					if (A_7 != null)
					{
						if (color.IsEmpty)
						{
							if (!A_8)
							{
								color2 = A_7.L;
								color3 = A_7.M;
							}
							else
							{
								color2 = Color.White;
								color3 = Color.White;
							}
						}
						else
						{
							color2 = color;
							if (A_4.b().IsEmpty)
							{
								color3 = color;
							}
							else
							{
								color3 = A_4.b();
							}
						}
					}
					else
					{
						color2 = color;
						color3 = color;
					}
				}
				else if (A_9 && A_7 != null)
				{
					color2 = A_7.i;
					color3 = A_7.j;
				}
				else
				{
					if (color.IsEmpty)
					{
						if (A_7 == null)
						{
							color = A_6;
						}
						else
						{
							color = A_7.L;
						}
					}
					if (A_9)
					{
						color2 = color;
						if (A_4.BackColorGradient.IsEmpty)
						{
							color3 = color2;
						}
						else
						{
							color3 = A_4.BackColorGradient;
						}
					}
					else
					{
						color2 = JNSBD.a(color, SystemColors.Window, 0.3f);
						if (A_4.BackgroundGradientMode != BackgroundGradientMode.Solid)
						{
							if (A_4.BackColorGradient.IsEmpty)
							{
								color3 = color;
							}
							else
							{
								color3 = A_4.b();
							}
						}
						else
						{
							color3 = color2;
						}
					}
				}
				Brush brush = null;
				Pen pen;
				if (A_7 != null)
				{
					pen = A_7.a();
				}
				else
				{
					pen = new Pen(A_3);
				}
				SmoothingMode smoothingMode = A_1.SmoothingMode;
				GraphicsPath graphicsPath = new GraphicsPath();
				Rectangle rectangle = this.c;
				switch (A_2)
				{
				case TabStripAlignment.Top:
				{
					int num;
					if (this.b() && (!this.b || this.c))
					{
						num = rectangle.Left + rectangle.Height;
					}
					else
					{
						num = rectangle.Left + 5;
					}
					num--;
					if (A_8)
					{
						rectangle.Height++;
					}
					graphicsPath.AddLine(num, rectangle.Top, rectangle.Right - 3, rectangle.Top);
					graphicsPath.AddLine(rectangle.Right - 3, rectangle.Top, rectangle.Right - 1, rectangle.Top + 2);
					graphicsPath.AddLine(rectangle.Right - 1, rectangle.Top + 2, rectangle.Right - 1, rectangle.Bottom);
					if (this.c || (A_8 && this.d))
					{
						graphicsPath.AddLine(rectangle.Right - 1, rectangle.Bottom, num - rectangle.Height, rectangle.Bottom);
						graphicsPath.AddLine(num - rectangle.Height, rectangle.Bottom - 1, num - 5, rectangle.Top + 3);
						graphicsPath.AddLine(num - 5, rectangle.Top + 3, num, rectangle.Top);
					}
					else
					{
						graphicsPath.AddLine(rectangle.Right - 1, rectangle.Bottom, num - 5, rectangle.Bottom);
						graphicsPath.AddLine(num - 5, rectangle.Bottom, num - 5, rectangle.Top + 3);
						graphicsPath.AddLine(num - 5, rectangle.Top + 3, num, rectangle.Top);
					}
					brush = new LinearGradientBrush(graphicsPath.GetBounds(), color2, color3, LinearGradientMode.Vertical);
					break;
				}
				case TabStripAlignment.Left:
				{
					int num2;
					if (this.b() && (!this.b || this.c))
					{
						num2 = rectangle.Top + rectangle.Width;
					}
					else
					{
						num2 = rectangle.Top + 5;
					}
					num2--;
					if (A_8)
					{
						rectangle.Width++;
					}
					graphicsPath.AddLine(rectangle.Left, num2, rectangle.Left, rectangle.Bottom - 3);
					graphicsPath.AddLine(rectangle.Left, rectangle.Bottom - 3, rectangle.Left + 2, rectangle.Bottom - 1);
					graphicsPath.AddLine(rectangle.Left + 2, rectangle.Bottom - 1, rectangle.Right, rectangle.Bottom - 1);
					if (this.c || (A_8 && this.d))
					{
						graphicsPath.AddLine(rectangle.Right, rectangle.Bottom, rectangle.Right, num2 - rectangle.Width);
						graphicsPath.AddLine(rectangle.Right, num2 - rectangle.Width, rectangle.Left + 3, num2 - 5);
						graphicsPath.AddLine(rectangle.Left + 3, num2 - 5, rectangle.Left, num2);
					}
					else
					{
						graphicsPath.AddLine(rectangle.Right, rectangle.Bottom, rectangle.Right, num2 - 5);
						graphicsPath.AddLine(rectangle.Right, num2 - 5, rectangle.Left + 3, num2 - 5);
						graphicsPath.AddLine(rectangle.Left + 3, num2 - 5, rectangle.Left, num2);
					}
					brush = new LinearGradientBrush(graphicsPath.GetBounds(), color3, color2, 180f);
					A_1.FillPath(brush, graphicsPath);
					break;
				}
				case TabStripAlignment.Right:
				{
					rectangle.X--;
					int num3 = rectangle.Right - 1;
					int num2;
					if (this.b() && (!this.b || this.c))
					{
						num2 = rectangle.Top + rectangle.Width;
					}
					else
					{
						num2 = rectangle.Top + 5;
					}
					num2--;
					if (A_8)
					{
						rectangle.X--;
						rectangle.Width++;
					}
					graphicsPath.AddLine(num3, num2, num3, rectangle.Bottom - 3);
					graphicsPath.AddLine(num3, rectangle.Bottom - 3, num3 - 2, rectangle.Bottom - 1);
					graphicsPath.AddLine(num3 - 2, rectangle.Bottom - 1, rectangle.Left, rectangle.Bottom - 1);
					if (this.c || (A_8 && this.d))
					{
						graphicsPath.AddLine(rectangle.Left, rectangle.Bottom, rectangle.Left, num2 - rectangle.Width);
						graphicsPath.AddLine(rectangle.Left, num2 - rectangle.Width, num3 - 3, num2 - 5);
						graphicsPath.AddLine(num3 - 3, num2 - 5, num3, num2);
					}
					else
					{
						graphicsPath.AddLine(rectangle.Left, rectangle.Bottom, rectangle.Left, num2 - 5);
						graphicsPath.AddLine(rectangle.Left, num2 - 5, num3 - 3, num2 - 5);
						graphicsPath.AddLine(num3 - 3, num2 - 5, num3, num2);
					}
					RectangleF bounds = graphicsPath.GetBounds();
					bounds.X -= 1f;
					bounds.Width += 1f;
					brush = new LinearGradientBrush(bounds, color2, color3, 180f);
					A_1.FillPath(brush, graphicsPath);
					break;
				}
				case TabStripAlignment.Bottom:
				{
					rectangle.Y--;
					int num;
					if (this.b() && (!this.b || this.c))
					{
						num = rectangle.Left + rectangle.Height;
					}
					else
					{
						num = rectangle.Left + 5;
					}
					int num4 = rectangle.Bottom - 1;
					num--;
					if (A_8)
					{
						rectangle.Y--;
						rectangle.Height++;
					}
					graphicsPath.AddLine(num, num4, rectangle.Right - 3, num4);
					graphicsPath.AddLine(rectangle.Right - 3, num4, rectangle.Right - 1, num4 - 2);
					graphicsPath.AddLine(rectangle.Right - 1, num4 - 2, rectangle.Right - 1, rectangle.Top);
					if (this.c || (A_8 && this.d))
					{
						graphicsPath.AddLine(rectangle.Right - 1, rectangle.Top, num - rectangle.Height, rectangle.Top);
						graphicsPath.AddLine(num - rectangle.Height, rectangle.Top + 1, num - 5, num4 - 3);
						graphicsPath.AddLine(num - 5, num4 - 3, num, num4);
					}
					else
					{
						graphicsPath.AddLine(rectangle.Right - 1, rectangle.Top, num - 5, rectangle.Top);
						graphicsPath.AddLine(num - 5, rectangle.Top, num - 5, num4 - 3);
						graphicsPath.AddLine(num - 5, num4 - 3, num, num4);
					}
					RectangleF bounds = graphicsPath.GetBounds();
					bounds.Y -= 1f;
					bounds.Height += 1f;
					brush = new LinearGradientBrush(bounds, color2, color3, -90f);
					A_1.FillPath(brush, graphicsPath);
					break;
				}
				}
				A_1.FillPath(brush, graphicsPath);
				A_1.SmoothingMode = SmoothingMode.AntiAlias;
				A_1.DrawPath(pen, graphicsPath);
				A_1.SmoothingMode = smoothingMode;
			}
		}

		// Token: 0x04000AF6 RID: 2806
		private new UITabPage a;

		// Token: 0x04000AF7 RID: 2807
		private new AccessibleObject a;

		// Token: 0x04000AF8 RID: 2808
		public new bool a;

		// Token: 0x04000AF9 RID: 2809
		public new bool b;

		// Token: 0x04000AFA RID: 2810
		private new bool c;

		// Token: 0x04000AFB RID: 2811
		private new bool d = true;

		// Token: 0x04000AFC RID: 2812
		public bool e;

		// Token: 0x04000AFD RID: 2813
		public new TabStripAlignment a = TabStripAlignment.Bottom;

		// Token: 0x04000AFE RID: 2814
		public new int a = -1;
	}
}
