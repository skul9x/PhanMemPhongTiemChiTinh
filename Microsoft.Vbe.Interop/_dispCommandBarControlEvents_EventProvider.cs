using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000060 RID: 96
	internal sealed class _dispCommandBarControlEvents_EventProvider : _dispCommandBarControlEvents_Event, IDisposable
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00002C68 File Offset: 0x00001C68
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

		// Token: 0x060001F3 RID: 499 RVA: 0x00002D7C File Offset: 0x00001D7C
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

		// Token: 0x060001F4 RID: 500 RVA: 0x00002E0C File Offset: 0x00001E0C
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

		// Token: 0x060001F5 RID: 501 RVA: 0x00002F0C File Offset: 0x00001F0C
		public _dispCommandBarControlEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002F34 File Offset: 0x00001F34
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

		// Token: 0x060001F7 RID: 503 RVA: 0x00002FF8 File Offset: 0x00001FF8
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400004B RID: 75
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400004C RID: 76
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400004D RID: 77
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
