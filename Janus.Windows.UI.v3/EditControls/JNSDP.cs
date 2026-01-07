using System;
using System.Windows.Forms;

namespace Janus.Windows.EditControls
{
	// Token: 0x0200018C RID: 396
	internal class JNSDP : Control.ControlAccessibleObject
	{
		// Token: 0x06001F18 RID: 7960 RVA: 0x000C388F File Offset: 0x000C1A8F
		public JNSDP(UICheckBox checkBox) : base(checkBox)
		{
			this.a = checkBox;
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x000C389F File Offset: 0x000C1A9F
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				return AccessibleRole.CheckButton;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x000C38C0 File Offset: 0x000C1AC0
		public override AccessibleStates State
		{
			get
			{
				AccessibleStates accessibleStates = AccessibleStates.Focused;
				if (this.a.CheckState == CheckState.Checked)
				{
					accessibleStates |= AccessibleStates.Checked;
				}
				else if (this.a.CheckState == CheckState.Indeterminate)
				{
					accessibleStates |= AccessibleStates.Mixed;
				}
				return accessibleStates;
			}
		}

		// Token: 0x04000D8D RID: 3469
		private UICheckBox a;
	}
}
