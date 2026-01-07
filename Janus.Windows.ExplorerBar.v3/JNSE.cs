using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000027 RID: 39
	internal class JNSE
	{
		// Token: 0x06000446 RID: 1094 RVA: 0x0001A11C File Offset: 0x0001831C
		internal static Color a(Color A_0, Color A_1, int A_2)
		{
			if (A_2 > 100)
			{
				A_2 = 100;
			}
			int num = (int)A_0.R * (100 - A_2) / 100 + (int)A_1.R * A_2 / 100;
			int num2 = (int)A_0.G * (100 - A_2) / 100 + (int)A_1.G * A_2 / 100;
			int num3 = (int)A_0.B * (100 - A_2) / 100 + (int)A_1.B * A_2 / 100;
			if (num > 255)
			{
				num = 255;
			}
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num3 > 255)
			{
				num3 = 255;
			}
			return Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001A1BC File Offset: 0x000183BC
		internal static Office2007ColorScheme a(Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Office2007ColorScheme.Blue:
				return Office2007ColorScheme.Blue;
			case Office2007ColorScheme.Silver:
				return Office2007ColorScheme.Silver;
			case Office2007ColorScheme.Black:
				return Office2007ColorScheme.Black;
			case Office2007ColorScheme.Custom:
				return Office2007ColorScheme.Custom;
			default:
				return Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001A1F0 File Offset: 0x000183F0
		internal static Office2007ColorScheme a(Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Office2007ColorScheme.Blue:
				return Office2007ColorScheme.Blue;
			case Office2007ColorScheme.Silver:
				return Office2007ColorScheme.Silver;
			case Office2007ColorScheme.Black:
				return Office2007ColorScheme.Black;
			case Office2007ColorScheme.Custom:
				return Office2007ColorScheme.Custom;
			default:
				return Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001A224 File Offset: 0x00018424
		internal static void a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				A_0.Focus();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001A260 File Offset: 0x00018460
		private static Bitmap a(Icon A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Bitmap result;
			try
			{
				JNSC.a a = default(JNSC.a);
				JNSC.a(A_0.Handle, out a);
				Bitmap bitmap = Image.FromHbitmap(a.b);
				JNSC.a(a.b);
				JNSC.a(a.a);
				if (Image.GetPixelFormatSize(bitmap.PixelFormat) < 32)
				{
					result = A_0.ToBitmap();
				}
				else
				{
					Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
					BitmapData bitmapData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, bitmap.PixelFormat);
					Bitmap original = new Bitmap(bitmapData.Width, bitmapData.Height, bitmapData.Stride, PixelFormat.Format32bppArgb, bitmapData.Scan0);
					bool flag = false;
					for (int i = 0; i <= bitmapData.Height - 1; i++)
					{
						for (int j = 0; j <= bitmapData.Width - 1; j++)
						{
							Color color = Color.FromArgb(Marshal.ReadInt32(bitmapData.Scan0, bitmapData.Stride * i + 4 * j));
							if (color.A > 0 & color.A < 255)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					bitmap.UnlockBits(bitmapData);
					if (flag)
					{
						result = new Bitmap(original);
					}
					else
					{
						result = new Bitmap(A_0.ToBitmap());
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001A3DC File Offset: 0x000185DC
		public static void a(Graphics A_0, Icon A_1, Rectangle A_2, bool A_3, Color A_4)
		{
			Icon icon = null;
			Icon icon2;
			if (A_1.Size == A_2.Size)
			{
				icon2 = A_1;
			}
			else
			{
				icon = new Icon(A_1, A_2.Size);
				if (icon.Size != A_2.Size)
				{
					icon2 = A_1;
				}
				else
				{
					icon2 = icon;
				}
			}
			if (A_3)
			{
				A_0.DrawIcon(icon2, A_2);
			}
			else
			{
				Bitmap bitmap = JNSE.a(icon2);
				if (bitmap.Size != A_2.Size)
				{
					bitmap = new Bitmap(bitmap, A_2.Size);
				}
				ControlPaint.DrawImageDisabled(A_0, bitmap, A_2.X, A_2.Y, A_4);
				bitmap.Dispose();
			}
			if (icon != null && icon != A_1)
			{
				icon.Dispose();
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001A494 File Offset: 0x00018694
		public static Bitmap a(Bitmap A_0)
		{
			Bitmap result;
			try
			{
				if (A_0 != null)
				{
					A_0.MakeTransparent(Color.Magenta);
				}
				result = A_0;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001A4CC File Offset: 0x000186CC
		public static object a(SerializationInfo A_0, string A_1, Type A_2, object A_3)
		{
			object result;
			try
			{
				result = A_0.GetValue(A_1, A_2);
			}
			catch
			{
				result = A_3;
			}
			return result;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001A4FC File Offset: 0x000186FC
		public static GraphicsPath a(Rectangle A_0, HeaderRoundCorners A_1, int A_2)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			switch (A_1)
			{
			case HeaderRoundCorners.Left:
				graphicsPath.AddPolygon(new Point[]
				{
					new Point(A_0.Left + A_2, A_0.Top),
					new Point(A_0.Right - 1, A_0.Top),
					new Point(A_0.Right - 1, A_0.Bottom),
					new Point(A_0.Left, A_0.Bottom),
					new Point(A_0.Left, A_0.Top + A_2),
					new Point(A_0.Left + A_2, A_0.Top)
				});
				break;
			case HeaderRoundCorners.Right:
				graphicsPath.AddPolygon(new Point[]
				{
					new Point(A_0.Left, A_0.Top),
					new Point(A_0.Right - A_2 - 1, A_0.Top),
					new Point(A_0.Right - 1, A_0.Top + A_2),
					new Point(A_0.Right - 1, A_0.Bottom),
					new Point(A_0.Left, A_0.Bottom),
					new Point(A_0.Left, A_0.Top)
				});
				break;
			case HeaderRoundCorners.Both:
				graphicsPath.AddPolygon(new Point[]
				{
					new Point(A_0.Left, A_0.Bottom - 1),
					new Point(A_0.Left, A_0.Top + A_2),
					new Point(A_0.Left + A_2, A_0.Top),
					new Point(A_0.Right - A_2 - 1, A_0.Top),
					new Point(A_0.Right - 1, A_0.Top + A_2),
					new Point(A_0.Right - 1, A_0.Bottom),
					new Point(A_0.Left, A_0.Bottom)
				});
				break;
			case HeaderRoundCorners.None:
				graphicsPath.AddRectangle(new Rectangle(A_0.X, A_0.Top, A_0.Width, A_0.Height));
				break;
			}
			return graphicsPath;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001A800 File Offset: 0x00018A00
		public static int a(object A_0, object A_1, IComparer A_2)
		{
			int result = 0;
			try
			{
				if (A_2 == null)
				{
					if (A_0 == DBNull.Value)
					{
						A_0 = null;
					}
					if (A_1 == DBNull.Value)
					{
						A_1 = null;
					}
					if (A_0 is string && A_1 is string)
					{
						result = CultureInfo.CurrentCulture.CompareInfo.Compare((string)A_0, (string)A_1);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								result = ((IComparable)A_0).CompareTo(A_1);
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_0 == null)
					{
						if (A_1 != null)
						{
							result = -1;
						}
					}
					else if (A_1 != null)
					{
						result = 1;
					}
				}
				else
				{
					result = A_2.Compare(A_0, A_1);
				}
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001A8AC File Offset: 0x00018AAC
		public static Brush a(Color A_0, int A_1, AlphaMode A_2)
		{
			if (A_2 == AlphaMode.Empty)
			{
				A_2 = AlphaMode.Opaque;
			}
			switch (A_2)
			{
			case AlphaMode.Transparent:
				return null;
			case AlphaMode.UseAlpha:
				if (A_1 == -1)
				{
					A_1 = 255;
				}
				return new SolidBrush(Color.FromArgb(A_1, A_0));
			default:
				return new SolidBrush(A_0);
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001A8F4 File Offset: 0x00018AF4
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001A9A8 File Offset: 0x00018BA8
		public static Rectangle a(Graphics A_0, Color A_1, Color A_2, Rectangle A_3, BorderStyle A_4)
		{
			if (A_4 == BorderStyle.None)
			{
				return A_3;
			}
			Color color = ControlPaint.Dark(A_1, 0f);
			Color color2 = ControlPaint.DarkDark(A_1);
			Color color3 = ControlPaint.Light(A_1, 0f);
			Color color4 = ControlPaint.LightLight(A_1);
			Pen pen = null;
			if (A_4 == BorderStyle.Flat)
			{
				pen = new Pen(A_2);
				A_3 = JNSE.a(A_0, pen, A_3);
				pen.Dispose();
				return A_3;
			}
			switch (A_4)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = new Pen(color4);
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = new Pen(color);
				break;
			}
			A_0.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Left, A_3.Top);
			A_0.DrawLine(pen, A_3.Left, A_3.Top, A_3.Right - 1, A_3.Top);
			pen.Dispose();
			pen = null;
			switch (A_4)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = new Pen(color);
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = new Pen(color4);
				break;
			}
			A_0.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Right - 1, A_3.Bottom - 1);
			A_0.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Bottom - 1);
			pen.Dispose();
			if (A_4 == BorderStyle.Raised || A_4 == BorderStyle.Sunken)
			{
				A_3.Inflate(-1, -1);
				if (A_4 == BorderStyle.Raised)
				{
					pen = new Pen(color3);
				}
				else
				{
					pen = new Pen(color2);
				}
				A_0.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Left, A_3.Top);
				A_0.DrawLine(pen, A_3.Left, A_3.Top, A_3.Right - 1, A_3.Top);
				pen.Dispose();
				if (A_4 == BorderStyle.Raised)
				{
					pen = new Pen(color);
				}
				else
				{
					pen = new Pen(color3);
				}
				A_0.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Right - 1, A_3.Bottom - 1);
				A_0.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Bottom - 1);
				pen.Dispose();
			}
			if (A_4 != BorderStyle.None)
			{
				A_3.Inflate(-1, -1);
			}
			return A_3;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001AC24 File Offset: 0x00018E24
		public static Rectangle a(Graphics A_0, ControlStyle A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_1 == null && A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				A_2 = JNSE.a(A_0, A_1.b(), A_2);
				return A_2;
			}
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = A_1.d();
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = A_1.e();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
				pen = A_1.e();
				break;
			case BorderStyle.Raised:
				pen = A_1.f();
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = A_1.d();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			if (A_3 == BorderStyle.Raised || A_3 == BorderStyle.Sunken)
			{
				A_2.Inflate(-1, -1);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.c();
				}
				else
				{
					pen = A_1.f();
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.e();
				}
				else
				{
					pen = A_1.c();
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			}
			if (A_3 != BorderStyle.None)
			{
				A_2.Inflate(-1, -1);
			}
			return A_2;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001AE34 File Offset: 0x00019034
		public static Brush a(Color A_0, Color A_1, Rectangle A_2, BackgroundGradientMode A_3)
		{
			switch (A_3)
			{
			case BackgroundGradientMode.Solid:
				return new SolidBrush(A_0);
			case BackgroundGradientMode.Horizontal:
				return new LinearGradientBrush(A_2, A_0, A_1, 0f);
			case BackgroundGradientMode.Vertical:
				return new LinearGradientBrush(A_2, A_0, A_1, 90f);
			case BackgroundGradientMode.Diagonal:
				return new LinearGradientBrush(A_2, A_0, A_1, 45f);
			case BackgroundGradientMode.DiagonalBackwards:
				return new LinearGradientBrush(A_2, A_0, A_1, 225f);
			default:
				return new SolidBrush(A_0);
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001AEA8 File Offset: 0x000190A8
		public static Color a(Color A_0, Color A_1, float A_2)
		{
			if (A_0 == Color.Empty)
			{
				return A_1;
			}
			if (A_1 == Color.Empty)
			{
				return A_0;
			}
			float num = (float)A_0.R * A_2 + (float)A_1.R * (1f - A_2);
			int num2 = (int)Math.Round((double)num, 0);
			float num3 = (float)A_0.G * A_2 + (float)A_1.G * (1f - A_2);
			int num4 = (int)Math.Round((double)num3, 0);
			float num5 = (float)A_0.B * A_2 + (float)A_1.B * (1f - A_2);
			int num6 = (int)Math.Round((double)num5, 0);
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num4 > 255)
			{
				num4 = 255;
			}
			if (num6 > 255)
			{
				num6 = 255;
			}
			return Color.FromArgb(num2, num4, num6);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001AF80 File Offset: 0x00019180
		public static void a(Graphics A_0, Rectangle A_1, bool A_2, ExplorerBarFormatStyle A_3, bool A_4)
		{
			Brush brush = A_3.b(A_1);
			if (A_2)
			{
				if (A_4)
				{
					A_1 = JNSE.a(A_0, A_3.BackColor, A_3.BackColor, A_1, BorderStyle.SunkenLight3D);
				}
				else
				{
					A_1 = JNSE.a(A_0, A_3.BackColor, A_3.BackColor, A_1, BorderStyle.RaisedLight3D);
				}
			}
			if (brush != null && A_3.b())
			{
				A_0.FillRectangle(brush, A_1);
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001AFDD File Offset: 0x000191DD
		public static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x04000208 RID: 520
		public const string _Deleted;
	}
}
