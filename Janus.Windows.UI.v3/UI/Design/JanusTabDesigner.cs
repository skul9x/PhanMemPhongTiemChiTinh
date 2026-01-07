using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000119 RID: 281
	public class JanusTabDesigner : ControlDesigner
	{
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000B1014 File Offset: 0x000AF214
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒪᓍᓍᒉᒽᓊᓋ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒽᓊᓋ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000B108A File Offset: 0x000AF28A
		private void a(object A_1, EventArgs A_2)
		{
			new JNSBT().a((UITab)this.Control);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x000B10A4 File Offset: 0x000AF2A4
		private void b(object A_1, EventArgs A_2)
		{
			this.a();
			if (this.Control is UITab)
			{
				UITab uitab = (UITab)this.Control;
				uitab.TabPages.Add(new UITabPage(global::a.a("ᒷᓎᓠᒉᒽᓊᓋ")));
			}
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x000B10EC File Offset: 0x000AF2EC
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				this.a();
				if (this.Control is UITab)
				{
					UITab uitab = (UITab)this.Control;
					if (uitab.SelectedTab != null)
					{
						uitab.TabPages.Remove(uitab.SelectedTab);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x000B1154 File Offset: 0x000AF354
		protected override void WndProc(ref Message msg)
		{
			UITab uitab = (UITab)this.Control;
			int msg2 = msg.Msg;
			if (msg2 != 513)
			{
				base.WndProc(ref msg);
				return;
			}
			Point point = Cursor.Position;
			point = uitab.PointToClient(point);
			if (uitab.a != null && uitab.a.b() && uitab.a.c.Contains(point))
			{
				uitab.I();
				return;
			}
			if (uitab.b != null && uitab.b.b() && uitab.b.c.Contains(point))
			{
				uitab.J();
				return;
			}
			JNSCD jnscd = uitab.a(point.X, point.Y);
			if (jnscd != null)
			{
				base.DefWndProc(ref msg);
				if (jnscd.a() != null)
				{
					uitab.Update();
					ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
					if (selectionService != null)
					{
						selectionService.SetSelectedComponents(new ArrayList
						{
							jnscd.a()
						});
					}
				}
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000B1260 File Offset: 0x000AF460
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this.Control)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, Color.Empty, this.Control.BackColor);
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000B12B0 File Offset: 0x000AF4B0
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
		}
	}
}
