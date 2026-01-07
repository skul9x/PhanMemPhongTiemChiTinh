using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x02000225 RID: 549
	internal sealed class BackupSink_EventProvider : BackupSink_Event, IDisposable
	{
		// Token: 0x060032B2 RID: 12978 RVA: 0x00002AE0 File Offset: 0x00001AE0
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				9,
				31,
				2,
				16,
				96,
				226,
				207,
				17,
				174,
				104,
				0,
				170,
				0,
				74,
				52,
				213
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x00002BF4 File Offset: 0x00001BF4
		public void add_PercentComplete(BackupSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				BackupSink_SinkHelper backupSink_SinkHelper = new BackupSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)backupSink_SinkHelper, out dwCookie);
				backupSink_SinkHelper.m_dwCookie = dwCookie;
				backupSink_SinkHelper.m_PercentCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)backupSink_SinkHelper);
			}
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x00002C84 File Offset: 0x00001C84
		public void remove_PercentComplete(BackupSink_PercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						BackupSink_SinkHelper backupSink_SinkHelper;
						for (;;)
						{
							backupSink_SinkHelper = (BackupSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (backupSink_SinkHelper.m_PercentCompleteDelegate != null && ((backupSink_SinkHelper.m_PercentCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(backupSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032B5 RID: 12981 RVA: 0x00002D94 File Offset: 0x00001D94
		public void add_NextMedia(BackupSink_NextMediaEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				BackupSink_SinkHelper backupSink_SinkHelper = new BackupSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)backupSink_SinkHelper, out dwCookie);
				backupSink_SinkHelper.m_dwCookie = dwCookie;
				backupSink_SinkHelper.m_NextMediaDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)backupSink_SinkHelper);
			}
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x00002E24 File Offset: 0x00001E24
		public void remove_NextMedia(BackupSink_NextMediaEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						BackupSink_SinkHelper backupSink_SinkHelper;
						for (;;)
						{
							backupSink_SinkHelper = (BackupSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (backupSink_SinkHelper.m_NextMediaDelegate != null && ((backupSink_SinkHelper.m_NextMediaDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(backupSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032B7 RID: 12983 RVA: 0x00002F34 File Offset: 0x00001F34
		public void add_Complete(BackupSink_CompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				BackupSink_SinkHelper backupSink_SinkHelper = new BackupSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)backupSink_SinkHelper, out dwCookie);
				backupSink_SinkHelper.m_dwCookie = dwCookie;
				backupSink_SinkHelper.m_CompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)backupSink_SinkHelper);
			}
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x00002FC4 File Offset: 0x00001FC4
		public void remove_Complete(BackupSink_CompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						BackupSink_SinkHelper backupSink_SinkHelper;
						for (;;)
						{
							backupSink_SinkHelper = (BackupSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (backupSink_SinkHelper.m_CompleteDelegate != null && ((backupSink_SinkHelper.m_CompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(backupSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032B9 RID: 12985 RVA: 0x000030D4 File Offset: 0x000020D4
		public BackupSink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000030FC File Offset: 0x000020FC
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
								BackupSink_SinkHelper backupSink_SinkHelper = (BackupSink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(backupSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032BB RID: 12987 RVA: 0x000031C0 File Offset: 0x000021C0
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400057D RID: 1405
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400057E RID: 1406
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400057F RID: 1407
		private IConnectionPoint m_ConnectionPoint;
	}
}
