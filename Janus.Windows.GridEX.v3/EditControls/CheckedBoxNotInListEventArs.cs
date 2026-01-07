using System;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200019D RID: 413
	public class CheckedBoxNotInListEventArs : EventArgs
	{
		// Token: 0x06001BE4 RID: 7140 RVA: 0x000A6EA8 File Offset: 0x000A50A8
		internal CheckedBoxNotInListEventArs(string text)
		{
			this.a = text;
			this.a = NotInListAction.Cancel;
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x000A6EBE File Offset: 0x000A50BE
		public string Text
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x000A6EC6 File Offset: 0x000A50C6
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x000A6ECE File Offset: 0x000A50CE
		public NotInListAction Action
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000BCB RID: 3019
		private readonly string a;

		// Token: 0x04000BCC RID: 3020
		private NotInListAction a;
	}
}
