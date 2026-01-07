using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027B RID: 635
	[DefaultMember("Item")]
	internal class c000069 : ArrayList
	{
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x0005E7F8 File Offset: 0x0005C9F8
		// (set) Token: 0x060015C0 RID: 5568 RVA: 0x0005E808 File Offset: 0x0005CA08
		internal c000068 p000013
		{
			get
			{
				return (c000068)base[p0];
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x0005E814 File Offset: 0x0005CA14
		internal bool p000022
		{
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this.get_p000013(i).m000067(3170))
					{
						return true;
					}
				}
				return false;
			}
		}
	}
}
