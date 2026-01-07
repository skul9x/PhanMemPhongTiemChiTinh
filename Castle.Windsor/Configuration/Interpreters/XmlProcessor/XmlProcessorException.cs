using System;
using System.Runtime.Serialization;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class XmlProcessorException : Exception
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00004094 File Offset: 0x00003094
		public XmlProcessorException(string message, params object[] args) : base(string.Format(message, args))
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000040A3 File Offset: 0x000030A3
		public XmlProcessorException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000040AD File Offset: 0x000030AD
		public XmlProcessorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
