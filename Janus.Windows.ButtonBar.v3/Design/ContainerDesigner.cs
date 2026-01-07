using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000031 RID: 49
	public class ContainerDesigner : ParentControlDesigner
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0001CB0E File Offset: 0x0001AD0E
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Visible | SelectionRules.BottomSizeable;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001CB15 File Offset: 0x0001AD15
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = true;
		}
	}
}
