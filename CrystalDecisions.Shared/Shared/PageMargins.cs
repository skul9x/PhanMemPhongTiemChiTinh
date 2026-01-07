using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000144 RID: 324
	[CLSCompliant(true)]
	public struct PageMargins
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x000142B8 File Offset: 0x000132B8
		public PageMargins(int l, int t, int r, int b)
		{
			this.leftMargin = l;
			this.topMargin = t;
			this.rightMargin = r;
			this.bottomMargin = b;
		}

		// Token: 0x04000E41 RID: 3649
		public int leftMargin;

		// Token: 0x04000E42 RID: 3650
		public int topMargin;

		// Token: 0x04000E43 RID: 3651
		public int rightMargin;

		// Token: 0x04000E44 RID: 3652
		public int bottomMargin;
	}
}
