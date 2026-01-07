using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200005E RID: 94
	internal sealed class _dispReferences_Events_EventProvider : _dispReferences_Events_Event, IDisposable
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00002500 File Offset: 0x00001500
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				4,
				56,
				222,
				205,
				100,
				32,
				207,
				17,
				134,
				127,
				0,
				170,
				0,
				95,
				243,
				74
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002614 File Offset: 0x00001614
		public void add_ItemRemoved(_dispReferences_Events_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = new _dispReferences_Events_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferences_Events_SinkHelper, out dwCookie);
				dispReferences_Events_SinkHelper.m_dwCookie = dwCookie;
				dispReferences_Events_SinkHelper.m_ItemRemovedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferences_Events_SinkHelper);
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000026A4 File Offset: 0x000016A4
		public void remove_ItemRemoved(_dispReferences_Events_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper;
					for (;;)
					{
						dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
						if (dispReferences_Events_SinkHelper.m_ItemRemovedDelegate != null && ((dispReferences_Events_SinkHelper.m_ItemRemovedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001E8 RID: 488 RVA: 0x000027A4 File Offset: 0x000017A4
		public void add_ItemAdded(_dispReferences_Events_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = new _dispReferences_Events_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferences_Events_SinkHelper, out dwCookie);
				dispReferences_Events_SinkHelper.m_dwCookie = dwCookie;
				dispReferences_Events_SinkHelper.m_ItemAddedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferences_Events_SinkHelper);
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002834 File Offset: 0x00001834
		public void remove_ItemAdded(_dispReferences_Events_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper;
					for (;;)
					{
						dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
						if (dispReferences_Events_SinkHelper.m_ItemAddedDelegate != null && ((dispReferences_Events_SinkHelper.m_ItemAddedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001EA RID: 490 RVA: 0x00002934 File Offset: 0x00001934
		public _dispReferences_Events_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000295C File Offset: 0x0000195C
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
								_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001EC RID: 492 RVA: 0x00002A20 File Offset: 0x00001A20
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000045 RID: 69
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000046 RID: 70
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000047 RID: 71
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
