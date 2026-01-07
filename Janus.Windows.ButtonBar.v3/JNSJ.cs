using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000016 RID: 22
	internal class JNSJ
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00017959 File Offset: 0x00015B59
		private JNSJ()
		{
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00017964 File Offset: 0x00015B64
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

		// Token: 0x06000324 RID: 804 RVA: 0x00017A04 File Offset: 0x00015C04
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

		// Token: 0x06000325 RID: 805 RVA: 0x00017A38 File Offset: 0x00015C38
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

		// Token: 0x06000326 RID: 806 RVA: 0x00017A6C File Offset: 0x00015C6C
		public static bool a()
		{
			bool result;
			try
			{
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				result = true;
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

		// Token: 0x06000327 RID: 807 RVA: 0x00017AB4 File Offset: 0x00015CB4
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

		// Token: 0x06000328 RID: 808 RVA: 0x00017AF0 File Offset: 0x00015CF0
		internal static bool a(VisualStyle A_0)
		{
			return A_0 == VisualStyle.Office2003 || A_0 == VisualStyle.VS2005 || A_0 == VisualStyle.Office2007;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00017B04 File Offset: 0x00015D04
		internal static void a(Control A_0, bool A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionClipboard.AllClipboard);
			uipermission.Assert();
			try
			{
				A_0.AllowDrop = A_1;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00017B40 File Offset: 0x00015D40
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

		// Token: 0x0600032B RID: 811 RVA: 0x00017B7C File Offset: 0x00015D7C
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

		// Token: 0x0600032C RID: 812 RVA: 0x00017BB4 File Offset: 0x00015DB4
		public static Bitmap a(string A_0)
		{
			Bitmap result;
			try
			{
				Bitmap bitmap = new Bitmap(typeof(ButtonBar), A_0);
				result = bitmap;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00017BEC File Offset: 0x00015DEC
		private static Bitmap a(Icon A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Bitmap result;
			try
			{
				JNSO.f f = default(JNSO.f);
				JNSO.a(A_0.Handle, out f);
				Bitmap bitmap = Image.FromHbitmap(f.b);
				JNSO.b(f.b);
				JNSO.b(f.a);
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

		// Token: 0x0600032E RID: 814 RVA: 0x00017D68 File Offset: 0x00015F68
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
				Bitmap bitmap = JNSJ.a(icon2);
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

		// Token: 0x0600032F RID: 815 RVA: 0x00017E20 File Offset: 0x00016020
		public static void a(Graphics A_0, Icon A_1, Image A_2, int A_3, ImageList A_4, bool A_5, Rectangle A_6, Color A_7)
		{
			if (A_1 != null)
			{
				JNSJ.a(A_0, A_1, A_6, A_5, A_7);
				return;
			}
			if (A_2 != null)
			{
				if (A_5)
				{
					if (A_3 >= 0 && A_4 != null && A_3 < A_4.Images.Count && A_4.ImageSize == A_6.Size)
					{
						A_4.Draw(A_0, A_6.X, A_6.Y, A_6.Width, A_6.Height, A_3);
						return;
					}
					A_0.DrawImage(A_2, A_6);
					return;
				}
				else
				{
					Bitmap bitmap = new Bitmap(A_2, A_6.Width, A_6.Height);
					ControlPaint.DrawImageDisabled(A_0, bitmap, A_6.X, A_6.Y, A_7);
					bitmap.Dispose();
				}
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00017ED8 File Offset: 0x000160D8
		public static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00017EEC File Offset: 0x000160EC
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
				A_0.DrawIcon(A_1, A_3);
			}
			else if (A_2 != null)
			{
				A_0.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel, imageAttributes);
				A_3.Offset(-2, -2);
				A_0.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
			}
			imageAttributes.Dispose();
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00018004 File Offset: 0x00016204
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

		// Token: 0x06000333 RID: 819 RVA: 0x00018034 File Offset: 0x00016234
		internal static string a(Type A_0, string A_1, int A_2, ArrayList A_3)
		{
			string text = global::a.a("");
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_0).Find(global::a.a("ᒴᓎᓢ"), true);
			if (propertyDescriptor != null)
			{
				text = A_1 + A_2;
				foreach (object component in A_3)
				{
					if (string.Compare((string)propertyDescriptor.GetValue(component), text, true) == 0)
					{
						return JNSJ.a(A_0, A_1, A_2 + 1, A_3);
					}
				}
				return text;
			}
			return text;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000180DC File Offset: 0x000162DC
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

		// Token: 0x06000335 RID: 821 RVA: 0x00018124 File Offset: 0x00016324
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

		// Token: 0x06000336 RID: 822 RVA: 0x000181D0 File Offset: 0x000163D0
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2, BorderFlags A_3)
		{
			Rectangle result = A_2;
			if ((A_3 & BorderFlags.Left) != BorderFlags.None)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				result.X++;
				result.Width--;
			}
			if ((A_3 & BorderFlags.Top) != BorderFlags.None)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				result.Y++;
				result.Height--;
			}
			if ((A_3 & BorderFlags.Bottom) != BorderFlags.None)
			{
				A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				result.Height--;
			}
			if ((A_3 & BorderFlags.Right) != BorderFlags.None)
			{
				A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				result.Width--;
			}
			return result;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000182EC File Offset: 0x000164EC
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000183A0 File Offset: 0x000165A0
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
	}
}
