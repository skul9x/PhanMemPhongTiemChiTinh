using System;
using System.Drawing;

namespace Aspose.Words.NS014
{
	// Token: 0x020001DF RID: 479
	internal struct c0002a3
	{
		// Token: 0x0600120E RID: 4622 RVA: 0x000445C4 File Offset: 0x000427C4
		internal c0002a3(Point point)
		{
			this.f000cdc = new c000182(point.X, false);
			this.f000cdd = new c000182(point.Y, false);
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x000445EC File Offset: 0x000427EC
		public override string ToString()
		{
			return string.Format("X:{0}, Y:{1}", this.f000cdc.ToString(), this.f000cdd.ToString());
		}

		// Token: 0x04000FA2 RID: 4002
		internal c000182 f000cdc;

		// Token: 0x04000FA3 RID: 4003
		internal c000182 f000cdd;
	}
}
