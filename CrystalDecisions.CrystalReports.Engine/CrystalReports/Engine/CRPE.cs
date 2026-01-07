using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using CrystalDecisions.Shared;
using Microsoft.Win32;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000012 RID: 18
	internal class CRPE
	{
		// Token: 0x0600008A RID: 138 RVA: 0x000034B4 File Offset: 0x000024B4
		static CRPE()
		{
			string text = Path.Combine(CRPE.GetDLLPath(), "crpe32.dll");
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			IntPtr value = CRPE.LoadLibrary(text);
			if (value == IntPtr.Zero)
			{
				string message = string.Format("Could not load {0}.", text);
				throw new CrystalReportsException(message);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000351C File Offset: 0x0000251C
		protected static string GetDLLPath()
		{
			string pathList = Registry.LocalMachine + "\\SOFTWARE\\Business Objects\\10.5\\Crystal Reports";
			RegistryPermission registryPermission = new RegistryPermission(RegistryPermissionAccess.Read, pathList);
			registryPermission.Assert();
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Business Objects\\10.5\\Crystal Reports");
			string result;
			if (registryKey == null)
			{
				result = string.Empty;
			}
			else
			{
				string text = (string)registryKey.GetValue("CommonFiles");
				if (text == null)
				{
					result = string.Empty;
				}
				else
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000035A0 File Offset: 0x000025A0
		internal static void InitCrpe()
		{
			if (!CRPE.crpeLoaded)
			{
				lock (CRPE.staticLock)
				{
					if (!CRPE.crpeLoaded)
					{
						PEEngineOptions peengineOptions = default(PEEngineOptions);
						peengineOptions.StructSize = (ushort)Marshal.SizeOf(typeof(PEEngineOptions));
						peengineOptions.openEngineType = 49153;
						peengineOptions.skipPerTaskInit = 1;
						peengineOptions.skipOleInit = 1;
						peengineOptions.useClonedJobsToOpen = 1;
						new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
						CRPE.PEOpenEngineEx(ref peengineOptions);
						CRPE.crpeLoaded = true;
					}
				}
			}
		}

		// Token: 0x0600008D RID: 141
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string filename);

		// Token: 0x0600008E RID: 142
		[DllImport("crpe32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PEOpenEngine();

		// Token: 0x0600008F RID: 143
		[DllImport("crpe32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PEOpenEngineEx(ref PEEngineOptions options);

		// Token: 0x04000009 RID: 9
		private const string DLLNAME = "crpe32.dll";

		// Token: 0x0400000A RID: 10
		public const ushort PE_OE_SINGLE_THREADED = 0;

		// Token: 0x0400000B RID: 11
		public const ushort PE_OE_MULTI_THREADED = 1;

		// Token: 0x0400000C RID: 12
		public const ushort PE_OE_USE_BACKGROUND_THREADS = 16384;

		// Token: 0x0400000D RID: 13
		public const ushort PE_OE_LIMITED_FREE_THREADED_MODE = 32768;

		// Token: 0x0400000E RID: 14
		private const string CR_REGKEY = "SOFTWARE\\Business Objects\\10.5\\Crystal Reports";

		// Token: 0x0400000F RID: 15
		private const string CR_COMMON_FILES = "CommonFiles";

		// Token: 0x04000010 RID: 16
		private static bool crpeLoaded = false;

		// Token: 0x04000011 RID: 17
		private static object staticLock = new object();
	}
}
