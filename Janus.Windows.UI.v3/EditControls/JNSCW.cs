using System;
using System.Windows.Forms;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000180 RID: 384
	internal class JNSCW : AccessibleObject
	{
		// Token: 0x06001EE7 RID: 7911 RVA: 0x000C2F77 File Offset: 0x000C1177
		public JNSCW(UIComboBoxItem item)
		{
			this.a = item;
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x000C2F86 File Offset: 0x000C1186
		public override AccessibleRole Role
		{
			get
			{
				return AccessibleRole.ListItem;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000C2F8A File Offset: 0x000C118A
		public override string Name
		{
			get
			{
				return this.a.Text;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000C2F98 File Offset: 0x000C1198
		public override AccessibleStates State
		{
			get
			{
				AccessibleStates accessibleStates = base.State;
				if (this.a.a() != null)
				{
					if (this.a.a().a.k() == this.a)
					{
						accessibleStates = AccessibleStates.Focused;
					}
					if (!this.a.a().DroppedDown)
					{
						accessibleStates |= AccessibleStates.Invisible;
					}
				}
				return accessibleStates;
			}
		}

		// Token: 0x04000D84 RID: 3460
		private UIComboBoxItem a;
	}
}
