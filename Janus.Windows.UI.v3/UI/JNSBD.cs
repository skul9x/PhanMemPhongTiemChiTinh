using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI
{
	// Token: 0x0200002D RID: 45
	internal class JNSBD
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x0002FA28 File Offset: 0x0002DC28
		internal static bool a(VisualStyle A_0)
		{
			switch (A_0)
			{
			case VisualStyle.VS2005:
			case VisualStyle.Office2003:
			case VisualStyle.Office2007:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002FA50 File Offset: 0x0002DC50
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

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002FA84 File Offset: 0x0002DC84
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

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002FAB8 File Offset: 0x0002DCB8
		internal static Form a(UIPanelManager A_0)
		{
			if (A_0.ContainerControl == null)
			{
				return null;
			}
			Form form = JNSBD.a(A_0.ContainerControl);
			if (form is UIFloatingWindow)
			{
				UIPanelBase panel = ((UIFloatingWindow)form).Panel;
				if (panel != null && panel.PanelManager != null)
				{
					form = JNSBD.a(panel.PanelManager);
				}
			}
			return form;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002FB08 File Offset: 0x0002DD08
		internal static Form a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Form result;
			try
			{
				result = A_0.FindForm();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002FB44 File Offset: 0x0002DD44
		internal static Control a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Control topLevelControl;
			try
			{
				topLevelControl = A_0.TopLevelControl;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return topLevelControl;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002FB80 File Offset: 0x0002DD80
		internal static Graphics a(IntPtr A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Graphics result;
			try
			{
				result = Graphics.FromHdc(A_0);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002FBBC File Offset: 0x0002DDBC
		internal static Control b(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Control parent;
			try
			{
				parent = A_0.Parent;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return parent;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002FBF8 File Offset: 0x0002DDF8
		internal static void a(Control A_0, bool A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				A_0.Capture = A_1;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0002FC34 File Offset: 0x0002DE34
		internal static void a(Graphics A_0, IntPtr A_1)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				A_0.ReleaseHdc(A_1);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002FC70 File Offset: 0x0002DE70
		internal static bool a(Control A_0)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			bool result;
			try
			{
				result = A_0.Focus();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002FCAC File Offset: 0x0002DEAC
		public static void a(Graphics A_0, Image A_1, Rectangle A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			Brush brush = new TextureBrush(A_1, WrapMode.Tile);
			A_0.FillRectangle(brush, A_2);
			brush.Dispose();
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002FCD4 File Offset: 0x0002DED4
		public static Blend a(int A_0)
		{
			Blend blend = new Blend(5);
			float num = 13f / (float)A_0;
			float num2 = 25f / (float)A_0;
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			blend.Positions = new float[]
			{
				0f,
				num,
				num,
				num2,
				1f
			};
			return blend;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002FD2C File Offset: 0x0002DF2C
		public static void a(Graphics A_0, Rectangle A_1, TabStripAlignment A_2, Color A_3, Color A_4, bool A_5, bool A_6)
		{
			if (!A_5)
			{
				Pen pen = new Pen(A_3);
				if (A_6)
				{
					A_0.DrawLine(pen, A_1.Right - 1, A_1.Top + 2, A_1.Right - 1, A_1.Bottom - 2);
				}
				else
				{
					A_0.DrawLine(pen, A_1.X + 1, A_1.Bottom - 1, A_1.Right - 2, A_1.Bottom - 1);
				}
				pen.Dispose();
				return;
			}
			Pen pen2 = new Pen(ControlPaint.LightLight(A_4));
			Pen pen3 = new Pen(ControlPaint.Dark(A_4, 0f));
			switch (A_2)
			{
			case TabStripAlignment.Top:
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.Right - 1, A_1.Y);
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.X, A_1.Bottom - 1);
				A_0.DrawLine(pen3, A_1.Right - 1, A_1.Y, A_1.Right - 1, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Left:
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.X, A_1.Bottom - 1);
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.Right - 1, A_1.Y);
				A_0.DrawLine(pen3, A_1.X, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Right:
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.Right - 1, A_1.Y);
				A_0.DrawLine(pen3, A_1.Right - 1, A_1.Y, A_1.Right - 1, A_1.Bottom - 1);
				A_0.DrawLine(pen3, A_1.X, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Bottom:
				A_0.DrawLine(pen2, A_1.X, A_1.Y, A_1.X, A_1.Bottom - 1);
				A_0.DrawLine(pen3, A_1.X, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
				A_0.DrawLine(pen3, A_1.Right - 1, A_1.Y, A_1.Right - 1, A_1.Bottom - 1);
				break;
			}
			pen2.Dispose();
			pen3.Dispose();
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002FFD0 File Offset: 0x0002E1D0
		public static Brush a(Color A_0)
		{
			Brush result;
			try
			{
				Color color = ControlPaint.LightLight(A_0);
				Bitmap bitmap = new Bitmap(8, 8);
				for (int i = 0; i < bitmap.Width; i += 2)
				{
					for (int j = 0; j < bitmap.Height; j++)
					{
						if (j % 2 == 0)
						{
							bitmap.SetPixel(i, j, A_0);
						}
						else
						{
							bitmap.SetPixel(i, j, color);
						}
					}
				}
				for (int i = 1; i < bitmap.Width; i += 2)
				{
					for (int j = 0; j < bitmap.Height; j++)
					{
						if (j % 2 == 0)
						{
							bitmap.SetPixel(i, j, color);
						}
						else
						{
							bitmap.SetPixel(i, j, A_0);
						}
					}
				}
				Brush brush = new TextureBrush(bitmap);
				bitmap.Dispose();
				result = brush;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00030090 File Offset: 0x0002E290
		public static Rectangle a(Graphics A_0, TabVisualStyle A_1, TabStripAlignment A_2, Color A_3, Color A_4, Rectangle A_5, Rectangle A_6, bool A_7, bool A_8, Brush A_9)
		{
			bool flag = false;
			bool flag2 = A_1 == TabVisualStyle.Light3D;
			if (A_3.IsEmpty)
			{
				A_3 = A_4;
			}
			Pen pen;
			Pen pen2;
			Pen pen3;
			Pen pen4;
			if (A_3 != SystemColors.Control)
			{
				flag = true;
				pen = new Pen(ControlPaint.LightLight(A_3));
				if (flag2)
				{
					if (A_9 != null)
					{
						pen2 = new Pen(A_9);
						pen3 = new Pen(A_9);
					}
					else
					{
						pen2 = new Pen(A_3);
						pen3 = new Pen(A_3);
					}
					pen4 = new Pen(ControlPaint.Dark(A_3, 0f));
				}
				else
				{
					pen3 = new Pen(ControlPaint.Dark(A_3, 0f));
					pen2 = new Pen(ControlPaint.Light(A_3));
					pen4 = new Pen(ControlPaint.Dark(A_3));
				}
			}
			else
			{
				pen = SystemPens.ControlLightLight;
				if (flag2)
				{
					pen2 = SystemPens.Control;
					pen4 = SystemPens.ControlDark;
					pen3 = SystemPens.Control;
				}
				else
				{
					pen2 = SystemPens.ControlLight;
					pen4 = SystemPens.ControlDarkDark;
					pen3 = SystemPens.ControlDark;
				}
			}
			switch (A_2)
			{
			case TabStripAlignment.Top:
			{
				int num = A_5.Bottom - 1;
				if (A_7)
				{
					num--;
					if (A_5.X == A_6.Left)
					{
						num++;
					}
				}
				A_0.DrawLine(pen, A_5.X + 2, A_5.Y, A_5.Right - 3, A_5.Y);
				A_0.DrawLine(pen, A_5.X, A_5.Y + 2, A_5.X, num);
				A_0.DrawLine(pen, A_5.X, A_5.Y + 2, A_5.X + 2, A_5.Y);
				A_0.DrawLine(pen2, A_5.X + 2, A_5.Y + 1, A_5.Right - 3, A_5.Y + 1);
				A_0.DrawLine(pen2, A_5.X + 1, A_5.Y + 2, A_5.X + 1, num);
				A_0.DrawLine(pen2, A_5.X + 1, A_5.Y + 2, A_5.X + 2, A_5.Y + 1);
				num = A_5.Bottom - 1;
				if (A_7)
				{
					num--;
					if (A_5.Right == A_6.Right)
					{
						num++;
					}
				}
				A_0.DrawLine(pen3, A_5.Right - 2, A_5.Y + 2, A_5.Right - 2, num);
				A_0.DrawLine(pen4, A_5.Right - 1, A_5.Y + 2, A_5.Right - 1, num);
				A_0.DrawLine(pen4, A_5.Right - 1, A_5.Y + 2, A_5.Right - 2, A_5.Y + 1);
				A_5.Inflate(-2, -2);
				A_5.Height += 2;
				break;
			}
			case TabStripAlignment.Left:
			{
				int num2 = A_5.Right - 1;
				if (A_7)
				{
					num2--;
					if (A_5.Y == A_6.Top)
					{
						num2++;
					}
				}
				A_0.DrawLine(pen, A_5.X + 2, A_5.Y, num2, A_5.Y);
				A_0.DrawLine(pen2, A_5.X + 2, A_5.Y + 1, num2, A_5.Y + 1);
				A_0.DrawLine(pen, A_5.X + 2, A_5.Y, A_5.X + 1, A_5.Y + 1);
				A_0.DrawLine(pen, A_5.X, A_5.Y + 2, A_5.X, A_5.Bottom - 3);
				A_0.DrawLine(pen2, A_5.X + 1, A_5.Y + 2, A_5.X + 1, A_5.Bottom - 3);
				num2 = A_5.Right - 1;
				if (A_7)
				{
					num2--;
					if (A_5.Bottom == A_6.Bottom)
					{
						num2++;
					}
				}
				A_0.DrawLine(pen4, A_5.X + 2, A_5.Bottom - 1, num2, A_5.Bottom - 1);
				A_0.DrawLine(pen3, A_5.X + 2, A_5.Bottom - 2, num2, A_5.Bottom - 2);
				A_0.DrawLine(pen4, A_5.X + 2, A_5.Bottom - 1, A_5.X + 1, A_5.Bottom - 2);
				A_5.Inflate(-2, -2);
				A_5.Width += 2;
				break;
			}
			case TabStripAlignment.Right:
			{
				int num3 = A_5.X;
				if (A_7)
				{
					num3++;
					if (A_5.X == A_6.Left)
					{
						num3--;
					}
				}
				A_0.DrawLine(pen, num3, A_5.Y, A_5.Right - 2, A_5.Y);
				A_0.DrawLine(pen2, num3, A_5.Y + 1, A_5.Right - 2, A_5.Y + 1);
				A_0.DrawLine(pen, A_5.Right - 2, A_5.Y, A_5.Right - 1, A_5.Y + 1);
				num3 = A_5.X;
				if (A_7)
				{
					num3++;
					if (A_5.Bottom == A_6.Bottom)
					{
						num3--;
					}
				}
				A_0.DrawLine(pen4, A_5.Right - 1, A_5.Y + 2, A_5.Right - 1, A_5.Bottom - 3);
				A_0.DrawLine(pen3, A_5.Right - 2, A_5.Y + 2, A_5.Right - 2, A_5.Bottom - 3);
				A_0.DrawLine(pen4, A_5.Right - 1, A_5.Bottom - 3, A_5.Right - 2, A_5.Bottom - 2);
				A_0.DrawLine(pen4, num3, A_5.Bottom - 1, A_5.Right - 3, A_5.Bottom - 1);
				A_0.DrawLine(pen3, num3, A_5.Bottom - 2, A_5.Right - 3, A_5.Bottom - 2);
				A_5.Inflate(-2, -2);
				A_5.Width += 2;
				A_5.X -= 2;
				break;
			}
			case TabStripAlignment.Bottom:
			{
				int num4 = A_5.Y;
				if (A_7)
				{
					num4++;
					if (A_5.X == A_6.Left)
					{
						num4--;
					}
				}
				A_0.DrawLine(pen, A_5.X, num4, A_5.X, A_5.Bottom - 3);
				A_0.DrawLine(pen2, A_5.X + 1, num4, A_5.X + 1, A_5.Bottom - 3);
				A_0.DrawLine(pen, A_5.X + 1, A_5.Bottom - 2, A_5.X + 2, A_5.Bottom - 2);
				A_0.DrawLine(pen3, A_5.X + 2, A_5.Bottom - 2, A_5.Right - 3, A_5.Bottom - 2);
				A_0.DrawLine(pen4, A_5.X + 2, A_5.Bottom - 1, A_5.Right - 3, A_5.Bottom - 1);
				num4 = A_5.Y;
				if (A_7)
				{
					num4++;
					if (A_5.Right == A_6.Right)
					{
						num4--;
					}
				}
				A_0.DrawLine(pen3, A_5.Right - 2, num4, A_5.Right - 2, A_5.Bottom - 3);
				A_0.DrawLine(pen4, A_5.Right - 1, num4, A_5.Right - 1, A_5.Bottom - 3);
				A_0.DrawLine(pen4, A_5.Right - 2, A_5.Bottom - 2, A_5.Right - 1, A_5.Bottom - 3);
				A_5.Inflate(-2, -2);
				A_5.Height += 2;
				A_5.Y -= 2;
				break;
			}
			}
			if (flag)
			{
				pen.Dispose();
				pen2.Dispose();
				pen4.Dispose();
				pen3.Dispose();
			}
			return A_5;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00030894 File Offset: 0x0002EA94
		public static void a(Graphics A_0, Icon A_1, Image A_2, int A_3, ImageList A_4, Rectangle A_5, bool A_6, bool A_7, bool A_8, Color A_9, VisualStyle A_10, bool A_11, ImageAttributes A_12)
		{
			if (A_10 != VisualStyle.Office2003 && A_10 != VisualStyle.VS2005 && A_6 && (A_7 || A_8))
			{
				if (!A_11 && A_10 == VisualStyle.OfficeXP)
				{
					if (A_7 && !A_8)
					{
						JNSBD.a(A_0, A_1, A_2, A_5);
						A_5.Offset(-1, -1);
					}
				}
				else if (A_8)
				{
					A_5.Offset(1, 1);
				}
			}
			if (A_1 != null)
			{
				JNSBD.a(A_0, A_1, A_5, A_6, A_9);
				return;
			}
			if (A_2 != null)
			{
				if (A_6)
				{
					if (A_12 != null)
					{
						A_0.DrawImage(A_2, A_5, 0, 0, A_2.Height, A_2.Width, GraphicsUnit.Pixel, A_12);
						return;
					}
					if (A_3 >= 0 && A_4 != null && A_3 < A_4.Images.Count && A_4.ImageSize == A_5.Size)
					{
						A_4.Draw(A_0, A_5.X, A_5.Y, A_5.Width, A_5.Height, A_3);
						return;
					}
					A_0.DrawImage(A_2, A_5);
					return;
				}
				else if (A_5.Width > 0 && A_5.Height > 0)
				{
					Bitmap bitmap = new Bitmap(A_2, A_5.Width, A_5.Height);
					ControlPaint.DrawImageDisabled(A_0, bitmap, A_5.X, A_5.Y, A_9);
					bitmap.Dispose();
				}
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000309C8 File Offset: 0x0002EBC8
		public static void a(Graphics A_0, Icon A_1, Image A_2, Rectangle A_3)
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			float[][] array = new float[5][];
			float[][] array2 = array;
			int num = 0;
			float[] array3 = new float[5];
			array2[num] = array3;
			float[][] array4 = array;
			int num2 = 1;
			float[] array5 = new float[5];
			array4[num2] = array5;
			float[][] array6 = array;
			int num3 = 2;
			float[] array7 = new float[5];
			array6[num3] = array7;
			float[][] array8 = array;
			int num4 = 3;
			float[] array9 = new float[5];
			array9[3] = 0.25f;
			array8[num4] = array9;
			array[4] = new float[]
			{
				0f,
				0f,
				0f,
				0f,
				1f
			};
			float[][] newColorMatrix = array;
			ColorMatrix newColorMatrix2 = new ColorMatrix(newColorMatrix);
			imageAttributes.SetColorMatrix(newColorMatrix2, ColorMatrixFlag.Default);
			A_3.Offset(1, 1);
			if (A_1 != null)
			{
				Bitmap image = new Bitmap(A_1.ToBitmap(), A_3.Size);
				A_0.DrawImage(image, A_3, 1, 1, A_3.Width, A_3.Height, GraphicsUnit.Pixel, imageAttributes);
				A_3.Offset(-2, -2);
				JNSBD.a(A_0, A_1, A_3, false, Color.Empty);
			}
			else if (A_2 != null)
			{
				A_0.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel, imageAttributes);
				A_3.Offset(-2, -2);
				A_0.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
			}
			imageAttributes.Dispose();
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00030AE8 File Offset: 0x0002ECE8
		private static Bitmap a(Icon A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Bitmap result;
			try
			{
				JNSBI.c c = default(JNSBI.c);
				JNSBI.a(A_0.Handle, out c);
				Bitmap bitmap = Image.FromHbitmap(c.b);
				JNSBI.a(c.b);
				JNSBI.a(c.a);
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

		// Token: 0x060009D5 RID: 2517 RVA: 0x00030C64 File Offset: 0x0002EE64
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
				Bitmap bitmap = JNSBD.a(icon2);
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

		// Token: 0x060009D6 RID: 2518 RVA: 0x00030D1C File Offset: 0x0002EF1C
		public static bool a(Color A_0, Color A_1)
		{
			return A_0.A == A_1.A && A_0.R == A_1.R && A_0.G == A_1.G && A_0.B == A_1.B;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00030D6C File Offset: 0x0002EF6C
		internal static int a(object A_0, object A_1, IComparer A_2, bool A_3)
		{
			int result = 0;
			if (A_0 != null && A_0 != DBNull.Value)
			{
				Type.GetTypeCode(A_0.GetType());
			}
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
						result = string.Compare((string)A_0, (string)A_1, A_3, CultureInfo.CurrentCulture);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								if (A_1.GetType() == A_0.GetType())
								{
									result = ((IComparable)A_0).CompareTo(A_1);
									goto IL_D0;
								}
								try
								{
									object obj = Convert.ChangeType(A_1, A_0.GetType());
									result = ((IComparable)A_0).CompareTo(obj);
									goto IL_D0;
								}
								catch
								{
									result = 1;
									goto IL_D0;
								}
							}
							if (A_0.Equals(A_1))
							{
								result = 0;
							}
							else
							{
								result = 1;
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_1 != null)
					{
						result = -1;
					}
				}
				else
				{
					result = A_2.Compare(A_0, A_1);
				}
				IL_D0:;
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00030E70 File Offset: 0x0002F070
		public static int b(object A_0, object A_1, IComparer A_2, bool A_3)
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
						result = string.Compare((string)A_0, (string)A_1, A_3, CultureInfo.InvariantCulture);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								result = ((IComparable)A_0).CompareTo(A_1);
							}
							else if (A_0.Equals(A_1))
							{
								result = 0;
							}
							else
							{
								result = 1;
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_1 != null)
					{
						result = -1;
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

		// Token: 0x060009D9 RID: 2521 RVA: 0x00030F1C File Offset: 0x0002F11C
		public static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00030F30 File Offset: 0x0002F130
		public static Rectangle a(Graphics A_0, UIControlAppearance A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_1 == null || A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				using (Pen pen2 = new Pen(A_1.a.FlatBorderColor))
				{
					return JNSBD.a(A_0, pen2, A_2);
				}
			}
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
			case BorderStyle.Raised:
				pen = A_1.c();
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = A_1.d();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
				pen = A_1.d();
				break;
			case BorderStyle.Raised:
				pen = A_1.e();
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = A_1.c();
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			if (A_3 == BorderStyle.Raised || A_3 == BorderStyle.Sunken)
			{
				A_2.Inflate(-1, -1);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.b();
				}
				else
				{
					pen = A_1.e();
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				if (A_3 == BorderStyle.Raised)
				{
					pen = A_1.d();
				}
				else
				{
					pen = A_1.b();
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

		// Token: 0x060009DB RID: 2523 RVA: 0x0003116C File Offset: 0x0002F36C
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, ImageHorizontalAlignment A_3, string A_4, JNSBW A_5, Font A_6)
		{
			return JNSBD.a(A_0, A_1, ref A_2, 0, A_3, A_4, A_5, A_6);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00031180 File Offset: 0x0002F380
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, int A_3, ImageHorizontalAlignment A_4, string A_5, JNSBW A_6, Font A_7)
		{
			StringAlignment stringAlignment = A_6.a();
			bool flag = A_6.a() == RightToLeft.Yes;
			if (flag)
			{
				if (stringAlignment == StringAlignment.Far)
				{
					stringAlignment = StringAlignment.Near;
				}
				else if (stringAlignment == StringAlignment.Near)
				{
					stringAlignment = StringAlignment.Far;
				}
				switch (A_4)
				{
				case ImageHorizontalAlignment.Near:
					A_4 = ImageHorizontalAlignment.Far;
					break;
				case ImageHorizontalAlignment.Far:
					A_4 = ImageHorizontalAlignment.Near;
					break;
				case ImageHorizontalAlignment.BeforeText:
					A_4 = ImageHorizontalAlignment.AfterText;
					break;
				case ImageHorizontalAlignment.AfterText:
					A_4 = ImageHorizontalAlignment.BeforeText;
					break;
				}
			}
			int num;
			switch (A_4)
			{
			case ImageHorizontalAlignment.Center:
				return A_2.Left + (A_2.Width - A_1.Width) / 2;
			case ImageHorizontalAlignment.Near:
			{
				int result = A_2.Left + 2;
				num = (int)A_6.a(A_0, A_5, A_7, A_3).Width + 1;
				if (stringAlignment == StringAlignment.Center)
				{
					A_2.X += A_1.Width + 4 + (A_2.Width - A_1.Width - num - 4) / 2;
					A_2.Width = num;
				}
				else if (stringAlignment == StringAlignment.Far)
				{
					A_2.X = A_2.Right - num;
					A_2.Width = num;
				}
				else
				{
					A_2.X += A_1.Width + 4;
					A_2.Width = num;
				}
				return result;
			}
			case ImageHorizontalAlignment.Far:
			{
				int result2 = A_2.Right - A_1.Width - 2;
				num = (int)A_6.a(A_0, A_5, A_7, A_3).Width + 1;
				if (stringAlignment == StringAlignment.Center)
				{
					A_2.X += (A_2.Width - num - A_1.Width - 4) / 2;
					A_2.Width = num;
				}
				else if (stringAlignment == StringAlignment.Far)
				{
					A_2.X = A_2.Right - A_1.Width - num - 4;
					A_2.Width = num;
				}
				else
				{
					A_2.Width = num;
				}
				return result2;
			}
			case ImageHorizontalAlignment.AfterText:
				num = (int)A_6.a(A_0, A_5, A_7, A_3).Width + 1;
				if (stringAlignment == StringAlignment.Center)
				{
					A_2.X += (A_2.Width - num - A_1.Width) / 2;
					A_2.Width = num;
					return A_2.Right;
				}
				if (stringAlignment == StringAlignment.Far)
				{
					A_2.X = A_2.Right - num - A_1.Width;
					A_2.Width = num;
					return A_2.Right;
				}
				A_2.Width = num;
				return A_2.Right;
			}
			num = (int)A_6.a(A_0, A_5, A_7, A_3).Width + 1;
			if (stringAlignment == StringAlignment.Center)
			{
				A_2.X += (A_2.Width - A_1.Width - num) / 2 + A_1.Width + 2;
				A_2.Width = num;
				return A_2.X - A_1.Width - 2;
			}
			if (stringAlignment == StringAlignment.Far)
			{
				A_2.X = A_2.Right - num;
				A_2.Width = num;
				return A_2.X - A_1.Width - 2;
			}
			int x = A_2.X;
			A_2.X += A_1.Width + 2;
			A_2.Width = num;
			return x;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00031470 File Offset: 0x0002F670
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, ImageVerticalAlignment A_3, string A_4, Font A_5, JNSBW A_6)
		{
			int num = A_2.Top;
			switch (A_3)
			{
			case ImageVerticalAlignment.Near:
				return A_2.Top;
			case ImageVerticalAlignment.Far:
				return A_2.Bottom - A_1.Height;
			case ImageVerticalAlignment.TopOfText:
			{
				int num2 = (int)A_6.a(A_0, A_4, A_5, A_2.Width).Height;
				num += (A_2.Height - num2 - A_1.Height) / 2;
				if (num < A_2.Top)
				{
					num = A_2.Top;
				}
				A_2.Y = num + A_1.Height + 1;
				A_2.Height = num2;
				return num;
			}
			case ImageVerticalAlignment.BottomOfText:
			{
				int num2 = (int)A_6.a(A_0, A_4, A_5, A_2.Width).Height;
				int num3 = (A_2.Height - num2 - A_1.Height - 2) / 2;
				if (num3 > 0)
				{
					A_2.Y += num3;
				}
				A_2.Height = num2;
				return A_2.Y + num2 + 2;
			}
			default:
				return A_2.Top + (A_2.Height - A_1.Height) / 2;
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00031584 File Offset: 0x0002F784
		public static void a(Graphics A_0, UIFormatStyle A_1, Rectangle A_2, Rectangle A_3)
		{
			Rectangle rect = Rectangle.Intersect(A_2, A_3);
			if (rect.Width == 0 || rect.Height == 0)
			{
				return;
			}
			if (A_1.BackgroundImage != null)
			{
				switch (A_1.BackgroundImageDrawMode)
				{
				case BackgroundImageDrawMode.Empty:
				case BackgroundImageDrawMode.Stretch:
					JNSBD.c(A_0, A_1.BackgroundImage, A_3);
					break;
				case BackgroundImageDrawMode.Tile:
					JNSBD.d(A_0, A_1.BackgroundImage, A_3);
					break;
				case BackgroundImageDrawMode.Center:
					JNSBD.b(A_0, A_1.BackgroundImage, A_3);
					break;
				}
			}
			Brush brush = A_1.a(A_3);
			if (brush != null)
			{
				A_0.FillRectangle(brush, rect);
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00031618 File Offset: 0x0002F818
		public static void b(Graphics A_0, Image A_1, Rectangle A_2)
		{
			Region region = null;
			Region clip = A_0.Clip;
			if (A_1.Width > A_2.Width || A_1.Height > A_2.Height)
			{
				region = new Region(A_2);
				A_0.Clip = region;
			}
			int x = A_2.X + (A_2.Width - A_1.Width) / 2;
			int y = A_2.Y + (A_2.Height - A_1.Height) / 2;
			A_0.DrawImage(A_1, new Rectangle(x, y, A_1.Width, A_1.Height), 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel);
			if (region != null)
			{
				A_0.Clip = clip;
				region.Dispose();
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000316C7 File Offset: 0x0002F8C7
		public static void c(Graphics A_0, Image A_1, Rectangle A_2)
		{
			A_0.DrawImage(A_1, A_2, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000316E0 File Offset: 0x0002F8E0
		public static void d(Graphics A_0, Image A_1, Rectangle A_2)
		{
			Brush brush = new TextureBrush(A_1, WrapMode.Tile);
			A_0.FillRectangle(brush, A_2);
			brush.Dispose();
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00031704 File Offset: 0x0002F904
		public static void a(Graphics A_0, Brush A_1, string A_2, Image A_3, int A_4, ImageList A_5, Rectangle A_6, ImageHorizontalAlignment A_7, ImageVerticalAlignment A_8, JNSBW A_9, Font A_10, bool A_11, Color A_12)
		{
			if (!A_6.IsEmpty)
			{
				if (A_3 != null)
				{
					Region region = new Region(A_6);
					Region clip = A_0.Clip;
					A_0.Clip = region;
					Point location = A_6.Location;
					location.X = JNSBD.a(A_0, A_3.Size, ref A_6, A_7, A_2, A_9, A_10);
					location.Y = JNSBD.a(A_0, A_3.Size, ref A_6, A_8, A_2, A_10, A_9);
					if (A_9.a() != RightToLeft.Yes)
					{
						A_6.Width += 10;
					}
					if (A_11)
					{
						if (A_4 >= 0 && A_5 != null && A_4 < A_5.Images.Count)
						{
							A_5.Draw(A_0, location.X, location.Y, A_3.Width, A_3.Height, A_4);
						}
						else
						{
							A_0.DrawImage(A_3, location.X, location.Y, A_3.Width, A_3.Height);
						}
					}
					else
					{
						Bitmap bitmap = new Bitmap(A_3, A_3.Width, A_3.Height);
						ControlPaint.DrawImageDisabled(A_0, bitmap, location.X, location.Y, A_12);
						bitmap.Dispose();
					}
					if (A_2.Length > 0 && A_1 != null)
					{
						A_9.a(A_0, A_2, A_6, A_10, A_1);
					}
					A_0.Clip = clip;
					region.Dispose();
					return;
				}
				if (A_1 != null && A_2.Length > 0)
				{
					A_9.a(A_0, A_2, A_6, A_10, A_1);
				}
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0003186F File Offset: 0x0002FA6F
		public static int a(float A_0)
		{
			return (int)Math.Round((double)A_0, 0);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0003187C File Offset: 0x0002FA7C
		public static MouseEventArgs a(Control A_0, Control A_1, MouseEventArgs A_2)
		{
			Point p = new Point(A_2.X, A_2.Y);
			p = A_0.PointToScreen(p);
			p = A_1.PointToClient(p);
			return new MouseEventArgs(A_2.Button, A_2.Clicks, p.X, p.Y, A_2.Delta);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000318D1 File Offset: 0x0002FAD1
		public static int a(bool A_0, bool A_1, bool A_2)
		{
			if (!A_0)
			{
				return 4;
			}
			if (A_2 && A_1)
			{
				return 3;
			}
			if (A_1)
			{
				return 2;
			}
			if (A_2)
			{
				return 5;
			}
			return 1;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000318EC File Offset: 0x0002FAEC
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

		// Token: 0x060009E7 RID: 2535 RVA: 0x00031924 File Offset: 0x0002FB24
		public static void a(Graphics A_0, Point A_1, int A_2, int A_3, Color A_4)
		{
			Size size = new Size(4, 4);
			for (int i = 0; i < 4; i++)
			{
				Color color = Color.FromArgb(A_2 + A_3 * i, A_4);
				Color color2 = Color.FromArgb(0, 0, 0, 0);
				Rectangle rect = new Rectangle(A_1, size);
				if (rect.Height > 0 && rect.Width > 0)
				{
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color2, color, 270f);
					Pen pen = new Pen(linearGradientBrush);
					Point pt = A_1;
					pt.Y += 3;
					A_0.DrawLine(pen, A_1, pt);
					pen.Dispose();
					linearGradientBrush.Dispose();
				}
				A_1.Offset(1, 0);
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000319D4 File Offset: 0x0002FBD4
		public static void b(Graphics A_0, Point A_1, int A_2, int A_3, Color A_4)
		{
			Size size = new Size(4, 4);
			for (int i = 0; i < 4; i++)
			{
				Color color = Color.FromArgb(A_2 + A_3 * i, A_4);
				Color color2 = Color.FromArgb(0, 0, 0, 0);
				Rectangle rect = new Rectangle(A_1, size);
				if (rect.Width > 0 && rect.Height > 0)
				{
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 0f);
					Pen pen = new Pen(linearGradientBrush);
					Point pt = A_1;
					pt.X += 3;
					A_0.DrawLine(pen, A_1, pt);
					pen.Dispose();
					linearGradientBrush.Dispose();
				}
				A_1.Offset(0, 1);
			}
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00031A84 File Offset: 0x0002FC84
		public static string a(Shortcut A_0)
		{
			char c = (char)(A_0 & (Shortcut)65535);
			if (c >= '0' && c <= '9')
			{
				string text = global::a.a("");
				int num = (int)((long)A_0 & (long)((ulong)-65536));
				if ((num & 131072) != 0)
				{
					text += global::a.a("ᒬᓝᓛᓕᒔ");
				}
				if ((num & 65536) != 0)
				{
					text += global::a.a("ᒼᓑᓒᓏᓝᒔ");
				}
				if ((num & 262144) != 0)
				{
					text += global::a.a("ᒪᓕᓝᒔ");
				}
				return text + c;
			}
			return TypeDescriptor.GetConverter(typeof(Keys)).ConvertToString((Keys)A_0);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00031B34 File Offset: 0x0002FD34
		public static int a(ImageList A_0, JNSE A_1, Janus.Windows.UI.CommandBars.View A_2)
		{
			UICommand a = A_1.a;
			if (a != null && a.r() == null && A_0 != null)
			{
				if (!A_1.b())
				{
					if (A_2 == Janus.Windows.UI.CommandBars.View.SmallIcons)
					{
						if (a.t().Length > 0 && A_0.Images.ContainsKey(a.t()))
						{
							return A_0.Images.IndexOfKey(a.t());
						}
						if (a.s() >= 0 && a.s() < A_0.Images.Count)
						{
							return a.s();
						}
					}
					else
					{
						if (a.B().Length > 0 && A_0.Images.ContainsKey(a.B()))
						{
							return A_0.Images.IndexOfKey(a.B());
						}
						if (a.A() >= 0 && a.A() < A_0.Images.Count)
						{
							return a.A();
						}
					}
				}
				else
				{
					if (A_1.c())
					{
						if (A_2 == Janus.Windows.UI.CommandBars.View.SmallIcons)
						{
							if (a.z().Length > 0 && A_0.Images.ContainsKey(a.z()))
							{
								return A_0.Images.IndexOfKey(a.z());
							}
							if (a.y() >= 0 && a.y() < A_0.Images.Count)
							{
								return a.y();
							}
						}
						else
						{
							if (a.H().Length > 0 && A_0.Images.ContainsKey(a.H()))
							{
								return A_0.Images.IndexOfKey(a.H());
							}
							if (a.G() >= 0 && a.G() < A_0.Images.Count)
							{
								return a.G();
							}
						}
					}
					if (a.IsChecked)
					{
						if (A_2 == Janus.Windows.UI.CommandBars.View.SmallIcons)
						{
							if (a.v().Length > 0 && A_0.Images.ContainsKey(a.v()))
							{
								return A_0.Images.IndexOfKey(a.v());
							}
							if (a.u() >= 0 && a.u() < A_0.Images.Count)
							{
								return a.u();
							}
						}
						else
						{
							if (a.D().Length > 0 && A_0.Images.ContainsKey(a.D()))
							{
								return A_0.Images.IndexOfKey(a.D());
							}
							if (a.C() >= 0 && a.C() < A_0.Images.Count)
							{
								return a.C();
							}
						}
					}
				}
				if (A_2 == Janus.Windows.UI.CommandBars.View.SmallIcons)
				{
					if (a.x().Length > 0 && A_0.Images.ContainsKey(a.x()))
					{
						return A_0.Images.IndexOfKey(a.x());
					}
					if (a.w() >= 0 && a.w() < A_0.Images.Count)
					{
						return A_1.a.w();
					}
				}
				else
				{
					if (a.F().Length > 0 && A_0.Images.ContainsKey(a.F()))
					{
						return A_0.Images.IndexOfKey(a.F());
					}
					if (a.E() >= 0 && A_1.a.E() < A_0.Images.Count)
					{
						return A_1.a.E();
					}
				}
			}
			return -1;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00031E5C File Offset: 0x0003005C
		public static Image a(ImageList A_0, JNSE A_1, Janus.Windows.UI.CommandBars.View A_2)
		{
			if (A_1.a.r() != null)
			{
				return A_1.a.r();
			}
			try
			{
				int num = JNSBD.a(A_0, A_1, A_2);
				if (num != -1)
				{
					return A_0.Images[num];
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00031EB8 File Offset: 0x000300B8
		public static void a(Graphics A_0, ref Bitmap A_1, Rectangle A_2, Rectangle A_3, TabStripAlignment A_4, VisualStyleElement A_5)
		{
			if (A_4 == TabStripAlignment.Top)
			{
				JNSAX.a(A_0, A_2, A_5);
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				if (A_1 == null)
				{
					Graphics graphics;
					if (A_4 == TabStripAlignment.Bottom)
					{
						A_1 = new Bitmap(A_2.Width, A_2.Height);
						graphics = Graphics.FromImage(A_1);
						JNSAX.a(graphics, A_2, A_5);
						A_1.RotateFlip(RotateFlipType.Rotate180FlipX);
					}
					else if (A_4 == TabStripAlignment.Right)
					{
						Rectangle a_ = new Rectangle(0, 0, A_2.Height, A_2.Width);
						A_1 = new Bitmap(A_2.Height, A_2.Width);
						graphics = Graphics.FromImage(A_1);
						JNSAX.a(graphics, a_, A_5);
						A_1.RotateFlip(RotateFlipType.Rotate90FlipNone);
					}
					else
					{
						Rectangle a_2 = new Rectangle(0, 0, A_2.Height, A_2.Width);
						A_1 = new Bitmap(A_2.Height, A_2.Width);
						graphics = Graphics.FromImage(A_1);
						JNSAX.a(graphics, a_2, A_5);
						A_1.RotateFlip(RotateFlipType.Rotate90FlipX);
					}
					graphics.Dispose();
				}
				Rectangle srcRect = new Rectangle(0, 0, A_3.Width, A_3.Height);
				A_0.DrawImage(A_1, A_3, srcRect, GraphicsUnit.Pixel);
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00031FEC File Offset: 0x000301EC
		public static Brush a(Color A_0, int A_1, AlphaMode A_2)
		{
			if (A_2 == AlphaMode.Empty)
			{
				A_2 = AlphaMode.Opaque;
			}
			Color color = A_0;
			switch (A_2)
			{
			case AlphaMode.Transparent:
				color = Color.Empty;
				break;
			case AlphaMode.UseAlpha:
				if (A_1 == -1)
				{
					A_1 = 255;
				}
				color = Color.FromArgb(A_1, A_0);
				break;
			}
			if (!color.IsEmpty)
			{
				return new SolidBrush(color);
			}
			return null;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00032044 File Offset: 0x00030244
		public static Brush a(Color A_0, Color A_1, Rectangle A_2, BackgroundGradientMode A_3, int A_4, AlphaMode A_5)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return null;
			}
			if (A_5 == AlphaMode.Empty)
			{
				A_5 = AlphaMode.Opaque;
			}
			switch (A_5)
			{
			case AlphaMode.Transparent:
				return null;
			case AlphaMode.UseAlpha:
				if (A_4 == -1)
				{
					A_4 = 255;
				}
				A_0 = Color.FromArgb(A_4, A_0);
				A_1 = Color.FromArgb(A_4, A_1);
				break;
			}
			switch (A_3)
			{
			case BackgroundGradientMode.Vertical:
				return new LinearGradientBrush(A_2, A_0, A_1, 90f);
			case BackgroundGradientMode.Horizontal:
				return new LinearGradientBrush(A_2, A_0, A_1, 0f);
			case BackgroundGradientMode.Diagonal:
				return new LinearGradientBrush(A_2, A_0, A_1, 45f);
			case BackgroundGradientMode.DiagonalBackwards:
				return new LinearGradientBrush(A_2, A_0, A_1, 225f);
			default:
				return new SolidBrush(A_0);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00032108 File Offset: 0x00030308
		public static void a(Rectangle[] A_0)
		{
			int a_ = 4;
			if (A_0.Length > 0)
			{
				IntPtr intPtr = JNSBD.a(A_0[0], a_);
				for (int i = 1; i < A_0.Length; i++)
				{
					JNSBI.h h = JNSBI.a(Rectangle.Empty);
					IntPtr intPtr2 = JNSBD.a(A_0[i], a_);
					IntPtr intPtr3 = JNSBI.a(ref h);
					JNSBI.a(intPtr3, intPtr, intPtr2, 3);
					JNSBI.a(intPtr);
					JNSBI.a(intPtr2);
					intPtr = intPtr3;
				}
				IntPtr intPtr4 = JNSBI.b(IntPtr.Zero);
				JNSBI.a(intPtr4, intPtr);
				JNSBI.h h2 = default(JNSBI.h);
				JNSBI.a(intPtr4, ref h2);
				IntPtr intPtr5 = JNSBD.a();
				IntPtr a_2 = JNSBI.a(intPtr4, intPtr5);
				JNSBI.a(intPtr4, h2.a, h2.b, h2.c - h2.a, h2.d - h2.b, 5898313U);
				JNSBI.a(intPtr4, a_2);
				JNSBI.a(intPtr4, IntPtr.Zero);
				JNSBI.a(intPtr);
				JNSBI.a(intPtr5);
				JNSBI.b(IntPtr.Zero, intPtr4);
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0003222C File Offset: 0x0003042C
		internal static IntPtr a()
		{
			Bitmap bitmap = new Bitmap(8, 8, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			Brush brush = new HatchBrush(HatchStyle.Percent50, Color.White, SystemColors.ControlDark);
			graphics.FillRectangle(brush, 0, 0, 8, 8);
			brush.Dispose();
			graphics.Dispose();
			IntPtr hbitmap = bitmap.GetHbitmap();
			JNSBI.e e = default(JNSBI.e);
			e.a = 3U;
			e.a = hbitmap;
			IntPtr result = JNSBI.a(ref e);
			JNSBI.a(hbitmap);
			bitmap.Dispose();
			return result;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000322B0 File Offset: 0x000304B0
		internal static IntPtr a(Rectangle A_0, int A_1)
		{
			JNSBI.h h = JNSBI.a(A_0);
			IntPtr intPtr = JNSBI.a(ref h);
			if (A_0.Width <= A_1 || A_1 <= 0 || A_0.Height <= A_1)
			{
				return intPtr;
			}
			A_0.Inflate(-A_1, -A_1);
			h = JNSBI.a(A_0);
			IntPtr intPtr2 = JNSBI.a(ref h);
			JNSBI.h h2 = default(JNSBI.h);
			IntPtr intPtr3 = JNSBI.a(ref h2);
			JNSBI.a(intPtr3, intPtr, intPtr2, 3);
			JNSBI.a(intPtr);
			JNSBI.a(intPtr2);
			return intPtr3;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0003232C File Offset: 0x0003052C
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x000323E0 File Offset: 0x000305E0
		public static void a(Graphics A_0, Image A_1, Rectangle A_2, bool A_3, bool A_4, Color A_5, Color A_6)
		{
			if (A_5.IsEmpty)
			{
				A_5 = SystemColors.Control;
			}
			if (A_4 || A_3)
			{
				Pen pen;
				if (A_3)
				{
					pen = new Pen(ControlPaint.Dark(A_5));
				}
				else
				{
					pen = new Pen(ControlPaint.LightLight(A_5));
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				pen.Dispose();
				if (A_3)
				{
					pen = new Pen(ControlPaint.LightLight(A_5));
				}
				else
				{
					pen = new Pen(ControlPaint.Dark(A_5));
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen.Dispose();
			}
			if (A_1 != null)
			{
				JNSBD.a(A_0, A_1, A_2, A_6);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00032500 File Offset: 0x00030700
		public static Color a(ColorName A_0, JanusColorScheme A_1)
		{
			switch (A_0)
			{
			case ColorName.Control:
				if (A_1 != null)
				{
					return A_1.ControlColor;
				}
				return SystemColors.Control;
			case ColorName.ControlText:
				if (A_1 != null)
				{
					return A_1.ControlTextColor;
				}
				return SystemColors.ControlText;
			case ColorName.ControlDark:
				if (A_1 != null)
				{
					return A_1.ControlDarkColor;
				}
				return SystemColors.ControlDark;
			case ColorName.Window:
				if (A_1 != null)
				{
					return A_1.WindowColor;
				}
				return SystemColors.Window;
			case ColorName.Highlight:
				if (A_1 != null)
				{
					return A_1.HighlightColor;
				}
				return SystemColors.Highlight;
			case ColorName.HighlightText:
				if (A_1 != null)
				{
					return A_1.HighlightTextColor;
				}
				return SystemColors.HighlightText;
			case ColorName.Info:
				if (A_1 != null)
				{
					return A_1.InfoColor;
				}
				return SystemColors.Info;
			case ColorName.InfoText:
				if (A_1 != null)
				{
					return A_1.InfoTextColor;
				}
				return SystemColors.InfoText;
			case ColorName.GrayText:
				if (A_1 != null)
				{
					return A_1.GrayTextColor;
				}
				return SystemColors.GrayText;
			case ColorName.DisabledColor:
				if (A_1 != null)
				{
					return A_1.DisabledColor;
				}
				return SystemColors.Control;
			case ColorName.Menu:
				return SystemColors.Menu;
			case ColorName.ActiveCaption:
				if (A_1 != null)
				{
					return A_1.ActiveCaptionColor;
				}
				return SystemColors.ActiveCaption;
			}
			return Color.Empty;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0003260C File Offset: 0x0003080C
		public static void a(Graphics A_0, JNSD A_1, Image A_2, VisualStyle A_3, UIFormatStyle A_4, JanusColorScheme A_5, bool A_6, bool A_7)
		{
			if (A_3 == VisualStyle.Standard)
			{
				JNSBD.a(A_0, A_2, A_1.c, A_7, A_6, A_4.BackColor, A_4.ForeColor);
				return;
			}
			if (A_7 || A_6)
			{
				Brush brush = A_4.a(A_1.c);
				if (brush != null)
				{
					A_0.FillRectangle(brush, A_1.c);
				}
				Pen pen = new Pen(A_4.a(A_6, A_7, A_5));
				JNSBD.a(A_0, pen, A_1.c);
				pen.Dispose();
			}
			if (A_2 != null)
			{
				JNSBD.a(A_0, A_2, A_1.c, A_4.ForeColor);
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000326A4 File Offset: 0x000308A4
		public static void a(Graphics A_0, Image A_1, Rectangle A_2, Color A_3)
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
			Rectangle destRect = new Rectangle(A_2.Left + (A_2.Width - A_1.Width) / 2, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
			A_0.DrawImage(A_1, destRect, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel, imageAttributes);
			imageAttributes.Dispose();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0003274C File Offset: 0x0003094C
		public static void a(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4, bool A_5)
		{
			int i = A_1 / 2 + 1;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			i /= 2;
			int num2;
			int y;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 - 1;
				y = A_2.Top + (A_2.Height - num) / 2 + num - 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num;
				y = A_2.Top + (A_2.Height - num) / 2 + 1;
			}
			int num3 = A_2.Left + (A_2.Width - i) / 2;
			A_0.DrawLine(A_4, num3, y, num3 + i, num2);
			A_0.DrawLine(A_4, num3, y, num3 - i, num2);
			A_0.DrawLine(A_4, num3 + i - 1, num2, num3 - i + 1, num2);
			if (A_5)
			{
				num3 -= i;
				i = i * 2 + 1;
				while (i >= 0)
				{
					A_0.DrawLine(A_4, num3, num2, num3 + i - 1, num2);
					num3++;
					i -= 2;
					num2 += A_3;
				}
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00032850 File Offset: 0x00030A50
		public static void b(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4, bool A_5)
		{
			int i = A_1 / 2 + 1;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			i /= 2;
			int num2;
			int x;
			if (A_3 > 0)
			{
				num2 = A_2.Left + (A_2.Width - num) / 2 - 1;
				x = A_2.Left + (A_2.Width - num) / 2 + num - 2;
			}
			else
			{
				x = A_2.Left + (A_2.Width - num) / 2 + 1;
				num2 = A_2.Left + (A_2.Width - num) / 2 + num;
			}
			int num3 = A_2.Top + (A_2.Height - i) / 2;
			A_0.DrawLine(A_4, x, num3, num2, num3 + i);
			A_0.DrawLine(A_4, x, num3, num2, num3 - i);
			A_0.DrawLine(A_4, num2, num3 + i - 1, num2, num3 - i + 1);
			if (A_5)
			{
				num3 -= i;
				i = i * 2 + 1;
				while (i >= 0)
				{
					A_0.DrawLine(A_4, num2, num3, num2, num3 + i - 1);
					num2 += A_3;
					i -= 2;
					num3++;
				}
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00032954 File Offset: 0x00030B54
		public static void a(Graphics A_0, int A_1, Rectangle A_2, int A_3, Color A_4)
		{
			Pen pen = new Pen(ControlPaint.LightLight(A_4));
			Pen pen2 = new Pen(ControlPaint.Dark(A_4, 0f));
			A_2.Offset(1, 1);
			JNSBD.a(A_0, A_1, A_2, A_3, pen);
			A_2.Offset(-1, -1);
			JNSBD.a(A_0, A_1, A_2, A_3, pen2);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000329B8 File Offset: 0x00030BB8
		public static void a(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4)
		{
			int i = A_1 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Left + (A_2.Width - num) / 2;
			}
			else
			{
				num2 = A_2.Left + (A_2.Width - num) / 2 + num - 1;
			}
			int num3 = A_2.Top + (A_2.Height - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(A_4, num2 - A_3, num3, num2, num3);
				}
				else
				{
					A_0.DrawLine(A_4, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_3;
				i -= 2;
				num3++;
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00032A54 File Offset: 0x00030C54
		public static void b(Graphics A_0, int A_1, Rectangle A_2, int A_3, Color A_4)
		{
			Pen pen = new Pen(ControlPaint.LightLight(A_4));
			Pen pen2 = new Pen(ControlPaint.Dark(A_4, 0f));
			A_2.Offset(1, 1);
			JNSBD.b(A_0, A_1, A_2, A_3, pen);
			A_2.Offset(-1, -1);
			JNSBD.b(A_0, A_1, A_2, A_3, pen2);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00032AB8 File Offset: 0x00030CB8
		public static void b(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4)
		{
			int i = A_1 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num - 1;
			}
			int num3 = A_2.Left + (A_2.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(A_4, num3, num2 - A_3, num3, num2);
				}
				else
				{
					A_0.DrawLine(A_4, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_3;
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00032B54 File Offset: 0x00030D54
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

		// Token: 0x060009FE RID: 2558 RVA: 0x00032C2C File Offset: 0x00030E2C
		public static Rectangle a(Graphics A_0, Color A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Color color;
			Color color2;
			Color color3;
			Color color4;
			if (A_1.Equals(SystemColors.Control) || A_1.Equals(SystemColors.Window) || A_1.IsEmpty)
			{
				color = SystemColors.ControlDark;
				color2 = SystemColors.ControlDarkDark;
				color3 = SystemColors.ControlLight;
				color4 = SystemColors.ControlLightLight;
			}
			else
			{
				color = ControlPaint.Dark(A_1, 0f);
				color2 = ControlPaint.Dark(A_1);
				color3 = ControlPaint.Light(A_1);
				color4 = ControlPaint.LightLight(A_1);
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				pen = new Pen(color);
				A_2 = JNSBD.a(A_0, pen, A_2);
				pen.Dispose();
				return A_2;
			}
			switch (A_3)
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
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			pen.Dispose();
			pen = null;
			switch (A_3)
			{
			case BorderStyle.RaisedLight3D:
				pen = new Pen(color);
				break;
			case BorderStyle.Raised:
				pen = new Pen(color2);
				break;
			case BorderStyle.SunkenLight3D:
			case BorderStyle.Sunken:
				pen = new Pen(color4);
				break;
			}
			A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			if (A_3 == BorderStyle.Raised || A_3 == BorderStyle.Sunken)
			{
				A_2.Inflate(-1, -1);
				if (A_3 == BorderStyle.Raised)
				{
					pen = new Pen(color3);
				}
				else
				{
					pen = new Pen(color2);
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_0.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				pen.Dispose();
				if (A_3 == BorderStyle.Raised)
				{
					pen = new Pen(color);
				}
				else
				{
					pen = new Pen(color3);
				}
				A_0.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				A_0.DrawLine(pen, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				pen.Dispose();
			}
			if (A_3 != BorderStyle.None)
			{
				A_2.Inflate(-1, -1);
			}
			return A_2;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00032EFC File Offset: 0x000310FC
		public static string a(object A_0)
		{
			string text = global::a.a("");
			if (A_0 is UICommandManager)
			{
				text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ");
			}
			else if (A_0 is UICommandBarCollection)
			{
				text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ");
			}
			else if (A_0 is UICommandCollection)
			{
				text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ");
			}
			else if (A_0 is UIContextMenuCollection)
			{
				text = global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᓜ");
			}
			else if (A_0 is UICommandBar)
			{
				UICommandBar uicommandBar = (UICommandBar)A_0;
				text = global::a.a("ᓄ") + uicommandBar.g() + global::a.a("ᓆ");
				if (uicommandBar.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + uicommandBar.Key + global::a.a("ᒐ");
				}
			}
			else if (A_0 is UIContextMenu)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)A_0;
				text = global::a.a("ᓄ") + uicontextMenu.Index + global::a.a("ᓆ");
				if (uicontextMenu.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + uicontextMenu.Key + global::a.a("ᒐ");
				}
			}
			else if (A_0 is UICommand)
			{
				UICommand uicommand = (UICommand)A_0;
				text = global::a.a("ᓄ") + uicommand.Q() + global::a.a("ᓆ");
				if (uicommand.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + uicommand.Key + global::a.a("ᒐ");
				}
			}
			else if (A_0 is UICommandCategory)
			{
				UICommandCategory uicommandCategory = (UICommandCategory)A_0;
				if (uicommandCategory.CategoryName.Length > 0)
				{
					text = uicommandCategory.CategoryName;
				}
			}
			return text;
		}
	}
}
