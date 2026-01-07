using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200003F RID: 63
	public class TabControlDesigner : ParentControlDesigner
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00010378 File Offset: 0x0000F378
		public override ICollection AssociatedComponents
		{
			get
			{
				ICollection result;
				if (base.Control is TabControl)
				{
					result = ((TabControl)base.Control).TabPages;
				}
				else
				{
					result = base.AssociatedComponents;
				}
				return result;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600035D RID: 861 RVA: 0x000103B0 File Offset: 0x0000F3B0
		public ISelectionService SelectionService
		{
			get
			{
				if (this._selectionService == null)
				{
					this._selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
				}
				return this._selectionService;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600035E RID: 862 RVA: 0x000103EC File Offset: 0x0000F3EC
		protected override bool DrawGrid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00010400 File Offset: 0x0000F400
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 513)
			{
				TabControl tabControl = this.SelectionService.PrimarySelection as TabControl;
				if (tabControl != null)
				{
					int x = (int)((short)((int)msg.LParam & 65535));
					int y = (int)((short)((uint)((int)msg.LParam & -65536) >> 16));
					tabControl.ExternalMouseTest(msg.HWnd, new Point(x, y));
				}
			}
			else if (msg.Msg == 515)
			{
				TabControl tabControl2 = this.SelectionService.PrimarySelection as TabControl;
				if (tabControl2 != null)
				{
					int x2 = (int)((short)((int)msg.LParam & 65535));
					int y2 = (int)((short)((uint)((int)msg.LParam & -65536) >> 16));
					if (tabControl2.WantDoubleClick(msg.HWnd, new Point(x2, y2)))
					{
						return;
					}
				}
			}
			base.WndProc(ref msg);
		}

		// Token: 0x04000133 RID: 307
		private ISelectionService _selectionService = null;
	}
}
