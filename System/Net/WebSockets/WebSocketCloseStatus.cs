using System;

namespace System.Net.WebSockets
{
	// Token: 0x02000232 RID: 562
	public enum WebSocketCloseStatus
	{
		// Token: 0x04001672 RID: 5746
		NormalClosure = 1000,
		// Token: 0x04001673 RID: 5747
		EndpointUnavailable,
		// Token: 0x04001674 RID: 5748
		ProtocolError,
		// Token: 0x04001675 RID: 5749
		InvalidMessageType,
		// Token: 0x04001676 RID: 5750
		Empty = 1005,
		// Token: 0x04001677 RID: 5751
		InvalidPayloadData = 1007,
		// Token: 0x04001678 RID: 5752
		PolicyViolation,
		// Token: 0x04001679 RID: 5753
		MessageTooBig,
		// Token: 0x0400167A RID: 5754
		MandatoryExtension,
		// Token: 0x0400167B RID: 5755
		InternalServerError
	}
}
