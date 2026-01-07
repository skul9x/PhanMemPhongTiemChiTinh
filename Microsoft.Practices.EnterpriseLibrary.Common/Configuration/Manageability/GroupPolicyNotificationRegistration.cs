using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200004C RID: 76
	public class GroupPolicyNotificationRegistration : IDisposable
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00006748 File Offset: 0x00005748
		public GroupPolicyNotificationRegistration()
		{
			this.machinePolicyEvent = new AutoResetEvent(false);
			this.userPolicyEvent = new AutoResetEvent(false);
			GroupPolicyNotificationRegistration.CheckReturnValue(NativeMethods.RegisterGPNotification(this.machinePolicyEvent.SafeWaitHandle, true));
			GroupPolicyNotificationRegistration.CheckReturnValue(NativeMethods.RegisterGPNotification(this.userPolicyEvent.SafeWaitHandle, false));
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000679F File Offset: 0x0000579F
		public AutoResetEvent MachinePolicyEvent
		{
			get
			{
				return this.machinePolicyEvent;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000067A7 File Offset: 0x000057A7
		public AutoResetEvent UserPolicyEvent
		{
			get
			{
				return this.userPolicyEvent;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000067AF File Offset: 0x000057AF
		private static void CheckReturnValue(bool returnValue)
		{
			if (!returnValue)
			{
				Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000067C0 File Offset: 0x000057C0
		public virtual void Dispose()
		{
			try
			{
				GroupPolicyNotificationRegistration.CheckReturnValue(NativeMethods.UnregisterGPNotification(this.machinePolicyEvent.SafeWaitHandle));
				GroupPolicyNotificationRegistration.CheckReturnValue(NativeMethods.UnregisterGPNotification(this.userPolicyEvent.SafeWaitHandle));
			}
			finally
			{
				this.machinePolicyEvent.Close();
				this.userPolicyEvent.Close();
			}
		}

		// Token: 0x0400009E RID: 158
		private readonly AutoResetEvent machinePolicyEvent;

		// Token: 0x0400009F RID: 159
		private readonly AutoResetEvent userPolicyEvent;
	}
}
