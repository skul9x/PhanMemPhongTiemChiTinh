using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D4 RID: 212
	internal class c000012 : c000090
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x00022DA0 File Offset: 0x00020FA0
		internal c000012() : base(4)
		{
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00022DAC File Offset: 0x00020FAC
		internal int m0013ee(int p0)
		{
			return (int)base.m000190(p0) * 512;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00022DC0 File Offset: 0x00020FC0
		protected override object DoReadItem(BinaryReader reader)
		{
			return reader.ReadInt32();
		}

		// Token: 0x040007EE RID: 2030
		private const int f001f91 = 4;
	}
}
