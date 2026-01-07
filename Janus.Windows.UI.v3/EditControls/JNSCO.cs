using System;
using System.Windows.Forms;

namespace Janus.Windows.EditControls
{
	// Token: 0x0200017C RID: 380
	internal class JNSCO : Control.ControlAccessibleObject
	{
		// Token: 0x06001EDE RID: 7902 RVA: 0x000C2DA7 File Offset: 0x000C0FA7
		public JNSCO(JNSCN dropDownList) : base(dropDownList)
		{
			this.a = dropDownList;
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x000C2DB7 File Offset: 0x000C0FB7
		public override AccessibleRole Role
		{
			get
			{
				return AccessibleRole.DropList;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x000C2DBB File Offset: 0x000C0FBB
		public override AccessibleStates State
		{
			get
			{
				return AccessibleStates.ReadOnly;
			}
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x000C2DBF File Offset: 0x000C0FBF
		public override int GetChildCount()
		{
			return this.a.d().Count;
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000C2DD1 File Offset: 0x000C0FD1
		public override AccessibleObject GetChild(int index)
		{
			if (index >= 0 && index < this.a.d().Count)
			{
				return this.a.d()[index].a();
			}
			return this.a.AccessibilityObject;
		}

		// Token: 0x04000D7A RID: 3450
		private JNSCN a;
	}
}
