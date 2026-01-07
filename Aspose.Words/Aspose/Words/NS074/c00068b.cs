using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using Aspose.Words.NS013;

namespace Aspose.Words.NS074
{
	// Token: 0x02000614 RID: 1556
	internal class c00068b
	{
		// Token: 0x06003B77 RID: 15223 RVA: 0x0013D978 File Offset: 0x0013BB78
		static c00068b()
		{
			using (Stream stream = c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Foundation.Resources.HatchMasks.dat"))
			{
				c00068b.f001cbf = new byte[stream.Length];
				stream.Read(c00068b.f001cbf, 0, c00068b.f001cbf.Length);
			}
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x0013D9F0 File Offset: 0x0013BBF0
		internal static byte[] m00122b(HatchBrush p0)
		{
			string key = c00068b.m00122d(p0);
			byte[] array;
			if (c00068b.f001d97.ContainsKey(key))
			{
				array = (byte[])c00068b.f001d97[key];
			}
			else
			{
				array = c00068b.m00122c(p0);
				c00068b.f001d97.Add(key, array);
			}
			return array;
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x0013DA38 File Offset: 0x0013BC38
		private static byte[] m00122c(HatchBrush p0)
		{
			byte[] array = new byte[8];
			Array.Copy(c00068b.f001cbf, (int)(p0.HatchStyle * HatchStyle.Percent20), array, 0, 8);
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (Bitmap bitmap = new Bitmap(c00068b.f001cc0, c00068b.f001cc0))
				{
					for (int i = 0; i < c00068b.f001cc0; i++)
					{
						for (int j = 0; j < c00068b.f001cc0; j++)
						{
							Color color = (((int)array[i] & 128 >> j) > 0) ? p0.ForegroundColor : p0.BackgroundColor;
							bitmap.SetPixel(j, c00068b.f001cc0 - 1 - i, color);
						}
					}
					bitmap.Save(memoryStream, ImageFormat.Png);
					buffer = memoryStream.GetBuffer();
				}
			}
			return buffer;
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x0013DB1C File Offset: 0x0013BD1C
		private static string m00122d(HatchBrush p0)
		{
			return string.Format("{0}{1:X}{2:X}", p0.HatchStyle, p0.BackgroundColor.ToArgb(), p0.ForegroundColor.ToArgb());
		}

		// Token: 0x04002B1F RID: 11039
		private static readonly byte[] f001cbf;

		// Token: 0x04002B20 RID: 11040
		private static readonly Hashtable f001d97 = new Hashtable();

		// Token: 0x04002B21 RID: 11041
		internal static int f001cc0 = 8;
	}
}
