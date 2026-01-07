using System;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.ServiceModel
{
	// Token: 0x02000035 RID: 53
	internal static class TransferModeHelper
	{
		// Token: 0x06000202 RID: 514 RVA: 0x00007E2C File Offset: 0x0000602C
		public static bool IsDefined(TransferMode transferMode)
		{
			return transferMode == TransferMode.Buffered || transferMode == TransferMode.Streamed || transferMode == TransferMode.StreamedRequest || transferMode == TransferMode.StreamedResponse;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00007E3F File Offset: 0x0000603F
		public static bool IsRequestStreamed(TransferMode transferMode)
		{
			return transferMode == TransferMode.StreamedRequest || transferMode == TransferMode.Streamed;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00007E4B File Offset: 0x0000604B
		public static bool IsResponseStreamed(TransferMode transferMode)
		{
			return transferMode == TransferMode.StreamedResponse || transferMode == TransferMode.Streamed;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00007E57 File Offset: 0x00006057
		public static void Validate(TransferMode value)
		{
			if (!TransferModeHelper.IsDefined(value))
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(TransferMode));
			}
		}
	}
}
