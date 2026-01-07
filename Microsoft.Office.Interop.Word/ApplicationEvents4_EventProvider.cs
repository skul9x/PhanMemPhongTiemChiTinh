using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000359 RID: 857
	internal sealed class ApplicationEvents4_EventProvider : ApplicationEvents4_Event, IDisposable
	{
		// Token: 0x06002689 RID: 9865 RVA: 0x00007A78 File Offset: 0x00006A78
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				1,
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

		// Token: 0x0600268A RID: 9866 RVA: 0x00007B8C File Offset: 0x00006B8C
		public void add_Startup(ApplicationEvents4_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00007C1C File Offset: 0x00006C1C
		public void remove_Startup(ApplicationEvents4_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_StartupDelegate != null && ((applicationEvents4_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x0600268C RID: 9868 RVA: 0x00007D2C File Offset: 0x00006D2C
		public void add_Quit(ApplicationEvents4_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x00007DBC File Offset: 0x00006DBC
		public void remove_Quit(ApplicationEvents4_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_QuitDelegate != null && ((applicationEvents4_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x0600268E RID: 9870 RVA: 0x00007ECC File Offset: 0x00006ECC
		public void add_DocumentChange(ApplicationEvents4_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x00007F5C File Offset: 0x00006F5C
		public void remove_DocumentChange(ApplicationEvents4_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06002690 RID: 9872 RVA: 0x0000806C File Offset: 0x0000706C
		public void add_DocumentOpen(ApplicationEvents4_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x000080FC File Offset: 0x000070FC
		public void remove_DocumentOpen(ApplicationEvents4_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06002692 RID: 9874 RVA: 0x0000820C File Offset: 0x0000720C
		public void add_DocumentBeforeClose(ApplicationEvents4_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x0000829C File Offset: 0x0000729C
		public void remove_DocumentBeforeClose(ApplicationEvents4_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06002694 RID: 9876 RVA: 0x000083AC File Offset: 0x000073AC
		public void add_DocumentBeforePrint(ApplicationEvents4_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0000843C File Offset: 0x0000743C
		public void remove_DocumentBeforePrint(ApplicationEvents4_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06002696 RID: 9878 RVA: 0x0000854C File Offset: 0x0000754C
		public void add_DocumentBeforeSave(ApplicationEvents4_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000085DC File Offset: 0x000075DC
		public void remove_DocumentBeforeSave(ApplicationEvents4_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06002698 RID: 9880 RVA: 0x000086EC File Offset: 0x000076EC
		public void add_NewDocument(ApplicationEvents4_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0000877C File Offset: 0x0000777C
		public void remove_NewDocument(ApplicationEvents4_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents4_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x0600269A RID: 9882 RVA: 0x0000888C File Offset: 0x0000788C
		public void add_WindowActivate(ApplicationEvents4_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x0000891C File Offset: 0x0000791C
		public void remove_WindowActivate(ApplicationEvents4_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents4_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x0600269C RID: 9884 RVA: 0x00008A2C File Offset: 0x00007A2C
		public void add_WindowDeactivate(ApplicationEvents4_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x00008ABC File Offset: 0x00007ABC
		public void remove_WindowDeactivate(ApplicationEvents4_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents4_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x0600269E RID: 9886 RVA: 0x00008BCC File Offset: 0x00007BCC
		public void add_WindowSelectionChange(ApplicationEvents4_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x00008C5C File Offset: 0x00007C5C
		public void remove_WindowSelectionChange(ApplicationEvents4_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026A0 RID: 9888 RVA: 0x00008D6C File Offset: 0x00007D6C
		public void add_WindowBeforeRightClick(ApplicationEvents4_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x00008DFC File Offset: 0x00007DFC
		public void remove_WindowBeforeRightClick(ApplicationEvents4_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026A2 RID: 9890 RVA: 0x00008F0C File Offset: 0x00007F0C
		public void add_WindowBeforeDoubleClick(ApplicationEvents4_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x00008F9C File Offset: 0x00007F9C
		public void remove_WindowBeforeDoubleClick(ApplicationEvents4_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026A4 RID: 9892 RVA: 0x000090AC File Offset: 0x000080AC
		public void add_EPostagePropertyDialog(ApplicationEvents4_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0000913C File Offset: 0x0000813C
		public void remove_EPostagePropertyDialog(ApplicationEvents4_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate != null && ((applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026A6 RID: 9894 RVA: 0x0000924C File Offset: 0x0000824C
		public void add_EPostageInsert(ApplicationEvents4_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostageInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000092DC File Offset: 0x000082DC
		public void remove_EPostageInsert(ApplicationEvents4_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_EPostageInsertDelegate != null && ((applicationEvents4_SinkHelper.m_EPostageInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026A8 RID: 9896 RVA: 0x000093EC File Offset: 0x000083EC
		public void add_MailMergeAfterMerge(ApplicationEvents4_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0000947C File Offset: 0x0000847C
		public void remove_MailMergeAfterMerge(ApplicationEvents4_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026AA RID: 9898 RVA: 0x0000958C File Offset: 0x0000858C
		public void add_MailMergeAfterRecordMerge(ApplicationEvents4_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0000961C File Offset: 0x0000861C
		public void remove_MailMergeAfterRecordMerge(ApplicationEvents4_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026AC RID: 9900 RVA: 0x0000972C File Offset: 0x0000872C
		public void add_MailMergeBeforeMerge(ApplicationEvents4_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000097BC File Offset: 0x000087BC
		public void remove_MailMergeBeforeMerge(ApplicationEvents4_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026AE RID: 9902 RVA: 0x000098CC File Offset: 0x000088CC
		public void add_MailMergeBeforeRecordMerge(ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0000995C File Offset: 0x0000895C
		public void remove_MailMergeBeforeRecordMerge(ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026B0 RID: 9904 RVA: 0x00009A6C File Offset: 0x00008A6C
		public void add_MailMergeDataSourceLoad(ApplicationEvents4_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x00009AFC File Offset: 0x00008AFC
		public void remove_MailMergeDataSourceLoad(ApplicationEvents4_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026B2 RID: 9906 RVA: 0x00009C0C File Offset: 0x00008C0C
		public void add_MailMergeDataSourceValidate(ApplicationEvents4_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x00009C9C File Offset: 0x00008C9C
		public void remove_MailMergeDataSourceValidate(ApplicationEvents4_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026B4 RID: 9908 RVA: 0x00009DAC File Offset: 0x00008DAC
		public void add_MailMergeWizardSendToCustom(ApplicationEvents4_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x00009E3C File Offset: 0x00008E3C
		public void remove_MailMergeWizardSendToCustom(ApplicationEvents4_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026B6 RID: 9910 RVA: 0x00009F4C File Offset: 0x00008F4C
		public void add_MailMergeWizardStateChange(ApplicationEvents4_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x00009FDC File Offset: 0x00008FDC
		public void remove_MailMergeWizardStateChange(ApplicationEvents4_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026B8 RID: 9912 RVA: 0x0000A0EC File Offset: 0x000090EC
		public void add_WindowSize(ApplicationEvents4_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowSizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x0000A17C File Offset: 0x0000917C
		public void remove_WindowSize(ApplicationEvents4_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_WindowSizeDelegate != null && ((applicationEvents4_SinkHelper.m_WindowSizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026BA RID: 9914 RVA: 0x0000A28C File Offset: 0x0000928C
		public void add_XMLSelectionChange(ApplicationEvents4_XMLSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0000A31C File Offset: 0x0000931C
		public void remove_XMLSelectionChange(ApplicationEvents4_XMLSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate != null && ((applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026BC RID: 9916 RVA: 0x0000A42C File Offset: 0x0000942C
		public void add_XMLValidationError(ApplicationEvents4_XMLValidationErrorEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x0000A4BC File Offset: 0x000094BC
		public void remove_XMLValidationError(ApplicationEvents4_XMLValidationErrorEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate != null && ((applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026BE RID: 9918 RVA: 0x0000A5CC File Offset: 0x000095CC
		public void add_DocumentSync(ApplicationEvents4_DocumentSyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentSyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0000A65C File Offset: 0x0000965C
		public void remove_DocumentSync(ApplicationEvents4_DocumentSyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_DocumentSyncDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentSyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026C0 RID: 9920 RVA: 0x0000A76C File Offset: 0x0000976C
		public void add_EPostageInsertEx(ApplicationEvents4_EPostageInsertExEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostageInsertExDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x0000A7FC File Offset: 0x000097FC
		public void remove_EPostageInsertEx(ApplicationEvents4_EPostageInsertExEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_EPostageInsertExDelegate != null && ((applicationEvents4_SinkHelper.m_EPostageInsertExDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026C2 RID: 9922 RVA: 0x0000A90C File Offset: 0x0000990C
		public void add_MailMergeDataSourceValidate2(ApplicationEvents4_MailMergeDataSourceValidate2EventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeDataSourceValidate2Delegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x0000A99C File Offset: 0x0000999C
		public void remove_MailMergeDataSourceValidate2(ApplicationEvents4_MailMergeDataSourceValidate2EventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_MailMergeDataSourceValidate2Delegate != null && ((applicationEvents4_SinkHelper.m_MailMergeDataSourceValidate2Delegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026C4 RID: 9924 RVA: 0x0000AAAC File Offset: 0x00009AAC
		public void add_ProtectedViewWindowOpen(ApplicationEvents4_ProtectedViewWindowOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0000AB3C File Offset: 0x00009B3C
		public void remove_ProtectedViewWindowOpen(ApplicationEvents4_ProtectedViewWindowOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowOpenDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026C6 RID: 9926 RVA: 0x0000AC4C File Offset: 0x00009C4C
		public void add_ProtectedViewWindowBeforeEdit(ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeEditDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x0000ACDC File Offset: 0x00009CDC
		public void remove_ProtectedViewWindowBeforeEdit(ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeEditDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeEditDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026C8 RID: 9928 RVA: 0x0000ADEC File Offset: 0x00009DEC
		public void add_ProtectedViewWindowBeforeClose(ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x0000AE7C File Offset: 0x00009E7C
		public void remove_ProtectedViewWindowBeforeClose(ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeCloseDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026CA RID: 9930 RVA: 0x0000AF8C File Offset: 0x00009F8C
		public void add_ProtectedViewWindowSize(ApplicationEvents4_ProtectedViewWindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowSizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x0000B01C File Offset: 0x0000A01C
		public void remove_ProtectedViewWindowSize(ApplicationEvents4_ProtectedViewWindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowSizeDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowSizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026CC RID: 9932 RVA: 0x0000B12C File Offset: 0x0000A12C
		public void add_ProtectedViewWindowActivate(ApplicationEvents4_ProtectedViewWindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x0000B1BC File Offset: 0x0000A1BC
		public void remove_ProtectedViewWindowActivate(ApplicationEvents4_ProtectedViewWindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowActivateDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026CE RID: 9934 RVA: 0x0000B2CC File Offset: 0x0000A2CC
		public void add_ProtectedViewWindowDeactivate(ApplicationEvents4_ProtectedViewWindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_ProtectedViewWindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x0000B35C File Offset: 0x0000A35C
		public void remove_ProtectedViewWindowDeactivate(ApplicationEvents4_ProtectedViewWindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
						for (;;)
						{
							applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents4_SinkHelper.m_ProtectedViewWindowDeactivateDelegate != null && ((applicationEvents4_SinkHelper.m_ProtectedViewWindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026D0 RID: 9936 RVA: 0x0000B46C File Offset: 0x0000A46C
		public ApplicationEvents4_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x0000B494 File Offset: 0x0000A494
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
								ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x060026D2 RID: 9938 RVA: 0x0000B558 File Offset: 0x0000A558
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400101B RID: 4123
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400101C RID: 4124
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400101D RID: 4125
		private IConnectionPoint m_ConnectionPoint;
	}
}
