using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A9 RID: 937
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ChartEvents_SinkHelper : ChartEvents
	{
		// Token: 0x060048FD RID: 18685 RVA: 0x0000AEFC File Offset: 0x00009EFC
		public void Calculate()
		{
			if (this.m_CalculateDelegate != null)
			{
				this.m_CalculateDelegate();
				return;
			}
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x0000AF28 File Offset: 0x00009F28
		public void SeriesChange(int A_1, int A_2)
		{
			if (this.m_SeriesChangeDelegate != null)
			{
				this.m_SeriesChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x0000AF5C File Offset: 0x00009F5C
		public void Select(int A_1, int A_2, int A_3)
		{
			if (this.m_SelectDelegate != null)
			{
				this.m_SelectDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x0000AF94 File Offset: 0x00009F94
		public void BeforeDoubleClick(int A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_BeforeDoubleClickDelegate != null)
			{
				this.m_BeforeDoubleClickDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06004901 RID: 18689 RVA: 0x0000AFD0 File Offset: 0x00009FD0
		public void DragOver()
		{
			if (this.m_DragOverDelegate != null)
			{
				this.m_DragOverDelegate();
				return;
			}
		}

		// Token: 0x06004902 RID: 18690 RVA: 0x0000AFFC File Offset: 0x00009FFC
		public void DragPlot()
		{
			if (this.m_DragPlotDelegate != null)
			{
				this.m_DragPlotDelegate();
				return;
			}
		}

		// Token: 0x06004903 RID: 18691 RVA: 0x0000B028 File Offset: 0x0000A028
		public void BeforeRightClick(ref bool A_1)
		{
			if (this.m_BeforeRightClickDelegate != null)
			{
				this.m_BeforeRightClickDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x0000B058 File Offset: 0x0000A058
		public void MouseMove(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseMoveDelegate != null)
			{
				this.m_MouseMoveDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004905 RID: 18693 RVA: 0x0000B094 File Offset: 0x0000A094
		public void MouseUp(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseUpDelegate != null)
			{
				this.m_MouseUpDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004906 RID: 18694 RVA: 0x0000B0D0 File Offset: 0x0000A0D0
		public void MouseDown(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseDownDelegate != null)
			{
				this.m_MouseDownDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004907 RID: 18695 RVA: 0x0000B10C File Offset: 0x0000A10C
		public void Resize()
		{
			if (this.m_ResizeDelegate != null)
			{
				this.m_ResizeDelegate();
				return;
			}
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x0000B138 File Offset: 0x0000A138
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x06004909 RID: 18697 RVA: 0x0000B164 File Offset: 0x0000A164
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x0600490A RID: 18698 RVA: 0x0000B190 File Offset: 0x0000A190
		internal ChartEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_CalculateDelegate = null;
			this.m_SeriesChangeDelegate = null;
			this.m_SelectDelegate = null;
			this.m_BeforeDoubleClickDelegate = null;
			this.m_DragOverDelegate = null;
			this.m_DragPlotDelegate = null;
			this.m_BeforeRightClickDelegate = null;
			this.m_MouseMoveDelegate = null;
			this.m_MouseUpDelegate = null;
			this.m_MouseDownDelegate = null;
			this.m_ResizeDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
		}

		// Token: 0x0400092C RID: 2348
		public ChartEvents_CalculateEventHandler m_CalculateDelegate;

		// Token: 0x0400092D RID: 2349
		public ChartEvents_SeriesChangeEventHandler m_SeriesChangeDelegate;

		// Token: 0x0400092E RID: 2350
		public ChartEvents_SelectEventHandler m_SelectDelegate;

		// Token: 0x0400092F RID: 2351
		public ChartEvents_BeforeDoubleClickEventHandler m_BeforeDoubleClickDelegate;

		// Token: 0x04000930 RID: 2352
		public ChartEvents_DragOverEventHandler m_DragOverDelegate;

		// Token: 0x04000931 RID: 2353
		public ChartEvents_DragPlotEventHandler m_DragPlotDelegate;

		// Token: 0x04000932 RID: 2354
		public ChartEvents_BeforeRightClickEventHandler m_BeforeRightClickDelegate;

		// Token: 0x04000933 RID: 2355
		public ChartEvents_MouseMoveEventHandler m_MouseMoveDelegate;

		// Token: 0x04000934 RID: 2356
		public ChartEvents_MouseUpEventHandler m_MouseUpDelegate;

		// Token: 0x04000935 RID: 2357
		public ChartEvents_MouseDownEventHandler m_MouseDownDelegate;

		// Token: 0x04000936 RID: 2358
		public ChartEvents_ResizeEventHandler m_ResizeDelegate;

		// Token: 0x04000937 RID: 2359
		public ChartEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x04000938 RID: 2360
		public ChartEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x04000939 RID: 2361
		public int m_dwCookie;
	}
}
