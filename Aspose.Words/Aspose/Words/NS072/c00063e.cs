using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C2 RID: 1474
	internal class c00063e : c000623
	{
		// Token: 0x06003918 RID: 14616 RVA: 0x00132DEC File Offset: 0x00130FEC
		internal c00063e(c000624 context, string glyphWidths) : base(context)
		{
			this.f001c14 = glyphWidths;
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x00132DFC File Offset: 0x00130FFC
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m000006(this.f001c14);
			writer.m0013e5();
		}

		// Token: 0x040028E9 RID: 10473
		private string f001c14;
	}
}
