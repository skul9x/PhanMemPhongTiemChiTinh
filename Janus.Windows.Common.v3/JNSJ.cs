using System;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x02000036 RID: 54
	internal class JNSJ : IMessageFilter
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0001C6CD File Offset: 0x0001B6CD
		internal JNSJ(JanusSuperTip owner)
		{
			this.a = owner;
			Application.AddMessageFilter(this);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0001C6E2 File Offset: 0x0001B6E2
		internal void a()
		{
			Application.RemoveMessageFilter(this);
			this.a = null;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0001C6F1 File Offset: 0x0001B6F1
		public bool PreFilterMessage(ref Message m)
		{
			if (m.Msg == 512 && this.a != null)
			{
				this.a.g();
			}
			return false;
		}

		// Token: 0x040002B0 RID: 688
		private JanusSuperTip a;
	}
}
