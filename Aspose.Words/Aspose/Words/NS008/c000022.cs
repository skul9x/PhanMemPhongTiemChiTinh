using System;
using System.IO;
using System.Reflection;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E9 RID: 233
	[DefaultMember("Item")]
	internal class c000022 : c000090
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x00026664 File Offset: 0x00024864
		internal c000022() : base(22)
		{
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00026670 File Offset: 0x00024870
		internal c00001e p000013
		{
			get
			{
				return (c00001e)base.m000190(p0);
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00026680 File Offset: 0x00024880
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c00001e(reader);
		}
	}
}
