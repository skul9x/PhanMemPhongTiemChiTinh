using System;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x020000CC RID: 204
	internal class JNSCZ : JanusRow
	{
		// Token: 0x06001516 RID: 5398 RVA: 0x00083102 File Offset: 0x00081302
		internal JNSCZ(JNSDG manager)
		{
			this.a = manager;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00083111 File Offset: 0x00081311
		public override bool IsVirtualRow()
		{
			return true;
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x00083114 File Offset: 0x00081314
		public override JanusTableBase Table
		{
			get
			{
				return (JanusTableBase)this.a.RootTable;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x00083126 File Offset: 0x00081326
		public override int RowManagerPosition
		{
			get
			{
				return -3;
			}
		}

		// Token: 0x040007CA RID: 1994
		private JNSDG a;
	}
}
