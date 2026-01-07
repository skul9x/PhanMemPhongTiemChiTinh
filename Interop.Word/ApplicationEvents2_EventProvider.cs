using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E0 RID: 480
	internal sealed class ApplicationEvents2_EventProvider : ApplicationEvents2_Event, IDisposable
	{
		// Token: 0x060015D6 RID: 5590 RVA: 0x0000237C File Offset: 0x0000137C
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x00002490 File Offset: 0x00001490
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

		// Token: 0x060015D8 RID: 5592 RVA: 0x00002520 File Offset: 0x00001520
		public void remove_WindowBeforeDoubleClick(ApplicationEvents2_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00002620 File Offset: 0x00001620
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

		// Token: 0x060015DA RID: 5594 RVA: 0x000026B0 File Offset: 0x000016B0
		public void remove_WindowBeforeRightClick(ApplicationEvents2_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x000027B0 File Offset: 0x000017B0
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

		// Token: 0x060015DC RID: 5596 RVA: 0x00002840 File Offset: 0x00001840
		public void remove_WindowSelectionChange(ApplicationEvents2_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00002940 File Offset: 0x00001940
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

		// Token: 0x060015DE RID: 5598 RVA: 0x000029D0 File Offset: 0x000019D0
		public void remove_WindowDeactivate(ApplicationEvents2_WindowDeactivateEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x00002AD0 File Offset: 0x00001AD0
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

		// Token: 0x060015E0 RID: 5600 RVA: 0x00002B60 File Offset: 0x00001B60
		public void remove_WindowActivate(ApplicationEvents2_WindowActivateEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x00002C60 File Offset: 0x00001C60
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

		// Token: 0x060015E2 RID: 5602 RVA: 0x00002CF0 File Offset: 0x00001CF0
		public void remove_NewDocument(ApplicationEvents2_NewDocumentEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00002DF0 File Offset: 0x00001DF0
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

		// Token: 0x060015E4 RID: 5604 RVA: 0x00002E80 File Offset: 0x00001E80
		public void remove_DocumentBeforeSave(ApplicationEvents2_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x00002F80 File Offset: 0x00001F80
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

		// Token: 0x060015E6 RID: 5606 RVA: 0x00003010 File Offset: 0x00002010
		public void remove_DocumentBeforePrint(ApplicationEvents2_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00003110 File Offset: 0x00002110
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

		// Token: 0x060015E8 RID: 5608 RVA: 0x000031A0 File Offset: 0x000021A0
		public void remove_DocumentBeforeClose(ApplicationEvents2_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x000032A0 File Offset: 0x000022A0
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

		// Token: 0x060015EA RID: 5610 RVA: 0x00003330 File Offset: 0x00002330
		public void remove_DocumentOpen(ApplicationEvents2_DocumentOpenEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x00003430 File Offset: 0x00002430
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

		// Token: 0x060015EC RID: 5612 RVA: 0x000034C0 File Offset: 0x000024C0
		public void remove_DocumentChange(ApplicationEvents2_DocumentChangeEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000035C0 File Offset: 0x000025C0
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

		// Token: 0x060015EE RID: 5614 RVA: 0x00003650 File Offset: 0x00002650
		public void remove_Quit(ApplicationEvents2_QuitEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00003750 File Offset: 0x00002750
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

		// Token: 0x060015F0 RID: 5616 RVA: 0x000037E0 File Offset: 0x000027E0
		public void remove_Startup(ApplicationEvents2_StartupEventHandler A_1)
		{
			lock (this)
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
							goto IL_D3;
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
				IL_D3:;
			}
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000038E0 File Offset: 0x000028E0
		public ApplicationEvents2_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00003908 File Offset: 0x00002908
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

		// Token: 0x060015F3 RID: 5619 RVA: 0x000039CC File Offset: 0x000029CC
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000A69 RID: 2665
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000A6A RID: 2666
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000A6B RID: 2667
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
