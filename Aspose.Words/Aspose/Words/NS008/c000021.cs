using System;
using System.IO;
using System.Reflection;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E8 RID: 232
	[DefaultMember("Item")]
	internal class c000021 : c000090
	{
		// Token: 0x060009BD RID: 2493 RVA: 0x00026640 File Offset: 0x00024840
		internal c000021() : base(26)
		{
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0002664C File Offset: 0x0002484C
		internal c000023 p000013
		{
			get
			{
				return (c000023)base.m000190(p0);
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002665C File Offset: 0x0002485C
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c000023(reader);
		}
	}
}
