using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Shell32
{
	// Token: 0x02000034 RID: 52
	internal sealed class DShellFolderViewEvents_EventProvider : DShellFolderViewEvents_Event, IDisposable
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00002184 File Offset: 0x00001184
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				162,
				42,
				17,
				98,
				228,
				235,
				207,
				17,
				165,
				251,
				0,
				32,
				175,
				231,
				41,
				45
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002298 File Offset: 0x00001298
		public void add_SelectionChanged(DShellFolderViewEvents_SelectionChangedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = new DShellFolderViewEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dshellFolderViewEvents_SinkHelper, out dwCookie);
				dshellFolderViewEvents_SinkHelper.m_dwCookie = dwCookie;
				dshellFolderViewEvents_SinkHelper.m_SelectionChangedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dshellFolderViewEvents_SinkHelper);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002328 File Offset: 0x00001328
		public void remove_SelectionChanged(DShellFolderViewEvents_SelectionChangedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper;
						for (;;)
						{
							dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dshellFolderViewEvents_SinkHelper.m_SelectionChangedDelegate != null && ((dshellFolderViewEvents_SinkHelper.m_SelectionChangedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06000216 RID: 534 RVA: 0x00002438 File Offset: 0x00001438
		public void add_EnumDone(DShellFolderViewEvents_EnumDoneEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = new DShellFolderViewEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dshellFolderViewEvents_SinkHelper, out dwCookie);
				dshellFolderViewEvents_SinkHelper.m_dwCookie = dwCookie;
				dshellFolderViewEvents_SinkHelper.m_EnumDoneDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dshellFolderViewEvents_SinkHelper);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000024C8 File Offset: 0x000014C8
		public void remove_EnumDone(DShellFolderViewEvents_EnumDoneEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper;
						for (;;)
						{
							dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dshellFolderViewEvents_SinkHelper.m_EnumDoneDelegate != null && ((dshellFolderViewEvents_SinkHelper.m_EnumDoneDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06000218 RID: 536 RVA: 0x000025D8 File Offset: 0x000015D8
		public void add_VerbInvoked(DShellFolderViewEvents_VerbInvokedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = new DShellFolderViewEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dshellFolderViewEvents_SinkHelper, out dwCookie);
				dshellFolderViewEvents_SinkHelper.m_dwCookie = dwCookie;
				dshellFolderViewEvents_SinkHelper.m_VerbInvokedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dshellFolderViewEvents_SinkHelper);
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002668 File Offset: 0x00001668
		public void remove_VerbInvoked(DShellFolderViewEvents_VerbInvokedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper;
						for (;;)
						{
							dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dshellFolderViewEvents_SinkHelper.m_VerbInvokedDelegate != null && ((dshellFolderViewEvents_SinkHelper.m_VerbInvokedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600021A RID: 538 RVA: 0x00002778 File Offset: 0x00001778
		public void add_DefaultVerbInvoked(DShellFolderViewEvents_DefaultVerbInvokedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = new DShellFolderViewEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dshellFolderViewEvents_SinkHelper, out dwCookie);
				dshellFolderViewEvents_SinkHelper.m_dwCookie = dwCookie;
				dshellFolderViewEvents_SinkHelper.m_DefaultVerbInvokedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dshellFolderViewEvents_SinkHelper);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002808 File Offset: 0x00001808
		public void remove_DefaultVerbInvoked(DShellFolderViewEvents_DefaultVerbInvokedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper;
						for (;;)
						{
							dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dshellFolderViewEvents_SinkHelper.m_DefaultVerbInvokedDelegate != null && ((dshellFolderViewEvents_SinkHelper.m_DefaultVerbInvokedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600021C RID: 540 RVA: 0x00002918 File Offset: 0x00001918
		public void add_BeginDrag(DShellFolderViewEvents_BeginDragEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = new DShellFolderViewEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dshellFolderViewEvents_SinkHelper, out dwCookie);
				dshellFolderViewEvents_SinkHelper.m_dwCookie = dwCookie;
				dshellFolderViewEvents_SinkHelper.m_BeginDragDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dshellFolderViewEvents_SinkHelper);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000029A8 File Offset: 0x000019A8
		public void remove_BeginDrag(DShellFolderViewEvents_BeginDragEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper;
						for (;;)
						{
							dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dshellFolderViewEvents_SinkHelper.m_BeginDragDelegate != null && ((dshellFolderViewEvents_SinkHelper.m_BeginDragDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x0600021E RID: 542 RVA: 0x00002AB8 File Offset: 0x00001AB8
		public DShellFolderViewEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002AE0 File Offset: 0x00001AE0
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
								DShellFolderViewEvents_SinkHelper dshellFolderViewEvents_SinkHelper = (DShellFolderViewEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dshellFolderViewEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06000220 RID: 544 RVA: 0x00002BA4 File Offset: 0x00001BA4
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400003C RID: 60
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400003D RID: 61
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400003E RID: 62
		private IConnectionPoint m_ConnectionPoint;
	}
}
