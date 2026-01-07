using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200005C RID: 92
	internal sealed class _dispCommandBarControlEvents_EventProvider : _dispCommandBarControlEvents_Event, IDisposable
	{
		// Token: 0x060001DC RID: 476 RVA: 0x000020B8 File Offset: 0x000010B8
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				49,
				225,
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

		// Token: 0x060001DD RID: 477 RVA: 0x000021CC File Offset: 0x000011CC
		public void add_Click(_dispCommandBarControlEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper = new _dispCommandBarControlEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispCommandBarControlEvents_SinkHelper, out dwCookie);
				dispCommandBarControlEvents_SinkHelper.m_dwCookie = dwCookie;
				dispCommandBarControlEvents_SinkHelper.m_ClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispCommandBarControlEvents_SinkHelper);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000225C File Offset: 0x0000125C
		public void remove_Click(_dispCommandBarControlEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper;
					for (;;)
					{
						dispCommandBarControlEvents_SinkHelper = (_dispCommandBarControlEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (dispCommandBarControlEvents_SinkHelper.m_ClickDelegate != null && ((dispCommandBarControlEvents_SinkHelper.m_ClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(dispCommandBarControlEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001DF RID: 479 RVA: 0x0000235C File Offset: 0x0000135C
		public _dispCommandBarControlEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002384 File Offset: 0x00001384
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
								_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper = (_dispCommandBarControlEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dispCommandBarControlEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001E1 RID: 481 RVA: 0x00002448 File Offset: 0x00001448
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400003F RID: 63
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000040 RID: 64
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000041 RID: 65
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
