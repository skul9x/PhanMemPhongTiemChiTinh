using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E4 RID: 228
	internal class c00001a : c000090
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x0002628C File Offset: 0x0002448C
		internal c00001a() : base(6)
		{
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00026298 File Offset: 0x00024498
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c000019(reader);
		}
	}
}
