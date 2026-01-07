using System;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000020 RID: 32
	public class ConvertUtil
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00004D40 File Offset: 0x00002F40
		private ConvertUtil()
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00004D48 File Offset: 0x00002F48
		public static double PointToPixel(double points)
		{
			return c00026e.m0007f6(points);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00004D50 File Offset: 0x00002F50
		public static double PointToPixel(double points, double resolution)
		{
			return c00026e.m0007f6(points, resolution);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00004D5C File Offset: 0x00002F5C
		public static double PixelToPoint(double pixels)
		{
			return c00026e.m0007f8(pixels);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00004D64 File Offset: 0x00002F64
		public static double PixelToPoint(double pixels, double resolution)
		{
			return c00026e.m0007f8(pixels, resolution);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00004D70 File Offset: 0x00002F70
		public static int PixelToNewDpi(double pixels, double oldDpi, double newDpi)
		{
			return c00026e.m0007fa(pixels, oldDpi, newDpi);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00004D7C File Offset: 0x00002F7C
		public static double InchToPoint(double inches)
		{
			return c00026e.m0007fb(inches);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00004D84 File Offset: 0x00002F84
		public static double PointToInch(double points)
		{
			return c00026e.m0007fc(points);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00004D8C File Offset: 0x00002F8C
		public static double MillimeterToPoint(double millimeters)
		{
			return c00026e.m0007fd(millimeters);
		}
	}
}
