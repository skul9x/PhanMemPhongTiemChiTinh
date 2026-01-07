using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000047 RID: 71
	public class WizardControlDesigner : ParentControlDesigner
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00012BBC File Offset: 0x00011BBC
		public override ICollection AssociatedComponents
		{
			get
			{
				ICollection result;
				if (base.Control is WizardControl)
				{
					result = ((WizardControl)base.Control).WizardPages;
				}
				else
				{
					result = base.AssociatedComponents;
				}
				return result;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00012BF4 File Offset: 0x00011BF4
		protected override bool DrawGrid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00012C08 File Offset: 0x00011C08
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

		// Token: 0x06000423 RID: 1059 RVA: 0x00012C44 File Offset: 0x00011C44
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 513)
			{
				WizardControl wizardControl = this.SelectionService.PrimarySelection as WizardControl;
				if (wizardControl != null)
				{
					TabControl tabControl = wizardControl.TabControl;
					if (tabControl != null)
					{
						int x = (int)((short)((int)msg.LParam & 65535));
						int y = (int)((short)((uint)((int)msg.LParam & -65536) >> 16));
						Point p = wizardControl.PointToScreen(new Point(x, y));
						Point mousePos = tabControl.PointToClient(p);
						tabControl.ExternalMouseTest(msg.HWnd, mousePos);
					}
				}
			}
			else if (msg.Msg == 515)
			{
				WizardControl wizardControl2 = this.SelectionService.PrimarySelection as WizardControl;
				if (wizardControl2 != null)
				{
					TabControl tabControl2 = wizardControl2.TabControl;
					if (tabControl2 != null)
					{
						int x2 = (int)((short)((int)msg.LParam & 65535));
						int y2 = (int)((short)((uint)((int)msg.LParam & -65536) >> 16));
						Point p2 = wizardControl2.PointToScreen(new Point(x2, y2));
						Point mousePos2 = tabControl2.PointToClient(p2);
						if (tabControl2.WantDoubleClick(msg.HWnd, mousePos2))
						{
							return;
						}
					}
				}
			}
			base.WndProc(ref msg);
		}

		// Token: 0x0400017D RID: 381
		private ISelectionService _selectionService = null;
	}
}
