using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000353 RID: 851
	internal sealed class ApplicationEvents_EventProvider : ApplicationEvents_Event, IDisposable
	{
		// Token: 0x060025E8 RID: 9704 RVA: 0x00002664 File Offset: 0x00001664
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00002778 File Offset: 0x00001778
		public ApplicationEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000027A0 File Offset: 0x000017A0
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

		// Token: 0x060025EB RID: 9707 RVA: 0x00002864 File Offset: 0x00001864
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000FC7 RID: 4039
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000FC8 RID: 4040
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000FC9 RID: 4041
		private IConnectionPoint m_ConnectionPoint;
	}
}
