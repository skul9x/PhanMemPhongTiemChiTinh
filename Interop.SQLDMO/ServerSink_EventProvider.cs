using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x0200022D RID: 557
	internal sealed class ServerSink_EventProvider : ServerSink_Event, IDisposable
	{
		// Token: 0x060032E6 RID: 13030 RVA: 0x00004710 File Offset: 0x00003710
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				9,
				2,
				2,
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

		// Token: 0x060032E7 RID: 13031 RVA: 0x00004824 File Offset: 0x00003824
		public void add_QueryTimeout(ServerSink_QueryTimeoutEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ServerSink_SinkHelper serverSink_SinkHelper = new ServerSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)serverSink_SinkHelper, out dwCookie);
				serverSink_SinkHelper.m_dwCookie = dwCookie;
				serverSink_SinkHelper.m_QueryTimeoutDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)serverSink_SinkHelper);
			}
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x000048B4 File Offset: 0x000038B4
		public void remove_QueryTimeout(ServerSink_QueryTimeoutEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ServerSink_SinkHelper serverSink_SinkHelper;
						for (;;)
						{
							serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (serverSink_SinkHelper.m_QueryTimeoutDelegate != null && ((serverSink_SinkHelper.m_QueryTimeoutDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032E9 RID: 13033 RVA: 0x000049C4 File Offset: 0x000039C4
		public void add_ServerMessage(ServerSink_ServerMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ServerSink_SinkHelper serverSink_SinkHelper = new ServerSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)serverSink_SinkHelper, out dwCookie);
				serverSink_SinkHelper.m_dwCookie = dwCookie;
				serverSink_SinkHelper.m_ServerMessageDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)serverSink_SinkHelper);
			}
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x00004A54 File Offset: 0x00003A54
		public void remove_ServerMessage(ServerSink_ServerMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ServerSink_SinkHelper serverSink_SinkHelper;
						for (;;)
						{
							serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (serverSink_SinkHelper.m_ServerMessageDelegate != null && ((serverSink_SinkHelper.m_ServerMessageDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032EB RID: 13035 RVA: 0x00004B64 File Offset: 0x00003B64
		public void add_ConnectionBroken(ServerSink_ConnectionBrokenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ServerSink_SinkHelper serverSink_SinkHelper = new ServerSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)serverSink_SinkHelper, out dwCookie);
				serverSink_SinkHelper.m_dwCookie = dwCookie;
				serverSink_SinkHelper.m_ConnectionBrokenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)serverSink_SinkHelper);
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x00004BF4 File Offset: 0x00003BF4
		public void remove_ConnectionBroken(ServerSink_ConnectionBrokenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ServerSink_SinkHelper serverSink_SinkHelper;
						for (;;)
						{
							serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (serverSink_SinkHelper.m_ConnectionBrokenDelegate != null && ((serverSink_SinkHelper.m_ConnectionBrokenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032ED RID: 13037 RVA: 0x00004D04 File Offset: 0x00003D04
		public void add_RemoteLoginFailed(ServerSink_RemoteLoginFailedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ServerSink_SinkHelper serverSink_SinkHelper = new ServerSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)serverSink_SinkHelper, out dwCookie);
				serverSink_SinkHelper.m_dwCookie = dwCookie;
				serverSink_SinkHelper.m_RemoteLoginFailedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)serverSink_SinkHelper);
			}
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x00004D94 File Offset: 0x00003D94
		public void remove_RemoteLoginFailed(ServerSink_RemoteLoginFailedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ServerSink_SinkHelper serverSink_SinkHelper;
						for (;;)
						{
							serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (serverSink_SinkHelper.m_RemoteLoginFailedDelegate != null && ((serverSink_SinkHelper.m_RemoteLoginFailedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032EF RID: 13039 RVA: 0x00004EA4 File Offset: 0x00003EA4
		public void add_CommandSent(ServerSink_CommandSentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ServerSink_SinkHelper serverSink_SinkHelper = new ServerSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)serverSink_SinkHelper, out dwCookie);
				serverSink_SinkHelper.m_dwCookie = dwCookie;
				serverSink_SinkHelper.m_CommandSentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)serverSink_SinkHelper);
			}
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x00004F34 File Offset: 0x00003F34
		public void remove_CommandSent(ServerSink_CommandSentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ServerSink_SinkHelper serverSink_SinkHelper;
						for (;;)
						{
							serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (serverSink_SinkHelper.m_CommandSentDelegate != null && ((serverSink_SinkHelper.m_CommandSentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032F1 RID: 13041 RVA: 0x00005044 File Offset: 0x00004044
		public ServerSink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x0000506C File Offset: 0x0000406C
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
								ServerSink_SinkHelper serverSink_SinkHelper = (ServerSink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(serverSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032F3 RID: 13043 RVA: 0x00005130 File Offset: 0x00004130
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000599 RID: 1433
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400059A RID: 1434
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400059B RID: 1435
		private IConnectionPoint m_ConnectionPoint;
	}
}
