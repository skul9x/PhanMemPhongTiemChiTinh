using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS038;

namespace Aspose.Words.NS014
{
	// Token: 0x020001DD RID: 477
	internal class c0002a0
	{
		// Token: 0x06001207 RID: 4615 RVA: 0x000443F0 File Offset: 0x000425F0
		internal static ImageType m000882(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f00078f:
				return ImageType.Unknown;
			case enum0002b8.f000b99:
				return ImageType.Emf;
			case enum0002b8.f000741:
				return ImageType.Wmf;
			case enum0002b8.f000b9a:
				return ImageType.Pict;
			case enum0002b8.f000b9c:
				return ImageType.Jpeg;
			case enum0002b8.f000b9b:
				return ImageType.Png;
			case enum0002b8.f000b9e:
				return ImageType.Bmp;
			default:
				return ImageType.Unknown;
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00044434 File Offset: 0x00042634
		internal static void m000883(Image p0, Stream p1)
		{
			switch (c0001c1.m00060c(p0.RawFormat))
			{
			case enum0002b8.f000b99:
			case enum0002b8.f000741:
				c0001c1.m000630((Metafile)p0, p1);
				return;
			case enum0002b8.f000b9c:
			case enum0002b8.f000b9b:
				p0.Save(p1, p0.RawFormat);
				return;
			}
			p0.Save(p1, ImageFormat.Png);
		}
	}
}
