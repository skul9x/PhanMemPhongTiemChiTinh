using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008E RID: 142
	internal abstract class \u0087\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x060005EF RID: 1519 RVA: 0x00031048 File Offset: 0x0002D848
		public \u0087\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00031054 File Offset: 0x0002D854
		public override void Write(BinaryWriter bw)
		{
			bw.Write(base.RealIdentifier);
		}
	}
}
