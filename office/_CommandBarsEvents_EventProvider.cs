using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000101 RID: 257
	internal sealed class _CommandBarsEvents_EventProvider : _CommandBarsEvents_Event, IDisposable
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x000024C0 File Offset: 0x000014C0
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				82,
				3,
				12,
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

		// Token: 0x060008A2 RID: 2210 RVA: 0x000025D4 File Offset: 0x000015D4
		public void add_OnUpdate(_CommandBarsEvents_OnUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper = new _CommandBarsEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarsEvents_SinkHelper, out dwCookie);
				commandBarsEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarsEvents_SinkHelper.m_OnUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarsEvents_SinkHelper);
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00002664 File Offset: 0x00001664
		public void remove_OnUpdate(_CommandBarsEvents_OnUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper;
					for (;;)
					{
						commandBarsEvents_SinkHelper = (_CommandBarsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (commandBarsEvents_SinkHelper.m_OnUpdateDelegate != null && ((commandBarsEvents_SinkHelper.m_OnUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(commandBarsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008A4 RID: 2212 RVA: 0x00002764 File Offset: 0x00001764
		public _CommandBarsEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0000278C File Offset: 0x0000178C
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
								_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper = (_CommandBarsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008A6 RID: 2214 RVA: 0x00002850 File Offset: 0x00001850
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400061D RID: 1565
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400061E RID: 1566
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400061F RID: 1567
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
