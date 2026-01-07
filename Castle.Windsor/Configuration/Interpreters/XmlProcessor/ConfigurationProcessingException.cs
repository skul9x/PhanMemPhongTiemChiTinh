using System;
using System.Runtime.Serialization;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class ConfigurationProcessingException : Exception
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000395C File Offset: 0x0000295C
		public ConfigurationProcessingException(string message) : base(message)
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003965 File Offset: 0x00002965
		public ConfigurationProcessingException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000396F File Offset: 0x0000296F
		public ConfigurationProcessingException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
