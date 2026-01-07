using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x02000227 RID: 551
	internal sealed class ReplicationSink_EventProvider : ReplicationSink_Event, IDisposable
	{
		// Token: 0x060032BF RID: 12991 RVA: 0x0000327C File Offset: 0x0000227C
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				9,
				16,
				3,
				16,
				96,
				226,
				207,
				17,
				174,
				104,
				0,
				170,
				0,
				74,
				52,
				213
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x00003390 File Offset: 0x00002390
		public void add_StatusMessage(ReplicationSink_StatusMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ReplicationSink_SinkHelper replicationSink_SinkHelper = new ReplicationSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)replicationSink_SinkHelper, out dwCookie);
				replicationSink_SinkHelper.m_dwCookie = dwCookie;
				replicationSink_SinkHelper.m_StatusMessageDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)replicationSink_SinkHelper);
			}
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x00003420 File Offset: 0x00002420
		public void remove_StatusMessage(ReplicationSink_StatusMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ReplicationSink_SinkHelper replicationSink_SinkHelper;
						for (;;)
						{
							replicationSink_SinkHelper = (ReplicationSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (replicationSink_SinkHelper.m_StatusMessageDelegate != null && ((replicationSink_SinkHelper.m_StatusMessageDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(replicationSink_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x00003530 File Offset: 0x00002530
		public void add_PercentComplete(ReplicationSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ReplicationSink_SinkHelper replicationSink_SinkHelper = new ReplicationSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)replicationSink_SinkHelper, out dwCookie);
				replicationSink_SinkHelper.m_dwCookie = dwCookie;
				replicationSink_SinkHelper.m_PercentCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)replicationSink_SinkHelper);
			}
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x000035C0 File Offset: 0x000025C0
		public void remove_PercentComplete(ReplicationSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ReplicationSink_SinkHelper replicationSink_SinkHelper;
						for (;;)
						{
							replicationSink_SinkHelper = (ReplicationSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (replicationSink_SinkHelper.m_PercentCompleteDelegate != null && ((replicationSink_SinkHelper.m_PercentCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(replicationSink_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000036D0 File Offset: 0x000026D0
		public ReplicationSink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x000036F8 File Offset: 0x000026F8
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
								ReplicationSink_SinkHelper replicationSink_SinkHelper = (ReplicationSink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(replicationSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032C6 RID: 12998 RVA: 0x000037BC File Offset: 0x000027BC
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000583 RID: 1411
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000584 RID: 1412
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000585 RID: 1413
		private IConnectionPoint m_ConnectionPoint;
	}
}
