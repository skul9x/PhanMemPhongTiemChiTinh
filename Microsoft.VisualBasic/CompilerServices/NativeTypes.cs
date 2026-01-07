using System;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x02000091 RID: 145
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class NativeTypes
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x0001AC4C File Offset: 0x00019C4C
		private NativeTypes()
		{
		}

		// Token: 0x040003BB RID: 955
		internal static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);

		// Token: 0x040003BC RID: 956
		internal const int GW_HWNDFIRST = 0;

		// Token: 0x040003BD RID: 957
		internal const int GW_HWNDLAST = 1;

		// Token: 0x040003BE RID: 958
		internal const int GW_HWNDNEXT = 2;

		// Token: 0x040003BF RID: 959
		internal const int GW_HWNDPREV = 3;

		// Token: 0x040003C0 RID: 960
		internal const int GW_OWNER = 4;

		// Token: 0x040003C1 RID: 961
		internal const int GW_CHILD = 5;

		// Token: 0x040003C2 RID: 962
		internal const int GW_MAX = 5;

		// Token: 0x040003C3 RID: 963
		internal const int STARTF_USESHOWWINDOW = 1;

		// Token: 0x040003C4 RID: 964
		internal const int NORMAL_PRIORITY_CLASS = 32;

		// Token: 0x040003C5 RID: 965
		internal const int LCMAP_TRADITIONAL_CHINESE = 67108864;

		// Token: 0x040003C6 RID: 966
		internal const int LCMAP_SIMPLIFIED_CHINESE = 33554432;

		// Token: 0x040003C7 RID: 967
		internal const int LCMAP_UPPERCASE = 512;

		// Token: 0x040003C8 RID: 968
		internal const int LCMAP_LOWERCASE = 256;

		// Token: 0x040003C9 RID: 969
		internal const int LCMAP_FULLWIDTH = 8388608;

		// Token: 0x040003CA RID: 970
		internal const int LCMAP_HALFWIDTH = 4194304;

		// Token: 0x040003CB RID: 971
		internal const int LCMAP_KATAKANA = 2097152;

		// Token: 0x040003CC RID: 972
		internal const int LCMAP_HIRAGANA = 1048576;

		// Token: 0x040003CD RID: 973
		internal const int ERROR_FILE_NOT_FOUND = 2;

		// Token: 0x040003CE RID: 974
		internal const int ERROR_PATH_NOT_FOUND = 3;

		// Token: 0x040003CF RID: 975
		internal const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x040003D0 RID: 976
		internal const int ERROR_ALREADY_EXISTS = 183;

		// Token: 0x040003D1 RID: 977
		internal const int ERROR_FILENAME_EXCED_RANGE = 206;

		// Token: 0x040003D2 RID: 978
		internal const int ERROR_INVALID_DRIVE = 15;

		// Token: 0x040003D3 RID: 979
		internal const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x040003D4 RID: 980
		internal const int ERROR_SHARING_VIOLATION = 32;

		// Token: 0x040003D5 RID: 981
		internal const int ERROR_FILE_EXISTS = 80;

		// Token: 0x040003D6 RID: 982
		internal const int ERROR_OPERATION_ABORTED = 995;

		// Token: 0x040003D7 RID: 983
		internal const int ERROR_CANCELLED = 1223;

		// Token: 0x02000092 RID: 146
		[StructLayout(LayoutKind.Sequential)]
		internal sealed class SECURITY_ATTRIBUTES : IDisposable
		{
			// Token: 0x06000424 RID: 1060 RVA: 0x0001AC54 File Offset: 0x00019C54
			public SECURITY_ATTRIBUTES()
			{
				this.nLength = Marshal.SizeOf(typeof(NativeTypes.SECURITY_ATTRIBUTES));
			}

			// Token: 0x06000425 RID: 1061 RVA: 0x0001AC74 File Offset: 0x00019C74
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			public void Dispose()
			{
				if (this.lpSecurityDescriptor != IntPtr.Zero)
				{
					UnsafeNativeMethods.LocalFree(this.lpSecurityDescriptor);
					this.lpSecurityDescriptor = IntPtr.Zero;
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x06000426 RID: 1062 RVA: 0x0001ACA8 File Offset: 0x00019CA8
			protected override void Finalize()
			{
				this.Dispose();
				base.Finalize();
			}

			// Token: 0x040003D8 RID: 984
			public int nLength;

			// Token: 0x040003D9 RID: 985
			public IntPtr lpSecurityDescriptor;

			// Token: 0x040003DA RID: 986
			public bool bInheritHandle;
		}

		// Token: 0x02000093 RID: 147
		[SuppressUnmanagedCodeSecurity]
		[StructLayout(LayoutKind.Sequential)]
		internal sealed class PROCESS_INFORMATION : IDisposable
		{
			// Token: 0x06000427 RID: 1063 RVA: 0x0001ACB8 File Offset: 0x00019CB8
			public PROCESS_INFORMATION()
			{
				this.hProcess = IntPtr.Zero;
				this.hThread = IntPtr.Zero;
			}

			// Token: 0x06000428 RID: 1064 RVA: 0x0001ACD8 File Offset: 0x00019CD8
			protected override void Finalize()
			{
				this.Dispose();
			}

			// Token: 0x06000429 RID: 1065 RVA: 0x0001ACE0 File Offset: 0x00019CE0
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			internal void Dispose()
			{
				if (this.hProcess != IntPtr.Zero && this.hProcess != NativeTypes.INVALID_HANDLE)
				{
					NativeMethods.CloseHandle(this.hProcess);
					this.hProcess = NativeTypes.INVALID_HANDLE;
				}
				if (!(this.hThread != IntPtr.Zero) && this.hThread != NativeTypes.INVALID_HANDLE)
				{
					NativeMethods.CloseHandle(this.hThread);
					this.hThread = NativeTypes.INVALID_HANDLE;
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x040003DB RID: 987
			public IntPtr hProcess;

			// Token: 0x040003DC RID: 988
			public IntPtr hThread;

			// Token: 0x040003DD RID: 989
			public int dwProcessId;

			// Token: 0x040003DE RID: 990
			public int dwThreadId;
		}

		// Token: 0x02000094 RID: 148
		[SuppressUnmanagedCodeSecurity]
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal sealed class STARTUPINFO : IDisposable
		{
			// Token: 0x0600042A RID: 1066 RVA: 0x0001AD6C File Offset: 0x00019D6C
			public STARTUPINFO()
			{
				this.lpReserved = IntPtr.Zero;
				this.lpDesktop = IntPtr.Zero;
				this.lpTitle = IntPtr.Zero;
				this.lpReserved2 = IntPtr.Zero;
				this.hStdInput = IntPtr.Zero;
				this.hStdOutput = IntPtr.Zero;
				this.hStdError = IntPtr.Zero;
			}

			// Token: 0x0600042B RID: 1067 RVA: 0x0001ADCC File Offset: 0x00019DCC
			protected override void Finalize()
			{
				this.Dispose();
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x0001ADD4 File Offset: 0x00019DD4
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			internal void Dispose()
			{
				if ((this.dwFlags & 256) != 0)
				{
					if (this.hStdInput != IntPtr.Zero && this.hStdInput != NativeTypes.INVALID_HANDLE)
					{
						NativeMethods.CloseHandle(this.hStdInput);
						this.hStdInput = NativeTypes.INVALID_HANDLE;
					}
					if (this.hStdOutput != IntPtr.Zero && this.hStdOutput != NativeTypes.INVALID_HANDLE)
					{
						NativeMethods.CloseHandle(this.hStdOutput);
						this.hStdOutput = NativeTypes.INVALID_HANDLE;
					}
					if (this.hStdError != IntPtr.Zero && this.hStdError != NativeTypes.INVALID_HANDLE)
					{
						NativeMethods.CloseHandle(this.hStdError);
						this.hStdError = NativeTypes.INVALID_HANDLE;
					}
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x040003DF RID: 991
			public int cb;

			// Token: 0x040003E0 RID: 992
			public IntPtr lpReserved;

			// Token: 0x040003E1 RID: 993
			public IntPtr lpDesktop;

			// Token: 0x040003E2 RID: 994
			public IntPtr lpTitle;

			// Token: 0x040003E3 RID: 995
			public int dwX;

			// Token: 0x040003E4 RID: 996
			public int dwY;

			// Token: 0x040003E5 RID: 997
			public int dwXSize;

			// Token: 0x040003E6 RID: 998
			public int dwYSize;

			// Token: 0x040003E7 RID: 999
			public int dwXCountChars;

			// Token: 0x040003E8 RID: 1000
			public int dwYCountChars;

			// Token: 0x040003E9 RID: 1001
			public int dwFillAttribute;

			// Token: 0x040003EA RID: 1002
			public int dwFlags;

			// Token: 0x040003EB RID: 1003
			public short wShowWindow;

			// Token: 0x040003EC RID: 1004
			public short cbReserved2;

			// Token: 0x040003ED RID: 1005
			public IntPtr lpReserved2;

			// Token: 0x040003EE RID: 1006
			public IntPtr hStdInput;

			// Token: 0x040003EF RID: 1007
			public IntPtr hStdOutput;

			// Token: 0x040003F0 RID: 1008
			public IntPtr hStdError;
		}

		// Token: 0x02000095 RID: 149
		[StructLayout(LayoutKind.Sequential)]
		internal sealed class SystemTime
		{
			// Token: 0x040003F1 RID: 1009
			public short wYear;

			// Token: 0x040003F2 RID: 1010
			public short wMonth;

			// Token: 0x040003F3 RID: 1011
			public short wDayOfWeek;

			// Token: 0x040003F4 RID: 1012
			public short wDay;

			// Token: 0x040003F5 RID: 1013
			public short wHour;

			// Token: 0x040003F6 RID: 1014
			public short wMinute;

			// Token: 0x040003F7 RID: 1015
			public short wSecond;

			// Token: 0x040003F8 RID: 1016
			public short wMilliseconds;
		}

		// Token: 0x02000096 RID: 150
		[Flags]
		internal enum MoveFileExFlags
		{
			// Token: 0x040003FA RID: 1018
			MOVEFILE_REPLACE_EXISTING = 1,
			// Token: 0x040003FB RID: 1019
			MOVEFILE_COPY_ALLOWED = 2,
			// Token: 0x040003FC RID: 1020
			MOVEFILE_DELAY_UNTIL_REBOOT = 4,
			// Token: 0x040003FD RID: 1021
			MOVEFILE_WRITE_THROUGH = 8
		}
	}
}
