using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C3 RID: 1219
	[DefaultMember("Item")]
	internal class c00053a : ArrayList
	{
		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002C66 RID: 11366 RVA: 0x000FD5E4 File Offset: 0x000FB7E4
		internal Paragraph p000013
		{
			get
			{
				return (Paragraph)base[p0];
			}
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000FD5F4 File Offset: 0x000FB7F4
		internal int m000063(Paragraph p0)
		{
			return base.Add(p0);
		}
	}
}
