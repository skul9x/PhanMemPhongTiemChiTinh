using System;

namespace Castle.Core.Logging
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class ConsoleLogger : LevelFilteredLogger
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00003136 File Offset: 0x00002136
		public ConsoleLogger() : this(string.Empty, LoggerLevel.Debug)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00003144 File Offset: 0x00002144
		public ConsoleLogger(LoggerLevel logLevel) : this(string.Empty, logLevel)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00003152 File Offset: 0x00002152
		public ConsoleLogger(string name) : this(name, LoggerLevel.Debug)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000315C File Offset: 0x0000215C
		public ConsoleLogger(string name, LoggerLevel logLevel) : base(name, logLevel)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003168 File Offset: 0x00002168
		protected override void Log(LoggerLevel level, string name, string message, Exception exception)
		{
			Console.Out.WriteLine(string.Format("[{0}] '{1}' {2}", level.ToString(), name, message));
			if (exception != null)
			{
				Console.Out.WriteLine("[{0}] '{1}' {2}: {3} {4}", new object[]
				{
					level.ToString(),
					name,
					exception.GetType().FullName,
					exception.Message,
					exception.StackTrace
				});
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000031E6 File Offset: 0x000021E6
		public override ILogger CreateChildLogger(string newName)
		{
			if (newName == null)
			{
				throw new ArgumentNullException("newName", "To create a child logger you must supply a non null name");
			}
			return new ConsoleLogger(string.Format("{0}.{1}", base.Name, newName), base.Level);
		}
	}
}
