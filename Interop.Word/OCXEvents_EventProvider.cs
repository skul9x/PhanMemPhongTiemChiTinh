using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E2 RID: 482
	internal sealed class OCXEvents_EventProvider : OCXEvents_Event, IDisposable
	{
		// Token: 0x060015F7 RID: 5623 RVA: 0x00003A7C File Offset: 0x00002A7C
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00003B90 File Offset: 0x00002B90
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

		// Token: 0x060015F9 RID: 5625 RVA: 0x00003C20 File Offset: 0x00002C20
		public void remove_LostFocus(OCXEvents_LostFocusEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00003D20 File Offset: 0x00002D20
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

		// Token: 0x060015FB RID: 5627 RVA: 0x00003DB0 File Offset: 0x00002DB0
		public void remove_GotFocus(OCXEvents_GotFocusEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00003EB0 File Offset: 0x00002EB0
		public OCXEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x00003ED8 File Offset: 0x00002ED8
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

		// Token: 0x060015FE RID: 5630 RVA: 0x00003F9C File Offset: 0x00002F9C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000A6F RID: 2671
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000A70 RID: 2672
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000A71 RID: 2673
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
