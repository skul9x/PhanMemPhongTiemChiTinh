using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x0200010C RID: 268
	[Serializable]
	public class UnitTestIsolationException : Exception
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x000095E8 File Offset: 0x000077E8
		public UnitTestIsolationException()
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000095F0 File Offset: 0x000077F0
		public UnitTestIsolationException(string message) : base(message)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000095F9 File Offset: 0x000077F9
		public UnitTestIsolationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00009603 File Offset: 0x00007803
		protected UnitTestIsolationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
