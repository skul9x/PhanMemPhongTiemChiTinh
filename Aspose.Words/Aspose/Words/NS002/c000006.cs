using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS002
{
	// Token: 0x02000084 RID: 132
	internal class c000006 : c000090
	{
		// Token: 0x060006EF RID: 1775 RVA: 0x00011104 File Offset: 0x0000F304
		internal c000006() : base(6)
		{
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00011110 File Offset: 0x0000F310
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c000005(reader);
		}
	}
}
