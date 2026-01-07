using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x02000229 RID: 553
	internal sealed class BulkCopySink_EventProvider : BulkCopySink_Event, IDisposable
	{
		// Token: 0x060032CA RID: 13002 RVA: 0x00003878 File Offset: 0x00002878
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				9,
				28,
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

		// Token: 0x060032CB RID: 13003 RVA: 0x0000398C File Offset: 0x0000298C
		public void add_RowsCopied(BulkCopySink_RowsCopiedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				BulkCopySink_SinkHelper bulkCopySink_SinkHelper = new BulkCopySink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)bulkCopySink_SinkHelper, out dwCookie);
				bulkCopySink_SinkHelper.m_dwCookie = dwCookie;
				bulkCopySink_SinkHelper.m_RowsCopiedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)bulkCopySink_SinkHelper);
			}
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x00003A1C File Offset: 0x00002A1C
		public void remove_RowsCopied(BulkCopySink_RowsCopiedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						BulkCopySink_SinkHelper bulkCopySink_SinkHelper;
						for (;;)
						{
							bulkCopySink_SinkHelper = (BulkCopySink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (bulkCopySink_SinkHelper.m_RowsCopiedDelegate != null && ((bulkCopySink_SinkHelper.m_RowsCopiedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(bulkCopySink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032CD RID: 13005 RVA: 0x00003B2C File Offset: 0x00002B2C
		public void add_BatchImported(BulkCopySink_BatchImportedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				BulkCopySink_SinkHelper bulkCopySink_SinkHelper = new BulkCopySink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)bulkCopySink_SinkHelper, out dwCookie);
				bulkCopySink_SinkHelper.m_dwCookie = dwCookie;
				bulkCopySink_SinkHelper.m_BatchImportedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)bulkCopySink_SinkHelper);
			}
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x00003BBC File Offset: 0x00002BBC
		public void remove_BatchImported(BulkCopySink_BatchImportedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						BulkCopySink_SinkHelper bulkCopySink_SinkHelper;
						for (;;)
						{
							bulkCopySink_SinkHelper = (BulkCopySink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (bulkCopySink_SinkHelper.m_BatchImportedDelegate != null && ((bulkCopySink_SinkHelper.m_BatchImportedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(bulkCopySink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032CF RID: 13007 RVA: 0x00003CCC File Offset: 0x00002CCC
		public BulkCopySink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x00003CF4 File Offset: 0x00002CF4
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
								BulkCopySink_SinkHelper bulkCopySink_SinkHelper = (BulkCopySink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(bulkCopySink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032D1 RID: 13009 RVA: 0x00003DB8 File Offset: 0x00002DB8
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000589 RID: 1417
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400058A RID: 1418
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400058B RID: 1419
		private IConnectionPoint m_ConnectionPoint;
	}
}
