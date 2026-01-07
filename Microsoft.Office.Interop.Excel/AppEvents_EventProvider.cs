using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A4 RID: 932
	internal sealed class AppEvents_EventProvider : AppEvents_Event, IDisposable
	{
		// Token: 0x06004890 RID: 18576 RVA: 0x00006440 File Offset: 0x00005440
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				19,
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

		// Token: 0x06004891 RID: 18577 RVA: 0x00006554 File Offset: 0x00005554
		public void add_AfterCalculate(AppEvents_AfterCalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_AfterCalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x000065E4 File Offset: 0x000055E4
		public void remove_AfterCalculate(AppEvents_AfterCalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_AfterCalculateDelegate != null && ((appEvents_SinkHelper.m_AfterCalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004893 RID: 18579 RVA: 0x000066E4 File Offset: 0x000056E4
		public void add_WorkbookRowsetComplete(AppEvents_WorkbookRowsetCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookRowsetCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x00006774 File Offset: 0x00005774
		public void remove_WorkbookRowsetComplete(AppEvents_WorkbookRowsetCompleteEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookRowsetCompleteDelegate != null && ((appEvents_SinkHelper.m_WorkbookRowsetCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004895 RID: 18581 RVA: 0x00006874 File Offset: 0x00005874
		public void add_WorkbookAfterXmlExport(AppEvents_WorkbookAfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x00006904 File Offset: 0x00005904
		public void remove_WorkbookAfterXmlExport(AppEvents_WorkbookAfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate != null && ((appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004897 RID: 18583 RVA: 0x00006A04 File Offset: 0x00005A04
		public void add_WorkbookBeforeXmlExport(AppEvents_WorkbookBeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x00006A94 File Offset: 0x00005A94
		public void remove_WorkbookBeforeXmlExport(AppEvents_WorkbookBeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06004899 RID: 18585 RVA: 0x00006B94 File Offset: 0x00005B94
		public void add_WorkbookAfterXmlImport(AppEvents_WorkbookAfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x00006C24 File Offset: 0x00005C24
		public void remove_WorkbookAfterXmlImport(AppEvents_WorkbookAfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate != null && ((appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600489B RID: 18587 RVA: 0x00006D24 File Offset: 0x00005D24
		public void add_WorkbookBeforeXmlImport(AppEvents_WorkbookBeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x00006DB4 File Offset: 0x00005DB4
		public void remove_WorkbookBeforeXmlImport(AppEvents_WorkbookBeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600489D RID: 18589 RVA: 0x00006EB4 File Offset: 0x00005EB4
		public void add_WorkbookSync(AppEvents_WorkbookSyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookSyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x00006F44 File Offset: 0x00005F44
		public void remove_WorkbookSync(AppEvents_WorkbookSyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookSyncDelegate != null && ((appEvents_SinkHelper.m_WorkbookSyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600489F RID: 18591 RVA: 0x00007044 File Offset: 0x00006044
		public void add_WorkbookPivotTableOpenConnection(AppEvents_WorkbookPivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x000070D4 File Offset: 0x000060D4
		public void remove_WorkbookPivotTableOpenConnection(AppEvents_WorkbookPivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate != null && ((appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048A1 RID: 18593 RVA: 0x000071D4 File Offset: 0x000061D4
		public void add_WorkbookPivotTableCloseConnection(AppEvents_WorkbookPivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x00007264 File Offset: 0x00006264
		public void remove_WorkbookPivotTableCloseConnection(AppEvents_WorkbookPivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate != null && ((appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048A3 RID: 18595 RVA: 0x00007364 File Offset: 0x00006364
		public void add_SheetPivotTableUpdate(AppEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x000073F4 File Offset: 0x000063F4
		public void remove_SheetPivotTableUpdate(AppEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate != null && ((appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048A5 RID: 18597 RVA: 0x000074F4 File Offset: 0x000064F4
		public void add_SheetFollowHyperlink(AppEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00007584 File Offset: 0x00006584
		public void remove_SheetFollowHyperlink(AppEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate != null && ((appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048A7 RID: 18599 RVA: 0x00007684 File Offset: 0x00006684
		public void add_WindowDeactivate(AppEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048A8 RID: 18600 RVA: 0x00007714 File Offset: 0x00006714
		public void remove_WindowDeactivate(AppEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowDeactivateDelegate != null && ((appEvents_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048A9 RID: 18601 RVA: 0x00007814 File Offset: 0x00006814
		public void add_WindowActivate(AppEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x000078A4 File Offset: 0x000068A4
		public void remove_WindowActivate(AppEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowActivateDelegate != null && ((appEvents_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048AB RID: 18603 RVA: 0x000079A4 File Offset: 0x000069A4
		public void add_WindowResize(AppEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x00007A34 File Offset: 0x00006A34
		public void remove_WindowResize(AppEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowResizeDelegate != null && ((appEvents_SinkHelper.m_WindowResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048AD RID: 18605 RVA: 0x00007B34 File Offset: 0x00006B34
		public void add_WorkbookAddinUninstall(AppEvents_WorkbookAddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048AE RID: 18606 RVA: 0x00007BC4 File Offset: 0x00006BC4
		public void remove_WorkbookAddinUninstall(AppEvents_WorkbookAddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate != null && ((appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048AF RID: 18607 RVA: 0x00007CC4 File Offset: 0x00006CC4
		public void add_WorkbookAddinInstall(AppEvents_WorkbookAddinInstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAddinInstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048B0 RID: 18608 RVA: 0x00007D54 File Offset: 0x00006D54
		public void remove_WorkbookAddinInstall(AppEvents_WorkbookAddinInstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAddinInstallDelegate != null && ((appEvents_SinkHelper.m_WorkbookAddinInstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048B1 RID: 18609 RVA: 0x00007E54 File Offset: 0x00006E54
		public void add_WorkbookNewSheet(AppEvents_WorkbookNewSheetEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookNewSheetDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x00007EE4 File Offset: 0x00006EE4
		public void remove_WorkbookNewSheet(AppEvents_WorkbookNewSheetEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookNewSheetDelegate != null && ((appEvents_SinkHelper.m_WorkbookNewSheetDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048B3 RID: 18611 RVA: 0x00007FE4 File Offset: 0x00006FE4
		public void add_WorkbookBeforePrint(AppEvents_WorkbookBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x00008074 File Offset: 0x00007074
		public void remove_WorkbookBeforePrint(AppEvents_WorkbookBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforePrintDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048B5 RID: 18613 RVA: 0x00008174 File Offset: 0x00007174
		public void add_WorkbookBeforeSave(AppEvents_WorkbookBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x00008204 File Offset: 0x00007204
		public void remove_WorkbookBeforeSave(AppEvents_WorkbookBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048B7 RID: 18615 RVA: 0x00008304 File Offset: 0x00007304
		public void add_WorkbookBeforeClose(AppEvents_WorkbookBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x00008394 File Offset: 0x00007394
		public void remove_WorkbookBeforeClose(AppEvents_WorkbookBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048B9 RID: 18617 RVA: 0x00008494 File Offset: 0x00007494
		public void add_WorkbookDeactivate(AppEvents_WorkbookDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048BA RID: 18618 RVA: 0x00008524 File Offset: 0x00007524
		public void remove_WorkbookDeactivate(AppEvents_WorkbookDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookDeactivateDelegate != null && ((appEvents_SinkHelper.m_WorkbookDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048BB RID: 18619 RVA: 0x00008624 File Offset: 0x00007624
		public void add_WorkbookActivate(AppEvents_WorkbookActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x000086B4 File Offset: 0x000076B4
		public void remove_WorkbookActivate(AppEvents_WorkbookActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookActivateDelegate != null && ((appEvents_SinkHelper.m_WorkbookActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048BD RID: 18621 RVA: 0x000087B4 File Offset: 0x000077B4
		public void add_WorkbookOpen(AppEvents_WorkbookOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x00008844 File Offset: 0x00007844
		public void remove_WorkbookOpen(AppEvents_WorkbookOpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookOpenDelegate != null && ((appEvents_SinkHelper.m_WorkbookOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048BF RID: 18623 RVA: 0x00008944 File Offset: 0x00007944
		public void add_SheetChange(AppEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x000089D4 File Offset: 0x000079D4
		public void remove_SheetChange(AppEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetChangeDelegate != null && ((appEvents_SinkHelper.m_SheetChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048C1 RID: 18625 RVA: 0x00008AD4 File Offset: 0x00007AD4
		public void add_SheetCalculate(AppEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetCalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x00008B64 File Offset: 0x00007B64
		public void remove_SheetCalculate(AppEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetCalculateDelegate != null && ((appEvents_SinkHelper.m_SheetCalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048C3 RID: 18627 RVA: 0x00008C64 File Offset: 0x00007C64
		public void add_SheetDeactivate(AppEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x00008CF4 File Offset: 0x00007CF4
		public void remove_SheetDeactivate(AppEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetDeactivateDelegate != null && ((appEvents_SinkHelper.m_SheetDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048C5 RID: 18629 RVA: 0x00008DF4 File Offset: 0x00007DF4
		public void add_SheetActivate(AppEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x00008E84 File Offset: 0x00007E84
		public void remove_SheetActivate(AppEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetActivateDelegate != null && ((appEvents_SinkHelper.m_SheetActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048C7 RID: 18631 RVA: 0x00008F84 File Offset: 0x00007F84
		public void add_SheetBeforeRightClick(AppEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048C8 RID: 18632 RVA: 0x00009014 File Offset: 0x00008014
		public void remove_SheetBeforeRightClick(AppEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetBeforeRightClickDelegate != null && ((appEvents_SinkHelper.m_SheetBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048C9 RID: 18633 RVA: 0x00009114 File Offset: 0x00008114
		public void add_SheetBeforeDoubleClick(AppEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x000091A4 File Offset: 0x000081A4
		public void remove_SheetBeforeDoubleClick(AppEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate != null && ((appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048CB RID: 18635 RVA: 0x000092A4 File Offset: 0x000082A4
		public void add_SheetSelectionChange(AppEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x00009334 File Offset: 0x00008334
		public void remove_SheetSelectionChange(AppEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetSelectionChangeDelegate != null && ((appEvents_SinkHelper.m_SheetSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048CD RID: 18637 RVA: 0x00009434 File Offset: 0x00008434
		public void add_NewWorkbook(AppEvents_NewWorkbookEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_NewWorkbookDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x060048CE RID: 18638 RVA: 0x000094C4 File Offset: 0x000084C4
		public void remove_NewWorkbook(AppEvents_NewWorkbookEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_NewWorkbookDelegate != null && ((appEvents_SinkHelper.m_NewWorkbookDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048CF RID: 18639 RVA: 0x000095C4 File Offset: 0x000085C4
		public AppEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060048D0 RID: 18640 RVA: 0x000095EC File Offset: 0x000085EC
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
								AppEvents_SinkHelper appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048D1 RID: 18641 RVA: 0x000096B0 File Offset: 0x000086B0
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000916 RID: 2326
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000917 RID: 2327
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000918 RID: 2328
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
