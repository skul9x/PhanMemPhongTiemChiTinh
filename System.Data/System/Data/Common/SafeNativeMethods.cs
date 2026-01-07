using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;

namespace System.Data.Common
{
	// Token: 0x0200030E RID: 782
	[SuppressUnmanagedCodeSecurity]
	internal static class SafeNativeMethods
	{
		// Token: 0x06003160 RID: 12640
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("ole32.dll")]
		internal static extern IntPtr CoTaskMemAlloc(IntPtr cb);

		// Token: 0x06003161 RID: 12641
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("ole32.dll")]
		internal static extern void CoTaskMemFree(IntPtr handle);

		// Token: 0x06003162 RID: 12642
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		internal static extern int GetUserDefaultLCID();

		// Token: 0x06003163 RID: 12643
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll")]
		internal static extern void ZeroMemory(IntPtr dest, IntPtr length);

		// Token: 0x06003164 RID: 12644 RVA: 0x00132C94 File Offset: 0x00132094
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		internal unsafe static IntPtr InterlockedExchangePointer(IntPtr lpAddress, IntPtr lpValue)
		{
			IntPtr intPtr = *(IntPtr*)lpAddress.ToPointer();
			IntPtr intPtr2;
			do
			{
				intPtr2 = intPtr;
				intPtr = Interlocked.CompareExchange(ref *(IntPtr*)lpAddress.ToPointer(), lpValue, intPtr2);
			}
			while (intPtr != intPtr2);
			return intPtr;
		}

		// Token: 0x06003165 RID: 12645
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetComputerNameExW", SetLastError = true)]
		internal static extern int GetComputerNameEx(int nameType, StringBuilder nameBuffer, ref int bufferSize);

		// Token: 0x06003166 RID: 12646
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		internal static extern int GetCurrentProcessId();

		// Token: 0x06003167 RID: 12647
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern IntPtr GetModuleHandle([MarshalAs(UnmanagedType.LPTStr)] [In] string moduleName);

		// Token: 0x06003168 RID: 12648
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern IntPtr GetProcAddress(IntPtr HModule, [MarshalAs(UnmanagedType.LPStr)] [In] string funcName);

		// Token: 0x06003169 RID: 12649
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr LocalAlloc(int flags, IntPtr countOfBytes);

		// Token: 0x0600316A RID: 12650
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr LocalFree(IntPtr handle);

		// Token: 0x0600316B RID: 12651
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode)]
		internal static extern IntPtr SysAllocStringLen(string src, int len);

		// Token: 0x0600316C RID: 12652
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("oleaut32.dll")]
		internal static extern void SysFreeString(IntPtr bstr);

		// Token: 0x0600316D RID: 12653
		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
		private static extern void SetErrorInfo(int dwReserved, IntPtr pIErrorInfo);

		// Token: 0x0600316E RID: 12654
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int ReleaseSemaphore(IntPtr handle, int releaseCount, IntPtr previousCount);

		// Token: 0x0600316F RID: 12655
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int WaitForMultipleObjectsEx(uint nCount, IntPtr lpHandles, bool bWaitAll, uint dwMilliseconds, bool bAlertable);

		// Token: 0x06003170 RID: 12656
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("kernel32.dll")]
		internal static extern int WaitForSingleObjectEx(IntPtr lpHandles, uint dwMilliseconds, bool bAlertable);

		// Token: 0x06003171 RID: 12657
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("ole32.dll", PreserveSig = false)]
		internal static extern void PropVariantClear(IntPtr pObject);

		// Token: 0x06003172 RID: 12658
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("oleaut32.dll", PreserveSig = false)]
		internal static extern void VariantClear(IntPtr pObject);

		// Token: 0x0200043F RID: 1087
		internal sealed class Wrapper
		{
			// Token: 0x0600364E RID: 13902 RVA: 0x00149888 File Offset: 0x00148C88
			private Wrapper()
			{
			}

			// Token: 0x0600364F RID: 13903 RVA: 0x0014989C File Offset: 0x00148C9C
			internal static void ClearErrorInfo()
			{
				SafeNativeMethods.SetErrorInfo(0, ADP.PtrZero);
			}
		}
	}
}
