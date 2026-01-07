using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005E RID: 94
	internal sealed class _dispReferencesEvents_EventProvider : _dispReferencesEvents_Event, IDisposable
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x000026C0 File Offset: 0x000016C0
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				24,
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

		// Token: 0x060001E9 RID: 489 RVA: 0x000027D4 File Offset: 0x000017D4
		public void add_ItemRemoved(_dispReferencesEvents_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferencesEvents_SinkHelper dispReferencesEvents_SinkHelper = new _dispReferencesEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferencesEvents_SinkHelper, out dwCookie);
				dispReferencesEvents_SinkHelper.m_dwCookie = dwCookie;
				dispReferencesEvents_SinkHelper.m_ItemRemovedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferencesEvents_SinkHelper);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002864 File Offset: 0x00001864
		public void remove_ItemRemoved(_dispReferencesEvents_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_dispReferencesEvents_SinkHelper dispReferencesEvents_SinkHelper;
					for (;;)
					{
						dispReferencesEvents_SinkHelper = (_dispReferencesEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (dispReferencesEvents_SinkHelper.m_ItemRemovedDelegate != null && ((dispReferencesEvents_SinkHelper.m_ItemRemovedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(dispReferencesEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001EB RID: 491 RVA: 0x00002964 File Offset: 0x00001964
		public void add_ItemAdded(_dispReferencesEvents_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferencesEvents_SinkHelper dispReferencesEvents_SinkHelper = new _dispReferencesEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferencesEvents_SinkHelper, out dwCookie);
				dispReferencesEvents_SinkHelper.m_dwCookie = dwCookie;
				dispReferencesEvents_SinkHelper.m_ItemAddedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferencesEvents_SinkHelper);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000029F4 File Offset: 0x000019F4
		public void remove_ItemAdded(_dispReferencesEvents_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_dispReferencesEvents_SinkHelper dispReferencesEvents_SinkHelper;
					for (;;)
					{
						dispReferencesEvents_SinkHelper = (_dispReferencesEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (dispReferencesEvents_SinkHelper.m_ItemAddedDelegate != null && ((dispReferencesEvents_SinkHelper.m_ItemAddedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(dispReferencesEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001ED RID: 493 RVA: 0x00002AF4 File Offset: 0x00001AF4
		public _dispReferencesEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002B1C File Offset: 0x00001B1C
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
								_dispReferencesEvents_SinkHelper dispReferencesEvents_SinkHelper = (_dispReferencesEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dispReferencesEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001EF RID: 495 RVA: 0x00002BE0 File Offset: 0x00001BE0
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000046 RID: 70
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000047 RID: 71
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000048 RID: 72
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
