using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS051;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B8 RID: 952
	[DefaultMember("Item")]
	internal class c00033e : ArrayList
	{
		// Token: 0x060021D4 RID: 8660 RVA: 0x000B38A0 File Offset: 0x000B1AA0
		internal c00033e(c0003d3 node)
		{
			this.f000f46 = node;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000B38B0 File Offset: 0x000B1AB0
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x000B38C0 File Offset: 0x000B1AC0
		internal c00033d p000013
		{
			get
			{
				return base[p0] as c00033d;
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000B38CC File Offset: 0x000B1ACC
		internal c0003d3 p00020a
		{
			get
			{
				return this.f000f46;
			}
		}

		// Token: 0x04001D46 RID: 7494
		private c0003d3 f000f46;
	}
}
