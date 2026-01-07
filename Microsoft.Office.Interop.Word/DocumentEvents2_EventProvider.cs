using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200035B RID: 859
	internal sealed class DocumentEvents2_EventProvider : DocumentEvents2_Event, IDisposable
	{
		// Token: 0x060026E1 RID: 9953 RVA: 0x0000B8B4 File Offset: 0x0000A8B4
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				2,
				10,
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

		// Token: 0x060026E2 RID: 9954 RVA: 0x0000B9C8 File Offset: 0x0000A9C8
		public void add_New(DocumentEvents2_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_NewDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x0000BA58 File Offset: 0x0000AA58
		public void remove_New(DocumentEvents2_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_NewDelegate != null && ((documentEvents2_SinkHelper.m_NewDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026E4 RID: 9956 RVA: 0x0000BB68 File Offset: 0x0000AB68
		public void add_Open(DocumentEvents2_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x0000BBF8 File Offset: 0x0000ABF8
		public void remove_Open(DocumentEvents2_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_OpenDelegate != null && ((documentEvents2_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026E6 RID: 9958 RVA: 0x0000BD08 File Offset: 0x0000AD08
		public void add_Close(DocumentEvents2_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_CloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x0000BD98 File Offset: 0x0000AD98
		public void remove_Close(DocumentEvents2_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_CloseDelegate != null && ((documentEvents2_SinkHelper.m_CloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026E8 RID: 9960 RVA: 0x0000BEA8 File Offset: 0x0000AEA8
		public void add_Sync(DocumentEvents2_SyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_SyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0000BF38 File Offset: 0x0000AF38
		public void remove_Sync(DocumentEvents2_SyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_SyncDelegate != null && ((documentEvents2_SinkHelper.m_SyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026EA RID: 9962 RVA: 0x0000C048 File Offset: 0x0000B048
		public void add_XMLAfterInsert(DocumentEvents2_XMLAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_XMLAfterInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x0000C0D8 File Offset: 0x0000B0D8
		public void remove_XMLAfterInsert(DocumentEvents2_XMLAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_XMLAfterInsertDelegate != null && ((documentEvents2_SinkHelper.m_XMLAfterInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026EC RID: 9964 RVA: 0x0000C1E8 File Offset: 0x0000B1E8
		public void add_XMLBeforeDelete(DocumentEvents2_XMLBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x0000C278 File Offset: 0x0000B278
		public void remove_XMLBeforeDelete(DocumentEvents2_XMLBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate != null && ((documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026EE RID: 9966 RVA: 0x0000C388 File Offset: 0x0000B388
		public void add_ContentControlAfterAdd(DocumentEvents2_ContentControlAfterAddEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlAfterAddDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x0000C418 File Offset: 0x0000B418
		public void remove_ContentControlAfterAdd(DocumentEvents2_ContentControlAfterAddEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlAfterAddDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlAfterAddDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026F0 RID: 9968 RVA: 0x0000C528 File Offset: 0x0000B528
		public void add_ContentControlBeforeDelete(DocumentEvents2_ContentControlBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlBeforeDeleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x0000C5B8 File Offset: 0x0000B5B8
		public void remove_ContentControlBeforeDelete(DocumentEvents2_ContentControlBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlBeforeDeleteDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlBeforeDeleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026F2 RID: 9970 RVA: 0x0000C6C8 File Offset: 0x0000B6C8
		public void add_ContentControlOnExit(DocumentEvents2_ContentControlOnExitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlOnExitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0000C758 File Offset: 0x0000B758
		public void remove_ContentControlOnExit(DocumentEvents2_ContentControlOnExitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlOnExitDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlOnExitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026F4 RID: 9972 RVA: 0x0000C868 File Offset: 0x0000B868
		public void add_ContentControlOnEnter(DocumentEvents2_ContentControlOnEnterEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlOnEnterDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0000C8F8 File Offset: 0x0000B8F8
		public void remove_ContentControlOnEnter(DocumentEvents2_ContentControlOnEnterEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlOnEnterDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlOnEnterDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026F6 RID: 9974 RVA: 0x0000CA08 File Offset: 0x0000BA08
		public void add_ContentControlBeforeStoreUpdate(DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlBeforeStoreUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x0000CA98 File Offset: 0x0000BA98
		public void remove_ContentControlBeforeStoreUpdate(DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlBeforeStoreUpdateDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlBeforeStoreUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026F8 RID: 9976 RVA: 0x0000CBA8 File Offset: 0x0000BBA8
		public void add_ContentControlBeforeContentUpdate(DocumentEvents2_ContentControlBeforeContentUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_ContentControlBeforeContentUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x0000CC38 File Offset: 0x0000BC38
		public void remove_ContentControlBeforeContentUpdate(DocumentEvents2_ContentControlBeforeContentUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_ContentControlBeforeContentUpdateDelegate != null && ((documentEvents2_SinkHelper.m_ContentControlBeforeContentUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026FA RID: 9978 RVA: 0x0000CD48 File Offset: 0x0000BD48
		public void add_BuildingBlockInsert(DocumentEvents2_BuildingBlockInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_BuildingBlockInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x0000CDD8 File Offset: 0x0000BDD8
		public void remove_BuildingBlockInsert(DocumentEvents2_BuildingBlockInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
						for (;;)
						{
							documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (documentEvents2_SinkHelper.m_BuildingBlockInsertDelegate != null && ((documentEvents2_SinkHelper.m_BuildingBlockInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026FC RID: 9980 RVA: 0x0000CEE8 File Offset: 0x0000BEE8
		public DocumentEvents2_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0000CF10 File Offset: 0x0000BF10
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
								DocumentEvents2_SinkHelper documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x060026FE RID: 9982 RVA: 0x0000CFD4 File Offset: 0x0000BFD4
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400102C RID: 4140
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400102D RID: 4141
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400102E RID: 4142
		private IConnectionPoint m_ConnectionPoint;
	}
}
