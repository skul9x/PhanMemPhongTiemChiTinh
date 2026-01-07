using System;
using System.Runtime.Serialization;

namespace SolrNet.Exceptions
{
	// Token: 0x02000145 RID: 325
	[Serializable]
	public class InvalidURLException : SolrNetException
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x0001EADE File Offset: 0x0001CCDE
		public InvalidURLException(Exception innerException) : base(innerException)
		{
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001EAEA File Offset: 0x0001CCEA
		public InvalidURLException(string message) : base(message)
		{
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001EAF6 File Offset: 0x0001CCF6
		public InvalidURLException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0001EB03 File Offset: 0x0001CD03
		public InvalidURLException()
		{
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0001EB0E File Offset: 0x0001CD0E
		protected InvalidURLException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
