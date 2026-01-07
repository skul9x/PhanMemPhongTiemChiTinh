using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS067;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D5 RID: 725
	internal class c0002d3 : i000274
	{
		// Token: 0x0600198C RID: 6540 RVA: 0x0007672C File Offset: 0x0007492C
		private c0002d3(c0005aa sectionPr)
		{
			this.f000f64 = sectionPr;
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0007673C File Offset: 0x0007493C
		internal static BorderCollection m00092f(c0005aa p0, params BorderType[] p1)
		{
			SortedList sortedList = new SortedList();
			foreach (BorderType borderType in p1)
			{
				sortedList.Add(borderType, borderType);
			}
			return new BorderCollection(new c0002d3(p0), sortedList);
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00076784 File Offset: 0x00074984
		public object m000818(int p0)
		{
			return c0005a8.m00039f(this.f000f64.p000452.get_p000013((BorderType)p0));
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0007679C File Offset: 0x0007499C
		public object m000819(int p0)
		{
			return null;
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000767A0 File Offset: 0x000749A0
		public void m00081a(int p0, object p1)
		{
		}

		// Token: 0x040017CA RID: 6090
		private readonly c0005aa f000f64;
	}
}
