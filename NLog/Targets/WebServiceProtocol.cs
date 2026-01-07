using System;

namespace NLog.Targets
{
	/// <summary>
	/// Web service protocol.
	/// </summary>
	// Token: 0x02000124 RID: 292
	public enum WebServiceProtocol
	{
		/// <summary>
		/// Use SOAP 1.1 Protocol.
		/// </summary>
		// Token: 0x0400030A RID: 778
		Soap11,
		/// <summary>
		/// Use SOAP 1.2 Protocol.
		/// </summary>
		// Token: 0x0400030B RID: 779
		Soap12,
		/// <summary>
		/// Use HTTP POST Protocol.
		/// </summary>
		// Token: 0x0400030C RID: 780
		HttpPost,
		/// <summary>
		/// Use HTTP GET Protocol.
		/// </summary>
		// Token: 0x0400030D RID: 781
		HttpGet
	}
}
