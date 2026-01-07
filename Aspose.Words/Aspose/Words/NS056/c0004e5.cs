using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;
using Aspose.Words.NS041;
using Aspose.Words.NS055;

namespace Aspose.Words.NS056
{
	// Token: 0x0200046E RID: 1134
	internal class c0004e5
	{
		// Token: 0x06002891 RID: 10385 RVA: 0x000DF87C File Offset: 0x000DDA7C
		private c0004e5()
		{
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x000DF884 File Offset: 0x000DDA84
		internal static void m000cb4(c0004f0 p0, string p1, c0001f0 p2)
		{
			c0004e6 p3 = p0.p000277;
			p3.m000cc7("\\object");
			c0004e0 c0004e = c0004e0.m000171(p1);
			p3.m000cc3(c0004e.p000389 ? "\\objautlink" : "\\objlink");
			p3.m000cc9("\\*\\objclass", c0004e.p00035d);
			if (p2.p00005d != null)
			{
				c0004e5.m000cb8(p3, c0004e.p00035d, p2.p00005d, null);
			}
			p3.m000cc7("\\result");
			c0004e5.m000cb7(p3, c0004e.p0002e9);
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000DF908 File Offset: 0x000DDB08
		internal static void m000cb5(c0004f0 p0)
		{
			p0.p000277.m000cc8();
			p0.p000277.m000cc8();
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x000DF920 File Offset: 0x000DDB20
		internal static void m000cb6(c0004f0 p0, Shape p1)
		{
			OleFormat oleFormat = p1.OleFormat;
			c0004e6 p2 = p0.p000277;
			p2.m000cc7("\\object");
			if (p1.p00061e)
			{
				p2.m000cc3("\\objocx");
			}
			else if (oleFormat.IsLink)
			{
				p2.m000cc3(oleFormat.AutoUpdate ? "\\objautlink" : "\\objlink");
			}
			else
			{
				p2.m000cc3("\\objemb");
			}
			if (oleFormat.IsLink)
			{
				c0004e5.m000cb7(p2, oleFormat.p0002e9);
			}
			p2.m000cc3("\\objw", c00026e.m00040b(p1.Width));
			p2.m000cc3("\\objh", c00026e.m00040b(p1.Height));
			p2.m000cc9("\\*\\objclass", oleFormat.ProgId);
			if (oleFormat.p0002e7 != null)
			{
				c0004e5.m000cb8(p2, oleFormat.ProgId, oleFormat.p0002e7.p00005d, p1);
			}
			else if (oleFormat.IsLink)
			{
				c0004e5.m000cbb(p2, p1);
			}
			p2.m000cc7("\\result");
			c0004e4 c0004e = new c0004e4(p0, p1);
			c0004e.m000006(true);
			p2.m000cc8();
			p2.m000cc8();
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x000DFA34 File Offset: 0x000DDC34
		private static void m000cb7(c0004e6 p0, enum0001fb p1)
		{
			switch (p1)
			{
			case enum0001fb.f0008eb:
				break;
			case enum0001fb.f000ab7:
				p0.m000cc3("\\rsltbmp");
				return;
			case enum0001fb.f000ab8:
				p0.m000cc3("\\rslthtml");
				return;
			case enum0001fb.f000ab9:
				p0.m000cc3("\\rsltrtf");
				break;
			case enum0001fb.f000aba:
				p0.m000cc3("\\rslttxt");
				return;
			case enum0001fb.f000abb:
				p0.m000cc3("\\rsltmerge");
				return;
			default:
				return;
			}
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x000DFAA0 File Offset: 0x000DDCA0
		private static void m000cb8(c0004e6 p0, string p1, c0001b9 p2, Shape p3)
		{
			p0.m000cc7("\\*\\objdata");
			p0.m000cbf();
			c0001f5 c0001f = new c0001f5(p2);
			MemoryStream memoryStream = new MemoryStream();
			c0001f.m00024e(memoryStream);
			c0004e5.m000cbc(p0, p1, (int)memoryStream.Length, true);
			byte[] p4 = memoryStream.ToArray();
			p0.m000cce(p4);
			c0004e5.m000cb9(p0, p3);
			p0.m000cc8();
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000DFAFC File Offset: 0x000DDCFC
		private static void m000cb9(c0004e6 p0, Shape p1)
		{
			p0.m000cd0(1281);
			byte[] array = c0004e5.m000cba(p1);
			if (array != null)
			{
				p0.m000cd0(5);
				c0004e5.m00070f(p0, "METAFILEPICT");
				c0004e5.m000cbd(p0, 8);
				int num = array.Length;
				if (p1.OleFormat.p0002e6)
				{
					num += 8;
				}
				p0.m000cd0(num);
				c0004e5.m000cbd(p0, 8);
				p0.m000cce(array);
				return;
			}
			p0.m000cd0(0);
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000DFB6C File Offset: 0x000DDD6C
		private static byte[] m000cba(Shape p0)
		{
			if (p0 == null)
			{
				return null;
			}
			ImageData imageData = p0.ImageData;
			if (imageData == null || !imageData.p0002e3)
			{
				return null;
			}
			if (imageData.ImageType == ImageType.Wmf)
			{
				return c0001c1.m00062f(imageData.ImageBytes);
			}
			if (p0.OleFormat.p0002e6 && imageData.ImageType == ImageType.Emf)
			{
				return c0001c1.m000632(imageData.ImageSize.WidthPixels, imageData.ImageSize.HeightPixels);
			}
			return null;
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000DFBDC File Offset: 0x000DDDDC
		private static void m000cbb(c0004e6 p0, Shape p1)
		{
			OleFormat oleFormat = p1.OleFormat;
			p0.m000cc7("\\*\\objdata");
			p0.m000cbf();
			c0004e5.m000cbc(p0, oleFormat.ProgId, 0, false);
			c0004e5.m00070f(p0, oleFormat.SourceFullName);
			c0004e5.m00070f(p0, oleFormat.SourceItem);
			c0004e5.m000cbd(p0, 8);
			p0.m000cd0(p1.OleFormat.AutoUpdate ? 0 : 2);
			c0004e5.m000cb9(p0, p1);
			p0.m000cc8();
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000DFC54 File Offset: 0x000DDE54
		private static void m00070f(c0004e6 p0, string p1)
		{
			if (p1.Length > 0)
			{
				p0.m000cd0(p1.Length + 1);
				p0.m000cd1(p1);
				p0.m000cd2(0);
				return;
			}
			p0.m000cd0(0);
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000DFC84 File Offset: 0x000DDE84
		private static void m000cbc(c0004e6 p0, string p1, int p2, bool p3)
		{
			p0.m000cd0(1281);
			p0.m000cd0(p3 ? 2 : 1);
			p0.m000cd0(p1.Length + 1);
			p0.m000cd1(p1);
			p0.m000cd2(0);
			if (p3)
			{
				for (int i = 0; i < 8; i++)
				{
					p0.m000cd2(0);
				}
				p0.m000cd0(p2);
			}
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x000DFCE4 File Offset: 0x000DDEE4
		private static void m000cbd(c0004e6 p0, int p1)
		{
			for (int i = 0; i < p1; i++)
			{
				p0.m000cd2(0);
			}
		}
	}
}
