using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200005B RID: 91
	public class ExplorerBarDesigner : ParentControlDesigner
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x00022F07 File Offset: 0x00021107
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			base.EnableDragDrop(true);
			this.DrawGrid = false;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00022F20 File Offset: 0x00021120
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), new EventHandler(this.a)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.b))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00022F78 File Offset: 0x00021178
		private void a(object A_1, EventArgs A_2)
		{
			try
			{
				GroupsDesigner groupsDesigner = new GroupsDesigner();
				groupsDesigner.ExplorerBar = (ExplorerBar)this.Control;
				groupsDesigner.ShowDialog();
				if (groupsDesigner.DialogResult == DialogResult.OK)
				{
					this.a();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00022FD4 File Offset: 0x000211D4
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this.Control)[global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ")];
			IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanged(this.Control, member, AlphaMode.Empty, AlphaMode.Opaque);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00023038 File Offset: 0x00021238
		private void b(object A_1, EventArgs A_2)
		{
			new JNSJ().a((ExplorerBar)this.Control);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0002304F File Offset: 0x0002124F
		public override bool CanParent(Control control)
		{
			return control.GetType() == typeof(ExplorerBarContainerControl) || base.CanParent(control);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0002306C File Offset: 0x0002126C
		protected override void WndProc(ref Message msg)
		{
			switch (msg.Msg)
			{
			case 513:
			{
				ExplorerBar explorerBar = (ExplorerBar)this.Control;
				Point point = explorerBar.PointToClient(Cursor.Position);
				if (explorerBar.a.Bounds.Contains(point))
				{
					base.DefWndProc(ref msg);
					return;
				}
				break;
			}
			case 514:
			{
				ExplorerBar explorerBar = (ExplorerBar)this.Control;
				Point point = Cursor.Position;
				point = explorerBar.PointToClient(point);
				explorerBar.a.a(point);
				if (explorerBar.a.Bounds.Contains(point) && explorerBar.a.h != -1)
				{
					base.DefWndProc(ref msg);
					return;
				}
				if (!explorerBar.a.Bounds.Contains(point) && explorerBar.a.h != -1)
				{
					explorerBar.a.h = -1;
				}
				ExplorerBarGroup groupAt = explorerBar.GetGroupAt(point);
				if (groupAt != null && groupAt.Expandable)
				{
					groupAt.Expanded = !groupAt.i;
					this.a();
				}
				break;
			}
			default:
				base.WndProc(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x040002E1 RID: 737
		private const int _Deleted;

		// Token: 0x040002E2 RID: 738
		private const int $FD$26E;

		// Token: 0x040002E3 RID: 739
		private const int $FD$26F;
	}
}
