using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x0200010B RID: 267
	internal static class NativeMethods
	{
		// Token: 0x060003B4 RID: 948
		[DllImport("kernel32.dll")]
		public static extern void GetSystemInfo(ref SYSTEM_INFO SystemInfo);

		// Token: 0x060003B5 RID: 949
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetModuleHandleW([MarshalAs(UnmanagedType.LPWStr)] [In] string fileName);

		// Token: 0x060003B6 RID: 950
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi)]
		public static extern IntPtr GetProcAddress(IntPtr hModule, [MarshalAs(UnmanagedType.LPStr)] [In] string procedureName);

		// Token: 0x060003B7 RID: 951
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern uint GetModuleFileName(IntPtr hModule, [Out] StringBuilder lpFilename, [MarshalAs(UnmanagedType.U4)] [In] int nSize);
	}
}
