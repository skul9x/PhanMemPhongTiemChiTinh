using System;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x02000029 RID: 41
	public interface ILoggerRepository
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000F3 RID: 243
		// (set) Token: 0x060000F4 RID: 244
		string Name { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F5 RID: 245
		RendererMap RendererMap { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F6 RID: 246
		PluginMap PluginMap { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000F7 RID: 247
		LevelMap LevelMap { get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000F8 RID: 248
		// (set) Token: 0x060000F9 RID: 249
		Level Threshold { get; set; }

		// Token: 0x060000FA RID: 250
		ILogger Exists(string name);

		// Token: 0x060000FB RID: 251
		ILogger[] GetCurrentLoggers();

		// Token: 0x060000FC RID: 252
		ILogger GetLogger(string name);

		// Token: 0x060000FD RID: 253
		void Shutdown();

		// Token: 0x060000FE RID: 254
		void ResetConfiguration();

		// Token: 0x060000FF RID: 255
		void Log(LoggingEvent logEvent);

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000100 RID: 256
		// (set) Token: 0x06000101 RID: 257
		bool Configured { get; set; }

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000102 RID: 258
		// (remove) Token: 0x06000103 RID: 259
		event LoggerRepositoryShutdownEventHandler ShutdownEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000104 RID: 260
		// (remove) Token: 0x06000105 RID: 261
		event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000106 RID: 262
		// (remove) Token: 0x06000107 RID: 263
		event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged;

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000108 RID: 264
		PropertiesDictionary Properties { get; }

		// Token: 0x06000109 RID: 265
		IAppender[] GetAppenders();
	}
}
