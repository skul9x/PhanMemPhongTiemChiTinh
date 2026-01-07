using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000103 RID: 259
	internal sealed class IMsoEnvelopeVBEvents_EventProvider : IMsoEnvelopeVBEvents_Event, IDisposable
	{
		// Token: 0x060008AA RID: 2218 RVA: 0x00002900 File Offset: 0x00001900
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				173,
				114,
				6,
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

		// Token: 0x060008AB RID: 2219 RVA: 0x00002A14 File Offset: 0x00001A14
		public void add_EnvelopeHide(IMsoEnvelopeVBEvents_EnvelopeHideEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = new IMsoEnvelopeVBEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)msoEnvelopeVBEvents_SinkHelper, out dwCookie);
				msoEnvelopeVBEvents_SinkHelper.m_dwCookie = dwCookie;
				msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)msoEnvelopeVBEvents_SinkHelper);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00002AA4 File Offset: 0x00001AA4
		public void remove_EnvelopeHide(IMsoEnvelopeVBEvents_EnvelopeHideEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper;
					for (;;)
					{
						msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate != null && ((msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008AD RID: 2221 RVA: 0x00002BA4 File Offset: 0x00001BA4
		public void add_EnvelopeShow(IMsoEnvelopeVBEvents_EnvelopeShowEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = new IMsoEnvelopeVBEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)msoEnvelopeVBEvents_SinkHelper, out dwCookie);
				msoEnvelopeVBEvents_SinkHelper.m_dwCookie = dwCookie;
				msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)msoEnvelopeVBEvents_SinkHelper);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00002C34 File Offset: 0x00001C34
		public void remove_EnvelopeShow(IMsoEnvelopeVBEvents_EnvelopeShowEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper;
					for (;;)
					{
						msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate != null && ((msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008AF RID: 2223 RVA: 0x00002D34 File Offset: 0x00001D34
		public IMsoEnvelopeVBEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00002D5C File Offset: 0x00001D5C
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
								IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008B1 RID: 2225 RVA: 0x00002E20 File Offset: 0x00001E20
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000623 RID: 1571
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000624 RID: 1572
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000625 RID: 1573
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
