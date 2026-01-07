using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class DiagnosticsLoggerFactory : AbstractLoggerFactory
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002BD5 File Offset: 0x00001BD5
		public override ILogger Create(string name)
		{
			return new DiagnosticsLogger(DiagnosticsLoggerFactory.DefaultLogName, name);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002BE4 File Offset: 0x00001BE4
		public override ILogger Create(string name, LoggerLevel level)
		{
			return new DiagnosticsLogger(DiagnosticsLoggerFactory.DefaultLogName, name)
			{
				Level = level
			};
		}

		// Token: 0x04000020 RID: 32
		private static readonly string DefaultLogName = "CastleDefaultLogger";
	}
}
