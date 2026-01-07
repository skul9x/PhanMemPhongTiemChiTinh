using System;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000B6 RID: 182
	internal class JNSCP : EventArgs
	{
		// Token: 0x0600146F RID: 5231 RVA: 0x0007F64F File Offset: 0x0007D84F
		internal JNSCP(int buttonIndex)
		{
			this.a = (NavigatorButton)buttonIndex;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0007F65E File Offset: 0x0007D85E
		public NavigatorButton a()
		{
			return this.a;
		}

		// Token: 0x04000733 RID: 1843
		private readonly NavigatorButton a;
	}
}
