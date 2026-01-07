using System;
using System.Runtime.CompilerServices;

namespace System.Data.SqlClient
{
	// Token: 0x02000230 RID: 560
	internal static class LocalAppContextSwitches
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060022D7 RID: 8919 RVA: 0x000F16DC File Offset: 0x000F0ADC
		public static bool MakeReadAsyncBlocking
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.MakeReadAsyncBlocking", ref LocalAppContextSwitches._makeReadAsyncBlocking);
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060022D8 RID: 8920 RVA: 0x000F16F8 File Offset: 0x000F0AF8
		public static bool UseMinimumLoginTimeout
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.UseOneSecFloorInTimeoutCalculationDuringLogin", ref LocalAppContextSwitches._useMinimumLoginTimeout);
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x000F1714 File Offset: 0x000F0B14
		public static bool DisableTNIRByDefault
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.DisableTNIRByDefaultInConnectionString", ref LocalAppContextSwitches._disableTNIRByDefault);
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x000F1730 File Offset: 0x000F0B30
		public static bool SendCancellationAfterBulkCopySuccess
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.SendCancellationAfterBulkCopySuccess", ref LocalAppContextSwitches._sendCancellationAfterBulkCopySuccess);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x000F174C File Offset: 0x000F0B4C
		public static bool UseCultureInfoKazakhCodePage
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.UseCultureInfoKazakhCodePage", ref LocalAppContextSwitches._useCultureInfoKazakhCodePage);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x000F1768 File Offset: 0x000F0B68
		public static bool CleanupParserOnAllFailures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Data.SqlClient.CleanupParserOnAllFailures", ref LocalAppContextSwitches._cleanupParserOnAllFailures);
			}
		}

		// Token: 0x04001518 RID: 5400
		internal const string MakeReadAsyncBlockingString = "Switch.System.Data.SqlClient.MakeReadAsyncBlocking";

		// Token: 0x04001519 RID: 5401
		private static int _makeReadAsyncBlocking;

		// Token: 0x0400151A RID: 5402
		internal const string UseMinimumLoginTimeoutString = "Switch.System.Data.SqlClient.UseOneSecFloorInTimeoutCalculationDuringLogin";

		// Token: 0x0400151B RID: 5403
		private static int _useMinimumLoginTimeout;

		// Token: 0x0400151C RID: 5404
		internal const string DisableTNIRByDefaultString = "Switch.System.Data.SqlClient.DisableTNIRByDefaultInConnectionString";

		// Token: 0x0400151D RID: 5405
		private static int _disableTNIRByDefault;

		// Token: 0x0400151E RID: 5406
		internal const string SendCancellationAfterBulkCopySuccessString = "Switch.System.Data.SqlClient.SendCancellationAfterBulkCopySuccess";

		// Token: 0x0400151F RID: 5407
		private static int _sendCancellationAfterBulkCopySuccess;

		// Token: 0x04001520 RID: 5408
		internal const string UseCultureInfoKazakhCodePageString = "Switch.System.Data.SqlClient.UseCultureInfoKazakhCodePage";

		// Token: 0x04001521 RID: 5409
		private static int _useCultureInfoKazakhCodePage;

		// Token: 0x04001522 RID: 5410
		internal const string CleanupParserOnAllFailuresString = "Switch.System.Data.SqlClient.CleanupParserOnAllFailures";

		// Token: 0x04001523 RID: 5411
		private static int _cleanupParserOnAllFailures;
	}
}
