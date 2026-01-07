using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x0200008D RID: 141
	internal class JNSDJ : IMessageFilter
	{
		// Token: 0x06001167 RID: 4455 RVA: 0x00066FB4 File Offset: 0x000651B4
		internal JNSDJ(JNSJ owner)
		{
			this.a = owner;
			if (owner is Control)
			{
				this.a = JNSBD.a((Control)owner);
				if (this.a != null)
				{
					this.a.Deactivate += this.a;
				}
			}
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x00067006 File Offset: 0x00065206
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.AllowCancelDrag)
			{
				this.a.CancelSizing();
			}
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x00067020 File Offset: 0x00065220
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Deactivate -= this.a;
				this.a = null;
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x00067048 File Offset: 0x00065248
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 168)
			{
				if (msg <= 162)
				{
					if (msg == 15)
					{
						this.a.EraseSizingBar();
						return false;
					}
					if (msg != 162)
					{
						return false;
					}
				}
				else if (msg != 165 && msg != 168)
				{
					return false;
				}
			}
			else if (msg <= 256)
			{
				if (msg != 172)
				{
					if (msg != 256)
					{
						return false;
					}
					if ((int)m.WParam == 27)
					{
						this.a.CancelSizing();
						return false;
					}
					return false;
				}
			}
			else if (msg != 517 && msg != 520 && msg != 524)
			{
				return false;
			}
			return true;
		}

		// Token: 0x04000674 RID: 1652
		private JNSJ a;

		// Token: 0x04000675 RID: 1653
		private Form a;
	}
}
