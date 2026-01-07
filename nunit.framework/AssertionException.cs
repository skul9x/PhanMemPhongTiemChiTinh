using System;
using System.Runtime.Serialization;

namespace NUnit.Framework
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class AssertionException : Exception
	{
		// Token: 0x06000117 RID: 279 RVA: 0x0000425D File Offset: 0x0000325D
		public AssertionException(string message) : base(message)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00004269 File Offset: 0x00003269
		public AssertionException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004276 File Offset: 0x00003276
		protected AssertionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
