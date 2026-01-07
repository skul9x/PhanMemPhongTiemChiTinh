using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000105 RID: 261
	internal sealed class _CommandBarComboBoxEvents_EventProvider : _CommandBarComboBoxEvents_Event, IDisposable
	{
		// Token: 0x060008B4 RID: 2228 RVA: 0x00002EA0 File Offset: 0x00001EA0
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				84,
				3,
				12,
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

		// Token: 0x060008B5 RID: 2229 RVA: 0x00002FB4 File Offset: 0x00001FB4
		public void add_Change(_CommandBarComboBoxEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper = new _CommandBarComboBoxEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarComboBoxEvents_SinkHelper, out dwCookie);
				commandBarComboBoxEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarComboBoxEvents_SinkHelper);
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00003044 File Offset: 0x00002044
		public void remove_Change(_CommandBarComboBoxEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper;
					for (;;)
					{
						commandBarComboBoxEvents_SinkHelper = (_CommandBarComboBoxEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate != null && ((commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(commandBarComboBoxEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008B7 RID: 2231 RVA: 0x00003144 File Offset: 0x00002144
		public _CommandBarComboBoxEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0000316C File Offset: 0x0000216C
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
								_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper = (_CommandBarComboBoxEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarComboBoxEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060008B9 RID: 2233 RVA: 0x00003230 File Offset: 0x00002230
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000628 RID: 1576
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000629 RID: 1577
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400062A RID: 1578
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
