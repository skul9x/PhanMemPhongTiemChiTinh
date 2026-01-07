using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FF RID: 255
	internal sealed class _CommandBarButtonEvents_EventProvider : _CommandBarButtonEvents_Event, IDisposable
	{
		// Token: 0x06000899 RID: 2201 RVA: 0x000020B4 File Offset: 0x000010B4
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				81,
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

		// Token: 0x0600089A RID: 2202 RVA: 0x000021C8 File Offset: 0x000011C8
		public void add_Click(_CommandBarButtonEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper = new _CommandBarButtonEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarButtonEvents_SinkHelper, out dwCookie);
				commandBarButtonEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarButtonEvents_SinkHelper.m_ClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarButtonEvents_SinkHelper);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00002258 File Offset: 0x00001258
		public void remove_Click(_CommandBarButtonEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper;
					for (;;)
					{
						commandBarButtonEvents_SinkHelper = (_CommandBarButtonEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (commandBarButtonEvents_SinkHelper.m_ClickDelegate != null && ((commandBarButtonEvents_SinkHelper.m_ClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(commandBarButtonEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600089C RID: 2204 RVA: 0x00002358 File Offset: 0x00001358
		public _CommandBarButtonEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00002380 File Offset: 0x00001380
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
								_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper = (_CommandBarButtonEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarButtonEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600089E RID: 2206 RVA: 0x00002444 File Offset: 0x00001444
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000618 RID: 1560
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000619 RID: 1561
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400061A RID: 1562
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
