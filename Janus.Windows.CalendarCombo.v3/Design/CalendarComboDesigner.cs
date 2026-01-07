using System;
using System.Collections;
using System.Windows.Forms.Design;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.CalendarCombo.Design
{
	// Token: 0x02000005 RID: 5
	public class CalendarComboDesigner : ControlDesigner
	{
		// Token: 0x0600000B RID: 11 RVA: 0x0000242A File Offset: 0x0000062A
		public CalendarComboDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000243C File Offset: 0x0000063C
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				CalendarCombo calendarCombo = this.Control as CalendarCombo;
				if (calendarCombo != null && calendarCombo.a > 0)
				{
					arrayList.Add(new SnapLine(SnapLineType.Baseline, calendarCombo.a, SnapLinePriority.Medium));
				}
				return arrayList;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002482 File Offset: 0x00000682
		public override SelectionRules SelectionRules
		{
			get
			{
				return SelectionRules.Moveable | SelectionRules.Visible | SelectionRules.TopSizeable | SelectionRules.BottomSizeable | SelectionRules.LeftSizeable | SelectionRules.RightSizeable;
			}
		}
	}
}
