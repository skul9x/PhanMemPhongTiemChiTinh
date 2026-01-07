using System;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000161 RID: 353
	internal class JNSBU : Control.ControlAccessibleObject
	{
		// Token: 0x06001D7E RID: 7550 RVA: 0x000B9024 File Offset: 0x000B7224
		public JNSBU(UICommandBar commandBar) : base(commandBar)
		{
			this.a = commandBar;
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x000B9034 File Offset: 0x000B7234
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x000B905D File Offset: 0x000B725D
		public override string Name
		{
			get
			{
				string accessibleName = this.a.AccessibleName;
				if (accessibleName != null)
				{
					return accessibleName;
				}
				return this.a.Text;
			}
			set
			{
				base.Name = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x000B9066 File Offset: 0x000B7266
		public override AccessibleRole Role
		{
			get
			{
				if (this.a.AccessibleRole != AccessibleRole.Default)
				{
					return this.a.AccessibleRole;
				}
				if (this.a.CommandBarType == CommandBarType.Menu)
				{
					return AccessibleRole.MenuBar;
				}
				return AccessibleRole.ToolBar;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000B9094 File Offset: 0x000B7294
		public override AccessibleStates State
		{
			get
			{
				return AccessibleStates.ReadOnly;
			}
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x000B9098 File Offset: 0x000B7298
		public override int GetChildCount()
		{
			int num = this.a.a.Count;
			if (this.a.e != null)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x000B90C8 File Offset: 0x000B72C8
		public override AccessibleObject GetChild(int index)
		{
			if (index >= 0 && index < this.a.a.Count)
			{
				return ((JNSE)this.a.a.a(index)).a();
			}
			if (index >= this.a.a.Count && this.a.e != null)
			{
				return this.a.e.a();
			}
			return this.a.AccessibilityObject;
		}

		// Token: 0x04000C9D RID: 3229
		private UICommandBar a;
	}
}
