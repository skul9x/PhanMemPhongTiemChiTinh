using System;
using System.Runtime.Serialization;

namespace NUnit.Framework
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class IgnoreException : Exception
	{
		// Token: 0x06000079 RID: 121 RVA: 0x000035B2 File Offset: 0x000025B2
		public IgnoreException(string message) : base(message)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000035BE File Offset: 0x000025BE
		public IgnoreException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000035CB File Offset: 0x000025CB
		protected IgnoreException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
