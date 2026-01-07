using System;
using System.Threading;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200004F RID: 79
	public sealed class GroupPolicyWatcher : IGroupPolicyWatcher, IDisposable
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000682F File Offset: 0x0000582F
		public GroupPolicyWatcher() : this(new GroupPolicyNotificationRegistrationBuilder())
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000683C File Offset: 0x0000583C
		public GroupPolicyWatcher(GroupPolicyNotificationRegistrationBuilder registrationBuilder)
		{
			this.registrationBuilder = registrationBuilder;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00006856 File Offset: 0x00005856
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00006865 File Offset: 0x00005865
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.StopWatching();
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00006870 File Offset: 0x00005870
		private void DoWatch(object parameter)
		{
			AutoResetEvent autoResetEvent = (AutoResetEvent)parameter;
			try
			{
				using (GroupPolicyNotificationRegistration groupPolicyNotificationRegistration = this.registrationBuilder.CreateRegistration())
				{
					AutoResetEvent[] waitHandles = new AutoResetEvent[]
					{
						autoResetEvent,
						groupPolicyNotificationRegistration.MachinePolicyEvent,
						groupPolicyNotificationRegistration.UserPolicyEvent
					};
					bool flag = true;
					while (flag)
					{
						int num = WaitHandle.WaitAny(waitHandles);
						if (num != 0)
						{
							if (this.GroupPolicyUpdated != null)
							{
								this.GroupPolicyUpdated(num == 1);
							}
						}
						else
						{
							flag = false;
						}
					}
				}
			}
			finally
			{
				autoResetEvent.Close();
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00006914 File Offset: 0x00005914
		~GroupPolicyWatcher()
		{
			this.Dispose(false);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060001F6 RID: 502 RVA: 0x00006944 File Offset: 0x00005944
		// (remove) Token: 0x060001F7 RID: 503 RVA: 0x0000695D File Offset: 0x0000595D
		public event GroupPolicyUpdateDelegate GroupPolicyUpdated;

		// Token: 0x060001F8 RID: 504 RVA: 0x00006978 File Offset: 0x00005978
		public void StartWatching()
		{
			lock (this.lockObject)
			{
				if (this.currentThreadExitEvent == null)
				{
					this.currentThreadExitEvent = new AutoResetEvent(false);
					new Thread(new ParameterizedThreadStart(this.DoWatch))
					{
						IsBackground = true,
						Name = Resources.GroupPolicyWatcherThread
					}.Start(this.currentThreadExitEvent);
				}
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000069F0 File Offset: 0x000059F0
		public void StopWatching()
		{
			lock (this.lockObject)
			{
				if (this.currentThreadExitEvent != null)
				{
					this.currentThreadExitEvent.Set();
					this.currentThreadExitEvent = null;
				}
			}
		}

		// Token: 0x040000A0 RID: 160
		private AutoResetEvent currentThreadExitEvent;

		// Token: 0x040000A1 RID: 161
		private object lockObject = new object();

		// Token: 0x040000A2 RID: 162
		private GroupPolicyNotificationRegistrationBuilder registrationBuilder;
	}
}
