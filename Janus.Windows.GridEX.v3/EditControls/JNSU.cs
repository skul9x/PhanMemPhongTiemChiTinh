using System;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000054 RID: 84
	internal class JNSU : EventArgs
	{
		// Token: 0x06000E62 RID: 3682 RVA: 0x0005F96B File Offset: 0x0005DB6B
		internal JNSU(bool valueSelected)
		{
			this.a = valueSelected;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0005F97A File Offset: 0x0005DB7A
		public bool a()
		{
			return this.a;
		}

		// Token: 0x040004CF RID: 1231
		private readonly bool a;
	}
}
