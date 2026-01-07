using System;
using System.Windows.Forms;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000167 RID: 359
	internal class JNSCX : Control.ControlAccessibleObject
	{
		// Token: 0x06001D8D RID: 7565 RVA: 0x000B9144 File Offset: 0x000B7344
		public JNSCX(UIButton button) : base(button)
		{
			this.a = button;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000B9154 File Offset: 0x000B7354
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				if (this.a.n() == ButtonStyle.DropDown || this.a.n() == ButtonStyle.DropDownButton)
				{
					return AccessibleRole.ButtonDropDown;
				}
				return AccessibleRole.PushButton;
			}
		}

		// Token: 0x04000CAF RID: 3247
		private UIButton a;
	}
}
