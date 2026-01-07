using System;

namespace Aspose.Words.NS014
{
	// Token: 0x020001D4 RID: 468
	internal struct c000182
	{
		// Token: 0x060011C1 RID: 4545 RVA: 0x00041F08 File Offset: 0x00040108
		internal c000182(int value, bool isFormula)
		{
			this.f00075f = value;
			this.f00075e = isFormula;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00041F18 File Offset: 0x00040118
		public override string ToString()
		{
			return string.Format("{0}{1}", this.f00075e ? "@" : "", this.f00075f);
		}

		// Token: 0x04000F70 RID: 3952
		internal bool f00075e;

		// Token: 0x04000F71 RID: 3953
		internal int f00075f;
	}
}
