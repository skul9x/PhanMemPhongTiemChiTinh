using System;

namespace NLog.Internal
{
	/// <summary>
	/// Returns details about current process and thread in a portable manner.
	/// </summary>
	// Token: 0x0200007D RID: 125
	internal abstract class ThreadIDHelper
	{
		/// <summary>
		/// Initializes static members of the ThreadIDHelper class.
		/// </summary>
		// Token: 0x060002FF RID: 767 RVA: 0x00009944 File Offset: 0x00007B44
		static ThreadIDHelper()
		{
			if (PlatformDetector.IsWin32)
			{
				ThreadIDHelper.Instance = new Win32ThreadIDHelper();
				return;
			}
			ThreadIDHelper.Instance = new PortableThreadIDHelper();
		}

		/// <summary>
		/// Gets the singleton instance of PortableThreadIDHelper or
		/// Win32ThreadIDHelper depending on runtime environment.
		/// </summary>
		/// <value>The instance.</value>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00009962 File Offset: 0x00007B62
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00009969 File Offset: 0x00007B69
		public static ThreadIDHelper Instance { get; private set; }

		/// <summary>
		/// Gets current thread ID.
		/// </summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000302 RID: 770
		public abstract int CurrentThreadID { get; }

		/// <summary>
		/// Gets current process ID.
		/// </summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000303 RID: 771
		public abstract int CurrentProcessID { get; }

		/// <summary>
		/// Gets current process name.
		/// </summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000304 RID: 772
		public abstract string CurrentProcessName { get; }

		/// <summary>
		/// Gets current process name (excluding filename extension, if any).
		/// </summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000305 RID: 773
		public abstract string CurrentProcessBaseName { get; }
	}
}
