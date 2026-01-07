using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000325 RID: 805
	internal class c0000f9
	{
		// Token: 0x06001C4E RID: 7246 RVA: 0x00091BDC File Offset: 0x0008FDDC
		private c0000f9()
		{
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00091BE4 File Offset: 0x0008FDE4
		internal static void m000329(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			if (!c0000fc.p0000ad)
			{
				return;
			}
			p0.p000655[c0000fc.p0000a6] = c0000fc.p0000a1;
			BookmarkStart bookmarkStart = new BookmarkStart(p0.p00001f, c0000fc.p0000a1);
			if (c0000fc.p0000ab >= 0 && c0000fc.p0000ac >= 0)
			{
				bookmarkStart.p000614 = c0000fc.p0000ab;
				bookmarkStart.p000615 = c0000fc.p0000ac + 1;
			}
			p0.m0010c0(bookmarkStart);
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00091C6C File Offset: 0x0008FE6C
		internal static void m00032a(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			if (!c0000fc.p0000ad)
			{
				return;
			}
			string text = (string)p0.p000655[c0000fc.p0000a6];
			if (text != null)
			{
				BookmarkEnd p = new BookmarkEnd(p0.p00001f, text);
				p0.m0010c0(p);
				p0.p000655.Remove(c0000fc.p0000a6);
			}
		}
	}
}
