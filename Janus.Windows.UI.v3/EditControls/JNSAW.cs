using System;
using System.Windows.Forms;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000144 RID: 324
	internal class JNSAW : Control.ControlAccessibleObject
	{
		// Token: 0x06001CFF RID: 7423 RVA: 0x000B7D40 File Offset: 0x000B5F40
		public JNSAW(UIRadioButton radioButton) : base(radioButton)
		{
			this.a = radioButton;
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x000B7D50 File Offset: 0x000B5F50
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				return AccessibleRole.RadioButton;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000B7D70 File Offset: 0x000B5F70
		public override AccessibleStates State
		{
			get
			{
				AccessibleStates accessibleStates = AccessibleStates.Focused;
				if (this.a.Checked)
				{
					accessibleStates |= AccessibleStates.Checked;
				}
				return accessibleStates;
			}
		}

		// Token: 0x04000C50 RID: 3152
		private UIRadioButton a;
	}
}
