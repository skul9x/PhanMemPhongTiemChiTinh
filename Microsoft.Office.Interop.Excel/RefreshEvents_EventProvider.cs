using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A2 RID: 930
	internal sealed class RefreshEvents_EventProvider : RefreshEvents_Event, IDisposable
	{
		// Token: 0x06004868 RID: 18536 RVA: 0x0000574C File Offset: 0x0000474C
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				27,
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

		// Token: 0x06004869 RID: 18537 RVA: 0x00005860 File Offset: 0x00004860
		public void add_AfterRefresh(RefreshEvents_AfterRefreshEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RefreshEvents_SinkHelper refreshEvents_SinkHelper = new RefreshEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)refreshEvents_SinkHelper, out dwCookie);
				refreshEvents_SinkHelper.m_dwCookie = dwCookie;
				refreshEvents_SinkHelper.m_AfterRefreshDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)refreshEvents_SinkHelper);
			}
		}

		// Token: 0x0600486A RID: 18538 RVA: 0x000058F0 File Offset: 0x000048F0
		public void remove_AfterRefresh(RefreshEvents_AfterRefreshEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					RefreshEvents_SinkHelper refreshEvents_SinkHelper;
					for (;;)
					{
						refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (refreshEvents_SinkHelper.m_AfterRefreshDelegate != null && ((refreshEvents_SinkHelper.m_AfterRefreshDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600486B RID: 18539 RVA: 0x000059F0 File Offset: 0x000049F0
		public void add_BeforeRefresh(RefreshEvents_BeforeRefreshEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RefreshEvents_SinkHelper refreshEvents_SinkHelper = new RefreshEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)refreshEvents_SinkHelper, out dwCookie);
				refreshEvents_SinkHelper.m_dwCookie = dwCookie;
				refreshEvents_SinkHelper.m_BeforeRefreshDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)refreshEvents_SinkHelper);
			}
		}

		// Token: 0x0600486C RID: 18540 RVA: 0x00005A80 File Offset: 0x00004A80
		public void remove_BeforeRefresh(RefreshEvents_BeforeRefreshEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					RefreshEvents_SinkHelper refreshEvents_SinkHelper;
					for (;;)
					{
						refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (refreshEvents_SinkHelper.m_BeforeRefreshDelegate != null && ((refreshEvents_SinkHelper.m_BeforeRefreshDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600486D RID: 18541 RVA: 0x00005B80 File Offset: 0x00004B80
		public RefreshEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x00005BA8 File Offset: 0x00004BA8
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
								RefreshEvents_SinkHelper refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600486F RID: 18543 RVA: 0x00005C6C File Offset: 0x00004C6C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040008F3 RID: 2291
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040008F4 RID: 2292
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040008F5 RID: 2293
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
