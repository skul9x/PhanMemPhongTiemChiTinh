using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000045 RID: 69
	public class ContainerDesigner : ParentControlDesigner
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0001C633 File Offset: 0x0001A833
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Visible | SelectionRules.BottomSizeable;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001C63A File Offset: 0x0001A83A
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = true;
		}
	}
}
