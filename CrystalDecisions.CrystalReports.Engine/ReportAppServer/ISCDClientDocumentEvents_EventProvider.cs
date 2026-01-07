using System;
using System.Collections;
using System.Runtime.InteropServices.ComTypes;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000085 RID: 133
	internal class ISCDClientDocumentEvents_EventProvider : _ISCDClientDocumentEvents_Event, IDisposable
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x0001B41D File Offset: 0x0001A41D
		public ISCDClientDocumentEvents_EventProvider(object source)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)source;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001B44C File Offset: 0x0001A44C
		~ISCDClientDocumentEvents_EventProvider()
		{
			try
			{
				this.Dispose(false);
			}
			catch
			{
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001B494 File Offset: 0x0001A494
		public virtual void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001B4A0 File Offset: 0x0001A4A0
		protected virtual void Dispose(bool bDisposeManaged)
		{
			lock (this)
			{
				if (bDisposeManaged)
				{
					try
					{
						if (this.m_ConnectionPoint == null)
						{
							return;
						}
						if (this.m_aEventSinkHelpers == null)
						{
							return;
						}
						int count = this.m_aEventSinkHelpers.Count;
						for (int i = 0; i < count; i++)
						{
							ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
						}
					}
					finally
					{
						SharedUtils.ReleaseComObject(this.m_ConnectionPoint);
						SharedUtils.ReleaseComObject(this.m_ConnectionPointContainer);
						GC.SuppressFinalize(this);
					}
				}
				this.m_ConnectionPoint = null;
				this.m_ConnectionPointContainer = null;
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001B59C File Offset: 0x0001A59C
		private void Init()
		{
			Guid guid = new Guid("BADD8A0A-704D-11D3-9DA3-00902741EE80");
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out this.m_ConnectionPoint);
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001B5DC File Offset: 0x0001A5DC
		private void Term()
		{
			SharedUtils.ReleaseComObject(this.m_ConnectionPoint);
			this.m_ConnectionPoint = null;
			if (this.m_aEventSinkHelpers != null)
			{
				this.m_aEventSinkHelpers.Clear();
				this.m_aEventSinkHelpers = null;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001B620 File Offset: 0x0001A620
		private void AddOnClosed(_ISCDClientDocumentEvents_OnClosedEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnClosedDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001B6A4 File Offset: 0x0001A6A4
		private void AddOnClosing(_ISCDClientDocumentEvents_OnClosingEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnClosingDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001B728 File Offset: 0x0001A728
		private void AddOnPropertyChanged(_ISCDClientDocumentEvents_OnPropertyChangedEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangedDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001B7AC File Offset: 0x0001A7AC
		private void AddOnPropertyChanging(_ISCDClientDocumentEvents_OnPropertyChangingEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangingDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001B830 File Offset: 0x0001A830
		private void AddOnSaved(_ISCDClientDocumentEvents_OnSavedEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnSavedDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001B8B4 File Offset: 0x0001A8B4
		private void AddOnSaving(_ISCDClientDocumentEvents_OnSavingEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_OnSavingDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001B938 File Offset: 0x0001A938
		private void AddPreClosing(_ISCDClientDocumentEvents_PreClosingEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_PreClosingDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001B9BC File Offset: 0x0001A9BC
		private void AddPreSaving(_ISCDClientDocumentEvents_PreSavingEventHandler handler)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = new ISCDClientDocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise(iscdclientDocumentEvents_SinkHelper, out dwCookie);
				iscdclientDocumentEvents_SinkHelper.m_dwCookie = dwCookie;
				iscdclientDocumentEvents_SinkHelper.m_PreSavingDelegate = handler;
				this.m_aEventSinkHelpers.Add(iscdclientDocumentEvents_SinkHelper);
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001BA40 File Offset: 0x0001AA40
		private void RemoveOnClosed(_ISCDClientDocumentEvents_OnClosedEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnClosedDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnClosedDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001BB0C File Offset: 0x0001AB0C
		private void RemoveOnClosing(_ISCDClientDocumentEvents_OnClosingEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnClosingDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnClosingDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001BBD8 File Offset: 0x0001ABD8
		private void RemoveOnPropertyChanged(_ISCDClientDocumentEvents_OnPropertyChangedEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangedDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangedDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001BCA4 File Offset: 0x0001ACA4
		private void RemoveOnPropertyChanging(_ISCDClientDocumentEvents_OnPropertyChangingEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangingDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnPropertyChangingDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001BD70 File Offset: 0x0001AD70
		private void RemoveOnSaved(_ISCDClientDocumentEvents_OnSavedEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnSavedDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnSavedDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001BE3C File Offset: 0x0001AE3C
		private void RemoveOnSaving(_ISCDClientDocumentEvents_OnSavingEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_OnSavingDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_OnSavingDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001BF08 File Offset: 0x0001AF08
		private void RemovePreClosing(_ISCDClientDocumentEvents_PreClosingEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_PreClosingDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_PreClosingDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001BFD4 File Offset: 0x0001AFD4
		private void RemovePreSaving(_ISCDClientDocumentEvents_PreSavingEventHandler handler)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				for (int i = 0; i < count; i++)
				{
					ISCDClientDocumentEvents_SinkHelper iscdclientDocumentEvents_SinkHelper = (ISCDClientDocumentEvents_SinkHelper)this.m_aEventSinkHelpers[i];
					if (iscdclientDocumentEvents_SinkHelper.m_PreSavingDelegate != null)
					{
						if (!(iscdclientDocumentEvents_SinkHelper.m_PreSavingDelegate != handler))
						{
							this.m_aEventSinkHelpers.RemoveAt(i);
							this.m_ConnectionPoint.Unadvise(iscdclientDocumentEvents_SinkHelper.m_dwCookie);
							if (count <= 1)
							{
								this.Term();
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600054A RID: 1354 RVA: 0x0001C0A0 File Offset: 0x0001B0A0
		// (remove) Token: 0x0600054B RID: 1355 RVA: 0x0001C0AB File Offset: 0x0001B0AB
		public virtual event _ISCDClientDocumentEvents_OnClosedEventHandler OnClosed
		{
			add
			{
				this.AddOnClosed(value);
			}
			remove
			{
				this.RemoveOnClosed(value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600054C RID: 1356 RVA: 0x0001C0B6 File Offset: 0x0001B0B6
		// (remove) Token: 0x0600054D RID: 1357 RVA: 0x0001C0C1 File Offset: 0x0001B0C1
		public virtual event _ISCDClientDocumentEvents_OnClosingEventHandler OnClosing
		{
			add
			{
				this.AddOnClosing(value);
			}
			remove
			{
				this.RemoveOnClosing(value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600054E RID: 1358 RVA: 0x0001C0CC File Offset: 0x0001B0CC
		// (remove) Token: 0x0600054F RID: 1359 RVA: 0x0001C0D7 File Offset: 0x0001B0D7
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangedEventHandler OnPropertyChanged
		{
			add
			{
				this.AddOnPropertyChanged(value);
			}
			remove
			{
				this.RemoveOnPropertyChanged(value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000550 RID: 1360 RVA: 0x0001C0E2 File Offset: 0x0001B0E2
		// (remove) Token: 0x06000551 RID: 1361 RVA: 0x0001C0ED File Offset: 0x0001B0ED
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangingEventHandler OnPropertyChanging
		{
			add
			{
				this.AddOnPropertyChanging(value);
			}
			remove
			{
				this.RemoveOnPropertyChanging(value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000552 RID: 1362 RVA: 0x0001C0F8 File Offset: 0x0001B0F8
		// (remove) Token: 0x06000553 RID: 1363 RVA: 0x0001C103 File Offset: 0x0001B103
		public virtual event _ISCDClientDocumentEvents_OnSavedEventHandler OnSaved
		{
			add
			{
				this.AddOnSaved(value);
			}
			remove
			{
				this.RemoveOnSaved(value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000554 RID: 1364 RVA: 0x0001C10E File Offset: 0x0001B10E
		// (remove) Token: 0x06000555 RID: 1365 RVA: 0x0001C119 File Offset: 0x0001B119
		public virtual event _ISCDClientDocumentEvents_OnSavingEventHandler OnSaving
		{
			add
			{
				this.AddOnSaving(value);
			}
			remove
			{
				this.RemoveOnSaving(value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000556 RID: 1366 RVA: 0x0001C124 File Offset: 0x0001B124
		// (remove) Token: 0x06000557 RID: 1367 RVA: 0x0001C12F File Offset: 0x0001B12F
		public virtual event _ISCDClientDocumentEvents_PreClosingEventHandler PreClosing
		{
			add
			{
				this.AddPreClosing(value);
			}
			remove
			{
				this.RemovePreClosing(value);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000558 RID: 1368 RVA: 0x0001C13A File Offset: 0x0001B13A
		// (remove) Token: 0x06000559 RID: 1369 RVA: 0x0001C145 File Offset: 0x0001B145
		public virtual event _ISCDClientDocumentEvents_PreSavingEventHandler PreSaving
		{
			add
			{
				this.AddPreSaving(value);
			}
			remove
			{
				this.RemovePreSaving(value);
			}
		}

		// Token: 0x04000429 RID: 1065
		private IConnectionPoint m_ConnectionPoint = null;

		// Token: 0x0400042A RID: 1066
		private IConnectionPointContainer m_ConnectionPointContainer = null;

		// Token: 0x0400042B RID: 1067
		private ArrayList m_aEventSinkHelpers = null;
	}
}
