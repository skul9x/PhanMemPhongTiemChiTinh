using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003AA RID: 938
	internal sealed class ChartEvents_EventProvider : ChartEvents_Event, IDisposable
	{
		// Token: 0x0600490B RID: 18699 RVA: 0x0000B238 File Offset: 0x0000A238
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				15,
				68,
				2,
				0,
				0,
				0,
				0,
				0,
				192,
				0,
				0,
				0,
				0,
				0,
				0,
				70
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x0600490C RID: 18700 RVA: 0x0000B34C File Offset: 0x0000A34C
		public void add_Calculate(ChartEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_CalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x0600490D RID: 18701 RVA: 0x0000B3DC File Offset: 0x0000A3DC
		public void remove_Calculate(ChartEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_CalculateDelegate != null && ((chartEvents_SinkHelper.m_CalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x0600490E RID: 18702 RVA: 0x0000B4DC File Offset: 0x0000A4DC
		public void add_SeriesChange(ChartEvents_SeriesChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_SeriesChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x0000B56C File Offset: 0x0000A56C
		public void remove_SeriesChange(ChartEvents_SeriesChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_SeriesChangeDelegate != null && ((chartEvents_SinkHelper.m_SeriesChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x0000B66C File Offset: 0x0000A66C
		public void add_Select(ChartEvents_SelectEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_SelectDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x0000B6FC File Offset: 0x0000A6FC
		public void remove_Select(ChartEvents_SelectEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_SelectDelegate != null && ((chartEvents_SinkHelper.m_SelectDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x0000B7FC File Offset: 0x0000A7FC
		public void add_BeforeDoubleClick(ChartEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_BeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x0000B88C File Offset: 0x0000A88C
		public void remove_BeforeDoubleClick(ChartEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_BeforeDoubleClickDelegate != null && ((chartEvents_SinkHelper.m_BeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004914 RID: 18708 RVA: 0x0000B98C File Offset: 0x0000A98C
		public void add_DragOver(ChartEvents_DragOverEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DragOverDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x0000BA1C File Offset: 0x0000AA1C
		public void remove_DragOver(ChartEvents_DragOverEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DragOverDelegate != null && ((chartEvents_SinkHelper.m_DragOverDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x0000BB1C File Offset: 0x0000AB1C
		public void add_DragPlot(ChartEvents_DragPlotEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DragPlotDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x0000BBAC File Offset: 0x0000ABAC
		public void remove_DragPlot(ChartEvents_DragPlotEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DragPlotDelegate != null && ((chartEvents_SinkHelper.m_DragPlotDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x0000BCAC File Offset: 0x0000ACAC
		public void add_BeforeRightClick(ChartEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_BeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x0000BD3C File Offset: 0x0000AD3C
		public void remove_BeforeRightClick(ChartEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_BeforeRightClickDelegate != null && ((chartEvents_SinkHelper.m_BeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x0000BE3C File Offset: 0x0000AE3C
		public void add_MouseMove(ChartEvents_MouseMoveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseMoveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x0000BECC File Offset: 0x0000AECC
		public void remove_MouseMove(ChartEvents_MouseMoveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseMoveDelegate != null && ((chartEvents_SinkHelper.m_MouseMoveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x0000BFCC File Offset: 0x0000AFCC
		public void add_MouseUp(ChartEvents_MouseUpEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseUpDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x0000C05C File Offset: 0x0000B05C
		public void remove_MouseUp(ChartEvents_MouseUpEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseUpDelegate != null && ((chartEvents_SinkHelper.m_MouseUpDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x0000C15C File Offset: 0x0000B15C
		public void add_MouseDown(ChartEvents_MouseDownEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseDownDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x0000C1EC File Offset: 0x0000B1EC
		public void remove_MouseDown(ChartEvents_MouseDownEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseDownDelegate != null && ((chartEvents_SinkHelper.m_MouseDownDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0000C2EC File Offset: 0x0000B2EC
		public void add_Resize(ChartEvents_ResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_ResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x0000C37C File Offset: 0x0000B37C
		public void remove_Resize(ChartEvents_ResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_ResizeDelegate != null && ((chartEvents_SinkHelper.m_ResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004922 RID: 18722 RVA: 0x0000C47C File Offset: 0x0000B47C
		public void add_Deactivate(ChartEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x0000C50C File Offset: 0x0000B50C
		public void remove_Deactivate(ChartEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DeactivateDelegate != null && ((chartEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x0000C60C File Offset: 0x0000B60C
		public void add_Activate(ChartEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x0000C69C File Offset: 0x0000B69C
		public void remove_Activate(ChartEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_ActivateDelegate != null && ((chartEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x0000C79C File Offset: 0x0000B79C
		public ChartEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x0000C7C4 File Offset: 0x0000B7C4
		public override void Finalize()
		{
			lock (this)
			{
				try
				{
					if (this.m_ConnectionPoint != null)
					{
						int count = this.m_aEventSinkHelpers.Count;
						int num = 0;
						if (0 < count)
						{
							do
							{
								ChartEvents_SinkHelper chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
								num++;
							}
							while (num < count);
						}
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x0000C888 File Offset: 0x0000B888
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400093A RID: 2362
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400093B RID: 2363
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400093C RID: 2364
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
