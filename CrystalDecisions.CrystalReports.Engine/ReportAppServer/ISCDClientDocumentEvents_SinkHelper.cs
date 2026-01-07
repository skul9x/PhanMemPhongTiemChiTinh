using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000086 RID: 134
	[ClassInterface(ClassInterfaceType.None)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	internal class ISCDClientDocumentEvents_SinkHelper : _ISCDClientDocumentEvents
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001C150 File Offset: 0x0001B150
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001C188 File Offset: 0x0001B188
		public _ISCDClientDocumentEvents_OnPropertyChangedEventHandler m_OnPropertyChangedDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnPropertyChangedEventHandler result;
				if (this.m_OnPropertyChangedDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnPropertyChangedEventHandler)this.m_OnPropertyChangedDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnPropertyChangedDelegate_internal == null)
				{
					this.m_OnPropertyChangedDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnPropertyChangedDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001C1C8 File Offset: 0x0001B1C8
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0001C200 File Offset: 0x0001B200
		public _ISCDClientDocumentEvents_OnPropertyChangingEventHandler m_OnPropertyChangingDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnPropertyChangingEventHandler result;
				if (this.m_OnPropertyChangingDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnPropertyChangingEventHandler)this.m_OnPropertyChangingDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnPropertyChangingDelegate_internal == null)
				{
					this.m_OnPropertyChangingDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnPropertyChangingDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001C240 File Offset: 0x0001B240
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x0001C278 File Offset: 0x0001B278
		public _ISCDClientDocumentEvents_OnSavedEventHandler m_OnSavedDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnSavedEventHandler result;
				if (this.m_OnSavedDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnSavedEventHandler)this.m_OnSavedDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnSavedDelegate_internal == null)
				{
					this.m_OnSavedDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnSavedDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001C2B8 File Offset: 0x0001B2B8
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0001C2F0 File Offset: 0x0001B2F0
		public _ISCDClientDocumentEvents_OnSavingEventHandler m_OnSavingDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnSavingEventHandler result;
				if (this.m_OnSavingDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnSavingEventHandler)this.m_OnSavingDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnSavingDelegate_internal == null)
				{
					this.m_OnSavingDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnSavingDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001C330 File Offset: 0x0001B330
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001C368 File Offset: 0x0001B368
		public _ISCDClientDocumentEvents_OnClosedEventHandler m_OnClosedDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnClosedEventHandler result;
				if (this.m_OnClosedDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnClosedEventHandler)this.m_OnClosedDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnClosedDelegate_internal == null)
				{
					this.m_OnClosedDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnClosedDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001C3A8 File Offset: 0x0001B3A8
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001C3E0 File Offset: 0x0001B3E0
		public _ISCDClientDocumentEvents_OnClosingEventHandler m_OnClosingDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_OnClosingEventHandler result;
				if (this.m_OnClosingDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_OnClosingEventHandler)this.m_OnClosingDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_OnClosingDelegate_internal == null)
				{
					this.m_OnClosingDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_OnClosingDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001C420 File Offset: 0x0001B420
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001C458 File Offset: 0x0001B458
		public _ISCDClientDocumentEvents_PreSavingEventHandler m_PreSavingDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_PreSavingEventHandler result;
				if (this.m_PreSavingDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_PreSavingEventHandler)this.m_PreSavingDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_PreSavingDelegate_internal == null)
				{
					this.m_PreSavingDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_PreSavingDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001C498 File Offset: 0x0001B498
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001C4D0 File Offset: 0x0001B4D0
		public _ISCDClientDocumentEvents_PreClosingEventHandler m_PreClosingDelegate
		{
			get
			{
				_ISCDClientDocumentEvents_PreClosingEventHandler result;
				if (this.m_PreClosingDelegate_internal == null)
				{
					result = null;
				}
				else
				{
					result = (_ISCDClientDocumentEvents_PreClosingEventHandler)this.m_PreClosingDelegate_internal.Target;
				}
				return result;
			}
			set
			{
				if (this.m_PreClosingDelegate_internal == null)
				{
					this.m_PreClosingDelegate_internal = new WeakReference(value);
				}
				else
				{
					this.m_PreClosingDelegate_internal.Target = value;
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001C510 File Offset: 0x0001B510
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001C528 File Offset: 0x0001B528
		public int m_dwCookie
		{
			get
			{
				return this.m_dwCookie_internal;
			}
			set
			{
				this.m_dwCookie_internal = value;
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001C58C File Offset: 0x0001B58C
		public virtual void OnPropertyChanged(int dispID, string sPropertyName)
		{
			try
			{
				if (this.m_OnPropertyChangedDelegate != null)
				{
					this.m_OnPropertyChangedDelegate.Invoke(dispID, sPropertyName);
				}
			}
			finally
			{
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001C5D4 File Offset: 0x0001B5D4
		public virtual void OnPropertyChanging(int dispID, string sPropertyName)
		{
			try
			{
				if (this.m_OnPropertyChangingDelegate != null)
				{
					this.m_OnPropertyChangingDelegate.Invoke(dispID, sPropertyName);
				}
			}
			finally
			{
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001C61C File Offset: 0x0001B61C
		public virtual void OnSaved(ClientDocument clientDoc)
		{
			try
			{
				if (this.m_OnSavedDelegate != null)
				{
					this.m_OnSavedDelegate.Invoke(clientDoc);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001C670 File Offset: 0x0001B670
		public virtual void OnSaving(ClientDocument clientDoc)
		{
			try
			{
				if (this.m_OnSavingDelegate != null)
				{
					this.m_OnSavingDelegate.Invoke(clientDoc);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001C6C4 File Offset: 0x0001B6C4
		public virtual void OnClosed(ClientDocument clientDoc)
		{
			try
			{
				if (this.m_OnClosedDelegate != null)
				{
					this.m_OnClosedDelegate.Invoke(clientDoc);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001C718 File Offset: 0x0001B718
		public virtual void OnClosing(ClientDocument clientDoc)
		{
			try
			{
				if (this.m_OnClosingDelegate != null)
				{
					this.m_OnClosingDelegate.Invoke(clientDoc);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001C76C File Offset: 0x0001B76C
		public virtual void PreSaving(ClientDocument clientDoc, out bool bCancel)
		{
			try
			{
				bCancel = false;
				if (this.m_PreSavingDelegate != null)
				{
					this.m_PreSavingDelegate.Invoke(clientDoc, ref bCancel);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001C7C4 File Offset: 0x0001B7C4
		public virtual void PreClosing(ClientDocument clientDoc, out bool bCancel)
		{
			try
			{
				bCancel = false;
				if (this.m_PreClosingDelegate != null)
				{
					this.m_PreClosingDelegate.Invoke(clientDoc, ref bCancel);
				}
			}
			finally
			{
				SharedUtils.ReleaseComObject(clientDoc);
				clientDoc = null;
			}
		}

		// Token: 0x0400042C RID: 1068
		private WeakReference m_OnPropertyChangedDelegate_internal = null;

		// Token: 0x0400042D RID: 1069
		private WeakReference m_OnPropertyChangingDelegate_internal = null;

		// Token: 0x0400042E RID: 1070
		private WeakReference m_OnSavedDelegate_internal = null;

		// Token: 0x0400042F RID: 1071
		private WeakReference m_OnSavingDelegate_internal = null;

		// Token: 0x04000430 RID: 1072
		private WeakReference m_OnClosedDelegate_internal = null;

		// Token: 0x04000431 RID: 1073
		private WeakReference m_OnClosingDelegate_internal = null;

		// Token: 0x04000432 RID: 1074
		private WeakReference m_PreSavingDelegate_internal = null;

		// Token: 0x04000433 RID: 1075
		private WeakReference m_PreClosingDelegate_internal = null;

		// Token: 0x04000434 RID: 1076
		private int m_dwCookie_internal = 0;
	}
}
