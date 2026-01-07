using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A7 RID: 935
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocEvents_SinkHelper : DocEvents
	{
		// Token: 0x060048DD RID: 18653 RVA: 0x00009CA0 File Offset: 0x00008CA0
		public void PivotTableUpdate(PivotTable A_1)
		{
			if (this.m_PivotTableUpdateDelegate != null)
			{
				this.m_PivotTableUpdateDelegate(A_1);
				return;
			}
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x00009CD0 File Offset: 0x00008CD0
		public void FollowHyperlink(Hyperlink A_1)
		{
			if (this.m_FollowHyperlinkDelegate != null)
			{
				this.m_FollowHyperlinkDelegate(A_1);
				return;
			}
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x00009D00 File Offset: 0x00008D00
		public void Change(Range A_1)
		{
			if (this.m_ChangeDelegate != null)
			{
				this.m_ChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x00009D30 File Offset: 0x00008D30
		public void Calculate()
		{
			if (this.m_CalculateDelegate != null)
			{
				this.m_CalculateDelegate();
				return;
			}
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x00009D5C File Offset: 0x00008D5C
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x00009D88 File Offset: 0x00008D88
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x00009DB4 File Offset: 0x00008DB4
		public void BeforeRightClick(Range A_1, ref bool A_2)
		{
			if (this.m_BeforeRightClickDelegate != null)
			{
				this.m_BeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x00009DE8 File Offset: 0x00008DE8
		public void BeforeDoubleClick(Range A_1, ref bool A_2)
		{
			if (this.m_BeforeDoubleClickDelegate != null)
			{
				this.m_BeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x00009E1C File Offset: 0x00008E1C
		public void SelectionChange(Range A_1)
		{
			if (this.m_SelectionChangeDelegate != null)
			{
				this.m_SelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x00009E4C File Offset: 0x00008E4C
		internal DocEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_PivotTableUpdateDelegate = null;
			this.m_FollowHyperlinkDelegate = null;
			this.m_ChangeDelegate = null;
			this.m_CalculateDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
			this.m_BeforeRightClickDelegate = null;
			this.m_BeforeDoubleClickDelegate = null;
			this.m_SelectionChangeDelegate = null;
		}

		// Token: 0x0400091F RID: 2335
		public DocEvents_PivotTableUpdateEventHandler m_PivotTableUpdateDelegate;

		// Token: 0x04000920 RID: 2336
		public DocEvents_FollowHyperlinkEventHandler m_FollowHyperlinkDelegate;

		// Token: 0x04000921 RID: 2337
		public DocEvents_ChangeEventHandler m_ChangeDelegate;

		// Token: 0x04000922 RID: 2338
		public DocEvents_CalculateEventHandler m_CalculateDelegate;

		// Token: 0x04000923 RID: 2339
		public DocEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x04000924 RID: 2340
		public DocEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x04000925 RID: 2341
		public DocEvents_BeforeRightClickEventHandler m_BeforeRightClickDelegate;

		// Token: 0x04000926 RID: 2342
		public DocEvents_BeforeDoubleClickEventHandler m_BeforeDoubleClickDelegate;

		// Token: 0x04000927 RID: 2343
		public DocEvents_SelectionChangeEventHandler m_SelectionChangeDelegate;

		// Token: 0x04000928 RID: 2344
		public int m_dwCookie;
	}
}
