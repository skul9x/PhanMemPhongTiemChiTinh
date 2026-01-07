using System;
using System.IO;
using System.Text;

namespace Castle.Core.Logging
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class StreamLoggerFactory : AbstractLoggerFactory
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00002C2F File Offset: 0x00001C2F
		public override ILogger Create(string name)
		{
			return new StreamLogger(name, new FileStream(name + ".log", FileMode.Append, FileAccess.Write), Encoding.Default);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002C50 File Offset: 0x00001C50
		public override ILogger Create(string name, LoggerLevel level)
		{
			return new StreamLogger(name, new FileStream(name + ".log", FileMode.Append, FileAccess.Write), Encoding.Default)
			{
				Level = level
			};
		}
	}
}
