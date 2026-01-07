using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200013A RID: 314
	public class DialogEventArgs : EventArgs
	{
		// Token: 0x06001CC0 RID: 7360 RVA: 0x000B6B63 File Offset: 0x000B4D63
		internal DialogEventArgs(Form dialog)
		{
			this.a = dialog;
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x000B6B72 File Offset: 0x000B4D72
		public Form Dialog
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000C34 RID: 3124
		private Form a;
	}
}
