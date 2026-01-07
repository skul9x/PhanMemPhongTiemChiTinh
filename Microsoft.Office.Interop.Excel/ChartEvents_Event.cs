using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200035D RID: 861
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(ChartEvents\u0000), typeof(ChartEvents_EventProvider\u0000))]
	public interface ChartEvents_Event
	{
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x060044ED RID: 17645
		// (remove) Token: 0x060044EE RID: 17646
		event ChartEvents_ActivateEventHandler Activate;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x060044EF RID: 17647
		// (remove) Token: 0x060044F0 RID: 17648
		event ChartEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x060044F1 RID: 17649
		// (remove) Token: 0x060044F2 RID: 17650
		event ChartEvents_ResizeEventHandler Resize;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x060044F3 RID: 17651
		// (remove) Token: 0x060044F4 RID: 17652
		event ChartEvents_MouseDownEventHandler MouseDown;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060044F5 RID: 17653
		// (remove) Token: 0x060044F6 RID: 17654
		event ChartEvents_MouseUpEventHandler MouseUp;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060044F7 RID: 17655
		// (remove) Token: 0x060044F8 RID: 17656
		event ChartEvents_MouseMoveEventHandler MouseMove;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060044F9 RID: 17657
		// (remove) Token: 0x060044FA RID: 17658
		event ChartEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060044FB RID: 17659
		// (remove) Token: 0x060044FC RID: 17660
		event ChartEvents_DragPlotEventHandler DragPlot;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060044FD RID: 17661
		// (remove) Token: 0x060044FE RID: 17662
		event ChartEvents_DragOverEventHandler DragOver;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x060044FF RID: 17663
		// (remove) Token: 0x06004500 RID: 17664
		event ChartEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06004501 RID: 17665
		// (remove) Token: 0x06004502 RID: 17666
		event ChartEvents_SelectEventHandler Select;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06004503 RID: 17667
		// (remove) Token: 0x06004504 RID: 17668
		event ChartEvents_SeriesChangeEventHandler SeriesChange;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06004505 RID: 17669
		// (remove) Token: 0x06004506 RID: 17670
		event ChartEvents_CalculateEventHandler Calculate;
	}
}
