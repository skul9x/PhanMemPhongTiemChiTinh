using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200015A RID: 346
	public class UIPanelBaseDesigner : ControlDesigner
	{
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000B8684 File Offset: 0x000B6884
		public override SelectionRules SelectionRules
		{
			get
			{
				UIPanelBase uipanelBase = (UIPanelBase)this.a;
				if (uipanelBase.ParentGroup == null)
				{
					SelectionRules selectionRules = SelectionRules.Visible;
					switch (uipanelBase.DockStyle)
					{
					case PanelDockStyle.Left:
						selectionRules |= SelectionRules.RightSizeable;
						break;
					case PanelDockStyle.Top:
						selectionRules |= SelectionRules.BottomSizeable;
						break;
					case PanelDockStyle.Bottom:
						selectionRules |= SelectionRules.TopSizeable;
						break;
					case PanelDockStyle.Right:
						selectionRules |= SelectionRules.LeftSizeable;
						break;
					default:
						selectionRules |= SelectionRules.Locked;
						break;
					}
					return selectionRules;
				}
				return SelectionRules.Visible | SelectionRules.Locked;
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000B86F1 File Offset: 0x000B68F1
		internal UIPanelManager a()
		{
			if (base.Component is UIPanelBase)
			{
				return ((UIPanelBase)base.Component).PanelManager;
			}
			return null;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x000B8712 File Offset: 0x000B6912
		private UIPanelBase a()
		{
			return (UIPanelBase)this.a;
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x000B871F File Offset: 0x000B691F
		private void a(UIPanelBase A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x000B8728 File Offset: 0x000B6928
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a = component;
			base.EnableDragDrop(false);
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x000B873F File Offset: 0x000B693F
		private void a(object A_1, EventArgs A_2)
		{
			((UIPanelBase)this.Control).a(0, 0, true);
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x000B8754 File Offset: 0x000B6954
		protected override void WndProc(ref Message msg)
		{
			try
			{
				if (this.a() == null || this.a().D() == null || !((IMessageFilter)this.a().D()).PreFilterMessage(ref msg))
				{
					int msg2 = msg.Msg;
					if (msg2 != 32)
					{
						switch (msg2)
						{
						case 512:
							if (this.Control.Capture)
							{
								base.DefWndProc(ref msg);
								return;
							}
							break;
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
						}
						base.WndProc(ref msg);
					}
					else
					{
						base.DefWndProc(ref msg);
					}
				}
			}
			catch
			{
				((UIPanelBase)this.Control).a(0, 0, true);
				base.WndProc(ref msg);
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000B8850 File Offset: 0x000B6A50
		protected override bool EnableDragRect
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000C95 RID: 3221
		private object a;
	}
}
