using System;
using System.Data.Common;
using System.Threading;

namespace System.Data.Odbc
{
	// Token: 0x02000299 RID: 665
	internal sealed class OdbcEnvironment
	{
		// Token: 0x060028C4 RID: 10436 RVA: 0x00110558 File Offset: 0x0010F958
		private OdbcEnvironment()
		{
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0011056C File Offset: 0x0010F96C
		internal static OdbcEnvironmentHandle GetGlobalEnvironmentHandle()
		{
			OdbcEnvironmentHandle odbcEnvironmentHandle = OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle;
			if (odbcEnvironmentHandle == null)
			{
				ADP.CheckVersionMDAC(true);
				object globalEnvironmentHandleLock = OdbcEnvironment._globalEnvironmentHandleLock;
				lock (globalEnvironmentHandleLock)
				{
					odbcEnvironmentHandle = (OdbcEnvironment._globalEnvironmentHandle as OdbcEnvironmentHandle);
					if (odbcEnvironmentHandle == null)
					{
						odbcEnvironmentHandle = new OdbcEnvironmentHandle();
						OdbcEnvironment._globalEnvironmentHandle = odbcEnvironmentHandle;
					}
				}
			}
			return odbcEnvironmentHandle;
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x001105E0 File Offset: 0x0010F9E0
		internal static void ReleaseObjectPool()
		{
			object obj = Interlocked.Exchange(ref OdbcEnvironment._globalEnvironmentHandle, null);
			if (obj != null)
			{
				(obj as OdbcEnvironmentHandle).Dispose();
			}
		}

		// Token: 0x04001A98 RID: 6808
		private static object _globalEnvironmentHandle;

		// Token: 0x04001A99 RID: 6809
		private static object _globalEnvironmentHandleLock = new object();
	}
}
