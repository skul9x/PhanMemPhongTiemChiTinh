using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS032;
using Aspose.Words.NS058;

namespace Aspose.Words.NS015
{
	// Token: 0x02000226 RID: 550
	internal class c00013b
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x0004D324 File Offset: 0x0004B524
		private c00013b()
		{
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0004D32C File Offset: 0x0004B52C
		internal static void m00001a(c0000d6 p0, CompositeNode p1, Shape p2)
		{
			p0.p00008f = null;
			c00013b.m0003bd(p0, p2);
			c00013b.m0003be(p0);
			p1.AppendChild(p2);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0004D34C File Offset: 0x0004B54C
		private static void m0003bd(c0000d6 p0, Shape p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (p0001e == "href")
						{
							string p2 = p00008b.p000158;
							if (p2.StartsWith("http:") || p2.StartsWith("https:") || p2.StartsWith("file:"))
							{
								p1.ImageData.SourceFullName = p2;
							}
							else
							{
								byte[] array = c00013b.m0003bf(p0);
								if (array != null)
								{
									p1.ImageData.m000bfb(array);
								}
							}
						}
					}
					else
					{
						p0.p00008f = p00008b.p000158;
					}
				}
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0004D3FC File Offset: 0x0004B5FC
		internal static void m0003be(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("image"))
			{
				string p0001e = p0.p00008b.p0001e3;
				p00008b.m00087d();
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0004D434 File Offset: 0x0004B634
		internal static byte[] m0003bf(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			string text = p00008b.p000158.Replace("./", "");
			text = string.Format("/{0}", text);
			c0000de c0000de = p0.p00008a.m00024d(text);
			if (c0000de == null)
			{
				return null;
			}
			byte[] array = c0000de.p0000a4.ToArray();
			Guid guid = c000522.m000d9c(array);
			if (!p0.p000096.ContainsKey(guid))
			{
				p0.p000096.Add(guid, array);
				return array;
			}
			return (byte[])p0.p000096[guid];
		}
	}
}
