using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public class SolrNetException : ApplicationException
	{
		// Token: 0x06000384 RID: 900 RVA: 0x0000B910 File Offset: 0x00009B10
		public SolrNetException(Exception innerException) : base(innerException.Message, innerException)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000B922 File Offset: 0x00009B22
		public SolrNetException(string message) : base(message)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000B92E File Offset: 0x00009B2E
		public SolrNetException()
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000B939 File Offset: 0x00009B39
		public SolrNetException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000B946 File Offset: 0x00009B46
		protected SolrNetException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
