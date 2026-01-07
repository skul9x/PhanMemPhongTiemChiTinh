using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000679 RID: 1657
	internal static class FileIntegrity
	{
		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x000FB211 File Offset: 0x000F9411
		public static bool IsEnabled
		{
			get
			{
				return FileIntegrity.s_lazyIsEnabled.Value;
			}
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x000FB220 File Offset: 0x000F9420
		public static void MarkAsTrusted(SafeFileHandle safeFileHandle)
		{
			int errorCode = UnsafeNativeMethods.WldpSetDynamicCodeTrust(safeFileHandle);
			Marshal.ThrowExceptionForHR(errorCode, new IntPtr(-1));
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x000FB240 File Offset: 0x000F9440
		public static bool IsTrusted(SafeFileHandle safeFileHandle)
		{
			int num = UnsafeNativeMethods.WldpQueryDynamicCodeTrust(safeFileHandle, IntPtr.Zero, 0U);
			if (num == -805305819)
			{
				return false;
			}
			Marshal.ThrowExceptionForHR(num, new IntPtr(-1));
			return true;
		}

		// Token: 0x04002C7C RID: 11388
		private static readonly Lazy<bool> s_lazyIsEnabled = new Lazy<bool>(delegate()
		{
			Version version = Environment.OSVersion.Version;
			if (version.Major < 6 || (version.Major == 6 && version.Minor < 2))
			{
				return false;
			}
			bool result;
			using (SafeLibraryHandle safeLibraryHandle = SafeLibraryHandle.LoadLibraryEx("wldp.dll", IntPtr.Zero, 2048))
			{
				if (safeLibraryHandle.IsInvalid)
				{
					result = false;
				}
				else
				{
					IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle("wldp.dll");
					if (!(moduleHandle != IntPtr.Zero) || !(IntPtr.Zero != UnsafeNativeMethods.GetProcAddress(moduleHandle, "WldpIsDynamicCodePolicyEnabled")) || !(IntPtr.Zero != UnsafeNativeMethods.GetProcAddress(moduleHandle, "WldpSetDynamicCodeTrust")) || !(IntPtr.Zero != UnsafeNativeMethods.GetProcAddress(moduleHandle, "WldpQueryDynamicCodeTrust")))
					{
						result = false;
					}
					else
					{
						int num = 0;
						int errorCode = UnsafeNativeMethods.WldpIsDynamicCodePolicyEnabled(out num);
						Marshal.ThrowExceptionForHR(errorCode, new IntPtr(-1));
						result = (num != 0);
					}
				}
			}
			return result;
		});
	}
}
