using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public class InvalidSortOrderException : SolrNetException
	{
		// Token: 0x0600053C RID: 1340 RVA: 0x00013076 File Offset: 0x00011276
		public InvalidSortOrderException()
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00013081 File Offset: 0x00011281
		public InvalidSortOrderException(string message) : base(message)
		{
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001308D File Offset: 0x0001128D
		public InvalidSortOrderException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001309A File Offset: 0x0001129A
		public InvalidSortOrderException(Exception innerException) : base(innerException)
		{
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000130A6 File Offset: 0x000112A6
		protected InvalidSortOrderException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
