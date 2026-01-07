using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x02000088 RID: 136
	[ComVisible(false)]
	internal sealed class NativeMethods
	{
		// Token: 0x0600040B RID: 1035
		[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int WaitForInputIdle(IntPtr Process, int Milliseconds);

		// Token: 0x0600040C RID: 1036
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr GetWindow(IntPtr hwnd, int wFlag);

		// Token: 0x0600040D RID: 1037
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr GetDesktopWindow();

		// Token: 0x0600040E RID: 1038
		[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int GetWindowText(IntPtr hWnd, [MarshalAs(UnmanagedType.LPTStr)] [Out] StringBuilder lpString, int nMaxCount);

		// Token: 0x0600040F RID: 1039
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int AttachThreadInput(int idAttach, int idAttachTo, int fAttach);

		// Token: 0x06000410 RID: 1040
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetForegroundWindow(IntPtr hwnd);

		// Token: 0x06000411 RID: 1041
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr SetFocus(IntPtr hwnd);

		// Token: 0x06000412 RID: 1042
		[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr FindWindow([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpClassName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpWindowName);

		// Token: 0x06000413 RID: 1043
		[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int CloseHandle(IntPtr hObject);

		// Token: 0x06000414 RID: 1044
		[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int WaitForSingleObject(IntPtr hHandle, int dwMilliseconds);

		// Token: 0x06000415 RID: 1045
		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern void GetStartupInfo([In] [Out] NativeTypes.STARTUPINFO lpStartupInfo);

		// Token: 0x06000416 RID: 1046
		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern int CreateProcess(string lpApplicationName, string lpCommandLine, NativeTypes.SECURITY_ATTRIBUTES lpProcessAttributes, NativeTypes.SECURITY_ATTRIBUTES lpThreadAttributes, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandles, int dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, NativeTypes.STARTUPINFO lpStartupInfo, NativeTypes.PROCESS_INFORMATION lpProcessInformation);

		// Token: 0x06000417 RID: 1047
		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern int GetVolumeInformation([MarshalAs(UnmanagedType.LPTStr)] string lpRootPathName, StringBuilder lpVolumeNameBuffer, int nVolumeNameSize, ref int lpVolumeSerialNumber, ref int lpMaximumComponentLength, ref int lpFileSystemFlags, IntPtr lpFileSystemNameBuffer, int nFileSystemNameSize);

		// Token: 0x06000418 RID: 1048 RVA: 0x0001AB78 File Offset: 0x00019B78
		internal static int SHFileOperation(ref NativeMethods.SHFILEOPSTRUCT lpFileOp)
		{
			if (IntPtr.Size == 4)
			{
				return NativeMethods.SHFileOperation32(ref lpFileOp);
			}
			NativeMethods.SHFILEOPSTRUCT64 shfileopstruct = default(NativeMethods.SHFILEOPSTRUCT64);
			shfileopstruct.hwnd = lpFileOp.hwnd;
			shfileopstruct.wFunc = lpFileOp.wFunc;
			shfileopstruct.pFrom = lpFileOp.pFrom;
			shfileopstruct.pTo = lpFileOp.pTo;
			shfileopstruct.fFlags = lpFileOp.fFlags;
			shfileopstruct.fAnyOperationsAborted = lpFileOp.fAnyOperationsAborted;
			shfileopstruct.hNameMappings = lpFileOp.hNameMappings;
			shfileopstruct.lpszProgressTitle = lpFileOp.lpszProgressTitle;
			int result = NativeMethods.SHFileOperation64(ref shfileopstruct);
			lpFileOp.fAnyOperationsAborted = shfileopstruct.fAnyOperationsAborted;
			return result;
		}

		// Token: 0x06000419 RID: 1049
		[DllImport("shell32.dll", CharSet = CharSet.Auto, EntryPoint = "SHFileOperation", SetLastError = true, ThrowOnUnmappableChar = true)]
		private static extern int SHFileOperation32(ref NativeMethods.SHFILEOPSTRUCT lpFileOp);

		// Token: 0x0600041A RID: 1050
		[DllImport("shell32.dll", CharSet = CharSet.Auto, EntryPoint = "SHFileOperation", SetLastError = true, ThrowOnUnmappableChar = true)]
		private static extern int SHFileOperation64(ref NativeMethods.SHFILEOPSTRUCT64 lpFileOp);

		// Token: 0x0600041B RID: 1051
		[DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

		// Token: 0x0600041C RID: 1052
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern void GlobalMemoryStatus(ref NativeMethods.MEMORYSTATUS lpBuffer);

		// Token: 0x0600041D RID: 1053
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GlobalMemoryStatusEx(ref NativeMethods.MEMORYSTATUSEX lpBuffer);

		// Token: 0x0600041E RID: 1054
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true, ThrowOnUnmappableChar = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(string StringSecurityDescriptor, uint StringSDRevision, ref IntPtr SecurityDescriptor, IntPtr SecurityDescriptorSize);

		// Token: 0x0600041F RID: 1055
		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, int dwFlags);

		// Token: 0x06000420 RID: 1056 RVA: 0x0001AC1C File Offset: 0x00019C1C
		private NativeMethods()
		{
		}

		// Token: 0x02000089 RID: 137
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		internal struct SHFILEOPSTRUCT
		{
			// Token: 0x0400037F RID: 895
			internal IntPtr hwnd;

			// Token: 0x04000380 RID: 896
			internal uint wFunc;

			// Token: 0x04000381 RID: 897
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string pFrom;

			// Token: 0x04000382 RID: 898
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string pTo;

			// Token: 0x04000383 RID: 899
			internal ushort fFlags;

			// Token: 0x04000384 RID: 900
			internal bool fAnyOperationsAborted;

			// Token: 0x04000385 RID: 901
			internal IntPtr hNameMappings;

			// Token: 0x04000386 RID: 902
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string lpszProgressTitle;
		}

		// Token: 0x0200008A RID: 138
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct SHFILEOPSTRUCT64
		{
			// Token: 0x04000387 RID: 903
			internal IntPtr hwnd;

			// Token: 0x04000388 RID: 904
			internal uint wFunc;

			// Token: 0x04000389 RID: 905
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string pFrom;

			// Token: 0x0400038A RID: 906
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string pTo;

			// Token: 0x0400038B RID: 907
			internal ushort fFlags;

			// Token: 0x0400038C RID: 908
			internal bool fAnyOperationsAborted;

			// Token: 0x0400038D RID: 909
			internal IntPtr hNameMappings;

			// Token: 0x0400038E RID: 910
			[MarshalAs(UnmanagedType.LPTStr)]
			internal string lpszProgressTitle;
		}

		// Token: 0x0200008B RID: 139
		internal enum SHFileOperationType : uint
		{
			// Token: 0x04000390 RID: 912
			FO_MOVE = 1U,
			// Token: 0x04000391 RID: 913
			FO_COPY,
			// Token: 0x04000392 RID: 914
			FO_DELETE,
			// Token: 0x04000393 RID: 915
			FO_RENAME
		}

		// Token: 0x0200008C RID: 140
		[Flags]
		internal enum ShFileOperationFlags : ushort
		{
			// Token: 0x04000395 RID: 917
			FOF_MULTIDESTFILES = 1,
			// Token: 0x04000396 RID: 918
			FOF_CONFIRMMOUSE = 2,
			// Token: 0x04000397 RID: 919
			FOF_SILENT = 4,
			// Token: 0x04000398 RID: 920
			FOF_RENAMEONCOLLISION = 8,
			// Token: 0x04000399 RID: 921
			FOF_NOCONFIRMATION = 16,
			// Token: 0x0400039A RID: 922
			FOF_WANTMAPPINGHANDLE = 32,
			// Token: 0x0400039B RID: 923
			FOF_ALLOWUNDO = 64,
			// Token: 0x0400039C RID: 924
			FOF_FILESONLY = 128,
			// Token: 0x0400039D RID: 925
			FOF_SIMPLEPROGRESS = 256,
			// Token: 0x0400039E RID: 926
			FOF_NOCONFIRMMKDIR = 512,
			// Token: 0x0400039F RID: 927
			FOF_NOERRORUI = 1024,
			// Token: 0x040003A0 RID: 928
			FOF_NOCOPYSECURITYATTRIBS = 2048,
			// Token: 0x040003A1 RID: 929
			FOF_NORECURSION = 4096,
			// Token: 0x040003A2 RID: 930
			FOF_NO_CONNECTED_ELEMENTS = 8192,
			// Token: 0x040003A3 RID: 931
			FOF_WANTNUKEWARNING = 16384,
			// Token: 0x040003A4 RID: 932
			FOF_NORECURSEREPARSE = 32768
		}

		// Token: 0x0200008D RID: 141
		internal enum SHChangeEventTypes : uint
		{
			// Token: 0x040003A6 RID: 934
			SHCNE_DISKEVENTS = 145439U,
			// Token: 0x040003A7 RID: 935
			SHCNE_ALLEVENTS = 2147483647U
		}

		// Token: 0x0200008E RID: 142
		internal enum SHChangeEventParameterFlags : uint
		{
			// Token: 0x040003A9 RID: 937
			SHCNF_DWORD = 3U
		}

		// Token: 0x0200008F RID: 143
		internal struct MEMORYSTATUS
		{
			// Token: 0x040003AA RID: 938
			internal uint dwLength;

			// Token: 0x040003AB RID: 939
			internal uint dwMemoryLoad;

			// Token: 0x040003AC RID: 940
			internal uint dwTotalPhys;

			// Token: 0x040003AD RID: 941
			internal uint dwAvailPhys;

			// Token: 0x040003AE RID: 942
			internal uint dwTotalPageFile;

			// Token: 0x040003AF RID: 943
			internal uint dwAvailPageFile;

			// Token: 0x040003B0 RID: 944
			internal uint dwTotalVirtual;

			// Token: 0x040003B1 RID: 945
			internal uint dwAvailVirtual;
		}

		// Token: 0x02000090 RID: 144
		internal struct MEMORYSTATUSEX
		{
			// Token: 0x06000421 RID: 1057 RVA: 0x0001AC24 File Offset: 0x00019C24
			internal void Init()
			{
				this.dwLength = checked((uint)Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX)));
			}

			// Token: 0x040003B2 RID: 946
			internal uint dwLength;

			// Token: 0x040003B3 RID: 947
			internal uint dwMemoryLoad;

			// Token: 0x040003B4 RID: 948
			internal ulong ullTotalPhys;

			// Token: 0x040003B5 RID: 949
			internal ulong ullAvailPhys;

			// Token: 0x040003B6 RID: 950
			internal ulong ullTotalPageFile;

			// Token: 0x040003B7 RID: 951
			internal ulong ullAvailPageFile;

			// Token: 0x040003B8 RID: 952
			internal ulong ullTotalVirtual;

			// Token: 0x040003B9 RID: 953
			internal ulong ullAvailVirtual;

			// Token: 0x040003BA RID: 954
			internal ulong ullAvailExtendedVirtual;
		}
	}
}
