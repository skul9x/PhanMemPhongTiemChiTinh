using System;
using System.Windows.Forms;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000062 RID: 98
	public class Redocker
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0001A5ED File Offset: 0x000195ED
		public Redocker()
		{
			this._tracking = false;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0001A5FC File Offset: 0x000195FC
		public bool Tracking
		{
			get
			{
				return this._tracking;
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001A613 File Offset: 0x00019613
		public virtual void EnterTrackingMode()
		{
			if (!this._tracking)
			{
				this._tracking = true;
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001A624 File Offset: 0x00019624
		public virtual bool ExitTrackingMode(MouseEventArgs e)
		{
			if (this._tracking)
			{
				this._tracking = false;
			}
			return false;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001A645 File Offset: 0x00019645
		public virtual void QuitTrackingMode(MouseEventArgs e)
		{
			if (this._tracking)
			{
				this._tracking = false;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001A656 File Offset: 0x00019656
		public virtual void OnMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001A65C File Offset: 0x0001965C
		public virtual bool OnMouseUp(MouseEventArgs e)
		{
			if (this._tracking)
			{
				if (e.Button == MouseButtons.Left)
				{
					return this.ExitTrackingMode(e);
				}
				this.QuitTrackingMode(e);
			}
			return false;
		}

		// Token: 0x0400021C RID: 540
		protected bool _tracking;
	}
}
