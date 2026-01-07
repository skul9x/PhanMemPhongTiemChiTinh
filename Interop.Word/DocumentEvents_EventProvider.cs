using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E4 RID: 484
	internal sealed class DocumentEvents_EventProvider : DocumentEvents_Event, IDisposable
	{
		// Token: 0x06001603 RID: 5635 RVA: 0x00004084 File Offset: 0x00003084
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				246,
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

		// Token: 0x06001604 RID: 5636 RVA: 0x00004198 File Offset: 0x00003198
		public void add_Close(DocumentEvents_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_CloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00004228 File Offset: 0x00003228
		public void remove_Close(DocumentEvents_CloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_CloseDelegate != null && ((documentEvents_SinkHelper.m_CloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001606 RID: 5638 RVA: 0x00004328 File Offset: 0x00003328
		public void add_Open(DocumentEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000043B8 File Offset: 0x000033B8
		public void remove_Open(DocumentEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_OpenDelegate != null && ((documentEvents_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001608 RID: 5640 RVA: 0x000044B8 File Offset: 0x000034B8
		public void add_New(DocumentEvents_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_NewDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00004548 File Offset: 0x00003548
		public void remove_New(DocumentEvents_NewEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_NewDelegate != null && ((documentEvents_SinkHelper.m_NewDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600160A RID: 5642 RVA: 0x00004648 File Offset: 0x00003648
		public DocumentEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00004670 File Offset: 0x00003670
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
								DocumentEvents_SinkHelper documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600160C RID: 5644 RVA: 0x00004734 File Offset: 0x00003734
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000A76 RID: 2678
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000A77 RID: 2679
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000A78 RID: 2680
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
