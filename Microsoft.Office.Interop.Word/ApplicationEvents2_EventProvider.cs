using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000357 RID: 855
	internal sealed class ApplicationEvents2_EventProvider : ApplicationEvents2_Event, IDisposable
	{
		// Token: 0x06002647 RID: 9799 RVA: 0x00005AA0 File Offset: 0x00004AA0
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				254,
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

		// Token: 0x06002648 RID: 9800 RVA: 0x00005BB4 File Offset: 0x00004BB4
		public void add_Startup(ApplicationEvents2_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00005C44 File Offset: 0x00004C44
		public void remove_Startup(ApplicationEvents2_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_StartupDelegate != null && ((applicationEvents2_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600264A RID: 9802 RVA: 0x00005D54 File Offset: 0x00004D54
		public void add_Quit(ApplicationEvents2_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00005DE4 File Offset: 0x00004DE4
		public void remove_Quit(ApplicationEvents2_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_QuitDelegate != null && ((applicationEvents2_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600264C RID: 9804 RVA: 0x00005EF4 File Offset: 0x00004EF4
		public void add_DocumentChange(ApplicationEvents2_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00005F84 File Offset: 0x00004F84
		public void remove_DocumentChange(ApplicationEvents2_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600264E RID: 9806 RVA: 0x00006094 File Offset: 0x00005094
		public void add_DocumentOpen(ApplicationEvents2_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x00006124 File Offset: 0x00005124
		public void remove_DocumentOpen(ApplicationEvents2_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002650 RID: 9808 RVA: 0x00006234 File Offset: 0x00005234
		public void add_DocumentBeforeClose(ApplicationEvents2_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x000062C4 File Offset: 0x000052C4
		public void remove_DocumentBeforeClose(ApplicationEvents2_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002652 RID: 9810 RVA: 0x000063D4 File Offset: 0x000053D4
		public void add_DocumentBeforePrint(ApplicationEvents2_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x00006464 File Offset: 0x00005464
		public void remove_DocumentBeforePrint(ApplicationEvents2_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002654 RID: 9812 RVA: 0x00006574 File Offset: 0x00005574
		public void add_DocumentBeforeSave(ApplicationEvents2_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x00006604 File Offset: 0x00005604
		public void remove_DocumentBeforeSave(ApplicationEvents2_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002656 RID: 9814 RVA: 0x00006714 File Offset: 0x00005714
		public void add_NewDocument(ApplicationEvents2_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x000067A4 File Offset: 0x000057A4
		public void remove_NewDocument(ApplicationEvents2_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents2_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002658 RID: 9816 RVA: 0x000068B4 File Offset: 0x000058B4
		public void add_WindowActivate(ApplicationEvents2_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x00006944 File Offset: 0x00005944
		public void remove_WindowActivate(ApplicationEvents2_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents2_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600265A RID: 9818 RVA: 0x00006A54 File Offset: 0x00005A54
		public void add_WindowDeactivate(ApplicationEvents2_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x00006AE4 File Offset: 0x00005AE4
		public void remove_WindowDeactivate(ApplicationEvents2_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents2_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600265C RID: 9820 RVA: 0x00006BF4 File Offset: 0x00005BF4
		public void add_WindowSelectionChange(ApplicationEvents2_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x00006C84 File Offset: 0x00005C84
		public void remove_WindowSelectionChange(ApplicationEvents2_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x0600265E RID: 9822 RVA: 0x00006D94 File Offset: 0x00005D94
		public void add_WindowBeforeRightClick(ApplicationEvents2_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x00006E24 File Offset: 0x00005E24
		public void remove_WindowBeforeRightClick(ApplicationEvents2_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002660 RID: 9824 RVA: 0x00006F34 File Offset: 0x00005F34
		public void add_WindowBeforeDoubleClick(ApplicationEvents2_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x00006FC4 File Offset: 0x00005FC4
		public void remove_WindowBeforeDoubleClick(ApplicationEvents2_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
						for (;;)
						{
							applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
							if (applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002662 RID: 9826 RVA: 0x000070D4 File Offset: 0x000060D4
		public ApplicationEvents2_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x000070FC File Offset: 0x000060FC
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
								ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06002664 RID: 9828 RVA: 0x000071C0 File Offset: 0x000061C0
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000FF4 RID: 4084
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000FF5 RID: 4085
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000FF6 RID: 4086
		private IConnectionPoint m_ConnectionPoint;
	}
}
