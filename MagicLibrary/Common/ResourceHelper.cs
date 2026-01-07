using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Crownwood.Magic.Common
{
	// Token: 0x0200001A RID: 26
	public class ResourceHelper
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00004B7C File Offset: 0x00003B7C
		public static Cursor LoadCursor(Type assemblyType, string cursorName)
		{
			Assembly assembly = Assembly.GetAssembly(assemblyType);
			Stream manifestResourceStream = assembly.GetManifestResourceStream(cursorName);
			return new Cursor(manifestResourceStream);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004BA4 File Offset: 0x00003BA4
		public static Icon LoadIcon(Type assemblyType, string iconName)
		{
			Assembly assembly = Assembly.GetAssembly(assemblyType);
			Stream manifestResourceStream = assembly.GetManifestResourceStream(iconName);
			return new Icon(manifestResourceStream);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004BCC File Offset: 0x00003BCC
		public static Icon LoadIcon(Type assemblyType, string iconName, Size iconSize)
		{
			Icon original = ResourceHelper.LoadIcon(assemblyType, iconName);
			return new Icon(original, iconSize);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004BEC File Offset: 0x00003BEC
		public static Bitmap LoadBitmap(Type assemblyType, string imageName)
		{
			return ResourceHelper.LoadBitmap(assemblyType, imageName, false, new Point(0, 0));
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004C0C File Offset: 0x00003C0C
		public static Bitmap LoadBitmap(Type assemblyType, string imageName, Point transparentPixel)
		{
			return ResourceHelper.LoadBitmap(assemblyType, imageName, true, transparentPixel);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004C28 File Offset: 0x00003C28
		public static ImageList LoadBitmapStrip(Type assemblyType, string imageName, Size imageSize)
		{
			return ResourceHelper.LoadBitmapStrip(assemblyType, imageName, imageSize, false, new Point(0, 0));
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004C4C File Offset: 0x00003C4C
		public static ImageList LoadBitmapStrip(Type assemblyType, string imageName, Size imageSize, Point transparentPixel)
		{
			return ResourceHelper.LoadBitmapStrip(assemblyType, imageName, imageSize, true, transparentPixel);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004C68 File Offset: 0x00003C68
		protected static Bitmap LoadBitmap(Type assemblyType, string imageName, bool makeTransparent, Point transparentPixel)
		{
			Assembly assembly = Assembly.GetAssembly(assemblyType);
			Stream manifestResourceStream = assembly.GetManifestResourceStream(imageName);
			Bitmap bitmap = new Bitmap(manifestResourceStream);
			if (makeTransparent)
			{
				Color pixel = bitmap.GetPixel(transparentPixel.X, transparentPixel.Y);
				bitmap.MakeTransparent(pixel);
			}
			return bitmap;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004CB4 File Offset: 0x00003CB4
		protected static ImageList LoadBitmapStrip(Type assemblyType, string imageName, Size imageSize, bool makeTransparent, Point transparentPixel)
		{
			ImageList imageList = new ImageList();
			imageList.ImageSize = imageSize;
			Assembly assembly = Assembly.GetAssembly(assemblyType);
			Stream manifestResourceStream = assembly.GetManifestResourceStream(imageName);
			Bitmap bitmap = new Bitmap(manifestResourceStream);
			if (makeTransparent)
			{
				Color pixel = bitmap.GetPixel(transparentPixel.X, transparentPixel.Y);
				bitmap.MakeTransparent(pixel);
			}
			imageList.Images.AddStrip(bitmap);
			return imageList;
		}
	}
}
