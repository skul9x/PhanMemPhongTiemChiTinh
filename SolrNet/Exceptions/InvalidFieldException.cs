using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x020000FD RID: 253
	[Obsolete("No longer thrown, catch SolrNetException or SolrConnectionException instead")]
	[Serializable]
	public class InvalidFieldException : SolrNetException
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x00013039 File Offset: 0x00011239
		public InvalidFieldException(Exception innerException) : base(innerException)
		{
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00013045 File Offset: 0x00011245
		public InvalidFieldException(string message) : base(message)
		{
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00013051 File Offset: 0x00011251
		public InvalidFieldException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001305E File Offset: 0x0001125E
		public InvalidFieldException()
		{
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00013069 File Offset: 0x00011269
		protected InvalidFieldException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
