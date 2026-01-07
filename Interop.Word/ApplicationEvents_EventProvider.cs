using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E6 RID: 486
	internal sealed class ApplicationEvents_EventProvider : ApplicationEvents_Event, IDisposable
	{
		// Token: 0x0600160E RID: 5646 RVA: 0x00004778 File Offset: 0x00003778
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				247,
				9,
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

		// Token: 0x0600160F RID: 5647 RVA: 0x0000488C File Offset: 0x0000388C
		public ApplicationEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000048B4 File Offset: 0x000038B4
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
								ApplicationEvents_SinkHelper applicationEvents_SinkHelper = (ApplicationEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001611 RID: 5649 RVA: 0x00004978 File Offset: 0x00003978
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000A7A RID: 2682
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000A7B RID: 2683
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000A7C RID: 2684
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
