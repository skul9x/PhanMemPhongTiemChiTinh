using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200017A RID: 378
	public class CommandBarDesigner : ControlDesigner
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x000C2BB0 File Offset: 0x000C0DB0
		protected override void Dispose(bool disposing)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SelectionChanged -= this.a;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000C2BF0 File Offset: 0x000C0DF0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control != null)
			{
				UICommandBar uicommandBar = (UICommandBar)this.Control;
				if (uicommandBar.a != null)
				{
					uicommandBar.a.a();
				}
			}
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x000C2C24 File Offset: 0x000C0E24
		private void a(object A_1, ActiveDesignerEventArgs A_2)
		{
			if (this.Control != null)
			{
				UICommandBar uicommandBar = (UICommandBar)this.Control;
				if (uicommandBar.a != null)
				{
					uicommandBar.a.a();
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000C2C58 File Offset: 0x000C0E58
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.None;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x000C2C5B File Offset: 0x000C0E5B
		protected override bool EnableDragRect
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000C2C60 File Offset: 0x000C0E60
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			base.EnableDragDrop(false);
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SelectionChanged += this.a;
			}
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000C2CA8 File Offset: 0x000C0EA8
		protected override void WndProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			switch (msg2)
			{
			case 512:
				base.DefWndProc(ref msg);
				return;
			case 513:
			{
				ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
				if (selectionService != null)
				{
					selectionService.SetSelectedComponents(new ArrayList
					{
						this.Control
					});
				}
				base.DefWndProc(ref msg);
				return;
			}
			case 514:
				base.DefWndProc(ref msg);
				return;
			default:
				if (msg2 == 675)
				{
					UICommandBar uicommandBar = (UICommandBar)this.Control;
					uicommandBar.aO();
				}
				base.WndProc(ref msg);
				return;
			}
		}
	}
}
