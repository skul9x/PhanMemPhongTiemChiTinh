using System;
using System.IO;
using Aspose.Words.NS057;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B9 RID: 1465
	internal class c000634 : c000633
	{
		// Token: 0x060038E0 RID: 14560 RVA: 0x00131E3C File Offset: 0x0013003C
		internal c000634(Stream outputStream) : base(outputStream)
		{
			this.f001be0 = new c000511(this.f001bdf);
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x00131E58 File Offset: 0x00130058
		public override void Write(byte[] srcBuffer, int srcOffset, int srcCount)
		{
			this.f001be0.Write(srcBuffer, srcOffset, srcCount);
			this.f001be0.Finish();
		}

		// Token: 0x040028B3 RID: 10419
		private readonly c000511 f001be0;
	}
}
