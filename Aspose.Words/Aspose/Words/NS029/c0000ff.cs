using System;
using System.IO;
using Aspose.Words.NS028;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000308 RID: 776
	internal class c0000ff : c0004c6
	{
		// Token: 0x06001B75 RID: 7029 RVA: 0x000877D4 File Offset: 0x000859D4
		internal c0000ff(Stream stream) : base(stream)
		{
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x000877E0 File Offset: 0x000859E0
		protected internal override LineStyle ReadLineStyle()
		{
			return c0000fe.m00033e(base.p000158);
		}
	}
}
