using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C1 RID: 449
	internal class c00028f : IComparer
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x0003E450 File Offset: 0x0003C650
		private c00028f()
		{
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0003E464 File Offset: 0x0003C664
		public int Compare(object a, object b)
		{
			return string.CompareOrdinal((string)a, (string)b);
		}

		// Token: 0x04000F00 RID: 3840
		public static readonly IComparer f00059c = new c00028f();
	}
}
