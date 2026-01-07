using System;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x02000107 RID: 263
	internal class JNSBS : EventArgs
	{
		// Token: 0x0600181A RID: 6170 RVA: 0x00095859 File Offset: 0x00093A59
		public JNSBS(DateTime date)
		{
			this.a = date;
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x00095868 File Offset: 0x00093A68
		public DateTime a()
		{
			return this.a;
		}

		// Token: 0x0400094A RID: 2378
		private DateTime a;
	}
}
