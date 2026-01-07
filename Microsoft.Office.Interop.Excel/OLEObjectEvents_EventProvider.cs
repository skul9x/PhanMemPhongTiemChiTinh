using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A6 RID: 934
	internal sealed class OLEObjectEvents_EventProvider : OLEObjectEvents_Event, IDisposable
	{
		// Token: 0x060048D5 RID: 18645 RVA: 0x00009760 File Offset: 0x00008760
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				16,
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

		// Token: 0x060048D6 RID: 18646 RVA: 0x00009874 File Offset: 0x00008874
		public void add_LostFocus(OLEObjectEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = new OLEObjectEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)oleobjectEvents_SinkHelper, out dwCookie);
				oleobjectEvents_SinkHelper.m_dwCookie = dwCookie;
				oleobjectEvents_SinkHelper.m_LostFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)oleobjectEvents_SinkHelper);
			}
		}

		// Token: 0x060048D7 RID: 18647 RVA: 0x00009904 File Offset: 0x00008904
		public void remove_LostFocus(OLEObjectEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper;
					for (;;)
					{
						oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (oleobjectEvents_SinkHelper.m_LostFocusDelegate != null && ((oleobjectEvents_SinkHelper.m_LostFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048D8 RID: 18648 RVA: 0x00009A04 File Offset: 0x00008A04
		public void add_GotFocus(OLEObjectEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = new OLEObjectEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)oleobjectEvents_SinkHelper, out dwCookie);
				oleobjectEvents_SinkHelper.m_dwCookie = dwCookie;
				oleobjectEvents_SinkHelper.m_GotFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)oleobjectEvents_SinkHelper);
			}
		}

		// Token: 0x060048D9 RID: 18649 RVA: 0x00009A94 File Offset: 0x00008A94
		public void remove_GotFocus(OLEObjectEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper;
					for (;;)
					{
						oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (oleobjectEvents_SinkHelper.m_GotFocusDelegate != null && ((oleobjectEvents_SinkHelper.m_GotFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048DA RID: 18650 RVA: 0x00009B94 File Offset: 0x00008B94
		public OLEObjectEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x00009BBC File Offset: 0x00008BBC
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
								OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060048DC RID: 18652 RVA: 0x00009C80 File Offset: 0x00008C80
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400091C RID: 2332
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400091D RID: 2333
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400091E RID: 2334
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
