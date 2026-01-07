using System;

namespace NLog.Internal
{
	/// <summary>
	/// Detects the platform the NLog is running on.
	/// </summary>
	// Token: 0x0200007B RID: 123
	internal static class PlatformDetector
	{
		/// <summary>
		/// Gets the current runtime OS.
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000986C File Offset: 0x00007A6C
		public static RuntimeOS CurrentOS
		{
			get
			{
				return PlatformDetector.currentOS;
			}
		}

		/// <summary>
		/// Gets a value indicating whether current OS is a desktop version of Windows.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00009873 File Offset: 0x00007A73
		public static bool IsDesktopWin32
		{
			get
			{
				return PlatformDetector.currentOS == RuntimeOS.Windows || PlatformDetector.currentOS == RuntimeOS.WindowsNT;
			}
		}

		/// <summary>
		/// Gets a value indicating whether current OS is Win32-based (desktop or mobile).
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00009887 File Offset: 0x00007A87
		public static bool IsWin32
		{
			get
			{
				return PlatformDetector.currentOS == RuntimeOS.Windows || PlatformDetector.currentOS == RuntimeOS.WindowsNT || PlatformDetector.currentOS == RuntimeOS.WindowsCE;
			}
		}

		/// <summary>
		/// Gets a value indicating whether current OS is Unix-based.
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000098A3 File Offset: 0x00007AA3
		public static bool IsUnix
		{
			get
			{
				return PlatformDetector.currentOS == RuntimeOS.Unix;
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x000098B0 File Offset: 0x00007AB0
		private static RuntimeOS GetCurrentRuntimeOS()
		{
			PlatformID platform = Environment.OSVersion.Platform;
			if (platform == PlatformID.Unix || platform == (PlatformID)128)
			{
				return RuntimeOS.Unix;
			}
			if (platform == PlatformID.WinCE)
			{
				return RuntimeOS.WindowsCE;
			}
			if (platform == PlatformID.Win32Windows)
			{
				return RuntimeOS.Windows;
			}
			if (platform == PlatformID.Win32NT)
			{
				return RuntimeOS.WindowsNT;
			}
			return RuntimeOS.Unknown;
		}

		// Token: 0x040000C7 RID: 199
		private static RuntimeOS currentOS = PlatformDetector.GetCurrentRuntimeOS();
	}
}
