using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x02000103 RID: 259
	internal static class LibraryMethods
	{
		// Token: 0x06000395 RID: 917 RVA: 0x00009134 File Offset: 0x00007334
		public static IntPtr GetModuleHandle(string fileName)
		{
			IntPtr moduleHandleW = NativeMethods.GetModuleHandleW(fileName);
			if (moduleHandleW == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return moduleHandleW;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00009164 File Offset: 0x00007364
		public static IntPtr GetProcAddress(IntPtr hModule, string functionName)
		{
			IntPtr procAddress = NativeMethods.GetProcAddress(hModule, functionName);
			if (procAddress == IntPtr.Zero)
			{
				string moduleFileName = LibraryMethods.GetModuleFileName(hModule);
				throw new UnitTestIsolationException(string.Format(CultureInfo.CurrentCulture, FakesFrameworkResources.FailedToGetFunctionAddress, new object[]
				{
					functionName,
					moduleFileName
				}));
			}
			return procAddress;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000091B4 File Offset: 0x000073B4
		public static T GetFunction<T>(IntPtr hModule, string functionName) where T : class
		{
			IntPtr procAddress = LibraryMethods.GetProcAddress(hModule, functionName);
			object delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer(procAddress, typeof(T));
			return (T)((object)delegateForFunctionPointer);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000091E0 File Offset: 0x000073E0
		public static string GetModuleFileName(IntPtr hModule)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			if (NativeMethods.GetModuleFileName(hModule, stringBuilder, stringBuilder.Capacity) == 0U)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return stringBuilder.ToString();
		}
	}
}
