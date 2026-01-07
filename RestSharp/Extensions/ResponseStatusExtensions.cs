using System;
using System.Net;

namespace RestSharp.Extensions
{
	// Token: 0x0200002E RID: 46
	public static class ResponseStatusExtensions
	{
		// Token: 0x0600018E RID: 398 RVA: 0x0000824C File Offset: 0x0000644C
		public static WebException ToWebException(this ResponseStatus responseStatus)
		{
			switch (responseStatus)
			{
			case ResponseStatus.None:
				return new WebException("The request could not be processed.", WebExceptionStatus.ServerProtocolViolation);
			case ResponseStatus.Error:
				return new WebException("An error occurred while processing the request.", WebExceptionStatus.ServerProtocolViolation);
			case ResponseStatus.TimedOut:
				return new WebException("The request timed-out.", WebExceptionStatus.Timeout);
			case ResponseStatus.Aborted:
				return new WebException("The request was aborted.", WebExceptionStatus.Timeout);
			}
			throw new ArgumentOutOfRangeException("responseStatus");
		}
	}
}
