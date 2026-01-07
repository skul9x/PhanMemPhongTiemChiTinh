using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Internal
{
	// Token: 0x020004E7 RID: 1255
	internal sealed class WindowsGraphics : MarshalByRefObject, IDisposable, IDeviceContext
	{
		// Token: 0x060051E4 RID: 20964 RVA: 0x00154190 File Offset: 0x00152390
		public WindowsGraphics(DeviceContext dc)
		{
			this.dc = dc;
			this.dc.SaveHdc();
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x001541AC File Offset: 0x001523AC
		public static WindowsGraphics CreateMeasurementWindowsGraphics()
		{
			DeviceContext deviceContext = DeviceContext.FromCompatibleDC(IntPtr.Zero);
			return new WindowsGraphics(deviceContext)
			{
				disposeDc = true
			};
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x001541D4 File Offset: 0x001523D4
		public static WindowsGraphics CreateMeasurementWindowsGraphics(IntPtr screenDC)
		{
			DeviceContext deviceContext = DeviceContext.FromCompatibleDC(screenDC);
			return new WindowsGraphics(deviceContext)
			{
				disposeDc = true
			};
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x001541F8 File Offset: 0x001523F8
		public static WindowsGraphics FromHwnd(IntPtr hWnd)
		{
			DeviceContext deviceContext = DeviceContext.FromHwnd(hWnd);
			return new WindowsGraphics(deviceContext)
			{
				disposeDc = true
			};
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x0015421C File Offset: 0x0015241C
		public static WindowsGraphics FromHdc(IntPtr hDc)
		{
			DeviceContext deviceContext = DeviceContext.FromHdc(hDc);
			return new WindowsGraphics(deviceContext)
			{
				disposeDc = true
			};
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x00154240 File Offset: 0x00152440
		public static WindowsGraphics FromGraphics(Graphics g)
		{
			ApplyGraphicsProperties properties = ApplyGraphicsProperties.All;
			return WindowsGraphics.FromGraphics(g, properties);
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x00154258 File Offset: 0x00152458
		public static WindowsGraphics FromGraphics(Graphics g, ApplyGraphicsProperties properties)
		{
			WindowsRegion windowsRegion = null;
			float[] array = null;
			Region region = null;
			Matrix matrix = null;
			if ((properties & ApplyGraphicsProperties.TranslateTransform) != ApplyGraphicsProperties.None || (properties & ApplyGraphicsProperties.Clipping) != ApplyGraphicsProperties.None)
			{
				object[] array2 = g.GetContextInfo() as object[];
				if (array2 != null && array2.Length == 2)
				{
					region = (array2[0] as Region);
					matrix = (array2[1] as Matrix);
				}
				if (matrix != null)
				{
					if ((properties & ApplyGraphicsProperties.TranslateTransform) != ApplyGraphicsProperties.None)
					{
						array = matrix.Elements;
					}
					matrix.Dispose();
				}
				if (region != null)
				{
					if ((properties & ApplyGraphicsProperties.Clipping) != ApplyGraphicsProperties.None && !region.IsInfinite(g))
					{
						windowsRegion = WindowsRegion.FromRegion(region, g);
					}
					region.Dispose();
				}
			}
			WindowsGraphics windowsGraphics = WindowsGraphics.FromHdc(g.GetHdc());
			windowsGraphics.graphics = g;
			if (windowsRegion != null)
			{
				using (windowsRegion)
				{
					windowsGraphics.DeviceContext.IntersectClip(windowsRegion);
				}
			}
			if (array != null)
			{
				windowsGraphics.DeviceContext.TranslateTransform((int)array[4], (int)array[5]);
			}
			return windowsGraphics;
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x00154338 File Offset: 0x00152538
		~WindowsGraphics()
		{
			this.Dispose(false);
		}

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x060051EC RID: 20972 RVA: 0x00154368 File Offset: 0x00152568
		public DeviceContext DeviceContext
		{
			get
			{
				return this.dc;
			}
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x00154370 File Offset: 0x00152570
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x00154380 File Offset: 0x00152580
		internal void Dispose(bool disposing)
		{
			if (this.dc != null)
			{
				try
				{
					this.dc.RestoreHdc();
					if (this.disposeDc)
					{
						this.dc.Dispose(disposing);
					}
					if (this.graphics != null)
					{
						this.graphics.ReleaseHdcInternal(this.dc.Hdc);
						this.graphics = null;
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.dc = null;
				}
			}
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x0015440C File Offset: 0x0015260C
		public IntPtr GetHdc()
		{
			return this.dc.Hdc;
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x00154419 File Offset: 0x00152619
		public void ReleaseHdc()
		{
			this.dc.Dispose();
		}

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x060051F1 RID: 20977 RVA: 0x00154426 File Offset: 0x00152626
		// (set) Token: 0x060051F2 RID: 20978 RVA: 0x0015442E File Offset: 0x0015262E
		public TextPaddingOptions TextPadding
		{
			get
			{
				return this.paddingFlags;
			}
			set
			{
				if (this.paddingFlags != value)
				{
					this.paddingFlags = value;
				}
			}
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x00154440 File Offset: 0x00152640
		public void DrawPie(WindowsPen pen, Rectangle bounds, float startAngle, float sweepAngle)
		{
			HandleRef handleRef = new HandleRef(this.dc, this.dc.Hdc);
			if (pen != null)
			{
				IntUnsafeNativeMethods.SelectObject(handleRef, new HandleRef(pen, pen.HPen));
			}
			int num = Math.Min(bounds.Width, bounds.Height);
			Point point = new Point(bounds.X + num / 2, bounds.Y + num / 2);
			int radius = num / 2;
			IntUnsafeNativeMethods.BeginPath(handleRef);
			IntUnsafeNativeMethods.MoveToEx(handleRef, point.X, point.Y, null);
			IntUnsafeNativeMethods.AngleArc(handleRef, point.X, point.Y, radius, startAngle, sweepAngle);
			IntUnsafeNativeMethods.LineTo(handleRef, point.X, point.Y);
			IntUnsafeNativeMethods.EndPath(handleRef);
			IntUnsafeNativeMethods.StrokePath(handleRef);
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x0015450C File Offset: 0x0015270C
		private void DrawEllipse(WindowsPen pen, WindowsBrush brush, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect)
		{
			HandleRef handleRef = new HandleRef(this.dc, this.dc.Hdc);
			if (pen != null)
			{
				IntUnsafeNativeMethods.SelectObject(handleRef, new HandleRef(pen, pen.HPen));
			}
			if (brush != null)
			{
				IntUnsafeNativeMethods.SelectObject(handleRef, new HandleRef(brush, brush.HBrush));
			}
			IntUnsafeNativeMethods.Ellipse(handleRef, nLeftRect, nTopRect, nRightRect, nBottomRect);
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x0015456B File Offset: 0x0015276B
		public void DrawAndFillEllipse(WindowsPen pen, WindowsBrush brush, Rectangle bounds)
		{
			this.DrawEllipse(pen, brush, bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
		}

		// Token: 0x060051F6 RID: 20982 RVA: 0x00154591 File Offset: 0x00152791
		public void DrawText(string text, WindowsFont font, Point pt, Color foreColor)
		{
			this.DrawText(text, font, pt, foreColor, Color.Empty, IntTextFormatFlags.Default);
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x001545A4 File Offset: 0x001527A4
		public void DrawText(string text, WindowsFont font, Point pt, Color foreColor, Color backColor)
		{
			this.DrawText(text, font, pt, foreColor, backColor, IntTextFormatFlags.Default);
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x001545B4 File Offset: 0x001527B4
		public void DrawText(string text, WindowsFont font, Point pt, Color foreColor, IntTextFormatFlags flags)
		{
			this.DrawText(text, font, pt, foreColor, Color.Empty, flags);
		}

		// Token: 0x060051F9 RID: 20985 RVA: 0x001545C8 File Offset: 0x001527C8
		public void DrawText(string text, WindowsFont font, Point pt, Color foreColor, Color backColor, IntTextFormatFlags flags)
		{
			Rectangle bounds = new Rectangle(pt.X, pt.Y, int.MaxValue, int.MaxValue);
			this.DrawText(text, font, bounds, foreColor, backColor, flags);
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x00154603 File Offset: 0x00152803
		public void DrawText(string text, WindowsFont font, Rectangle bounds, Color foreColor)
		{
			this.DrawText(text, font, bounds, foreColor, Color.Empty);
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x00154615 File Offset: 0x00152815
		public void DrawText(string text, WindowsFont font, Rectangle bounds, Color foreColor, Color backColor)
		{
			this.DrawText(text, font, bounds, foreColor, backColor, IntTextFormatFlags.HorizontalCenter | IntTextFormatFlags.VerticalCenter);
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x00154625 File Offset: 0x00152825
		public void DrawText(string text, WindowsFont font, Rectangle bounds, Color color, IntTextFormatFlags flags)
		{
			this.DrawText(text, font, bounds, color, Color.Empty, flags);
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x0015463C File Offset: 0x0015283C
		public void DrawText(string text, WindowsFont font, Rectangle bounds, Color foreColor, Color backColor, IntTextFormatFlags flags)
		{
			if (string.IsNullOrEmpty(text) || foreColor == Color.Transparent)
			{
				return;
			}
			HandleRef handleRef = new HandleRef(this.dc, this.dc.Hdc);
			if (this.dc.TextAlignment != DeviceContextTextAlignment.Top)
			{
				this.dc.SetTextAlignment(DeviceContextTextAlignment.Top);
			}
			if (!foreColor.IsEmpty && foreColor != this.dc.TextColor)
			{
				this.dc.SetTextColor(foreColor);
			}
			if (font != null)
			{
				this.dc.SelectFont(font);
			}
			DeviceContextBackgroundMode deviceContextBackgroundMode = (backColor.IsEmpty || backColor == Color.Transparent) ? DeviceContextBackgroundMode.Transparent : DeviceContextBackgroundMode.Opaque;
			if (this.dc.BackgroundMode != deviceContextBackgroundMode)
			{
				this.dc.SetBackgroundMode(deviceContextBackgroundMode);
			}
			if (deviceContextBackgroundMode != DeviceContextBackgroundMode.Transparent && backColor != this.dc.BackgroundColor)
			{
				this.dc.SetBackgroundColor(backColor);
			}
			IntNativeMethods.DRAWTEXTPARAMS textMargins = this.GetTextMargins(font);
			bounds = WindowsGraphics.AdjustForVerticalAlignment(handleRef, text, bounds, flags, textMargins);
			if (bounds.Width == WindowsGraphics.MaxSize.Width)
			{
				bounds.Width -= bounds.X;
			}
			if (bounds.Height == WindowsGraphics.MaxSize.Height)
			{
				bounds.Height -= bounds.Y;
			}
			IntNativeMethods.RECT rect = new IntNativeMethods.RECT(bounds);
			IntUnsafeNativeMethods.DrawTextEx(handleRef, text, ref rect, (int)flags, textMargins);
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x001547B0 File Offset: 0x001529B0
		public Color GetNearestColor(Color color)
		{
			HandleRef hDC = new HandleRef(null, this.dc.Hdc);
			int nearestColor = IntUnsafeNativeMethods.GetNearestColor(hDC, ColorTranslator.ToWin32(color));
			return ColorTranslator.FromWin32(nearestColor);
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x001547E4 File Offset: 0x001529E4
		public float GetOverhangPadding(WindowsFont font)
		{
			WindowsFont windowsFont = font;
			if (windowsFont == null)
			{
				windowsFont = this.dc.Font;
			}
			float result = (float)windowsFont.Height / 6f;
			if (windowsFont != font)
			{
				windowsFont.Dispose();
			}
			return result;
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x0015481C File Offset: 0x00152A1C
		public IntNativeMethods.DRAWTEXTPARAMS GetTextMargins(WindowsFont font)
		{
			int leftMargin = 0;
			int rightMargin = 0;
			switch (this.TextPadding)
			{
			case TextPaddingOptions.GlyphOverhangPadding:
			{
				float overhangPadding = this.GetOverhangPadding(font);
				leftMargin = (int)Math.Ceiling((double)overhangPadding);
				rightMargin = (int)Math.Ceiling((double)(overhangPadding * 1.5f));
				break;
			}
			case TextPaddingOptions.LeftAndRightPadding:
			{
				float overhangPadding = this.GetOverhangPadding(font);
				leftMargin = (int)Math.Ceiling((double)(2f * overhangPadding));
				rightMargin = (int)Math.Ceiling((double)(overhangPadding * 2.5f));
				break;
			}
			}
			return new IntNativeMethods.DRAWTEXTPARAMS(leftMargin, rightMargin);
		}

		// Token: 0x06005201 RID: 20993 RVA: 0x001548A0 File Offset: 0x00152AA0
		public Size GetTextExtent(string text, WindowsFont font)
		{
			if (string.IsNullOrEmpty(text))
			{
				return Size.Empty;
			}
			IntNativeMethods.SIZE size = new IntNativeMethods.SIZE();
			HandleRef hDC = new HandleRef(null, this.dc.Hdc);
			if (font != null)
			{
				this.dc.SelectFont(font);
			}
			IntUnsafeNativeMethods.GetTextExtentPoint32(hDC, text, size);
			if (font != null && !MeasurementDCInfo.IsMeasurementDC(this.dc))
			{
				this.dc.ResetFont();
			}
			return new Size(size.cx, size.cy);
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x00154919 File Offset: 0x00152B19
		public Size MeasureText(string text, WindowsFont font)
		{
			return this.MeasureText(text, font, WindowsGraphics.MaxSize, IntTextFormatFlags.Default);
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x00154929 File Offset: 0x00152B29
		public Size MeasureText(string text, WindowsFont font, Size proposedSize)
		{
			return this.MeasureText(text, font, proposedSize, IntTextFormatFlags.Default);
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x00154938 File Offset: 0x00152B38
		public Size MeasureText(string text, WindowsFont font, Size proposedSize, IntTextFormatFlags flags)
		{
			if (string.IsNullOrEmpty(text))
			{
				return Size.Empty;
			}
			IntNativeMethods.DRAWTEXTPARAMS drawtextparams = null;
			if (MeasurementDCInfo.IsMeasurementDC(this.DeviceContext))
			{
				drawtextparams = MeasurementDCInfo.GetTextMargins(this, font);
			}
			if (drawtextparams == null)
			{
				drawtextparams = this.GetTextMargins(font);
			}
			int num = 1 + drawtextparams.iLeftMargin + drawtextparams.iRightMargin;
			if (proposedSize.Width <= num)
			{
				proposedSize.Width = num;
			}
			if (proposedSize.Height <= 0)
			{
				proposedSize.Height = 1;
			}
			IntNativeMethods.RECT rect = IntNativeMethods.RECT.FromXYWH(0, 0, proposedSize.Width, proposedSize.Height);
			HandleRef hDC = new HandleRef(null, this.dc.Hdc);
			if (font != null)
			{
				this.dc.SelectFont(font);
			}
			if (proposedSize.Height >= WindowsGraphics.MaxSize.Height && (flags & IntTextFormatFlags.SingleLine) != IntTextFormatFlags.Default)
			{
				flags &= ~(IntTextFormatFlags.Bottom | IntTextFormatFlags.VerticalCenter);
			}
			if (proposedSize.Width == WindowsGraphics.MaxSize.Width)
			{
				flags &= ~IntTextFormatFlags.WordBreak;
			}
			flags |= IntTextFormatFlags.CalculateRectangle;
			IntUnsafeNativeMethods.DrawTextEx(hDC, text, ref rect, (int)flags, drawtextparams);
			return rect.Size;
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x00154A44 File Offset: 0x00152C44
		public static Rectangle AdjustForVerticalAlignment(HandleRef hdc, string text, Rectangle bounds, IntTextFormatFlags flags, IntNativeMethods.DRAWTEXTPARAMS dtparams)
		{
			if (((flags & IntTextFormatFlags.Bottom) == IntTextFormatFlags.Default && (flags & IntTextFormatFlags.VerticalCenter) == IntTextFormatFlags.Default) || (flags & IntTextFormatFlags.SingleLine) != IntTextFormatFlags.Default || (flags & IntTextFormatFlags.CalculateRectangle) != IntTextFormatFlags.Default)
			{
				return bounds;
			}
			IntNativeMethods.RECT rect = new IntNativeMethods.RECT(bounds);
			flags |= IntTextFormatFlags.CalculateRectangle;
			int num = IntUnsafeNativeMethods.DrawTextEx(hdc, text, ref rect, (int)flags, dtparams);
			if (num > bounds.Height)
			{
				return bounds;
			}
			Rectangle result = bounds;
			if ((flags & IntTextFormatFlags.VerticalCenter) != IntTextFormatFlags.Default)
			{
				result.Y = result.Top + result.Height / 2 - num / 2;
			}
			else
			{
				result.Y = result.Bottom - num;
			}
			return result;
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x00154AD4 File Offset: 0x00152CD4
		public void DrawRectangle(WindowsPen pen, Rectangle rect)
		{
			this.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x00154AFC File Offset: 0x00152CFC
		public void DrawRectangle(WindowsPen pen, int x, int y, int width, int height)
		{
			HandleRef hdc = new HandleRef(this.dc, this.dc.Hdc);
			if (pen != null)
			{
				this.dc.SelectObject(pen.HPen, GdiObjectType.Pen);
			}
			DeviceContextBinaryRasterOperationFlags deviceContextBinaryRasterOperationFlags = this.dc.BinaryRasterOperation;
			if (deviceContextBinaryRasterOperationFlags != DeviceContextBinaryRasterOperationFlags.CopyPen)
			{
				deviceContextBinaryRasterOperationFlags = this.dc.SetRasterOperation(DeviceContextBinaryRasterOperationFlags.CopyPen);
			}
			IntUnsafeNativeMethods.SelectObject(hdc, new HandleRef(null, IntUnsafeNativeMethods.GetStockObject(5)));
			IntUnsafeNativeMethods.Rectangle(hdc, x, y, x + width, y + height);
			if (deviceContextBinaryRasterOperationFlags != DeviceContextBinaryRasterOperationFlags.CopyPen)
			{
				this.dc.SetRasterOperation(deviceContextBinaryRasterOperationFlags);
			}
		}

		// Token: 0x06005208 RID: 21000 RVA: 0x00154B8C File Offset: 0x00152D8C
		public void FillRectangle(WindowsBrush brush, Rectangle rect)
		{
			this.FillRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x00154BB4 File Offset: 0x00152DB4
		public void FillRectangle(WindowsBrush brush, int x, int y, int width, int height)
		{
			HandleRef hDC = new HandleRef(this.dc, this.dc.Hdc);
			IntPtr hbrush = brush.HBrush;
			IntNativeMethods.RECT rect = new IntNativeMethods.RECT(x, y, x + width, y + height);
			IntUnsafeNativeMethods.FillRect(hDC, ref rect, new HandleRef(brush, hbrush));
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x00154C01 File Offset: 0x00152E01
		public void DrawLine(WindowsPen pen, Point p1, Point p2)
		{
			this.DrawLine(pen, p1.X, p1.Y, p2.X, p2.Y);
		}

		// Token: 0x0600520B RID: 21003 RVA: 0x00154C28 File Offset: 0x00152E28
		public void DrawLine(WindowsPen pen, int x1, int y1, int x2, int y2)
		{
			HandleRef hdc = new HandleRef(this.dc, this.dc.Hdc);
			DeviceContextBinaryRasterOperationFlags deviceContextBinaryRasterOperationFlags = this.dc.BinaryRasterOperation;
			DeviceContextBackgroundMode deviceContextBackgroundMode = this.dc.BackgroundMode;
			if (deviceContextBinaryRasterOperationFlags != DeviceContextBinaryRasterOperationFlags.CopyPen)
			{
				deviceContextBinaryRasterOperationFlags = this.dc.SetRasterOperation(DeviceContextBinaryRasterOperationFlags.CopyPen);
			}
			if (deviceContextBackgroundMode != DeviceContextBackgroundMode.Transparent)
			{
				deviceContextBackgroundMode = this.dc.SetBackgroundMode(DeviceContextBackgroundMode.Transparent);
			}
			if (pen != null)
			{
				this.dc.SelectObject(pen.HPen, GdiObjectType.Pen);
			}
			IntNativeMethods.POINT point = new IntNativeMethods.POINT();
			IntUnsafeNativeMethods.MoveToEx(hdc, x1, y1, point);
			IntUnsafeNativeMethods.LineTo(hdc, x2, y2);
			if (deviceContextBackgroundMode != DeviceContextBackgroundMode.Transparent)
			{
				this.dc.SetBackgroundMode(deviceContextBackgroundMode);
			}
			if (deviceContextBinaryRasterOperationFlags != DeviceContextBinaryRasterOperationFlags.CopyPen)
			{
				this.dc.SetRasterOperation(deviceContextBinaryRasterOperationFlags);
			}
			IntUnsafeNativeMethods.MoveToEx(hdc, point.x, point.y, null);
		}

		// Token: 0x0600520C RID: 21004 RVA: 0x00154CF4 File Offset: 0x00152EF4
		public IntNativeMethods.TEXTMETRIC GetTextMetrics()
		{
			IntNativeMethods.TEXTMETRIC result = default(IntNativeMethods.TEXTMETRIC);
			HandleRef hDC = new HandleRef(this.dc, this.dc.Hdc);
			DeviceContextMapMode deviceContextMapMode = this.dc.MapMode;
			bool flag = deviceContextMapMode != DeviceContextMapMode.Text;
			if (flag)
			{
				this.dc.SaveHdc();
			}
			try
			{
				if (flag)
				{
					deviceContextMapMode = this.dc.SetMapMode(DeviceContextMapMode.Text);
				}
				IntUnsafeNativeMethods.GetTextMetrics(hDC, ref result);
			}
			finally
			{
				if (flag)
				{
					this.dc.RestoreHdc();
				}
			}
			return result;
		}

		// Token: 0x040035E7 RID: 13799
		private DeviceContext dc;

		// Token: 0x040035E8 RID: 13800
		private bool disposeDc;

		// Token: 0x040035E9 RID: 13801
		private Graphics graphics;

		// Token: 0x040035EA RID: 13802
		public const int GdiUnsupportedFlagMask = -16777216;

		// Token: 0x040035EB RID: 13803
		public static readonly Size MaxSize = new Size(int.MaxValue, int.MaxValue);

		// Token: 0x040035EC RID: 13804
		private const float ItalicPaddingFactor = 0.5f;

		// Token: 0x040035ED RID: 13805
		private TextPaddingOptions paddingFlags;
	}
}
