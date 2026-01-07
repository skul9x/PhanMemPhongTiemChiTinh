using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000034 RID: 52
	public class ButtonBarDesigner : ParentControlDesigner
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0001CB41 File Offset: 0x0001AD41
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			base.EnableDragDrop(true);
			this.DrawGrid = false;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001CB58 File Offset: 0x0001AD58
		public override bool CanParent(Control control)
		{
			return control.GetType() == typeof(ButtonBarContainerControl);
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0001CB70 File Offset: 0x0001AD70
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒪᓞᓝᓘᒉᒯᓘᓛᓖᓊᓝ"), new EventHandler(this.e)),
					new DesignerVerb(global::a.a("ᒪᓍᓍᒉᒰᓛᓘᓞᓙ"), new EventHandler(this.d)),
					new DesignerVerb(global::a.a("ᒪᓍᓍᒉᒲᓝᓎᓖ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001CC22 File Offset: 0x0001AE22
		private void a(object A_1, EventArgs A_2)
		{
			new JNSC().a((ButtonBar)this.Control);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0001CC3C File Offset: 0x0001AE3C
		private void b(object A_1, EventArgs A_2)
		{
			GroupsDesigner groupsDesigner = new GroupsDesigner();
			groupsDesigner.ButtonBar = (ButtonBar)this.Control;
			groupsDesigner.ShowDialog();
			if (groupsDesigner.DialogResult == DialogResult.OK)
			{
				this.a();
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001CC78 File Offset: 0x0001AE78
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this.Control)[global::a.a("ᒪᓕᓙᓑᓊᒶᓘᓍᓎ")];
			IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanged(this.Control, member, AlphaMode.Empty, AlphaMode.Opaque);
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001CCDC File Offset: 0x0001AEDC
		private void c(object A_1, EventArgs A_2)
		{
			ButtonBar buttonBar = (ButtonBar)this.Control;
			if (buttonBar.SelectedGroup == null)
			{
				this.b();
			}
			ButtonBarItem buttonBarItem = new ButtonBarItem(global::a.a("ᒷᓎᓠᒉᒲᓝᓎᓖ"));
			ArrayList arrayList = new ArrayList(buttonBar.d.Items.Count);
			foreach (object obj in buttonBar.d.Items)
			{
				ButtonBarItem value = (ButtonBarItem)obj;
				arrayList.Add(value);
			}
			buttonBarItem.Key = JNSJ.a(typeof(ButtonBarItem), global::a.a("ᒲᓝᓎᓖ"), 1, arrayList);
			buttonBar.SelectedGroup.Items.Add(buttonBarItem);
			this.a();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001CDBC File Offset: 0x0001AFBC
		private void d(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001CDC4 File Offset: 0x0001AFC4
		private void b()
		{
			ButtonBar buttonBar = (ButtonBar)this.Control;
			ButtonBarGroup buttonBarGroup = new ButtonBarGroup(global::a.a("ᒷᓎᓠᒉᒰᓛᓘᓞᓙ"));
			ArrayList arrayList = new ArrayList(buttonBar.Groups.Count);
			foreach (object obj in buttonBar.Groups)
			{
				ButtonBarGroup value = (ButtonBarGroup)obj;
				arrayList.Add(value);
			}
			buttonBarGroup.Key = JNSJ.a(typeof(ButtonBarGroup), global::a.a("ᒰᓛᓘᓞᓙ"), 1, arrayList);
			buttonBar.Groups.Add(buttonBarGroup);
			this.a();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001CE88 File Offset: 0x0001B088
		private void e(object A_1, EventArgs A_2)
		{
			AutoFormatDialog autoFormatDialog = new AutoFormatDialog();
			autoFormatDialog.ButtonBar = (ButtonBar)this.Control;
			autoFormatDialog.ShowDialog();
			if (autoFormatDialog.DialogResult == DialogResult.OK)
			{
				PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")];
				base.RaiseComponentChanging(member);
				base.RaiseComponentChanged(member, Color.Empty, ((ButtonBar)this.Control).BackColor);
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001CF00 File Offset: 0x0001B100
		protected override void WndProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 == 514)
			{
				ButtonBar buttonBar = (ButtonBar)this.Control;
				Point pt = buttonBar.PointToClient(Cursor.Position);
				foreach (object obj in buttonBar.Groups)
				{
					ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
					if (buttonBarGroup.a().Contains(pt))
					{
						buttonBar.SelectedGroup = buttonBarGroup;
					}
				}
				try
				{
					if (buttonBar.b.Bounds.Contains(pt) && buttonBar.b.c())
					{
						buttonBar.r();
					}
					if (buttonBar.a.Bounds.Contains(pt) && buttonBar.a.c())
					{
						buttonBar.q();
					}
					goto IL_E0;
				}
				catch
				{
					goto IL_E0;
				}
				goto IL_D8;
				IL_E0:
				base.WndProc(ref msg);
				return;
			}
			IL_D8:
			base.WndProc(ref msg);
		}

		// Token: 0x04000213 RID: 531
		private const int _Deleted;

		// Token: 0x04000214 RID: 532
		private const int $FD$B9;
	}
}
