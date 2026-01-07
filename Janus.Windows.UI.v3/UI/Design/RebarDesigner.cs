using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C4 RID: 196
	public class RebarDesigner : ParentControlDesigner
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x00095587 File Offset: 0x00093787
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Visible;
			}
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00095590 File Offset: 0x00093790
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control is UIRebar)
			{
				JNSCS jnscs = new JNSCS();
				jnscs.a(((UIRebar)this.Control).CommandManager);
				if (jnscs.DialogResult == DialogResult.OK)
				{
					this.a();
				}
			}
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x000955D8 File Offset: 0x000937D8
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(base.Component)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, null, base.Component.Site);
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x0009561A File Offset: 0x0009381A
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = false;
		}
	}
}
