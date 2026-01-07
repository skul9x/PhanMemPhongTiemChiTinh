using System;
using System.Reflection;
using log4net.Appender;
using log4net.Layout;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x0200004B RID: 75
	public sealed class BasicConfigurator
	{
		// Token: 0x060001DB RID: 475 RVA: 0x000056D2 File Offset: 0x000046D2
		private BasicConfigurator()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000056DA File Offset: 0x000046DA
		public static void Configure()
		{
			BasicConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000056EB File Offset: 0x000046EB
		public static void Configure(IAppender appender)
		{
			BasicConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), appender);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00005700 File Offset: 0x00004700
		public static void Configure(ILoggerRepository repository)
		{
			PatternLayout patternLayout = new PatternLayout();
			patternLayout.ConversionPattern = "%timestamp [%thread] %level %logger %ndc - %message%newline";
			patternLayout.ActivateOptions();
			ConsoleAppender consoleAppender = new ConsoleAppender();
			consoleAppender.Layout = patternLayout;
			consoleAppender.ActivateOptions();
			BasicConfigurator.Configure(repository, consoleAppender);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00005740 File Offset: 0x00004740
		public static void Configure(ILoggerRepository repository, IAppender appender)
		{
			IBasicRepositoryConfigurator basicRepositoryConfigurator = repository as IBasicRepositoryConfigurator;
			if (basicRepositoryConfigurator != null)
			{
				basicRepositoryConfigurator.Configure(appender);
				return;
			}
			LogLog.Warn("BasicConfigurator: Repository [" + repository + "] does not support the BasicConfigurator");
		}
	}
}
