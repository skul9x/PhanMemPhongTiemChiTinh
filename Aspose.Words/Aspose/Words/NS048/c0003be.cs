using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS048
{
	// Token: 0x0200040E RID: 1038
	[DefaultMember("Item")]
	internal class c0003be
	{
		// Token: 0x0600252C RID: 9516 RVA: 0x000CB2B0 File Offset: 0x000C94B0
		internal c0003be(bool addFirstEntry)
		{
			if (addFirstEntry)
			{
				this.m000063("Unknown");
			}
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x000CB2D4 File Offset: 0x000C94D4
		internal int m000063(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("author");
			}
			int num = this.f00147c.IndexOf(p0);
			if (num == -1)
			{
				return this.f00147c.Add(p0);
			}
			return num;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x000CB310 File Offset: 0x000C9510
		internal string p000013
		{
			get
			{
				if (p0 >= this.p000006)
				{
					return "Unknown";
				}
				return (string)this.f00147c[p0];
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x000CB334 File Offset: 0x000C9534
		internal int p000006
		{
			get
			{
				return this.f00147c.Count;
			}
		}

		// Token: 0x04001F20 RID: 7968
		private ArrayList f00147c = new ArrayList();
	}
}
