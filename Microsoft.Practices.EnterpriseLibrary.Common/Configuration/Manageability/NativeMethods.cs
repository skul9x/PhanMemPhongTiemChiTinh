using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000063 RID: 99
	internal static class NativeMethods
	{
		// Token: 0x06000262 RID: 610
		[DllImport("userenv.dll", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool RegisterGPNotification(SafeWaitHandle hEvent, [MarshalAs(UnmanagedType.Bool)] bool bMachine);

		// Token: 0x06000263 RID: 611
		[DllImport("userenv.dll", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool UnregisterGPNotification(SafeWaitHandle hEvent);

		// Token: 0x06000264 RID: 612
		[DllImport("userenv.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr EnterCriticalPolicySection([MarshalAs(UnmanagedType.Bool)] bool bMachine);

		// Token: 0x06000265 RID: 613
		[DllImport("userenv.dll", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool LeaveCriticalPolicySection(IntPtr handle);
	}
}
