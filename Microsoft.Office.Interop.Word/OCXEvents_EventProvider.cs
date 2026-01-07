using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000351 RID: 849
	internal sealed class OCXEvents_EventProvider : OCXEvents_Event, IDisposable
	{
		// Token: 0x060025DF RID: 9695 RVA: 0x000020E0 File Offset: 0x000010E0
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				243,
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

		// Token: 0x060025E0 RID: 9696 RVA: 0x000021F4 File Offset: 0x000011F4
		public void add_GotFocus(OCXEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OCXEvents_SinkHelper ocxevents_SinkHelper = new OCXEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)ocxevents_SinkHelper, out dwCookie);
				ocxevents_SinkHelper.m_dwCookie = dwCookie;
				ocxevents_SinkHelper.m_GotFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)ocxevents_SinkHelper);
			}
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x00002284 File Offset: 0x00001284
		public void remove_GotFocus(OCXEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						OCXEvents_SinkHelper ocxevents_SinkHelper;
						for (;;)
						{
							ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (ocxevents_SinkHelper.m_GotFocusDelegate != null && ((ocxevents_SinkHelper.m_GotFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x060025E2 RID: 9698 RVA: 0x00002394 File Offset: 0x00001394
		public void add_LostFocus(OCXEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OCXEvents_SinkHelper ocxevents_SinkHelper = new OCXEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)ocxevents_SinkHelper, out dwCookie);
				ocxevents_SinkHelper.m_dwCookie = dwCookie;
				ocxevents_SinkHelper.m_LostFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)ocxevents_SinkHelper);
			}
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x00002424 File Offset: 0x00001424
		public void remove_LostFocus(OCXEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						OCXEvents_SinkHelper ocxevents_SinkHelper;
						for (;;)
						{
							ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (ocxevents_SinkHelper.m_LostFocusDelegate != null && ((ocxevents_SinkHelper.m_LostFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x060025E4 RID: 9700 RVA: 0x00002534 File Offset: 0x00001534
		public OCXEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0000255C File Offset: 0x0000155C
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
								OCXEvents_SinkHelper ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x060025E6 RID: 9702 RVA: 0x00002620 File Offset: 0x00001620
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000FC3 RID: 4035
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000FC4 RID: 4036
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000FC5 RID: 4037
		private IConnectionPoint m_ConnectionPoint;
	}
}
