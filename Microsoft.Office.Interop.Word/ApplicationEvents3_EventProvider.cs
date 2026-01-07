using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000355 RID: 853
	internal sealed class ApplicationEvents3_EventProvider : ApplicationEvents3_Event, IDisposable
	{
		// Token: 0x06002605 RID: 9733 RVA: 0x00002E54 File Offset: 0x00001E54
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				0,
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

		// Token: 0x06002606 RID: 9734 RVA: 0x00002F68 File Offset: 0x00001F68
		public void add_Startup(ApplicationEvents3_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x00002FF8 File Offset: 0x00001FF8
		public void remove_Startup(ApplicationEvents3_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_StartupDelegate != null && ((applicationEvents3_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002608 RID: 9736 RVA: 0x00003108 File Offset: 0x00002108
		public void add_Quit(ApplicationEvents3_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x00003198 File Offset: 0x00002198
		public void remove_Quit(ApplicationEvents3_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_QuitDelegate != null && ((applicationEvents3_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600260A RID: 9738 RVA: 0x000032A8 File Offset: 0x000022A8
		public void add_DocumentChange(ApplicationEvents3_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x00003338 File Offset: 0x00002338
		public void remove_DocumentChange(ApplicationEvents3_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600260C RID: 9740 RVA: 0x00003448 File Offset: 0x00002448
		public void add_DocumentOpen(ApplicationEvents3_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000034D8 File Offset: 0x000024D8
		public void remove_DocumentOpen(ApplicationEvents3_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600260E RID: 9742 RVA: 0x000035E8 File Offset: 0x000025E8
		public void add_DocumentBeforeClose(ApplicationEvents3_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x00003678 File Offset: 0x00002678
		public void remove_DocumentBeforeClose(ApplicationEvents3_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002610 RID: 9744 RVA: 0x00003788 File Offset: 0x00002788
		public void add_DocumentBeforePrint(ApplicationEvents3_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x00003818 File Offset: 0x00002818
		public void remove_DocumentBeforePrint(ApplicationEvents3_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002612 RID: 9746 RVA: 0x00003928 File Offset: 0x00002928
		public void add_DocumentBeforeSave(ApplicationEvents3_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000039B8 File Offset: 0x000029B8
		public void remove_DocumentBeforeSave(ApplicationEvents3_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002614 RID: 9748 RVA: 0x00003AC8 File Offset: 0x00002AC8
		public void add_NewDocument(ApplicationEvents3_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x00003B58 File Offset: 0x00002B58
		public void remove_NewDocument(ApplicationEvents3_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents3_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002616 RID: 9750 RVA: 0x00003C68 File Offset: 0x00002C68
		public void add_WindowActivate(ApplicationEvents3_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x00003CF8 File Offset: 0x00002CF8
		public void remove_WindowActivate(ApplicationEvents3_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents3_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002618 RID: 9752 RVA: 0x00003E08 File Offset: 0x00002E08
		public void add_WindowDeactivate(ApplicationEvents3_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00003E98 File Offset: 0x00002E98
		public void remove_WindowDeactivate(ApplicationEvents3_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents3_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600261A RID: 9754 RVA: 0x00003FA8 File Offset: 0x00002FA8
		public void add_WindowSelectionChange(ApplicationEvents3_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00004038 File Offset: 0x00003038
		public void remove_WindowSelectionChange(ApplicationEvents3_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600261C RID: 9756 RVA: 0x00004148 File Offset: 0x00003148
		public void add_WindowBeforeRightClick(ApplicationEvents3_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000041D8 File Offset: 0x000031D8
		public void remove_WindowBeforeRightClick(ApplicationEvents3_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600261E RID: 9758 RVA: 0x000042E8 File Offset: 0x000032E8
		public void add_WindowBeforeDoubleClick(ApplicationEvents3_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x00004378 File Offset: 0x00003378
		public void remove_WindowBeforeDoubleClick(ApplicationEvents3_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002620 RID: 9760 RVA: 0x00004488 File Offset: 0x00003488
		public void add_EPostagePropertyDialog(ApplicationEvents3_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00004518 File Offset: 0x00003518
		public void remove_EPostagePropertyDialog(ApplicationEvents3_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate != null && ((applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002622 RID: 9762 RVA: 0x00004628 File Offset: 0x00003628
		public void add_EPostageInsert(ApplicationEvents3_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_EPostageInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000046B8 File Offset: 0x000036B8
		public void remove_EPostageInsert(ApplicationEvents3_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_EPostageInsertDelegate != null && ((applicationEvents3_SinkHelper.m_EPostageInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002624 RID: 9764 RVA: 0x000047C8 File Offset: 0x000037C8
		public void add_MailMergeAfterMerge(ApplicationEvents3_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x00004858 File Offset: 0x00003858
		public void remove_MailMergeAfterMerge(ApplicationEvents3_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002626 RID: 9766 RVA: 0x00004968 File Offset: 0x00003968
		public void add_MailMergeAfterRecordMerge(ApplicationEvents3_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000049F8 File Offset: 0x000039F8
		public void remove_MailMergeAfterRecordMerge(ApplicationEvents3_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002628 RID: 9768 RVA: 0x00004B08 File Offset: 0x00003B08
		public void add_MailMergeBeforeMerge(ApplicationEvents3_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x00004B98 File Offset: 0x00003B98
		public void remove_MailMergeBeforeMerge(ApplicationEvents3_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600262A RID: 9770 RVA: 0x00004CA8 File Offset: 0x00003CA8
		public void add_MailMergeBeforeRecordMerge(ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00004D38 File Offset: 0x00003D38
		public void remove_MailMergeBeforeRecordMerge(ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600262C RID: 9772 RVA: 0x00004E48 File Offset: 0x00003E48
		public void add_MailMergeDataSourceLoad(ApplicationEvents3_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x00004ED8 File Offset: 0x00003ED8
		public void remove_MailMergeDataSourceLoad(ApplicationEvents3_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x0600262E RID: 9774 RVA: 0x00004FE8 File Offset: 0x00003FE8
		public void add_MailMergeDataSourceValidate(ApplicationEvents3_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00005078 File Offset: 0x00004078
		public void remove_MailMergeDataSourceValidate(ApplicationEvents3_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002630 RID: 9776 RVA: 0x00005188 File Offset: 0x00004188
		public void add_MailMergeWizardSendToCustom(ApplicationEvents3_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x00005218 File Offset: 0x00004218
		public void remove_MailMergeWizardSendToCustom(ApplicationEvents3_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002632 RID: 9778 RVA: 0x00005328 File Offset: 0x00004328
		public void add_MailMergeWizardStateChange(ApplicationEvents3_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000053B8 File Offset: 0x000043B8
		public void remove_MailMergeWizardStateChange(ApplicationEvents3_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002634 RID: 9780 RVA: 0x000054C8 File Offset: 0x000044C8
		public void add_WindowSize(ApplicationEvents3_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowSizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00005558 File Offset: 0x00004558
		public void remove_WindowSize(ApplicationEvents3_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
						for (;;)
						{
							applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents3_SinkHelper.m_WindowSizeDelegate != null && ((applicationEvents3_SinkHelper.m_WindowSizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002636 RID: 9782 RVA: 0x00005668 File Offset: 0x00004668
		public ApplicationEvents3_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00005690 File Offset: 0x00004690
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
								ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06002638 RID: 9784 RVA: 0x00005754 File Offset: 0x00004754
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000FE3 RID: 4067
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000FE4 RID: 4068
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000FE5 RID: 4069
		private IConnectionPoint m_ConnectionPoint;
	}
}
