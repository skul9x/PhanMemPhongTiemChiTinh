using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common;
using Janus.Windows.UI;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200001E RID: 30
	internal class JNSDL
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x0001FC54 File Offset: 0x0001DE54
		internal static Janus.Windows.UI.Office2007ColorScheme a(Janus.Windows.Ribbon.Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Janus.Windows.Ribbon.Office2007ColorScheme.Blue:
				return Janus.Windows.UI.Office2007ColorScheme.Blue;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Silver:
				return Janus.Windows.UI.Office2007ColorScheme.Silver;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Black:
				return Janus.Windows.UI.Office2007ColorScheme.Black;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Custom:
				return Janus.Windows.UI.Office2007ColorScheme.Custom;
			default:
				return Janus.Windows.UI.Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001FC88 File Offset: 0x0001DE88
		internal static Janus.Windows.Ribbon.Office2007ColorScheme a(Janus.Windows.UI.Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Janus.Windows.UI.Office2007ColorScheme.Blue:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Blue;
			case Janus.Windows.UI.Office2007ColorScheme.Silver:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Silver;
			case Janus.Windows.UI.Office2007ColorScheme.Black:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Black;
			case Janus.Windows.UI.Office2007ColorScheme.Custom:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Custom;
			default:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001FCBC File Offset: 0x0001DEBC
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

		// Token: 0x0600051A RID: 1306 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
		public static void a(Graphics A_0, Image A_1, Rectangle A_2, Color A_3, Color A_4, Color A_5, Color A_6)
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			ColorMap[] remapTable = new ColorMap[]
			{
				new ColorMap
				{
					NewColor = A_5,
					OldColor = A_3
				},
				new ColorMap
				{
					NewColor = A_6,
					OldColor = A_4
				}
			};
			imageAttributes.SetRemapTable(remapTable);
			Rectangle destRect = new Rectangle(A_2.Left + (A_2.Width - A_1.Width) / 2, A_2.Top + (A_2.Height - A_1.Height) / 2, A_1.Width, A_1.Height);
			A_0.DrawImage(A_1, destRect, 0, 0, A_1.Width, A_1.Height, GraphicsUnit.Pixel, imageAttributes);
			imageAttributes.Dispose();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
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

		// Token: 0x0600051C RID: 1308 RVA: 0x0001FE5C File Offset: 0x0001E05C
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

		// Token: 0x0600051D RID: 1309 RVA: 0x0001FE98 File Offset: 0x0001E098
		internal static Control a(Control A_0)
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

		// Token: 0x0600051E RID: 1310 RVA: 0x0001FED4 File Offset: 0x0001E0D4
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

		// Token: 0x0600051F RID: 1311 RVA: 0x0001FF10 File Offset: 0x0001E110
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

		// Token: 0x06000520 RID: 1312 RVA: 0x0001FF4C File Offset: 0x0001E14C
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

		// Token: 0x06000521 RID: 1313 RVA: 0x0001FF88 File Offset: 0x0001E188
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

		// Token: 0x06000522 RID: 1314 RVA: 0x00020038 File Offset: 0x0001E238
		public static int a(Graphics A_0, JNSF A_1, string A_2, RibbonForegroundStyle A_3, Font A_4, int A_5, int A_6)
		{
			string[] array = A_2.Split(null);
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (int)A_1.a(A_0, array[i], A_3, A_4, 0, 0).Width;
			}
			int j = 0;
			int num = 0;
			for (int k = 0; k < array.Length; k++)
			{
				j += array2[k];
			}
			int num2 = 0;
			int num3 = array.Length;
			int num4 = 0;
			while (j > num)
			{
				int num5 = array2[array2.Length - 1 - num2];
				if (num2 != 0 && num + num5 >= j)
				{
					break;
				}
				num += num5;
				j -= num5;
				num2++;
				if (num2 == array.Length - 1)
				{
					break;
				}
			}
			if (j > num + A_6)
			{
				if (j < A_5)
				{
					return A_5;
				}
				return j + num4 * (array.Length - num2 - 1);
			}
			else
			{
				if (num < A_5)
				{
					return A_5;
				}
				return num + num4 * (array.Length - num2) + A_6;
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00020118 File Offset: 0x0001E318
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000201CB File Offset: 0x0001E3CB
		public static bool a(Icon A_0, Image A_1, ImageList A_2, int A_3, string A_4)
		{
			if (A_0 != null || A_1 != null)
			{
				return true;
			}
			if (A_2 != null)
			{
				if (A_3 >= 0 && A_3 < A_2.Images.Count)
				{
					return true;
				}
				if (A_4 != null && A_2.Images.ContainsKey(A_4))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00020204 File Offset: 0x0001E404
		public static bool a(ButtonCommand A_0, CommandSizeStyle A_1, ImageList A_2, ImageList A_3)
		{
			if (A_0.a() == CommandStyle.Text)
			{
				return false;
			}
			if (A_1 == CommandSizeStyle.Large)
			{
				if (A_0.LargeIcon != null || A_0.LargeImage != null)
				{
					return true;
				}
				if (A_3 != null)
				{
					if (A_0.LargeImageKey != null && A_3.Images.ContainsKey(A_0.LargeImageKey))
					{
						return true;
					}
					if (A_0.LargeImageIndex >= 0 && A_0.LargeImageIndex < A_3.Images.Count)
					{
						return true;
					}
				}
			}
			if (A_0.Icon != null || A_0.Image != null)
			{
				return true;
			}
			if (A_2 != null)
			{
				if (A_0.ImageKey != null && A_2.Images.ContainsKey(A_0.ImageKey))
				{
					return true;
				}
				if (A_0.ImageIndex >= 0 && A_0.ImageIndex < A_2.Images.Count)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x000202C4 File Offset: 0x0001E4C4
		public static void a(Graphics A_0, Icon A_1, Rectangle A_2, bool A_3, Color A_4, bool A_5)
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
				if (A_5)
				{
					Image image = icon2.ToBitmap();
					A_0.DrawImage(image, A_2);
					image.Dispose();
				}
				else
				{
					A_0.DrawIcon(icon2, A_2);
				}
			}
			else
			{
				Bitmap bitmap = JNSDL.a(icon2);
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

		// Token: 0x06000527 RID: 1319 RVA: 0x00020394 File Offset: 0x0001E594
		public static void a(Graphics A_0, Image A_1, Rectangle A_2)
		{
			Size size = A_1.Size;
			float[][] array = new float[5][];
			Color color = Color.FromArgb(100, 110, 127);
			array[0] = new float[]
			{
				0.2125f,
				0.2125f,
				0.2125f,
				0f,
				0f
			};
			array[1] = new float[]
			{
				0.2577f,
				0.2577f,
				0.2577f,
				0f,
				0f
			};
			array[2] = new float[]
			{
				0.0361f,
				0.0361f,
				0.0361f,
				0f,
				0f
			};
			float[] array2 = new float[5];
			array2[3] = 1f;
			array[3] = array2;
			float num = (float)color.R / 255f;
			float num2 = (float)color.G / 255f;
			float num3 = (float)color.B / 255f;
			array[4] = new float[]
			{
				num,
				num2,
				num3,
				0f,
				1f
			};
			ColorMatrix colorMatrix = new ColorMatrix(array);
			ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.ClearColorKey();
			imageAttributes.SetColorMatrix(colorMatrix);
			using (Bitmap bitmap = new Bitmap(A_1.Width, A_1.Height))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.DrawImage(A_1, new Rectangle(0, 0, size.Width, size.Height), 0, 0, size.Width, size.Height, GraphicsUnit.Pixel, imageAttributes);
				}
				A_0.DrawImage(bitmap, A_2);
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00020510 File Offset: 0x0001E710
		public static void a(Graphics A_0, Icon A_1, Image A_2, int A_3, string A_4, ImageList A_5, Rectangle A_6, bool A_7, bool A_8)
		{
			if (A_6.Width <= 0 || A_6.Height <= 0)
			{
				return;
			}
			if (A_1 != null)
			{
				JNSDL.a(A_0, A_1, A_6, A_7, SystemColors.Window, A_8);
				return;
			}
			if (A_2 == null)
			{
				if (A_5 != null)
				{
					if (A_4 != null && A_5.Images.ContainsKey(A_4))
					{
						if (!A_7)
						{
							JNSDL.a(A_0, A_5.Images[A_4], A_6);
							return;
						}
						RectangleF clipBounds = A_0.ClipBounds;
						if (clipBounds.X > (float)A_6.X || clipBounds.Right < (float)A_6.Right || clipBounds.Y > (float)A_6.Y || clipBounds.Bottom < (float)A_6.Bottom)
						{
							A_0.DrawImage(A_5.Images[A_4], A_6);
							return;
						}
						if (A_5.ImageSize.Width == A_6.Width && A_5.ImageSize.Height == A_6.Height)
						{
							A_5.Draw(A_0, A_6.X, A_6.Y, A_6.Width, A_6.Height, A_5.Images.IndexOfKey(A_4));
							return;
						}
						A_0.DrawImage(A_5.Images[A_4], A_6);
						return;
					}
					else if (A_3 >= 0 && A_3 < A_5.Images.Count)
					{
						if (A_7)
						{
							RectangleF clipBounds2 = A_0.ClipBounds;
							if (clipBounds2.X > (float)A_6.X || clipBounds2.Right < (float)A_6.Right || clipBounds2.Y > (float)A_6.Y || clipBounds2.Bottom < (float)A_6.Bottom)
							{
								A_0.DrawImage(A_5.Images[A_3], A_6);
								return;
							}
							if (A_5.ImageSize.Width == A_6.Width && A_5.ImageSize.Height == A_6.Height)
							{
								A_5.Draw(A_0, A_6.X, A_6.Y, A_6.Width, A_6.Height, A_3);
								return;
							}
							A_0.DrawImage(A_5.Images[A_3], A_6);
							return;
						}
						else
						{
							JNSDL.a(A_0, A_5.Images[A_3], A_6);
						}
					}
				}
				return;
			}
			if (A_7)
			{
				A_0.DrawImage(A_2, A_6);
				return;
			}
			JNSDL.a(A_0, A_2, A_6);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00020794 File Offset: 0x0001E994
		public static void a(Graphics A_0, ButtonCommand A_1, ImageList A_2, ImageList A_3, Rectangle A_4, CommandSizeStyle A_5, bool A_6)
		{
			if (A_4.Width <= 0 || A_4.Height <= 0)
			{
				return;
			}
			if (A_5 == CommandSizeStyle.Large)
			{
				if (A_1.LargeIcon != null)
				{
					JNSDL.a(A_0, A_1.LargeIcon, A_4, A_1.IsEnabled, SystemColors.Window, A_6);
					return;
				}
				Image image = null;
				if (A_1.LargeImage != null)
				{
					image = A_1.LargeImage;
				}
				else if (A_2 != null)
				{
					if (A_1.LargeImageKey != null && A_2.Images.ContainsKey(A_1.LargeImageKey))
					{
						if (A_1.IsEnabled)
						{
							RectangleF clipBounds = A_0.ClipBounds;
							if (clipBounds.X > (float)A_4.X || clipBounds.Right < (float)A_4.Right)
							{
								A_0.DrawImage(A_2.Images[A_1.LargeImageKey], A_4);
								return;
							}
							if (A_2.ImageSize.Width == A_4.Width && A_2.ImageSize.Height == A_4.Height)
							{
								A_2.Draw(A_0, A_4.X, A_4.Y, A_4.Width, A_4.Height, A_2.Images.IndexOfKey(A_1.LargeImageKey));
								return;
							}
							A_0.DrawImage(A_2.Images[A_1.LargeImageKey], A_4);
							return;
						}
						else
						{
							image = A_2.Images[A_1.LargeImageKey];
						}
					}
					else if (A_1.LargeImageIndex >= 0 && A_1.LargeImageIndex < A_2.Images.Count)
					{
						if (A_1.IsEnabled)
						{
							RectangleF clipBounds2 = A_0.ClipBounds;
							if (clipBounds2.X > (float)A_4.X || clipBounds2.Right < (float)A_4.Right)
							{
								A_0.DrawImage(A_2.Images[A_1.LargeImageIndex], A_4);
								return;
							}
							if (A_2.ImageSize.Width == A_4.Width && A_2.ImageSize.Height == A_4.Height)
							{
								A_2.Draw(A_0, A_4.X, A_4.Y, A_4.Width, A_4.Height, A_1.LargeImageIndex);
								return;
							}
							A_0.DrawImage(A_2.Images[A_1.LargeImageIndex], A_4);
							return;
						}
						else
						{
							image = A_2.Images[A_1.LargeImageIndex];
						}
					}
				}
				if (image != null)
				{
					if (A_1.IsEnabled)
					{
						A_0.DrawImage(image, A_4);
						return;
					}
					if (A_4.Width > 0 && A_4.Height > 0)
					{
						JNSDL.a(A_0, image, A_4);
					}
					return;
				}
			}
			if (A_1.Icon != null)
			{
				JNSDL.a(A_0, A_1.Icon, A_4, A_1.IsEnabled, SystemColors.Window, A_6);
				return;
			}
			Image image2 = null;
			if (A_1.Image != null)
			{
				image2 = A_1.Image;
			}
			else if (A_3 != null)
			{
				if (A_1.ImageKey != null && A_3.Images.ContainsKey(A_1.ImageKey))
				{
					if (A_1.IsEnabled)
					{
						RectangleF clipBounds3 = A_0.ClipBounds;
						if (clipBounds3.X > (float)A_4.X || clipBounds3.Right < (float)A_4.Right)
						{
							A_0.DrawImage(A_3.Images[A_1.ImageKey], A_4);
							return;
						}
						if (A_3.ImageSize.Width == A_4.Width && A_3.ImageSize.Height == A_4.Height)
						{
							A_3.Draw(A_0, A_4.X, A_4.Y, A_4.Width, A_4.Height, A_3.Images.IndexOfKey(A_1.ImageKey));
							return;
						}
						A_0.DrawImage(A_3.Images[A_1.ImageKey], A_4);
						return;
					}
					else
					{
						image2 = A_3.Images[A_1.ImageKey];
					}
				}
				else if (A_1.ImageIndex >= 0 && A_1.ImageIndex < A_3.Images.Count)
				{
					if (A_1.IsEnabled)
					{
						RectangleF clipBounds4 = A_0.ClipBounds;
						if (clipBounds4.X > (float)A_4.X || clipBounds4.Right < (float)A_4.Right)
						{
							A_0.DrawImage(A_3.Images[A_1.ImageIndex], A_4);
							return;
						}
						if (A_3.ImageSize.Width == A_4.Width && A_3.ImageSize.Height == A_4.Height)
						{
							A_3.Draw(A_0, A_4.X, A_4.Y, A_4.Width, A_4.Height, A_1.ImageIndex);
							return;
						}
						A_0.DrawImage(A_3.Images[A_1.ImageIndex], A_4);
						return;
					}
					else
					{
						image2 = A_3.Images[A_1.ImageIndex];
					}
				}
			}
			if (image2 != null)
			{
				if (A_1.IsEnabled)
				{
					A_0.DrawImage(image2, A_4);
					return;
				}
				if (A_4.Width > 0 && A_4.Height > 0)
				{
					JNSDL.a(A_0, image2, A_4);
				}
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00020CA8 File Offset: 0x0001EEA8
		public static bool a()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				if (!OSFeature.Feature.IsPresent(OSFeature.LayeredWindows))
				{
					result = false;
				}
				else
				{
					IntPtr intPtr = JNSAU.c(IntPtr.Zero);
					int num = JNSAU.a(intPtr, 12).ToInt32();
					JNSAU.a(IntPtr.Zero, intPtr);
					if (num < 16)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00020D3C File Offset: 0x0001EF3C
		private static Bitmap a(Icon A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Bitmap result;
			try
			{
				JNSAU.g g = default(JNSAU.g);
				JNSAU.a(A_0.Handle, out g);
				Bitmap bitmap = Image.FromHbitmap(g.b);
				JNSAU.a(g.b);
				JNSAU.a(g.a);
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

		// Token: 0x0600052C RID: 1324 RVA: 0x00020EB8 File Offset: 0x0001F0B8
		public static void a(Graphics A_0, string A_1, Font A_2, Rectangle A_3, int A_4, bool A_5)
		{
			if (A_5)
			{
				StringFormat stringFormat = new StringFormat();
				stringFormat.LineAlignment = StringAlignment.Center;
				stringFormat.Alignment = StringAlignment.Center;
				stringFormat.FormatFlags = StringFormatFlags.NoClip;
				stringFormat.Trimming = StringTrimming.EllipsisCharacter;
				stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
				A_0.DrawString(A_1, A_2, Brushes.White, A_3, stringFormat);
				stringFormat.Dispose();
				return;
			}
			int a_ = 2085;
			JNSAU.f f = default(JNSAU.f);
			JNSAU.f f2 = default(JNSAU.f);
			f.a = A_3.Left - A_4;
			f.c = A_3.Right + 2 * A_4;
			f.b = A_3.Top;
			f.d = A_3.Bottom;
			f2.a = 0;
			f2.b = 0;
			f2.c = f.c - f.a;
			f2.d = f.d - f.b;
			IntPtr hdc = A_0.GetHdc();
			IntPtr intPtr = JNSAU.b(hdc);
			IntPtr a_2 = IntPtr.Zero;
			JNSAU.n n = default(JNSAU.n);
			n.a.c = -(f.d - f.b);
			n.a.b = f.c - f.a;
			n.a.a = 1;
			n.a.a = Marshal.SizeOf(typeof(JNSAU.o));
			n.a.b = 32;
			n.a.d = 0;
			if (JNSAU.a(intPtr) != 0)
			{
				IntPtr intPtr2 = JNSAU.a(intPtr, ref n, 0U, 0, IntPtr.Zero, 0U);
				if (intPtr2 != IntPtr.Zero)
				{
					a_2 = JNSAU.a(intPtr, intPtr2);
					IntPtr intPtr3 = ((Font)A_2.Clone()).ToHfont();
					IntPtr a_3 = JNSAU.a(intPtr, intPtr3);
					try
					{
						VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
						JNSAU.m m = default(JNSAU.m);
						m.a = (uint)Marshal.SizeOf(typeof(JNSAU.m));
						m.b = 10240U;
						m.g = A_4;
						IntPtr a_4 = Marshal.StringToBSTR(A_1);
						JNSAU.a(visualStyleRenderer.Handle, intPtr, 0, 0, a_4, -1, a_, ref f2, ref m);
						JNSAU.a(hdc, f.a, f.b, f.c - f.a, f.d - f.b, intPtr, 0, 0, 13369376);
					}
					catch
					{
					}
					JNSAU.a(intPtr, a_2);
					JNSAU.a(intPtr, a_3);
					JNSAU.a(intPtr2);
					JNSAU.a(intPtr3);
					JNSAU.a(intPtr, (IntPtr)(-1));
					JNSAU.a(intPtr);
				}
			}
			A_0.ReleaseHdc(hdc);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00021194 File Offset: 0x0001F394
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

		// Token: 0x0600052E RID: 1326 RVA: 0x00021230 File Offset: 0x0001F430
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

		// Token: 0x0600052F RID: 1327 RVA: 0x000212CC File Offset: 0x0001F4CC
		public static RectangleF a(Graphics A_0, string A_1, Rectangle A_2, Font A_3)
		{
			int num = A_1.LastIndexOf(global::a.a("ᒉ"));
			CharacterRange[] measurableCharacterRanges = new CharacterRange[]
			{
				new CharacterRange(num + 1, A_1.Length - num - 1)
			};
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.SetMeasurableCharacterRanges(measurableCharacterRanges);
			Region[] array = A_0.MeasureCharacterRanges(A_1, A_3, A_2, stringFormat);
			return array[0].GetBounds(A_0);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00021344 File Offset: 0x0001F544
		public static Rectangle a(Graphics A_0, JNSF A_1, string A_2, Rectangle A_3, Font A_4, int A_5, bool A_6)
		{
			if (A_2.Length == 0)
			{
				return Rectangle.Empty;
			}
			if (char.IsSeparator(A_2[A_2.Length - 1]))
			{
				A_2 = A_2.Substring(0, A_2.Length - 1);
				return JNSDL.a(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
			}
			int num = A_3.Height / 2;
			if (A_6)
			{
				return new Rectangle(A_3.Left + (A_3.Width - A_5) / 2, A_3.Top + num - 1, A_5, num);
			}
			int num2 = A_2.LastIndexOf(global::a.a("ᒉ"));
			CharacterRange[] measurableCharacterRanges = new CharacterRange[]
			{
				new CharacterRange(num2 + 1, A_2.Length - num2 - 1)
			};
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.SetMeasurableCharacterRanges(measurableCharacterRanges);
			Region[] array = A_0.MeasureCharacterRanges(A_2, A_4, A_3, stringFormat);
			int num3 = (int)(A_4.SizeInPoints / 2f);
			if (A_1.a)
			{
				num3 = (int)A_4.SizeInPoints - (int)A_4.SizeInPoints / 4;
			}
			RectangleF bounds = array[0].GetBounds(A_0);
			if (bounds.Y <= (float)(A_3.Y + 5))
			{
				return new Rectangle(A_3.Left + (A_3.Width - A_5) / 2, A_3.Top + num - 1, A_5, num);
			}
			return new Rectangle((int)bounds.Right - num3, A_3.Top + num - 1, A_5, num);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000214C0 File Offset: 0x0001F6C0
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

		// Token: 0x06000532 RID: 1330 RVA: 0x00021598 File Offset: 0x0001F798
		public static string a(object A_0)
		{
			string text = global::a.a("");
			if (A_0 is RibbonTab)
			{
				RibbonTab ribbonTab = (RibbonTab)A_0;
				text = global::a.a("ᓄ") + ribbonTab.b() + global::a.a("ᓆ");
				if (ribbonTab.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + ribbonTab.Key + global::a.a("ᒐ");
				}
			}
			else if (A_0 is RibbonContextualTab)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)A_0;
				text = global::a.a("ᓄ") + ribbonContextualTab.c() + global::a.a("ᓆ");
				if (ribbonContextualTab.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + ribbonContextualTab.Key + global::a.a("ᒐ");
				}
			}
			else if (A_0 is CommandBase)
			{
				CommandBase commandBase = (CommandBase)A_0;
				text = global::a.a("ᓄ") + commandBase.h() + global::a.a("ᓆ");
				if (commandBase.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + commandBase.Key + global::a.a("ᒐ");
				}
			}
			return text;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000216E8 File Offset: 0x0001F8E8
		internal static Janus.Windows.Ribbon.Office2007ColorScheme a(Janus.Windows.Common.Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Janus.Windows.Common.Office2007ColorScheme.Blue:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Blue;
			case Janus.Windows.Common.Office2007ColorScheme.Silver:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Silver;
			case Janus.Windows.Common.Office2007ColorScheme.Black:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Black;
			case Janus.Windows.Common.Office2007ColorScheme.Custom:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Custom;
			default:
				return Janus.Windows.Ribbon.Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0002171C File Offset: 0x0001F91C
		internal static Janus.Windows.Common.Office2007ColorScheme a(Janus.Windows.Ribbon.Office2007ColorScheme A_0)
		{
			switch (A_0)
			{
			case Janus.Windows.Ribbon.Office2007ColorScheme.Blue:
				return Janus.Windows.Common.Office2007ColorScheme.Blue;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Silver:
				return Janus.Windows.Common.Office2007ColorScheme.Silver;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Black:
				return Janus.Windows.Common.Office2007ColorScheme.Black;
			case Janus.Windows.Ribbon.Office2007ColorScheme.Custom:
				return Janus.Windows.Common.Office2007ColorScheme.Custom;
			default:
				return Janus.Windows.Common.Office2007ColorScheme.Default;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00021750 File Offset: 0x0001F950
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, int A_3, HorizontalAlignment A_4, string A_5, JNSF A_6, Font A_7, RibbonForegroundStyle A_8)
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
				case HorizontalAlignment.Left:
					A_4 = HorizontalAlignment.Right;
					break;
				case HorizontalAlignment.Right:
					A_4 = HorizontalAlignment.Left;
					break;
				}
			}
			switch (A_4)
			{
			case HorizontalAlignment.Left:
			{
				int result = A_2.Left + 2;
				int num = (int)A_6.a(A_0, A_5, A_8, A_7, A_3, 0).Width + 1;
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
			case HorizontalAlignment.Right:
			{
				int result2 = A_2.Right - A_1.Width - 2;
				int num = (int)A_6.a(A_0, A_5, A_8, A_7, A_3, 0).Width + 1;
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
			default:
				return A_2.Left + (A_2.Width - A_1.Width) / 2;
			}
		}
	}
}
