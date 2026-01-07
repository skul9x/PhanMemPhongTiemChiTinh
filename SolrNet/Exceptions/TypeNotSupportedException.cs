using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class TypeNotSupportedException : SolrNetException
	{
		// Token: 0x06000389 RID: 905 RVA: 0x0000B953 File Offset: 0x00009B53
		public TypeNotSupportedException(Exception innerException) : base(innerException)
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000B95F File Offset: 0x00009B5F
		public TypeNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000B96B File Offset: 0x00009B6B
		public TypeNotSupportedException()
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000B976 File Offset: 0x00009B76
		public TypeNotSupportedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000B983 File Offset: 0x00009B83
		protected TypeNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
