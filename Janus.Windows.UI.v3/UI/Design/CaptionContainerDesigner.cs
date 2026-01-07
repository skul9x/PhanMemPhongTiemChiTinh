using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200018B RID: 395
	public class CaptionContainerDesigner : ParentControlDesigner
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x000C3878 File Offset: 0x000C1A78
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Visible | SelectionRules.BottomSizeable;
			}
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000C387F File Offset: 0x000C1A7F
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.DrawGrid = true;
		}
	}
}
