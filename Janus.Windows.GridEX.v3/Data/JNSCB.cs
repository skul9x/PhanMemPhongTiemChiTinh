using System;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x02000114 RID: 276
	internal class JNSCB : JanusRow
	{
		// Token: 0x060018A7 RID: 6311 RVA: 0x0009874B File Offset: 0x0009694B
		internal JNSCB(JNSDG manager)
		{
			this.a = manager;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0009875A File Offset: 0x0009695A
		public override bool IsVirtualRow()
		{
			return true;
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0009875D File Offset: 0x0009695D
		public override JanusTableBase Table
		{
			get
			{
				return (JanusTableBase)this.a.RootTable;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x0009876F File Offset: 0x0009696F
		public override int RowManagerPosition
		{
			get
			{
				return -2;
			}
		}

		// Token: 0x04000991 RID: 2449
		private JNSDG a;
	}
}
