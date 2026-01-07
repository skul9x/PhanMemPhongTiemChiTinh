using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Crownwood.Magic.Win32;

namespace Crownwood.Magic.Common
{
	// Token: 0x02000015 RID: 21
	public class DrawHelper
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00003BE4 File Offset: 0x00002BE4
		public static void DrawReverseString(Graphics g, string drawText, Font drawFont, Rectangle drawRect, Brush drawBrush, StringFormat drawFormat)
		{
			GraphicsContainer container = g.BeginContainer();
			g.TranslateTransform((float)(drawRect.Left * 2 + drawRect.Width), (float)(drawRect.Top * 2 + drawRect.Height));
			g.RotateTransform(180f);
			g.DrawString(drawText, drawFont, drawBrush, drawRect, drawFormat);
			g.EndContainer(container);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003C48 File Offset: 0x00002C48
		public static void DrawPlainRaised(Graphics g, Rectangle boxRect, Color baseColor)
		{
			using (Pen pen = new Pen(ControlPaint.LightLight(baseColor)))
			{
				using (Pen pen2 = new Pen(ControlPaint.DarkDark(baseColor)))
				{
					g.DrawLine(pen, boxRect.Left, boxRect.Bottom, boxRect.Left, boxRect.Top);
					g.DrawLine(pen, boxRect.Left, boxRect.Top, boxRect.Right, boxRect.Top);
					g.DrawLine(pen2, boxRect.Right, boxRect.Top, boxRect.Right, boxRect.Bottom);
					g.DrawLine(pen2, boxRect.Right, boxRect.Bottom, boxRect.Left, boxRect.Bottom);
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003D48 File Offset: 0x00002D48
		public static void DrawPlainSunken(Graphics g, Rectangle boxRect, Color baseColor)
		{
			using (Pen pen = new Pen(ControlPaint.LightLight(baseColor)))
			{
				using (Pen pen2 = new Pen(ControlPaint.DarkDark(baseColor)))
				{
					g.DrawLine(pen2, boxRect.Left, boxRect.Bottom, boxRect.Left, boxRect.Top);
					g.DrawLine(pen2, boxRect.Left, boxRect.Top, boxRect.Right, boxRect.Top);
					g.DrawLine(pen, boxRect.Right, boxRect.Top, boxRect.Right, boxRect.Bottom);
					g.DrawLine(pen, boxRect.Right, boxRect.Bottom, boxRect.Left, boxRect.Bottom);
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003E48 File Offset: 0x00002E48
		public static void DrawPlainRaisedBorder(Graphics g, Rectangle rect, Color lightLight, Color baseColor, Color dark, Color darkDark)
		{
			if (rect.Width > 2 && rect.Height > 2)
			{
				using (Pen pen = new Pen(lightLight))
				{
					using (Pen pen2 = new Pen(baseColor))
					{
						using (Pen pen3 = new Pen(dark))
						{
							using (Pen pen4 = new Pen(darkDark))
							{
								int left = rect.Left;
								int top = rect.Top;
								int right = rect.Right;
								int bottom = rect.Bottom;
								g.DrawLine(pen2, right - 1, top, left, top);
								g.DrawLine(pen, right - 2, top + 1, left + 1, top + 1);
								g.DrawLine(pen2, right - 3, top + 2, left + 2, top + 2);
								g.DrawLine(pen2, left, top, left, bottom - 1);
								g.DrawLine(pen, left + 1, top + 1, left + 1, bottom - 2);
								g.DrawLine(pen2, left + 2, top + 2, left + 2, bottom - 3);
								g.DrawLine(pen4, right - 1, top + 1, right - 1, bottom - 1);
								g.DrawLine(pen3, right - 2, top + 2, right - 2, bottom - 2);
								g.DrawLine(pen2, right - 3, top + 3, right - 3, bottom - 3);
								g.DrawLine(pen4, right - 1, bottom - 1, left, bottom - 1);
								g.DrawLine(pen3, right - 2, bottom - 2, left + 1, bottom - 2);
								g.DrawLine(pen2, right - 3, bottom - 3, left + 2, bottom - 3);
							}
						}
					}
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000404C File Offset: 0x0000304C
		public static void DrawPlainRaisedBorderTopOrBottom(Graphics g, Rectangle rect, Color lightLight, Color baseColor, Color dark, Color darkDark, bool drawTop)
		{
			if (rect.Width > 2 && rect.Height > 2)
			{
				using (Pen pen = new Pen(lightLight))
				{
					using (Pen pen2 = new Pen(baseColor))
					{
						using (Pen pen3 = new Pen(dark))
						{
							using (Pen pen4 = new Pen(darkDark))
							{
								int left = rect.Left;
								int top = rect.Top;
								int right = rect.Right;
								int bottom = rect.Bottom;
								if (drawTop)
								{
									g.DrawLine(pen2, right - 1, top, left, top);
									g.DrawLine(pen, right - 1, top + 1, left, top + 1);
									g.DrawLine(pen2, right - 1, top + 2, left, top + 2);
								}
								else
								{
									g.DrawLine(pen4, right - 1, bottom - 1, left, bottom - 1);
									g.DrawLine(pen3, right - 1, bottom - 2, left, bottom - 2);
									g.DrawLine(pen2, right - 1, bottom - 3, left, bottom - 3);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000041CC File Offset: 0x000031CC
		public static void DrawPlainSunkenBorder(Graphics g, Rectangle rect, Color lightLight, Color baseColor, Color dark, Color darkDark)
		{
			if (rect.Width > 2 && rect.Height > 2)
			{
				using (Pen pen = new Pen(lightLight))
				{
					using (Pen pen2 = new Pen(baseColor))
					{
						using (Pen pen3 = new Pen(dark))
						{
							using (Pen pen4 = new Pen(darkDark))
							{
								int left = rect.Left;
								int top = rect.Top;
								int right = rect.Right;
								int bottom = rect.Bottom;
								g.DrawLine(pen3, right - 1, top, left, top);
								g.DrawLine(pen4, right - 2, top + 1, left + 1, top + 1);
								g.DrawLine(pen2, right - 3, top + 2, left + 2, top + 2);
								g.DrawLine(pen3, left, top, left, bottom - 1);
								g.DrawLine(pen4, left + 1, top + 1, left + 1, bottom - 2);
								g.DrawLine(pen2, left + 2, top + 2, left + 2, bottom - 3);
								g.DrawLine(pen, right - 1, top + 1, right - 1, bottom - 1);
								g.DrawLine(pen2, right - 2, top + 2, right - 2, bottom - 2);
								g.DrawLine(pen2, right - 3, top + 3, right - 3, bottom - 3);
								g.DrawLine(pen, right - 1, bottom - 1, left, bottom - 1);
								g.DrawLine(pen2, right - 2, bottom - 2, left + 1, bottom - 2);
								g.DrawLine(pen2, right - 3, bottom - 3, left + 2, bottom - 3);
							}
						}
					}
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000043D0 File Offset: 0x000033D0
		public static void DrawPlainSunkenBorderTopOrBottom(Graphics g, Rectangle rect, Color lightLight, Color baseColor, Color dark, Color darkDark, bool drawTop)
		{
			if (rect.Width > 2 && rect.Height > 2)
			{
				using (Pen pen = new Pen(lightLight))
				{
					using (Pen pen2 = new Pen(baseColor))
					{
						using (Pen pen3 = new Pen(dark))
						{
							using (Pen pen4 = new Pen(darkDark))
							{
								int left = rect.Left;
								int top = rect.Top;
								int right = rect.Right;
								int bottom = rect.Bottom;
								if (drawTop)
								{
									g.DrawLine(pen3, right - 1, top, left, top);
									g.DrawLine(pen4, right - 1, top + 1, left, top + 1);
									g.DrawLine(pen2, right - 1, top + 2, left, top + 2);
								}
								else
								{
									g.DrawLine(pen, right - 1, bottom - 1, left, bottom - 1);
									g.DrawLine(pen2, right - 1, bottom - 2, left, bottom - 2);
									g.DrawLine(pen2, right - 1, bottom - 3, left, bottom - 3);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004550 File Offset: 0x00003550
		public static void DrawButtonCommand(Graphics g, VisualStyle style, Direction direction, Rectangle drawRect, DrawHelper.CommandState state, Color baseColor, Color trackLight, Color trackBorder)
		{
			Rectangle rectangle = new Rectangle(drawRect.Left, drawRect.Top, drawRect.Width - 1, drawRect.Height - 1);
			switch (style)
			{
			case VisualStyle.IDE:
				switch (state)
				{
				case DrawHelper.CommandState.Normal:
					using (SolidBrush solidBrush = new SolidBrush(baseColor))
					{
						g.FillRectangle(solidBrush, rectangle);
					}
					break;
				case DrawHelper.CommandState.HotTrack:
					g.FillRectangle(Brushes.White, rectangle);
					using (SolidBrush solidBrush2 = new SolidBrush(trackLight))
					{
						g.FillRectangle(solidBrush2, rectangle);
					}
					using (Pen pen = new Pen(trackBorder))
					{
						g.DrawRectangle(pen, rectangle);
					}
					break;
				}
				break;
			case VisualStyle.Plain:
				using (SolidBrush solidBrush3 = new SolidBrush(baseColor))
				{
					g.FillRectangle(solidBrush3, rectangle);
				}
				switch (state)
				{
				case DrawHelper.CommandState.HotTrack:
					DrawHelper.DrawPlainRaised(g, rectangle, baseColor);
					break;
				case DrawHelper.CommandState.Pushed:
					DrawHelper.DrawPlainSunken(g, rectangle, baseColor);
					break;
				}
				break;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000046D4 File Offset: 0x000036D4
		public static void DrawSeparatorCommand(Graphics g, VisualStyle style, Direction direction, Rectangle drawRect, Color baseColor)
		{
			if (style == VisualStyle.IDE)
			{
				using (Pen pen = new Pen(ControlPaint.Dark(baseColor)))
				{
					if (direction == Direction.Horizontal)
					{
						g.DrawLine(pen, drawRect.Left, drawRect.Top, drawRect.Left, drawRect.Bottom - 1);
					}
					else
					{
						g.DrawLine(pen, drawRect.Left, drawRect.Top, drawRect.Right - 1, drawRect.Top);
					}
				}
			}
			else
			{
				using (Pen pen2 = new Pen(ControlPaint.Dark(baseColor)))
				{
					using (Pen pen3 = new Pen(ControlPaint.LightLight(baseColor)))
					{
						if (direction == Direction.Horizontal)
						{
							g.DrawLine(pen2, drawRect.Left, drawRect.Top, drawRect.Left, drawRect.Bottom - 1);
							g.DrawLine(pen3, drawRect.Left + 1, drawRect.Top, drawRect.Left + 1, drawRect.Bottom - 1);
						}
						else
						{
							g.DrawLine(pen2, drawRect.Left, drawRect.Top, drawRect.Right - 1, drawRect.Top);
							g.DrawLine(pen3, drawRect.Left, drawRect.Top + 1, drawRect.Right - 1, drawRect.Top + 1);
						}
					}
				}
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004874 File Offset: 0x00003874
		public static void DrawDragRectangle(Rectangle newRect, int indent)
		{
			DrawHelper.DrawDragRectangles(new Rectangle[]
			{
				newRect
			}, indent);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000489C File Offset: 0x0000389C
		public static void DrawDragRectangles(Rectangle[] newRects, int indent)
		{
			if (newRects.Length > 0)
			{
				IntPtr intPtr = DrawHelper.CreateRectangleRegion(newRects[0], indent);
				for (int i = 1; i < newRects.Length; i++)
				{
					IntPtr intPtr2 = DrawHelper.CreateRectangleRegion(newRects[i], indent);
					Gdi32.CombineRgn(intPtr, intPtr, intPtr2, 3);
					Gdi32.DeleteObject(intPtr2);
				}
				IntPtr dc = User32.GetDC(IntPtr.Zero);
				Gdi32.SelectClipRgn(dc, intPtr);
				RECT rect = default(RECT);
				Gdi32.GetClipBox(dc, ref rect);
				IntPtr halfToneBrush = DrawHelper.GetHalfToneBrush();
				IntPtr hObject = Gdi32.SelectObject(dc, halfToneBrush);
				Gdi32.PatBlt(dc, rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top, 5898313U);
				Gdi32.SelectObject(dc, hObject);
				Gdi32.SelectClipRgn(dc, IntPtr.Zero);
				Gdi32.DeleteObject(intPtr);
				User32.ReleaseDC(IntPtr.Zero, dc);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000498C File Offset: 0x0000398C
		protected static IntPtr CreateRectangleRegion(Rectangle rect, int indent)
		{
			RECT rect2 = default(RECT);
			rect2.left = rect.Left;
			rect2.top = rect.Top;
			rect2.right = rect.Right;
			rect2.bottom = rect.Bottom;
			IntPtr intPtr = Gdi32.CreateRectRgnIndirect(ref rect2);
			IntPtr result;
			if (indent <= 0 || rect.Width <= indent || rect.Height <= indent)
			{
				result = intPtr;
			}
			else
			{
				rect2.left += indent;
				rect2.top += indent;
				rect2.right -= indent;
				rect2.bottom -= indent;
				IntPtr intPtr2 = Gdi32.CreateRectRgnIndirect(ref rect2);
				RECT rect3 = default(RECT);
				rect3.left = 0;
				rect3.top = 0;
				rect3.right = 0;
				rect3.bottom = 0;
				IntPtr intPtr3 = Gdi32.CreateRectRgnIndirect(ref rect3);
				Gdi32.CombineRgn(intPtr3, intPtr, intPtr2, 3);
				Gdi32.DeleteObject(intPtr);
				Gdi32.DeleteObject(intPtr2);
				result = intPtr3;
			}
			return result;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004A98 File Offset: 0x00003A98
		protected static IntPtr GetHalfToneBrush()
		{
			if (DrawHelper._halfToneBrush == IntPtr.Zero)
			{
				Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppArgb);
				Color color = Color.FromArgb(255, 255, 255, 255);
				Color color2 = Color.FromArgb(255, 0, 0, 0);
				bool flag = true;
				int i = 0;
				while (i < 8)
				{
					int j = 0;
					while (j < 8)
					{
						bitmap.SetPixel(i, j, flag ? color : color2);
						j++;
						flag = !flag;
					}
					i++;
					flag = !flag;
				}
				IntPtr hbitmap = bitmap.GetHbitmap();
				LOGBRUSH logbrush = default(LOGBRUSH);
				logbrush.lbStyle = 3U;
				logbrush.lbHatch = (uint)((int)hbitmap);
				DrawHelper._halfToneBrush = Gdi32.CreateBrushIndirect(ref logbrush);
			}
			return DrawHelper._halfToneBrush;
		}

		// Token: 0x04000012 RID: 18
		protected static IntPtr _halfToneBrush = IntPtr.Zero;

		// Token: 0x02000016 RID: 22
		public enum CommandState
		{
			// Token: 0x04000014 RID: 20
			Normal,
			// Token: 0x04000015 RID: 21
			HotTrack,
			// Token: 0x04000016 RID: 22
			Pushed
		}
	}
}
