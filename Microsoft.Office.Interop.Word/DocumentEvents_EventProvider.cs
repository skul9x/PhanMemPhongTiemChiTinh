using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200035D RID: 861
	internal sealed class DocumentEvents_EventProvider : DocumentEvents_Event, IDisposable
	{
		// Token: 0x06002703 RID: 9987 RVA: 0x0000D0BC File Offset: 0x0000C0BC
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0000D1D0 File Offset: 0x0000C1D0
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

		// Token: 0x06002705 RID: 9989 RVA: 0x0000D260 File Offset: 0x0000C260
		public void remove_New(DocumentEvents_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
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
								goto IL_E1;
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
				}
				IL_E1:;
			}
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x0000D370 File Offset: 0x0000C370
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

		// Token: 0x06002707 RID: 9991 RVA: 0x0000D400 File Offset: 0x0000C400
		public void remove_Open(DocumentEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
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
								goto IL_E1;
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
				}
				IL_E1:;
			}
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x0000D510 File Offset: 0x0000C510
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

		// Token: 0x06002709 RID: 9993 RVA: 0x0000D5A0 File Offset: 0x0000C5A0
		public void remove_Close(DocumentEvents_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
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
								goto IL_E1;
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
				}
				IL_E1:;
			}
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x0000D6B0 File Offset: 0x0000C6B0
		public DocumentEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x0000D6D8 File Offset: 0x0000C6D8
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

		// Token: 0x0600270C RID: 9996 RVA: 0x0000D79C File Offset: 0x0000C79C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001033 RID: 4147
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04001034 RID: 4148
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04001035 RID: 4149
		private IConnectionPoint m_ConnectionPoint;
	}
}
