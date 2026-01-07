using System;
using System.Runtime.Serialization;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class RegistryAccessException : Exception, ISerializable
	{
		// Token: 0x0600029A RID: 666 RVA: 0x00007F00 File Offset: 0x00006F00
		public RegistryAccessException()
		{
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00007F08 File Offset: 0x00006F08
		public RegistryAccessException(string message) : base(message)
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00007F11 File Offset: 0x00006F11
		public RegistryAccessException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00007F1B File Offset: 0x00006F1B
		protected RegistryAccessException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
