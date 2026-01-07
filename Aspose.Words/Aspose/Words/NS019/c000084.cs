using System;
using System.Collections;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027D RID: 637
	internal class c000084 : Stack
	{
		// Token: 0x060015CD RID: 5581 RVA: 0x0005EB10 File Offset: 0x0005CD10
		internal void m000152(c000082 p0)
		{
			base.Push(p0);
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x0005EB1C File Offset: 0x0005CD1C
		internal c000082 p000048
		{
			get
			{
				return this.Peek() as c000082;
			}
		}
	}
}
