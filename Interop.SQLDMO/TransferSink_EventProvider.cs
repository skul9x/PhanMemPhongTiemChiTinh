using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace SQLDMO
{
	// Token: 0x02000223 RID: 547
	internal sealed class TransferSink_EventProvider : TransferSink_Event, IDisposable
	{
		// Token: 0x060032A2 RID: 12962 RVA: 0x00002168 File Offset: 0x00001168
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				9,
				30,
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

		// Token: 0x060032A3 RID: 12963 RVA: 0x0000227C File Offset: 0x0000127C
		public void add_StatusMessage(TransferSink_StatusMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				TransferSink_SinkHelper transferSink_SinkHelper = new TransferSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)transferSink_SinkHelper, out dwCookie);
				transferSink_SinkHelper.m_dwCookie = dwCookie;
				transferSink_SinkHelper.m_StatusMessageDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)transferSink_SinkHelper);
			}
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x0000230C File Offset: 0x0000130C
		public void remove_StatusMessage(TransferSink_StatusMessageEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						TransferSink_SinkHelper transferSink_SinkHelper;
						for (;;)
						{
							transferSink_SinkHelper = (TransferSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (transferSink_SinkHelper.m_StatusMessageDelegate != null && ((transferSink_SinkHelper.m_StatusMessageDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(transferSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032A5 RID: 12965 RVA: 0x0000241C File Offset: 0x0000141C
		public void add_PercentCompleteAtStep(TransferSink_PercentCompleteAtStepEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				TransferSink_SinkHelper transferSink_SinkHelper = new TransferSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)transferSink_SinkHelper, out dwCookie);
				transferSink_SinkHelper.m_dwCookie = dwCookie;
				transferSink_SinkHelper.m_PercentCompleteAtStepDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)transferSink_SinkHelper);
			}
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x000024AC File Offset: 0x000014AC
		public void remove_PercentCompleteAtStep(TransferSink_PercentCompleteAtStepEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						TransferSink_SinkHelper transferSink_SinkHelper;
						for (;;)
						{
							transferSink_SinkHelper = (TransferSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (transferSink_SinkHelper.m_PercentCompleteAtStepDelegate != null && ((transferSink_SinkHelper.m_PercentCompleteAtStepDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(transferSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032A7 RID: 12967 RVA: 0x000025BC File Offset: 0x000015BC
		public void add_ScriptTransferPercentComplete(TransferSink_ScriptTransferPercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				TransferSink_SinkHelper transferSink_SinkHelper = new TransferSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)transferSink_SinkHelper, out dwCookie);
				transferSink_SinkHelper.m_dwCookie = dwCookie;
				transferSink_SinkHelper.m_ScriptTransferPercentCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)transferSink_SinkHelper);
			}
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x0000264C File Offset: 0x0000164C
		public void remove_ScriptTransferPercentComplete(TransferSink_ScriptTransferPercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						TransferSink_SinkHelper transferSink_SinkHelper;
						for (;;)
						{
							transferSink_SinkHelper = (TransferSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (transferSink_SinkHelper.m_ScriptTransferPercentCompleteDelegate != null && ((transferSink_SinkHelper.m_ScriptTransferPercentCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(transferSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032A9 RID: 12969 RVA: 0x0000275C File Offset: 0x0000175C
		public void add_TransferPercentComplete(TransferSink_TransferPercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				TransferSink_SinkHelper transferSink_SinkHelper = new TransferSink_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)transferSink_SinkHelper, out dwCookie);
				transferSink_SinkHelper.m_dwCookie = dwCookie;
				transferSink_SinkHelper.m_TransferPercentCompleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)transferSink_SinkHelper);
			}
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x000027EC File Offset: 0x000017EC
		public void remove_TransferPercentComplete(TransferSink_TransferPercentCompleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						TransferSink_SinkHelper transferSink_SinkHelper;
						for (;;)
						{
							transferSink_SinkHelper = (TransferSink_SinkHelper)this.m_aEventSinkHelpers[num];
							if (transferSink_SinkHelper.m_TransferPercentCompleteDelegate != null && ((transferSink_SinkHelper.m_TransferPercentCompleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(transferSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032AB RID: 12971 RVA: 0x000028FC File Offset: 0x000018FC
		public TransferSink_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x00002924 File Offset: 0x00001924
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
								TransferSink_SinkHelper transferSink_SinkHelper = (TransferSink_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(transferSink_SinkHelper.m_dwCookie);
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

		// Token: 0x060032AD RID: 12973 RVA: 0x000029E8 File Offset: 0x000019E8
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000576 RID: 1398
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000577 RID: 1399
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000578 RID: 1400
		private IConnectionPoint m_ConnectionPoint;
	}
}
