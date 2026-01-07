using System;
using System.Drawing;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.NS074
{
	// Token: 0x02000613 RID: 1555
	internal class c00068a
	{
		// Token: 0x06003B73 RID: 15219 RVA: 0x0013D878 File Offset: 0x0013BA78
		internal static byte[] m001228(Image p0)
		{
			enum0002b8 p = c0001c1.m00060c(p0.RawFormat);
			if (!c00068a.m00122a(p))
			{
				return c00068a.m001229(p0);
			}
			MemoryStream memoryStream = new MemoryStream();
			p0.Save(memoryStream, p0.RawFormat);
			return c0001c3.m000647(memoryStream);
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x0013D8BC File Offset: 0x0013BABC
		internal static byte[] m001228(byte[] p0)
		{
			enum0002b8 p = c0001c1.m000607(p0);
			if (!c00068a.m00122a(p))
			{
				try
				{
					using (Image image = Image.FromStream(new MemoryStream(p0)))
					{
						p0 = c00068a.m001229(image);
					}
				}
				catch
				{
					p0 = c0001c3.m00064a();
				}
			}
			return p0;
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x0013D924 File Offset: 0x0013BB24
		private static byte[] m001229(Image p0)
		{
			MemoryStream memoryStream = new MemoryStream();
			c00014b.m0003e3(p0, memoryStream, 100);
			return c0001c3.m000647(memoryStream);
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x0013D948 File Offset: 0x0013BB48
		private static bool m00122a(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f000b9c:
			case enum0002b8.f000b9b:
			case enum0002b8.f000eaf:
				return true;
			}
			return false;
		}
	}
}
