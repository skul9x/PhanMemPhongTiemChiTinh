using System;
using System.Collections;
using System.Windows.Forms.Design;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.EditControls.Design
{
	// Token: 0x02000181 RID: 385
	public class BaseEditControlDesigner : ControlDesigner
	{
		// Token: 0x06001EEB RID: 7915 RVA: 0x000C2FF3 File Offset: 0x000C11F3
		public BaseEditControlDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x000C3002 File Offset: 0x000C1202
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Moveable | SelectionRules.Visible | SelectionRules.TopSizeable | SelectionRules.BottomSizeable | SelectionRules.LeftSizeable | SelectionRules.RightSizeable;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x000C300C File Offset: 0x000C120C
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				if (this.Control is JNSAA)
				{
					JNSAA jnsaa = this.Control as JNSAA;
					if (jnsaa.Offset > 0)
					{
						arrayList.Add(new SnapLine(SnapLineType.Baseline, jnsaa.Offset, SnapLinePriority.Medium));
					}
				}
				return arrayList;
			}
		}
	}
}
