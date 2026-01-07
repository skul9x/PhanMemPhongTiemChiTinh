using System;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F7 RID: 247
	internal class c0002f1
	{
		// Token: 0x06000A43 RID: 2627 RVA: 0x00028970 File Offset: 0x00026B70
		internal c0002f1(BookmarkStart start, BookmarkEnd end)
		{
			this.f000f42 = start;
			this.f000f43 = end;
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00028988 File Offset: 0x00026B88
		internal bool p00024f
		{
			get
			{
				return this.f000f42 != null && this.f000f43 == null;
			}
		}

		// Token: 0x0400089D RID: 2205
		internal BookmarkStart f000f42;

		// Token: 0x0400089E RID: 2206
		internal BookmarkEnd f000f43;
	}
}
