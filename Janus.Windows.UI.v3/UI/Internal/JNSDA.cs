using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000182 RID: 386
	internal class JNSDA : Control.ControlAccessibleObject
	{
		// Token: 0x06001EEE RID: 7918 RVA: 0x000C305C File Offset: 0x000C125C
		public JNSDA(JNSCZ puMenu) : base(puMenu)
		{
			this.a = puMenu;
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x000C306C File Offset: 0x000C126C
		public override AccessibleRole Role
		{
			get
			{
				return AccessibleRole.MenuPopup;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000C3070 File Offset: 0x000C1270
		public override AccessibleStates State
		{
			get
			{
				return AccessibleStates.ReadOnly;
			}
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x000C3074 File Offset: 0x000C1274
		public override int GetChildCount()
		{
			return this.a.a.Count;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000C3086 File Offset: 0x000C1286
		public override AccessibleObject GetChild(int index)
		{
			if (index >= 0 && index < this.a.a.Count)
			{
				return ((JNSE)this.a.a.a(index)).a();
			}
			return this.a.AccessibilityObject;
		}

		// Token: 0x04000D85 RID: 3461
		private JNSCZ a;
	}
}
