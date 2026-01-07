using System;
using System.Windows.Forms;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000E1 RID: 225
	internal class JNSAL : Control.ControlAccessibleObject
	{
		// Token: 0x06001958 RID: 6488 RVA: 0x000A20DB File Offset: 0x000A02DB
		public JNSAL(UIComboBase comboBox) : base(comboBox)
		{
			this.a = comboBox;
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x000A20EB File Offset: 0x000A02EB
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				return AccessibleRole.ComboBox;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x000A210C File Offset: 0x000A030C
		public override string Name
		{
			get
			{
				if (this.a.AccessibleName != null && this.a.AccessibleName.Length > 0)
				{
					return this.a.AccessibleName;
				}
				Label label = this.a();
				if (label != null)
				{
					string name = label.AccessibilityObject.Name;
					return name + this.a.Text;
				}
				return base.Name;
			}
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000A2178 File Offset: 0x000A0378
		private Label a()
		{
			Control control = JNSBD.b(this.a);
			if (control != null)
			{
				Control nextControl = control.GetNextControl(this.a, false);
				if (nextControl != null && nextControl is Label)
				{
					return nextControl as Label;
				}
			}
			return null;
		}

		// Token: 0x04000A4B RID: 2635
		private UIComboBase a;
	}
}
