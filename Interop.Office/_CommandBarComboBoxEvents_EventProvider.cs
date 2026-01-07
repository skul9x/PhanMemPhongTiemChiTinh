using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000AD RID: 173
	internal sealed class _CommandBarComboBoxEvents_EventProvider : _CommandBarComboBoxEvents_Event, IDisposable
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x000028D0 File Offset: 0x000018D0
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

		// Token: 0x0600060A RID: 1546 RVA: 0x000029E4 File Offset: 0x000019E4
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

		// Token: 0x0600060B RID: 1547 RVA: 0x00002A74 File Offset: 0x00001A74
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

		// Token: 0x0600060C RID: 1548 RVA: 0x00002B74 File Offset: 0x00001B74
		public _CommandBarComboBoxEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00002B9C File Offset: 0x00001B9C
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

		// Token: 0x0600060E RID: 1550 RVA: 0x00002C60 File Offset: 0x00001C60
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040004F7 RID: 1271
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040004F8 RID: 1272
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040004F9 RID: 1273
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
