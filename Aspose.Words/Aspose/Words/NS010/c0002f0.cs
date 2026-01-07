using System;
using System.Collections;
using System.Collections.Specialized;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F6 RID: 246
	internal class c0002f0
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x00028878 File Offset: 0x00026A78
		internal VisitorAction m00094e(BookmarkStart p0)
		{
			if (this.f000f8e[p0.Name] == null)
			{
				this.f000f8e.Add(p0.Name, new c0002f1(p0, null));
				return VisitorAction.Continue;
			}
			p0.Remove();
			return VisitorAction.SkipThisNode;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000288BC File Offset: 0x00026ABC
		internal VisitorAction m00094f(BookmarkEnd p0)
		{
			c0002f1 c0002f = (c0002f1)this.f000f8e[p0.Name];
			if (c0002f != null && c0002f.p00024f)
			{
				c0002f.f000f43 = p0;
				return VisitorAction.Continue;
			}
			p0.Remove();
			return VisitorAction.SkipThisNode;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000288FC File Offset: 0x00026AFC
		internal void m000950()
		{
			foreach (object obj in this.f000f8e)
			{
				c0002f1 c0002f = (c0002f1)((DictionaryEntry)obj).Value;
				if (c0002f.p00024f)
				{
					c0002f.f000f42.Remove();
				}
			}
		}

		// Token: 0x0400089C RID: 2204
		private readonly Hashtable f000f8e = CollectionsUtil.CreateCaseInsensitiveHashtable();
	}
}
