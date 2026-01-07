using System;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x0200017F RID: 383
	internal class JNSCP : Control.ControlAccessibleObject
	{
		// Token: 0x06001EE3 RID: 7907 RVA: 0x000C2E0C File Offset: 0x000C100C
		public JNSCP(UITab tabControl) : base(tabControl)
		{
			this.a = tabControl;
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x000C2E1C File Offset: 0x000C101C
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				return AccessibleRole.PageTabList;
			}
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000C2E3C File Offset: 0x000C103C
		public override int GetChildCount()
		{
			int num = this.a.a.Count;
			if (this.a.a != null && this.a.a.b() && this.a.a.a())
			{
				num++;
			}
			if (this.a.b != null && this.a.b.b() && this.a.b.a())
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000C2EC8 File Offset: 0x000C10C8
		public override AccessibleObject GetChild(int index)
		{
			if (index >= 0 && index < this.a.a.Count)
			{
				return ((JNSCD)this.a.a.a(index)).a();
			}
			if (index == this.a.a.Count)
			{
				if (this.a.a != null)
				{
					return this.a.a.a();
				}
			}
			else if (index == this.a.a.Count + 1 && this.a.b != null)
			{
				return this.a.b.a();
			}
			return this.a.AccessibilityObject;
		}

		// Token: 0x04000D83 RID: 3459
		private UITab a;
	}
}
