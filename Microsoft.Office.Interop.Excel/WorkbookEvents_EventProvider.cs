using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A0 RID: 928
	internal sealed class WorkbookEvents_EventProvider : WorkbookEvents_Event, IDisposable
	{
		// Token: 0x06004827 RID: 18471 RVA: 0x00002744 File Offset: 0x00001744
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				18,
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

		// Token: 0x06004828 RID: 18472 RVA: 0x00002858 File Offset: 0x00001858
		public void add_RowsetComplete(WorkbookEvents_RowsetCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_RowsetCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x000028E8 File Offset: 0x000018E8
		public void remove_RowsetComplete(WorkbookEvents_RowsetCompleteEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_RowsetCompleteDelegate != null && ((workbookEvents_SinkHelper.m_RowsetCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600482A RID: 18474 RVA: 0x000029E8 File Offset: 0x000019E8
		public void add_AfterXmlExport(WorkbookEvents_AfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AfterXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x00002A78 File Offset: 0x00001A78
		public void remove_AfterXmlExport(WorkbookEvents_AfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AfterXmlExportDelegate != null && ((workbookEvents_SinkHelper.m_AfterXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600482C RID: 18476 RVA: 0x00002B78 File Offset: 0x00001B78
		public void add_BeforeXmlExport(WorkbookEvents_BeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x00002C08 File Offset: 0x00001C08
		public void remove_BeforeXmlExport(WorkbookEvents_BeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeXmlExportDelegate != null && ((workbookEvents_SinkHelper.m_BeforeXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600482E RID: 18478 RVA: 0x00002D08 File Offset: 0x00001D08
		public void add_AfterXmlImport(WorkbookEvents_AfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AfterXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x00002D98 File Offset: 0x00001D98
		public void remove_AfterXmlImport(WorkbookEvents_AfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AfterXmlImportDelegate != null && ((workbookEvents_SinkHelper.m_AfterXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004830 RID: 18480 RVA: 0x00002E98 File Offset: 0x00001E98
		public void add_BeforeXmlImport(WorkbookEvents_BeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x00002F28 File Offset: 0x00001F28
		public void remove_BeforeXmlImport(WorkbookEvents_BeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeXmlImportDelegate != null && ((workbookEvents_SinkHelper.m_BeforeXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004832 RID: 18482 RVA: 0x00003028 File Offset: 0x00002028
		public void add_Sync(WorkbookEvents_SyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x000030B8 File Offset: 0x000020B8
		public void remove_Sync(WorkbookEvents_SyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SyncDelegate != null && ((workbookEvents_SinkHelper.m_SyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004834 RID: 18484 RVA: 0x000031B8 File Offset: 0x000021B8
		public void add_PivotTableOpenConnection(WorkbookEvents_PivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x00003248 File Offset: 0x00002248
		public void remove_PivotTableOpenConnection(WorkbookEvents_PivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate != null && ((workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004836 RID: 18486 RVA: 0x00003348 File Offset: 0x00002348
		public void add_PivotTableCloseConnection(WorkbookEvents_PivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x000033D8 File Offset: 0x000023D8
		public void remove_PivotTableCloseConnection(WorkbookEvents_PivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate != null && ((workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004838 RID: 18488 RVA: 0x000034D8 File Offset: 0x000024D8
		public void add_SheetPivotTableUpdate(WorkbookEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004839 RID: 18489 RVA: 0x00003568 File Offset: 0x00002568
		public void remove_SheetPivotTableUpdate(WorkbookEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate != null && ((workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600483A RID: 18490 RVA: 0x00003668 File Offset: 0x00002668
		public void add_SheetFollowHyperlink(WorkbookEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x000036F8 File Offset: 0x000026F8
		public void remove_SheetFollowHyperlink(WorkbookEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate != null && ((workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600483C RID: 18492 RVA: 0x000037F8 File Offset: 0x000027F8
		public void add_SheetChange(WorkbookEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x00003888 File Offset: 0x00002888
		public void remove_SheetChange(WorkbookEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetChangeDelegate != null && ((workbookEvents_SinkHelper.m_SheetChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600483E RID: 18494 RVA: 0x00003988 File Offset: 0x00002988
		public void add_SheetCalculate(WorkbookEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetCalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x00003A18 File Offset: 0x00002A18
		public void remove_SheetCalculate(WorkbookEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetCalculateDelegate != null && ((workbookEvents_SinkHelper.m_SheetCalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004840 RID: 18496 RVA: 0x00003B18 File Offset: 0x00002B18
		public void add_SheetDeactivate(WorkbookEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x00003BA8 File Offset: 0x00002BA8
		public void remove_SheetDeactivate(WorkbookEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetDeactivateDelegate != null && ((workbookEvents_SinkHelper.m_SheetDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004842 RID: 18498 RVA: 0x00003CA8 File Offset: 0x00002CA8
		public void add_SheetActivate(WorkbookEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x00003D38 File Offset: 0x00002D38
		public void remove_SheetActivate(WorkbookEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetActivateDelegate != null && ((workbookEvents_SinkHelper.m_SheetActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004844 RID: 18500 RVA: 0x00003E38 File Offset: 0x00002E38
		public void add_SheetBeforeRightClick(WorkbookEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x00003EC8 File Offset: 0x00002EC8
		public void remove_SheetBeforeRightClick(WorkbookEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate != null && ((workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004846 RID: 18502 RVA: 0x00003FC8 File Offset: 0x00002FC8
		public void add_SheetBeforeDoubleClick(WorkbookEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x00004058 File Offset: 0x00003058
		public void remove_SheetBeforeDoubleClick(WorkbookEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate != null && ((workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004848 RID: 18504 RVA: 0x00004158 File Offset: 0x00003158
		public void add_SheetSelectionChange(WorkbookEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004849 RID: 18505 RVA: 0x000041E8 File Offset: 0x000031E8
		public void remove_SheetSelectionChange(WorkbookEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate != null && ((workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600484A RID: 18506 RVA: 0x000042E8 File Offset: 0x000032E8
		public void add_WindowDeactivate(WorkbookEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600484B RID: 18507 RVA: 0x00004378 File Offset: 0x00003378
		public void remove_WindowDeactivate(WorkbookEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowDeactivateDelegate != null && ((workbookEvents_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600484C RID: 18508 RVA: 0x00004478 File Offset: 0x00003478
		public void add_WindowActivate(WorkbookEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600484D RID: 18509 RVA: 0x00004508 File Offset: 0x00003508
		public void remove_WindowActivate(WorkbookEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowActivateDelegate != null && ((workbookEvents_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600484E RID: 18510 RVA: 0x00004608 File Offset: 0x00003608
		public void add_WindowResize(WorkbookEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x00004698 File Offset: 0x00003698
		public void remove_WindowResize(WorkbookEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowResizeDelegate != null && ((workbookEvents_SinkHelper.m_WindowResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004850 RID: 18512 RVA: 0x00004798 File Offset: 0x00003798
		public void add_AddinUninstall(WorkbookEvents_AddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AddinUninstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x00004828 File Offset: 0x00003828
		public void remove_AddinUninstall(WorkbookEvents_AddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AddinUninstallDelegate != null && ((workbookEvents_SinkHelper.m_AddinUninstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004852 RID: 18514 RVA: 0x00004928 File Offset: 0x00003928
		public void add_AddinInstall(WorkbookEvents_AddinInstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AddinInstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x000049B8 File Offset: 0x000039B8
		public void remove_AddinInstall(WorkbookEvents_AddinInstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AddinInstallDelegate != null && ((workbookEvents_SinkHelper.m_AddinInstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004854 RID: 18516 RVA: 0x00004AB8 File Offset: 0x00003AB8
		public void add_NewSheet(WorkbookEvents_NewSheetEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_NewSheetDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004855 RID: 18517 RVA: 0x00004B48 File Offset: 0x00003B48
		public void remove_NewSheet(WorkbookEvents_NewSheetEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_NewSheetDelegate != null && ((workbookEvents_SinkHelper.m_NewSheetDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004856 RID: 18518 RVA: 0x00004C48 File Offset: 0x00003C48
		public void add_BeforePrint(WorkbookEvents_BeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x00004CD8 File Offset: 0x00003CD8
		public void remove_BeforePrint(WorkbookEvents_BeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforePrintDelegate != null && ((workbookEvents_SinkHelper.m_BeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004858 RID: 18520 RVA: 0x00004DD8 File Offset: 0x00003DD8
		public void add_BeforeSave(WorkbookEvents_BeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004859 RID: 18521 RVA: 0x00004E68 File Offset: 0x00003E68
		public void remove_BeforeSave(WorkbookEvents_BeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeSaveDelegate != null && ((workbookEvents_SinkHelper.m_BeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600485A RID: 18522 RVA: 0x00004F68 File Offset: 0x00003F68
		public void add_BeforeClose(WorkbookEvents_BeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600485B RID: 18523 RVA: 0x00004FF8 File Offset: 0x00003FF8
		public void remove_BeforeClose(WorkbookEvents_BeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeCloseDelegate != null && ((workbookEvents_SinkHelper.m_BeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600485C RID: 18524 RVA: 0x000050F8 File Offset: 0x000040F8
		public void add_Deactivate(WorkbookEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600485D RID: 18525 RVA: 0x00005188 File Offset: 0x00004188
		public void remove_Deactivate(WorkbookEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_DeactivateDelegate != null && ((workbookEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600485E RID: 18526 RVA: 0x00005288 File Offset: 0x00004288
		public void add_Activate(WorkbookEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x00005318 File Offset: 0x00004318
		public void remove_Activate(WorkbookEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_ActivateDelegate != null && ((workbookEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004860 RID: 18528 RVA: 0x00005418 File Offset: 0x00004418
		public void add_Open(WorkbookEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x000054A8 File Offset: 0x000044A8
		public void remove_Open(WorkbookEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_OpenDelegate != null && ((workbookEvents_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004862 RID: 18530 RVA: 0x000055A8 File Offset: 0x000045A8
		public WorkbookEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06004863 RID: 18531 RVA: 0x000055D0 File Offset: 0x000045D0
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
								WorkbookEvents_SinkHelper workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004864 RID: 18532 RVA: 0x00005694 File Offset: 0x00004694
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040008ED RID: 2285
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040008EE RID: 2286
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040008EF RID: 2287
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
