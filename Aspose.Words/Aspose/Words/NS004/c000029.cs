using System;
using System.IO;
using System.Reflection;
using Aspose.Words.NS003;

namespace Aspose.Words.NS004
{
	// Token: 0x020000C7 RID: 199
	[DefaultMember("Item")]
	internal class c000029 : c000090
	{
		// Token: 0x060008A6 RID: 2214 RVA: 0x000215B0 File Offset: 0x0001F7B0
		internal c000029() : base(2)
		{
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000215BC File Offset: 0x0001F7BC
		internal c000028 p000013
		{
			get
			{
				return (c000028)base.m000190(p0);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000215CC File Offset: 0x0001F7CC
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c000028(reader);
		}
	}
}
