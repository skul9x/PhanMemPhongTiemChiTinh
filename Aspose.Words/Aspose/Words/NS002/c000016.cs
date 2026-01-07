using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS002
{
	// Token: 0x02000088 RID: 136
	internal class c000016 : c000090
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x00011434 File Offset: 0x0000F634
		internal c000016() : base(4)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00011440 File Offset: 0x0000F640
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c000018(reader);
		}
	}
}
