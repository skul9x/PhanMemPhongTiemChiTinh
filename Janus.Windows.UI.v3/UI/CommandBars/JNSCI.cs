using System;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000014 RID: 20
	internal class JNSCI : EventArgs
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x000229A8 File Offset: 0x00020BA8
		internal JNSCI(UICommand command, UICommand parentCommand)
		{
			this.a = command;
			this.b = parentCommand;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000229BE File Offset: 0x00020BBE
		public UICommand a()
		{
			return this.a;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000229C6 File Offset: 0x00020BC6
		public UICommand b()
		{
			return this.b;
		}

		// Token: 0x040001BD RID: 445
		private UICommand a;

		// Token: 0x040001BE RID: 446
		private UICommand b;
	}
}
