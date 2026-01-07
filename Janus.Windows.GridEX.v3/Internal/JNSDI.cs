using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000021 RID: 33
	internal class JNSDI
	{
		// Token: 0x0600083B RID: 2107 RVA: 0x00044CC4 File Offset: 0x00042EC4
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

		// Token: 0x0600083C RID: 2108 RVA: 0x00044CF8 File Offset: 0x00042EF8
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

		// Token: 0x0600083D RID: 2109 RVA: 0x00044D2C File Offset: 0x00042F2C
		internal static VisualStyle a(VisualStyle A_0)
		{
			switch (A_0)
			{
			case VisualStyle.Office2003:
				return VisualStyle.Office2003;
			case VisualStyle.VS2005:
				return VisualStyle.VS2005;
			case VisualStyle.Office2007:
				return VisualStyle.Office2007;
			default:
				return VisualStyle.Standard;
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00044D58 File Offset: 0x00042F58
		internal static VisualStyle a(VisualStyle A_0)
		{
			switch (A_0)
			{
			case VisualStyle.Office2003:
				return VisualStyle.Office2003;
			case VisualStyle.VS2005:
				return VisualStyle.VS2005;
			case VisualStyle.Office2007:
				return VisualStyle.Office2007;
			default:
				return VisualStyle.Standard;
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00044D84 File Offset: 0x00042F84
		internal static bool a(PropertyDescriptor A_0)
		{
			return (typeof(IList).IsAssignableFrom(A_0.PropertyType) || typeof(IListSource).IsAssignableFrom(A_0.PropertyType)) && A_0.PropertyType != typeof(byte[]);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00044DD8 File Offset: 0x00042FD8
		internal static bool a(string A_0)
		{
			string text = global::a.a("ᒬᒾᒻᒻᒮᒷᒬᓂ");
			string text2 = global::a.a("ᒹᒮᒻᒬᒮᒷᒽ");
			string text3 = global::a.a("ᒰᒮᒷᒮᒻᒪᒵ");
			string text4 = global::a.a("ᒷᒾᒶᒫᒮᒻ");
			A_0 = A_0.ToUpper();
			if (A_0.StartsWith(text))
			{
				if (A_0 == text)
				{
					return true;
				}
				A_0 = A_0.Substring(text.Length);
			}
			else if (A_0.StartsWith(text2))
			{
				if (A_0 == text2)
				{
					return true;
				}
				A_0 = A_0.Substring(text2.Length);
			}
			else if (A_0.StartsWith(text3))
			{
				if (A_0 == text3)
				{
					return true;
				}
				A_0 = A_0.Substring(text3.Length);
			}
			else
			{
				if (!A_0.StartsWith(text4))
				{
					return false;
				}
				if (A_0 == text4)
				{
					return true;
				}
				A_0 = A_0.Substring(text4.Length);
			}
			bool result;
			try
			{
				int.Parse(A_0);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00044ED0 File Offset: 0x000430D0
		internal static Control a(Control A_0)
		{
			if (A_0 != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					Control nextControl = A_0.Parent.GetNextControl(A_0, false);
					while (nextControl != A_0)
					{
						if (nextControl == null)
						{
							nextControl = nextControl.Parent.GetNextControl(null, false);
							if (nextControl == null)
							{
								break;
							}
						}
						nextControl = nextControl.Parent.GetNextControl(nextControl, false);
						if (nextControl.CanSelect)
						{
							break;
						}
					}
					return nextControl;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			return null;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00044F48 File Offset: 0x00043148
		internal static CultureInfo a()
		{
			return Application.CurrentCulture;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00044F4F File Offset: 0x0004314F
		private JNSDI()
		{
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00044F58 File Offset: 0x00043158
		internal static Image a(Image A_0, Color A_1)
		{
			if (A_0 == null)
			{
				return null;
			}
			Image result;
			try
			{
				Rectangle rectangle = new Rectangle(0, 0, A_0.Width, A_0.Height);
				Bitmap bitmap = new Bitmap(A_0.Width, A_0.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
				Brush brush = new SolidBrush(A_1);
				graphics.FillRectangle(brush, rectangle);
				graphics.DrawImage(A_0, rectangle, rectangle, GraphicsUnit.Pixel);
				brush.Dispose();
				graphics.Dispose();
				result = bitmap;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00044FE4 File Offset: 0x000431E4
		internal static string a(object A_0)
		{
			if (A_0 == null)
			{
				return string.Empty;
			}
			return A_0.ToString();
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00044FF8 File Offset: 0x000431F8
		internal static object a(object A_0, Type A_1)
		{
			object[] customAttributes = A_1.GetCustomAttributes(typeof(TypeConverterAttribute), false);
			if (A_0 != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
				Type type = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
				TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type, false);
				if (typeConverter.CanConvertFrom(A_0.GetType()))
				{
					return typeConverter.ConvertFrom(null, Application.CurrentCulture, A_0);
				}
			}
			return null;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00045068 File Offset: 0x00043268
		internal static object a(string A_0, Type A_1, CultureInfo A_2)
		{
			if (A_1.IsEnum)
			{
				try
				{
					return Enum.Parse(A_1, A_0, true);
				}
				catch
				{
				}
			}
			if (!A_1.IsGenericType || A_1.GetGenericTypeDefinition() != typeof(Nullable<>))
			{
				switch (Type.GetTypeCode(A_1))
				{
				case TypeCode.Object:
				{
					if (A_1 == typeof(TimeSpan))
					{
						return TimeSpan.Parse(A_0);
					}
					if (A_1 == typeof(Guid))
					{
						return new Guid(A_0);
					}
					object obj = JNSDI.a(A_0, A_1);
					if (obj != null)
					{
						return obj;
					}
					return A_0;
				}
				case TypeCode.Boolean:
					if (string.Compare(A_0, bool.TrueString, true, A_2) == 0)
					{
						return true;
					}
					if (string.Compare(A_0, bool.FalseString, true, A_2) == 0)
					{
						return false;
					}
					throw new InvalidCastException();
				case TypeCode.Int16:
					return short.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.UInt16:
					return ushort.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.Int32:
					return int.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.UInt32:
					return uint.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.Int64:
					return long.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.UInt64:
					return ulong.Parse(A_0, NumberStyles.Integer, Application.CurrentCulture.NumberFormat);
				case TypeCode.Single:
					return float.Parse(A_0, NumberStyles.Float, Application.CurrentCulture.NumberFormat);
				case TypeCode.Double:
					return double.Parse(A_0, NumberStyles.Float, Application.CurrentCulture.NumberFormat);
				case TypeCode.Decimal:
					return decimal.Parse(A_0, NumberStyles.Currency, Application.CurrentCulture.NumberFormat);
				case TypeCode.DateTime:
					return DateTime.Parse(A_0, Application.CurrentCulture.DateTimeFormat, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
				}
				return Convert.ChangeType(A_0, A_1);
			}
			Type[] genericArguments = A_1.GetGenericArguments();
			if (genericArguments.Length == 1)
			{
				Type a_ = genericArguments[0];
				return JNSDI.a(A_0, a_, A_2);
			}
			return new InvalidCastException();
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x000452A0 File Offset: 0x000434A0
		private static object a(string A_0, Type A_1)
		{
			object[] customAttributes = A_1.GetCustomAttributes(typeof(TypeConverterAttribute), false);
			if (customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
				Type type = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
				TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type, false);
				if (typeConverter.CanConvertFrom(typeof(string)))
				{
					return typeConverter.ConvertFrom(null, Application.CurrentCulture, A_0);
				}
			}
			return null;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00045311 File Offset: 0x00043511
		public static Bitmap a(Bitmap A_0, Color A_1)
		{
			A_0.MakeTransparent(A_1);
			return A_0;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0004531C File Offset: 0x0004351C
		public static Cursor a(string A_0)
		{
			Stream manifestResourceStream = typeof(GridEX).Assembly.GetManifestResourceStream(typeof(GridEX), A_0);
			Cursor result = new Cursor(manifestResourceStream);
			manifestResourceStream.Close();
			return result;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00045359 File Offset: 0x00043559
		public static Image a(string A_0)
		{
			return new Icon(typeof(GridEX), A_0).ToBitmap();
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00045370 File Offset: 0x00043570
		public static Cursor a()
		{
			if (JNSDI.a == null)
			{
				JNSDI.a = JNSDI.a(global::a.a("ᒪᓛᓛᓘᓠᒗᓌᓞᓛ"));
			}
			return JNSDI.a;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00045398 File Offset: 0x00043598
		public static Color a(Color A_0, Color A_1, float A_2)
		{
			int red = (int)((float)A_0.R * A_2 + (float)A_1.R * (1f - A_2));
			int green = (int)((float)A_0.G * A_2 + (float)A_1.G * (1f - A_2));
			int blue = (int)((float)A_0.B * A_2 + (float)A_1.B * (1f - A_2));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00045404 File Offset: 0x00043604
		public static MouseEventArgs a(Control A_0, Control A_1, MouseEventArgs A_2)
		{
			Point p = new Point(A_2.X, A_2.Y);
			p = A_0.PointToScreen(p);
			p = A_1.PointToClient(p);
			return new MouseEventArgs(A_2.Button, A_2.Clicks, p.X, p.Y, A_2.Delta);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0004545C File Offset: 0x0004365C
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

		// Token: 0x06000850 RID: 2128 RVA: 0x0004548C File Offset: 0x0004368C
		public static RowType a(double A_0)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00045493 File Offset: 0x00043693
		public static bool a(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000454A8 File Offset: 0x000436A8
		public static bool b(object A_0)
		{
			bool result;
			try
			{
				if (A_0 == null)
				{
					result = false;
				}
				else if (A_0 == DBNull.Value)
				{
					result = false;
				}
				else if (A_0 is string)
				{
					result = false;
				}
				else
				{
					Convert.ToDouble(A_0);
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000454F8 File Offset: 0x000436F8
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

		// Token: 0x06000854 RID: 2132 RVA: 0x00045550 File Offset: 0x00043750
		public static Brush a(Color A_0, Color A_1, Rectangle A_2, BackgroundGradientMode A_3, int A_4, AlphaMode A_5)
		{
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

		// Token: 0x06000855 RID: 2133 RVA: 0x000455F8 File Offset: 0x000437F8
		public static void a(Graphics A_0, Image A_1, BackgroundImageDrawMode A_2, Rectangle A_3, Rectangle A_4, int A_5, AlphaMode A_6)
		{
			if (A_1 == null)
			{
				return;
			}
			switch (A_2)
			{
			case BackgroundImageDrawMode.Empty:
			case BackgroundImageDrawMode.Tile:
			{
				Brush brush = new TextureBrush(A_1, WrapMode.Tile);
				A_0.FillRectangle(brush, A_3);
				brush.Dispose();
				return;
			}
			case BackgroundImageDrawMode.None:
				break;
			case BackgroundImageDrawMode.Center:
			{
				int x = A_3.X + (A_3.Width - A_1.Width) / 2;
				int y = A_3.Y + (A_3.Height - A_1.Height) / 2;
				A_0.DrawImage(A_1, new Rectangle(x, y, A_1.Width, A_1.Height), new Rectangle(0, 0, A_1.Width, A_1.Height), GraphicsUnit.Pixel);
				break;
			}
			case BackgroundImageDrawMode.Stretch:
				A_0.DrawImage(A_1, A_3, new Rectangle(0, 0, A_1.Width, A_1.Height), GraphicsUnit.Pixel);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x000456BC File Offset: 0x000438BC
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, ImageHorizontalAlignment A_3, string A_4, JNSCC A_5, Font A_6, bool A_7)
		{
			switch (A_3)
			{
			case ImageHorizontalAlignment.Center:
				return A_2.Left + (A_2.Width - A_1.Width) / 2;
			case ImageHorizontalAlignment.Near:
				if (A_7)
				{
					return A_2.Right - A_1.Width;
				}
				return A_2.Left;
			case ImageHorizontalAlignment.Far:
				if (A_7)
				{
					return A_2.Left;
				}
				return A_2.Right - A_1.Width;
			case ImageHorizontalAlignment.AfterText:
				if (!A_5.b())
				{
					if (!JNSDI.b(A_4))
					{
						A_4 = JNSDI.a(A_4);
					}
					int num = (int)A_5.a(A_0, A_4, A_6, 0).Width + 2;
					if (A_7)
					{
						A_2.X = A_2.Right - num;
						A_2.Width = num;
						return A_2.Right - A_1.Width;
					}
					if (A_5.a() == StringAlignment.Far)
					{
						A_2.X = A_2.Right - num - A_1.Width;
						A_2.Width = num;
						return A_2.Right;
					}
					if (num < A_2.Width)
					{
						A_2.Width = num;
					}
					return A_2.Right;
				}
				else
				{
					if (A_7)
					{
						A_2.X += A_1.Width + 2;
						A_2.Width -= A_1.Width + 2;
						return A_2.X;
					}
					A_2.Width -= A_1.Width + 2;
					return A_2.Right + 2;
				}
				break;
			}
			if (A_7)
			{
				A_2.Width -= A_1.Width + 2;
				return A_2.Right + 2;
			}
			int x = A_2.X;
			A_2.X += A_1.Width + 2;
			A_2.Width -= A_1.Width + 2;
			return x;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0004588C File Offset: 0x00043A8C
		public static int a(Graphics A_0, Size A_1, ref Rectangle A_2, ImageVerticalAlignment A_3, string A_4, JNSCC A_5, Font A_6, bool A_7)
		{
			switch (A_3)
			{
			case ImageVerticalAlignment.Near:
				return A_2.Top;
			case ImageVerticalAlignment.Far:
				return A_2.Bottom - A_1.Height;
			case ImageVerticalAlignment.TopOfText:
			{
				int top = A_2.Top;
				A_2.Y += A_1.Height + 2;
				A_2.Height -= A_1.Height + 2;
				return top;
			}
			case ImageVerticalAlignment.BottomOfText:
			{
				if (!JNSDI.b(A_4))
				{
					A_4 = JNSDI.a(A_4);
				}
				int height = (int)A_5.a(A_0, A_4, A_6, A_2.Width).Height;
				A_2.Height = height;
				return A_2.Bottom;
			}
			default:
				return A_2.Top + (A_2.Height - A_1.Height) / 2;
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00045958 File Offset: 0x00043B58
		public static void a(Graphics A_0, Brush A_1, string A_2, Image A_3, Rectangle A_4, ImageHorizontalAlignment A_5, ImageVerticalAlignment A_6, JNSCC A_7, Font A_8, bool A_9, int A_10, ImageList A_11, bool A_12)
		{
			if (!A_4.IsEmpty)
			{
				Region region = new Region(A_4);
				Region clip = A_0.Clip;
				if (clip != null)
				{
					region.Intersect(clip.Clone());
				}
				A_0.Clip = region;
				if (A_12 && A_3 == null && A_11 != null && A_10 >= 0 && A_10 < A_11.Images.Count)
				{
					A_3 = A_11.Images[A_10];
				}
				if (!JNSDI.b(A_2))
				{
					A_2 = JNSDI.a(A_2);
				}
				if (A_3 != null || (A_11 != null && A_10 >= 0 && A_10 < A_11.Images.Count))
				{
					Point location = A_4.Location;
					Size a_ = Size.Empty;
					if (A_3 != null)
					{
						a_ = A_3.Size;
					}
					else if (A_11 != null)
					{
						a_ = A_11.ImageSize;
					}
					location.X = JNSDI.a(A_0, a_, ref A_4, A_5, A_2, A_7, A_8, A_9);
					location.Y = JNSDI.a(A_0, a_, ref A_4, A_6, A_2, A_7, A_8, A_9);
					if (A_3 != null)
					{
						A_0.DrawImage(A_3, location.X, location.Y, A_3.Width, A_3.Height);
					}
					else if (A_11 != null && A_10 >= 0 && A_10 < A_11.Images.Count)
					{
						A_3 = A_11.Images[A_10];
						A_0.DrawImage(A_3, location.X, location.Y, A_3.Width, A_3.Height);
					}
					if (A_2 != global::a.a("") && A_1 != null)
					{
						A_7.a(A_0, A_2, A_4, A_8, A_1);
					}
				}
				else if (A_1 != null && A_2 != global::a.a(""))
				{
					A_7.a(A_0, A_2, A_4, A_8, A_1);
				}
				A_0.Clip = clip;
				region.Dispose();
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00045B1C File Offset: 0x00043D1C
		public static Size a(Graphics A_0, GridEXColumn A_1, string A_2, Image A_3, Rectangle A_4, ImageHorizontalAlignment A_5, ImageVerticalAlignment A_6, JNSCC A_7, Font A_8, bool A_9)
		{
			if (!JNSDI.b(A_2))
			{
				A_2 = JNSDI.a(A_2);
			}
			Size result = Size.Empty;
			if (!A_4.IsEmpty)
			{
				if (A_3 != null)
				{
					Point location = A_4.Location;
					location.X = JNSDI.a(A_0, A_3.Size, ref A_4, A_5, A_2, A_7, A_8, A_9);
					location.Y = JNSDI.a(A_0, A_3.Size, ref A_4, A_6, A_2, A_7, A_8, A_9);
					if (A_2 != global::a.a(""))
					{
						if (A_1 == null || A_1.WordWrap)
						{
							result = A_7.a(A_0, A_2, A_8, A_4.Width).ToSize();
						}
						else
						{
							result = A_7.a(A_0, A_2, A_8, 0).ToSize();
						}
					}
					if (A_5 == ImageHorizontalAlignment.Empty || A_5 == ImageHorizontalAlignment.BeforeText || A_5 == ImageHorizontalAlignment.AfterText)
					{
						result.Width += A_3.Width + 2;
					}
				}
				else if (A_2 != global::a.a(""))
				{
					if (A_1 == null || A_1.WordWrap)
					{
						result = A_7.a(A_0, A_2, A_8, A_4.Width).ToSize();
					}
					else
					{
						result = A_7.a(A_0, A_2, A_8, 0).ToSize();
					}
				}
			}
			result.Width += 3;
			result.Height += 2;
			return result;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00045C7C File Offset: 0x00043E7C
		public static Pen a(Color A_0, Color A_1)
		{
			Brush brush = new HatchBrush(HatchStyle.Percent50, A_0, A_1);
			Pen result = new Pen(brush, 1f);
			brush.Dispose();
			return result;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00045CA8 File Offset: 0x00043EA8
		internal static int a(object A_0, object A_1, IComparer A_2, bool A_3)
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
						result = string.Compare((string)A_0, (string)A_1, A_3, JNSDI.a());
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
								}
								else
								{
									result = 1;
								}
							}
							else if (A_0 == A_1)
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

		// Token: 0x0600085C RID: 2140 RVA: 0x00045D64 File Offset: 0x00043F64
		internal static int b(object A_0, object A_1, IComparer A_2, bool A_3)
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
						result = string.Compare((string)A_0, (string)A_1, A_3, JNSDI.a());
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
									goto IL_111;
								}
								if (!typeof(IConvertible).IsAssignableFrom(A_1.GetType()))
								{
									if (A_0 is string)
									{
										result = string.Compare((string)A_0, A_1.ToString(), A_3, JNSDI.a());
										goto IL_111;
									}
									result = 1;
									goto IL_111;
								}
								else
								{
									try
									{
										object obj = Convert.ChangeType(A_1, A_0.GetType());
										result = ((IComparable)A_0).CompareTo(obj);
										goto IL_111;
									}
									catch
									{
										result = 1;
										goto IL_111;
									}
								}
							}
							if (A_0 == A_1)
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
				IL_111:;
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00045EA8 File Offset: 0x000440A8
		public static bool a(object A_0, object A_1, bool A_2)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			if (A_2)
			{
				A_0 = ((string)A_0).ToUpper();
				A_1 = ((string)A_1).ToUpper();
			}
			int num = ((string)A_0).IndexOf((string)A_1);
			return num > -1;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00045F00 File Offset: 0x00044100
		public static bool b(object A_0, object A_1, bool A_2)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			if (A_2)
			{
				A_0 = ((string)A_0).ToUpper();
				A_1 = ((string)A_1).ToUpper();
			}
			return ((string)A_0).EndsWith((string)A_1);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00045F50 File Offset: 0x00044150
		public static bool c(object A_0, object A_1, bool A_2)
		{
			if (!(A_0 is string) || !(A_1 is string))
			{
				return false;
			}
			if (A_2)
			{
				A_0 = ((string)A_0).ToUpper();
				A_1 = ((string)A_1).ToUpper();
			}
			return ((string)A_0).StartsWith((string)A_1);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00045FA0 File Offset: 0x000441A0
		public static StringAlignment a(TextAlignment A_0)
		{
			switch (A_0)
			{
			case TextAlignment.Center:
				return StringAlignment.Center;
			case TextAlignment.Far:
				return StringAlignment.Far;
			default:
				return StringAlignment.Near;
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00045FC8 File Offset: 0x000441C8
		public static StringAlignment b(TextAlignment A_0)
		{
			switch (A_0)
			{
			case TextAlignment.Near:
				return StringAlignment.Near;
			case TextAlignment.Far:
				return StringAlignment.Far;
			}
			return StringAlignment.Center;
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00045FF4 File Offset: 0x000441F4
		public static JNSCC a(GridEXFormatStyle A_0, bool A_1)
		{
			JNSCC jnscc = new JNSCC(A_1);
			if (A_0 != null)
			{
				jnscc.a(JNSDI.a(A_0.TextAlignment));
			}
			else
			{
				jnscc.a(StringAlignment.Near);
			}
			jnscc.a(StringTrimming.EllipsisCharacter);
			if (A_0 != null)
			{
				jnscc.b(JNSDI.b(A_0.LineAlignment));
			}
			else
			{
				jnscc.b(StringAlignment.Center);
			}
			return jnscc;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0004604C File Offset: 0x0004424C
		public static Rectangle a(Graphics A_0, Pen A_1, Rectangle A_2)
		{
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
			A_0.DrawLine(A_1, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_0.DrawLine(A_1, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Inflate(-1, -1);
			return A_2;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00046100 File Offset: 0x00044300
		internal static Rectangle a(Graphics A_0, Rectangle A_1, BorderFlags A_2, Pen A_3, bool A_4)
		{
			int num = A_1.Left;
			int num2 = A_1.Top;
			int num3 = A_1.Width;
			int num4 = A_1.Height;
			if ((A_2 & BorderFlags.Top) != BorderFlags.None)
			{
				A_0.DrawLine(A_3, A_1.Left, A_1.Top, A_1.Right - 1, A_1.Top);
				num2++;
				num4--;
			}
			if ((A_2 & BorderFlags.Bottom) != BorderFlags.None)
			{
				A_0.DrawLine(A_3, A_1.Right - 1, A_1.Bottom - 1, A_1.Left, A_1.Bottom - 1);
				num4--;
			}
			if (A_4)
			{
				if ((A_2 & BorderFlags.Left) != BorderFlags.None)
				{
					A_0.DrawLine(A_3, A_1.Right - 1, A_1.Top, A_1.Right - 1, A_1.Bottom - 1);
					num3--;
				}
				if ((A_2 & BorderFlags.Right) != BorderFlags.None)
				{
					A_0.DrawLine(A_3, A_1.Left, A_1.Top, A_1.Left, A_1.Bottom - 1);
					num++;
					num3--;
				}
			}
			else
			{
				if ((A_2 & BorderFlags.Left) != BorderFlags.None)
				{
					A_0.DrawLine(A_3, A_1.Left, A_1.Top, A_1.Left, A_1.Bottom - 1);
					num++;
					num3--;
				}
				if ((A_2 & BorderFlags.Right) != BorderFlags.None)
				{
					A_0.DrawLine(A_3, A_1.Right - 1, A_1.Top, A_1.Right - 1, A_1.Bottom - 1);
					num3--;
				}
			}
			return new Rectangle(num, num2, num3, num4);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0004626C File Offset: 0x0004446C
		public static Rectangle a(Graphics A_0, ControlStyle A_1, Rectangle A_2, BorderStyle A_3)
		{
			if (A_1 == null || A_3 == BorderStyle.None)
			{
				return A_2;
			}
			Pen pen = null;
			if (A_3 == BorderStyle.Flat)
			{
				return JNSDI.a(A_0, A_1.a(), A_2);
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

		// Token: 0x06000866 RID: 2150 RVA: 0x00046478 File Offset: 0x00044678
		public static void a(Graphics A_0, Rectangle A_1, Pen A_2, int A_3)
		{
			A_1.Inflate(-1, 0);
			int num = A_1.Width / 2;
			if (num % 2 == 0)
			{
				num--;
			}
			Point point;
			Point pt;
			if (A_3 == -1)
			{
				point = new Point(A_1.Left + num, A_1.Top + 2 * A_1.Height / 3 - 1);
				pt = point;
				pt.Offset(1, 0);
				for (int i = 0; i < A_1.Width / 3; i++)
				{
					A_0.DrawLine(A_2, point, pt);
					point.Offset(-1, -1);
					pt.Offset(1, -1);
				}
				return;
			}
			point = new Point(A_1.Left + num, A_1.Top + A_1.Height / 3 + 1);
			pt = point;
			pt.Offset(1, 0);
			for (int i = A_1.Width / 3; i > 0; i--)
			{
				A_0.DrawLine(A_2, point, pt);
				point.Offset(-1, 1);
				pt.Offset(1, 1);
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0004656A File Offset: 0x0004476A
		public static int a(float A_0)
		{
			return (int)Math.Round((double)A_0, 0);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00046578 File Offset: 0x00044778
		public static int a(Graphics A_0, Font A_1, string A_2, JNSCC A_3, int A_4, int A_5, int A_6)
		{
			if (!JNSDI.b(A_2))
			{
				A_2 = JNSDI.a(A_2);
			}
			if (A_1 == null)
			{
				return 0;
			}
			int num = JNSDI.a(A_1.GetHeight(A_0)) + 1;
			int num2;
			if (A_2.Length > 0)
			{
				num2 = JNSDI.a(A_3.a(A_0, A_2, A_1, A_4).Height);
			}
			else
			{
				num2 = num;
			}
			if (A_5 > 0 && num2 < A_5 * num)
			{
				num2 = A_5 * num;
			}
			if (A_6 > 0 && num2 > A_6 * num)
			{
				num2 = A_6 * num;
			}
			return num2 + 4;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000465F6 File Offset: 0x000447F6
		public static int a(object A_0, object A_1)
		{
			if (A_0 == null)
			{
				if (A_1 == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (A_1 == null)
				{
					return 1;
				}
				if (A_0 is DateTime && A_1 is DateTime)
				{
					return DateTime.Compare((DateTime)A_0, (DateTime)A_1);
				}
				return 0;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0004662A File Offset: 0x0004482A
		public static bool a(GridEXFormatStyle A_0)
		{
			return A_0 != null && A_0.a != null;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00046640 File Offset: 0x00044840
		public static string a(GridEX A_0, object A_1)
		{
			string text = global::a.a("");
			if (A_1 is GridEXDropDown)
			{
				GridEXDropDown gridEXDropDown = (GridEXDropDown)A_1;
				if (gridEXDropDown.DropDownCollection == null)
				{
					text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒵᓒᓜᓝ");
				}
				else
				{
					text = global::a.a("ᓄ") + gridEXDropDown.DropDownCollection.IndexOf(gridEXDropDown) + global::a.a("ᓆ");
					if (gridEXDropDown.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXDropDown.Key + global::a.a("ᒐ");
					}
				}
			}
			else if (A_1 is GridEX)
			{
				GridEX gridEX = (GridEX)A_1;
				text = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ");
				if (gridEX.Site != null)
				{
					text = text + global::a.a("ᒉᒑ") + gridEX.Site.Name + global::a.a("ᒒ");
				}
			}
			else if (A_1 is GridEXTable)
			{
				GridEXTable gridEXTable = (GridEXTable)A_1;
				if (gridEXTable.GridEX != null && gridEXTable.GridEX.RootTable == gridEXTable)
				{
					text = global::a.a("ᒻᓘᓘᓝᒽᓊᓋᓕᓎ");
					if (gridEXTable.Key != null && gridEXTable.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉ") + gridEXTable.Key;
					}
				}
				else
				{
					text = global::a.a("ᒐ") + gridEXTable.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is GridEXColumnCollection)
			{
				text = global::a.a("ᒬᓘᓕᓞᓖᓗᓜ");
			}
			else if (A_1 is GridEXStoredFilterCollection)
			{
				text = global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ");
			}
			else if (A_1 is GridEXColumn)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)A_1;
				text = global::a.a("ᓄ") + gridEXColumn.Index + global::a.a("ᓆ");
				if (gridEXColumn.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXColumn.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is GridEXGroupHeaderTotalCollection)
			{
				text = global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ");
			}
			else if (A_1 is GridEXGroupHeaderTotal)
			{
				GridEXGroupHeaderTotal gridEXGroupHeaderTotal = (GridEXGroupHeaderTotal)A_1;
				text = global::a.a("ᓄ") + gridEXGroupHeaderTotal.a().IndexOf(gridEXGroupHeaderTotal) + global::a.a("ᓆ");
				if (gridEXGroupHeaderTotal.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXGroupHeaderTotal.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is GridEXColumnSetCollection)
			{
				text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ");
			}
			else if (A_1 is GridEXColumnSet)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)A_1;
				text = global::a.a("ᓄ") + gridEXColumnSet.Index + global::a.a("ᓆ");
				if (gridEXColumnSet.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXColumnSet.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is GridEXFormatConditionCollection)
			{
				text = global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ");
			}
			else if (A_1 is GridEXFormatCondition)
			{
				GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)A_1;
				text = global::a.a("ᓄ") + gridEXFormatCondition.Index + global::a.a("ᓆ");
				if (gridEXFormatCondition.Key.Length > 0)
				{
					text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXFormatCondition.Key + global::a.a("ᒐ");
				}
			}
			else if (A_1 is GridEXSortKeyCollection)
			{
				text = global::a.a("ᒼᓘᓛᓝᒴᓎᓢᓜ");
			}
			else if (A_1 is GridEXSortKey)
			{
				GridEXSortKey gridEXSortKey = (GridEXSortKey)A_1;
				text = global::a.a("ᓄ") + gridEXSortKey.Index + global::a.a("ᓆ");
				if (gridEXSortKey.Column != null)
				{
					if (gridEXSortKey.Column.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXSortKey.Column.Key + global::a.a("ᒐ");
					}
					else
					{
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							global::a.a("ᒉᒖᒉᒬᓘᓕᓞᓖᓗᓄ"),
							gridEXSortKey.Column.Index,
							global::a.a("ᓆ")
						});
					}
				}
			}
			else if (A_1 is GridEXGroupCollection)
			{
				text = global::a.a("ᒰᓛᓘᓞᓙᓜ");
			}
			else if (A_1 is GridEXGroup)
			{
				GridEXGroup gridEXGroup = (GridEXGroup)A_1;
				text = global::a.a("ᓄ") + gridEXGroup.Index + global::a.a("ᓆ");
				if (gridEXGroup.Column != null)
				{
					if (gridEXGroup.Column.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXGroup.Column.Key + global::a.a("ᒐ");
					}
					else
					{
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							global::a.a("ᒉᒖᒉᒬᓘᓕᓞᓖᓗᓄ"),
							gridEXGroup.Column.Index,
							global::a.a("ᓆ")
						});
					}
				}
			}
			else if (A_1 is GridEXChildTableCollection)
			{
				text = global::a.a("ᒬᓑᓒᓕᓍᒽᓊᓋᓕᓎᓜ");
			}
			else if (A_1 is GridEXFormatStyleCollection)
			{
				text = global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓜ");
			}
			else if (A_1 is GridEXFormatStyle)
			{
				GridEXFormatStyle gridEXFormatStyle = (GridEXFormatStyle)A_1;
				if (gridEXFormatStyle.a() == A_0)
				{
					text = gridEXFormatStyle.PredefinedStyle.ToString();
				}
				else if (gridEXFormatStyle.a() is GridEXFormatStyleCollection)
				{
					text = global::a.a("ᓄ") + ((GridEXFormatStyleCollection)gridEXFormatStyle.a()).IndexOf(gridEXFormatStyle) + global::a.a("ᓆ");
					if (gridEXFormatStyle.Key.Length > 0)
					{
						text = text + global::a.a("ᒉᒖᒉᒐ") + gridEXFormatStyle.Key + global::a.a("ᒐ");
					}
					else
					{
						text += global::a.a("ᒉᓤᒰᓛᓒᓍᒮᓁᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓦ");
					}
				}
			}
			else if (A_1 is GridEXDropDownCollection)
			{
				text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᓜ");
			}
			else if (A_1 is GridEXCustomGroupCollection)
			{
				text = global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᓜ");
			}
			return text;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00046CED File Offset: 0x00044EED
		internal static bool b(string A_0)
		{
			return A_0 != null && A_0.Length < 65536;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00046D01 File Offset: 0x00044F01
		internal static string a(string A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			return A_0.Substring(0, 65535);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00046D14 File Offset: 0x00044F14
		internal static Control b(Control A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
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

		// Token: 0x0600086F RID: 2159 RVA: 0x00046D54 File Offset: 0x00044F54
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

		// Token: 0x06000870 RID: 2160 RVA: 0x00046D90 File Offset: 0x00044F90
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

		// Token: 0x06000871 RID: 2161 RVA: 0x00046DCC File Offset: 0x00044FCC
		internal static IJanusContainer a(Control A_0)
		{
			A_0 = JNSDI.b(A_0);
			while (A_0 != null && !(A_0 is IJanusContainer))
			{
				A_0 = JNSDI.b(A_0);
			}
			return (IJanusContainer)A_0;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00046DF4 File Offset: 0x00044FF4
		internal static GridEXLicenseProvider.a a(object A_0)
		{
			if (JNSDI.a)
			{
				return null;
			}
			if (LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Runtime)
			{
				lock (typeof(LicenseManager))
				{
					LicenseContext currentContext = LicenseManager.CurrentContext;
					try
					{
						LicenseManager.CurrentContext = new JNSBZ();
						LicenseManager.LockContext(JNSDI.a);
						GridEXLicenseProvider.a a = (GridEXLicenseProvider.a)LicenseManager.Validate(A_0.GetType(), A_0);
						if (a != null)
						{
							JNSDI.a = true;
						}
						return a;
					}
					finally
					{
						LicenseManager.UnlockContext(JNSDI.a);
						LicenseManager.CurrentContext = currentContext;
					}
				}
			}
			return (GridEXLicenseProvider.a)LicenseManager.Validate(A_0.GetType(), A_0);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00046EA8 File Offset: 0x000450A8
		public static void a(Control A_0, Point A_1, Point A_2, Color A_3)
		{
			Rectangle a_ = Rectangle.Empty;
			if (A_1.X == A_2.X)
			{
				a_ = Rectangle.FromLTRB(A_1.X, A_1.Y, A_1.X + 1, A_2.Y);
			}
			else if (A_1.Y == A_2.Y)
			{
				a_ = Rectangle.FromLTRB(A_1.X, A_1.Y, A_1.X + 1, A_2.Y);
			}
			if (!a_.IsEmpty)
			{
				JNSDI.a(A_0, a_, 1, A_3);
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00046F38 File Offset: 0x00045138
		public static void a(Control A_0, Rectangle A_1, int A_2, Color A_3)
		{
			A_1.Location = A_0.PointToClient(A_1.Location);
			IntPtr intPtr = JNSDB.c(A_0.Handle);
			IntPtr intPtr2 = JNSDI.a(A_3);
			IntPtr a_ = JNSDB.b(intPtr, intPtr2);
			JNSDB.a(intPtr, A_1.Left, A_1.Top, A_1.Width, A_1.Height, 5898313U);
			JNSDB.b(intPtr, a_);
			JNSDB.b(intPtr2);
			JNSDB.a(A_0.Handle, intPtr);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00046FB8 File Offset: 0x000451B8
		internal static IntPtr a(Color A_0)
		{
			JNSDB.g g = default(JNSDB.g);
			g.a = 0U;
			g.b = (uint)ColorTranslator.ToWin32(Color.White);
			return JNSDB.a(ref g);
		}

		// Token: 0x040002CD RID: 717
		internal const int _Deleted;

		// Token: 0x040002CE RID: 718
		public const string _Deleted;

		// Token: 0x040002CF RID: 719
		private static Cursor a;

		// Token: 0x040002D0 RID: 720
		public static DateTime a = new DateTime(2002, 7, 31);

		// Token: 0x040002D1 RID: 721
		private static readonly object a = new object();

		// Token: 0x040002D2 RID: 722
		private static bool a;
	}
}
