using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x020000FF RID: 255
	[Serializable]
	public class SolrConnectionException : SolrNetException
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x000130B4 File Offset: 0x000112B4
		public string Url
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000130CC File Offset: 0x000112CC
		public SolrConnectionException(string message) : base(message)
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000130D8 File Offset: 0x000112D8
		public SolrConnectionException(Exception innerException) : base(innerException)
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000130E4 File Offset: 0x000112E4
		public SolrConnectionException(Exception innerException, string url) : base(innerException)
		{
			this.url = url;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000130F7 File Offset: 0x000112F7
		public SolrConnectionException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00013104 File Offset: 0x00011304
		public SolrConnectionException(string message, Exception innerException, string url) : base(message, innerException)
		{
			this.url = url;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00013118 File Offset: 0x00011318
		public SolrConnectionException()
		{
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00013123 File Offset: 0x00011323
		protected SolrConnectionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x040001F7 RID: 503
		private readonly string url;
	}
}
