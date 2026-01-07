using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C7 RID: 199
	public class JanusTabPageDesigner : ScrollableControlDesigner
	{
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x00096BCD File Offset: 0x00094DCD
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Visible | SelectionRules.Locked;
			}
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00096BD4 File Offset: 0x00094DD4
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = true;
		}
	}
}
