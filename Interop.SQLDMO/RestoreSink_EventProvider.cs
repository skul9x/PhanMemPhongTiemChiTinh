using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x0200022B RID: 555
	internal sealed class RestoreSink_EventProvider : RestoreSink_Event, IDisposable
	{
		// Token: 0x060032D6 RID: 13014 RVA: 0x00003EB0 File Offset: 0x00002EB0
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				6,
				50,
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

		// Token: 0x060032D7 RID: 13015 RVA: 0x00003FC4 File Offset: 0x00002FC4
		public void add_PercentComplete(RestoreSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RestoreSink_SinkHelper restoreSink_SinkHelper = new RestoreSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)restoreSink_SinkHelper, out dwCookie);
				restoreSink_SinkHelper.m_dwCookie = dwCookie;
				restoreSink_SinkHelper.m_PercentCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)restoreSink_SinkHelper);
			}
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x00004054 File Offset: 0x00003054
		public void remove_PercentComplete(RestoreSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						RestoreSink_SinkHelper restoreSink_SinkHelper;
						for (;;)
						{
							restoreSink_SinkHelper = (RestoreSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (restoreSink_SinkHelper.m_PercentCompleteDelegate != null && ((restoreSink_SinkHelper.m_PercentCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(restoreSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032D9 RID: 13017 RVA: 0x00004164 File Offset: 0x00003164
		public void add_NextMedia(RestoreSink_NextMediaEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RestoreSink_SinkHelper restoreSink_SinkHelper = new RestoreSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)restoreSink_SinkHelper, out dwCookie);
				restoreSink_SinkHelper.m_dwCookie = dwCookie;
				restoreSink_SinkHelper.m_NextMediaDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)restoreSink_SinkHelper);
			}
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x000041F4 File Offset: 0x000031F4
		public void remove_NextMedia(RestoreSink_NextMediaEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						RestoreSink_SinkHelper restoreSink_SinkHelper;
						for (;;)
						{
							restoreSink_SinkHelper = (RestoreSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (restoreSink_SinkHelper.m_NextMediaDelegate != null && ((restoreSink_SinkHelper.m_NextMediaDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(restoreSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032DB RID: 13019 RVA: 0x00004304 File Offset: 0x00003304
		public void add_Complete(RestoreSink_CompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RestoreSink_SinkHelper restoreSink_SinkHelper = new RestoreSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)restoreSink_SinkHelper, out dwCookie);
				restoreSink_SinkHelper.m_dwCookie = dwCookie;
				restoreSink_SinkHelper.m_CompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)restoreSink_SinkHelper);
			}
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x00004394 File Offset: 0x00003394
		public void remove_Complete(RestoreSink_CompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						RestoreSink_SinkHelper restoreSink_SinkHelper;
						for (;;)
						{
							restoreSink_SinkHelper = (RestoreSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (restoreSink_SinkHelper.m_CompleteDelegate != null && ((restoreSink_SinkHelper.m_CompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(restoreSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032DD RID: 13021 RVA: 0x000044A4 File Offset: 0x000034A4
		public RestoreSink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x000044CC File Offset: 0x000034CC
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
								RestoreSink_SinkHelper restoreSink_SinkHelper = (RestoreSink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(restoreSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032DF RID: 13023 RVA: 0x00004590 File Offset: 0x00003590
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000590 RID: 1424
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000591 RID: 1425
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000592 RID: 1426
		private IConnectionPoint m_ConnectionPoint;
	}
}
