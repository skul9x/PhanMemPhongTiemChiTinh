using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000025 RID: 37
	internal class JNSAC
	{
		// Token: 0x060008C3 RID: 2243 RVA: 0x000497D1 File Offset: 0x000479D1
		internal JNSAC(JNSAB owner, JNSDD drawingStyle)
		{
			if (drawingStyle == null)
			{
				this.a = new JNSDD(null, false);
			}
			else
			{
				this.a = drawingStyle;
			}
			this.a = owner;
			this.b = true;
			this.c = true;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00049807 File Offset: 0x00047A07
		internal void a()
		{
			this.OnDispose();
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0004980F File Offset: 0x00047A0F
		internal virtual void OnDispose()
		{
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00049814 File Offset: 0x00047A14
		internal Image a(string A_1)
		{
			if (this.a != null)
			{
				ImageList imageList = this.a.GetImageList();
				if (imageList != null && imageList.Images.ContainsKey(A_1))
				{
					return imageList.Images[A_1];
				}
			}
			return null;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00049854 File Offset: 0x00047A54
		internal Image a(int A_1)
		{
			if (this.a != null)
			{
				ImageList imageList = this.a.GetImageList();
				if (imageList != null && A_1 >= 0 && A_1 < imageList.Images.Count)
				{
					return imageList.Images[A_1];
				}
			}
			return null;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00049898 File Offset: 0x00047A98
		internal bool a(Rectangle A_1)
		{
			return A_1.Width <= 0 || A_1.Height <= 0;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000498B4 File Offset: 0x00047AB4
		internal virtual void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (this.a(rect))
			{
				return;
			}
			Brush backBrush = this.GetBackBrush(rect, item, style, selected, focused);
			if (backBrush != null)
			{
				g.FillRectangle(backBrush, rect);
				backBrush.Dispose();
			}
			this.PaintBackgroundImage(g, rect, style);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x000498F9 File Offset: 0x00047AF9
		internal virtual Brush GetBackBrush(Rectangle rect, JNSN item, GridEXFormatStyle style, bool selected, bool focused)
		{
			return style.b(rect);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00049902 File Offset: 0x00047B02
		internal virtual void PaintBackgroundImage(Graphics g, Rectangle rect, GridEXFormatStyle style)
		{
			if (style != null && style.BackgroundImage != null)
			{
				JNSDI.a(g, style.BackgroundImage, style.BackgroundImageDrawMode, rect, rect, style.Alpha, style.BackColorAlphaMode);
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00049930 File Offset: 0x00047B30
		internal virtual void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (this.a(rect))
			{
				return;
			}
			Image a_ = null;
			int a_2 = -1;
			string text = global::a.a("");
			if (this.ShouldDrawImage())
			{
				a_ = item.b(this.a.GetImageList());
				a_2 = item.a();
				text = item.a();
				if (text.Length > 0 && this.a.GetImageList() != null)
				{
					a_2 = this.a.GetImageList().Images.IndexOfKey(text);
				}
			}
			string a_3 = global::a.a("");
			if (this.ShouldDrawText())
			{
				a_3 = item.b();
			}
			JNSCC textRenderer = this.GetTextRenderer(item, style);
			Brush foreBrush = this.GetForeBrush(style, selected, focused);
			Font font = this.GetFont(style);
			JNSDI.a(g, foreBrush, a_3, a_, rect, style.ImageHorizontalAlignment, style.ImageVerticalAlignment, textRenderer, font, item.a(this.a.RightToLeft), a_2, this.a.GetImageList(), this.a.IsPrinting());
			if (foreBrush != null)
			{
				foreBrush.Dispose();
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00049A3B File Offset: 0x00047C3B
		internal virtual Font GetFont(GridEXFormatStyle style)
		{
			return style.a(this.a.DefaultFont);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00049A50 File Offset: 0x00047C50
		internal virtual Brush GetForeBrush(GridEXFormatStyle style, bool selected, bool focused)
		{
			return JNSDI.a(style.ForeColor, style.Alpha, style.ForeColorAlphaMode);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00049A78 File Offset: 0x00047C78
		internal virtual JNSCC GetTextRenderer(JNSN item, GridEXFormatStyle style)
		{
			JNSCC jnscc = item.a(style, this.a.b());
			if (item.a(this.a.RightToLeft))
			{
				jnscc.a(RightToLeft.Yes);
			}
			return jnscc;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00049AB3 File Offset: 0x00047CB3
		internal virtual bool ShouldDrawImage()
		{
			return this.b;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00049ABB File Offset: 0x00047CBB
		internal virtual bool ShouldDrawText()
		{
			return this.c;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00049AC4 File Offset: 0x00047CC4
		internal virtual Rectangle GetForegroundRect(Rectangle rect, JNSN item, GridEXFormatStyle style)
		{
			Rectangle rectangle;
			switch (style.Appearance)
			{
			case Appearance.Sunken:
				rectangle = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 3, rect.Height - 3);
				break;
			case Appearance.SunkenLight:
			case Appearance.RaisedLight:
				rectangle = Rectangle.Inflate(rect, -1, -1);
				break;
			case Appearance.Raised:
				rectangle = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 3, rect.Height - 3);
				break;
			default:
				rectangle = rect;
				break;
			}
			rectangle = item.c(rectangle, item.a(this.a.RightToLeft));
			return rectangle;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00049B74 File Offset: 0x00047D74
		internal virtual void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			if (this.a.IsPrinting())
			{
				if (style.Appearance != Appearance.Flat && style.Appearance != Appearance.Empty)
				{
					rect = new Rectangle(rect.X - 1, rect.Y - 1, rect.Width + 1, rect.Height + 1);
					Pen pen = new Pen(JNSDI.a(style.i(), Color.Black, 0.5f));
					JNSDI.a(g, pen, rect);
					pen.Dispose();
					return;
				}
			}
			else
			{
				JNSAC.a(g, rect, style.Appearance, style.i());
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00049C0A File Offset: 0x00047E0A
		internal virtual void PaintGridlines(Graphics g, JNSN item, Rectangle rect)
		{
			if (this.a != null)
			{
				this.a.PaintGridlines(g, item, rect, this.a.RightToLeft);
				this.a.a(g, item, rect);
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00049C3C File Offset: 0x00047E3C
		internal static void a(Graphics A_0, Image A_1, Rectangle A_2, Color A_3, bool A_4, ImageHorizontalAlignment A_5, bool A_6)
		{
			if (A_1 != null)
			{
				ImageAttributes imageAttributes = new ImageAttributes();
				ColorMap[] remapTable = new ColorMap[]
				{
					new ColorMap
					{
						NewColor = A_3,
						OldColor = Color.Black
					}
				};
				imageAttributes.SetRemapTable(remapTable);
				Rectangle destRect;
				switch (A_5)
				{
				case ImageHorizontalAlignment.Near:
				case ImageHorizontalAlignment.BeforeText:
					if (A_6)
					{
						destRect = new Rectangle(A_2.Right - 4 - A_1.Width, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
					}
					else
					{
						destRect = new Rectangle(A_2.Left + 4, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
					}
					break;
				case ImageHorizontalAlignment.Far:
				case ImageHorizontalAlignment.AfterText:
					if (A_6)
					{
						int num = A_2.Width - A_1.Width / 2;
						if (num > 2)
						{
							num = 2;
						}
						destRect = new Rectangle(A_2.Left + num, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
					}
					else
					{
						destRect = new Rectangle(A_2.Right - 4 - A_1.Width, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
					}
					break;
				default:
					destRect = new Rectangle(A_2.Left + (A_2.Width - A_1.Width) / 2, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
					break;
				}
				if ((A_2.Width - A_1.Width) % 2 != 0)
				{
					destRect.X++;
				}
				if ((A_2.Height - A_1.Height) % 2 != 0)
				{
					destRect.Y++;
				}
				if (A_4)
				{
					destRect.X = destRect.Right;
					destRect.Width = -destRect.Width;
					A_0.DrawImage(A_1, destRect, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel, imageAttributes);
					return;
				}
				A_0.DrawImage(A_1, destRect, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel, imageAttributes);
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00049E94 File Offset: 0x00048094
		internal static void a(Graphics A_0, Rectangle A_1, Appearance A_2, Color A_3)
		{
			if (A_2 == Appearance.Flat || A_2 == Appearance.Empty)
			{
				return;
			}
			Pen pen = null;
			bool flag = false;
			if (A_3 == SystemColors.Control || A_3 == SystemColors.Window)
			{
				flag = true;
			}
			switch (A_2)
			{
			case Appearance.Sunken:
			case Appearance.SunkenLight:
				if (flag)
				{
					pen = SystemPens.ControlDark;
				}
				else
				{
					pen = new Pen(JNSDI.a(A_3, Color.Black, 0.5f));
				}
				break;
			case Appearance.Raised:
			case Appearance.RaisedLight:
				if (flag)
				{
					pen = SystemPens.ControlLightLight;
				}
				else
				{
					pen = new Pen(JNSDI.a(Color.White, A_3, 0.75f));
				}
				break;
			}
			A_0.DrawLine(pen, A_1.Left, A_1.Bottom - 1, A_1.Left, A_1.Top);
			A_0.DrawLine(pen, A_1.Left, A_1.Top, A_1.Right - 1, A_1.Top);
			if (!flag)
			{
				pen.Dispose();
			}
			switch (A_2)
			{
			case Appearance.Sunken:
			case Appearance.SunkenLight:
				if (flag)
				{
					pen = SystemPens.ControlLightLight;
				}
				else
				{
					pen = new Pen(JNSDI.a(Color.White, A_3, 0.75f));
				}
				break;
			case Appearance.Raised:
				if (flag)
				{
					pen = SystemPens.ControlDarkDark;
				}
				else
				{
					pen = new Pen(JNSDI.a(Color.Black, A_3, 0.75f));
				}
				break;
			case Appearance.RaisedLight:
				if (flag)
				{
					pen = SystemPens.ControlDark;
				}
				else
				{
					pen = new Pen(JNSDI.a(A_3, Color.Black, 0.5f));
				}
				break;
			}
			A_0.DrawLine(pen, A_1.Left, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
			A_0.DrawLine(pen, A_1.Right - 1, A_1.Top, A_1.Right - 1, A_1.Bottom - 1);
			if (!flag)
			{
				pen.Dispose();
			}
			if (A_2 == Appearance.Raised || A_2 == Appearance.Sunken)
			{
				A_1.Inflate(-1, -1);
				if (A_2 == Appearance.Raised)
				{
					if (flag)
					{
						pen = SystemPens.ControlLight;
					}
					else
					{
						pen = new Pen(A_3);
					}
				}
				else if (flag)
				{
					pen = SystemPens.ControlDarkDark;
				}
				else
				{
					pen = new Pen(JNSDI.a(Color.Black, A_3, 0.75f));
				}
				A_0.DrawLine(pen, A_1.Left, A_1.Bottom - 1, A_1.Left, A_1.Top);
				A_0.DrawLine(pen, A_1.Left, A_1.Top, A_1.Right - 1, A_1.Top);
				if (!flag)
				{
					pen.Dispose();
				}
				if (A_2 == Appearance.Raised)
				{
					if (flag)
					{
						pen = SystemPens.ControlDark;
					}
					else
					{
						pen = new Pen(JNSDI.a(Color.Black, A_3, 0.5f));
					}
				}
				else if (flag)
				{
					pen = SystemPens.ControlLight;
				}
				else
				{
					pen = new Pen(A_3);
				}
				A_0.DrawLine(pen, A_1.Left, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
				A_0.DrawLine(pen, A_1.Right - 1, A_1.Top, A_1.Right - 1, A_1.Bottom - 1);
				if (!flag)
				{
					pen.Dispose();
				}
			}
		}

		// Token: 0x04000306 RID: 774
		protected JNSDD a;

		// Token: 0x04000307 RID: 775
		protected JNSAB a;

		// Token: 0x04000308 RID: 776
		internal JNSAZ a;

		// Token: 0x04000309 RID: 777
		internal bool a;

		// Token: 0x0400030A RID: 778
		internal bool b;

		// Token: 0x0400030B RID: 779
		internal bool c;
	}
}
