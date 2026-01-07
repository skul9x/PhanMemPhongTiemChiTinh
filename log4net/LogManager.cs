using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;

namespace log4net
{
	// Token: 0x020000C4 RID: 196
	public sealed class LogManager
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x00011448 File Offset: 0x00010448
		private LogManager()
		{
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00011450 File Offset: 0x00010450
		public static ILog Exists(string name)
		{
			return LogManager.Exists(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001145D File Offset: 0x0001045D
		public static ILog Exists(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repository, name));
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001146B File Offset: 0x0001046B
		public static ILog Exists(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repositoryAssembly, name));
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00011479 File Offset: 0x00010479
		public static ILog[] GetCurrentLoggers()
		{
			return LogManager.GetCurrentLoggers(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00011485 File Offset: 0x00010485
		public static ILog[] GetCurrentLoggers(string repository)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repository));
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00011492 File Offset: 0x00010492
		public static ILog[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repositoryAssembly));
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001149F File Offset: 0x0001049F
		public static ILog GetLogger(string name)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000114AC File Offset: 0x000104AC
		public static ILog GetLogger(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, name));
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000114BA File Offset: 0x000104BA
		public static ILog GetLogger(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, name));
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000114C8 File Offset: 0x000104C8
		public static ILog GetLogger(Type type)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), type.FullName);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x000114DA File Offset: 0x000104DA
		public static ILog GetLogger(string repository, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, type));
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x000114E8 File Offset: 0x000104E8
		public static ILog GetLogger(Assembly repositoryAssembly, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, type));
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x000114F6 File Offset: 0x000104F6
		public static void Shutdown()
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000114FD File Offset: 0x000104FD
		public static void ShutdownRepository()
		{
			LogManager.ShutdownRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00011509 File Offset: 0x00010509
		public static void ShutdownRepository(string repository)
		{
			LoggerManager.ShutdownRepository(repository);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00011511 File Offset: 0x00010511
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			LoggerManager.ShutdownRepository(repositoryAssembly);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00011519 File Offset: 0x00010519
		public static void ResetConfiguration()
		{
			LogManager.ResetConfiguration(Assembly.GetCallingAssembly());
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00011525 File Offset: 0x00010525
		public static void ResetConfiguration(string repository)
		{
			LoggerManager.ResetConfiguration(repository);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001152D File Offset: 0x0001052D
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			LoggerManager.ResetConfiguration(repositoryAssembly);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00011535 File Offset: 0x00010535
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00011541 File Offset: 0x00010541
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LogManager.GetRepository(repository);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00011549 File Offset: 0x00010549
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LogManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00011551 File Offset: 0x00010551
		public static ILoggerRepository GetRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001155D File Offset: 0x0001055D
		public static ILoggerRepository GetRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00011565 File Offset: 0x00010565
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001156D File Offset: 0x0001056D
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001157A File Offset: 0x0001057A
		public static ILoggerRepository CreateRepository(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00011587 File Offset: 0x00010587
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001158F File Offset: 0x0001058F
		public static ILoggerRepository CreateRepository(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00011597 File Offset: 0x00010597
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000115A0 File Offset: 0x000105A0
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000115A9 File Offset: 0x000105A9
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x000115B2 File Offset: 0x000105B2
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000115BB File Offset: 0x000105BB
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.GetAllRepositories();
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000115C2 File Offset: 0x000105C2
		private static ILog WrapLogger(ILogger logger)
		{
			return (ILog)LogManager.s_wrapperMap.GetWrapper(logger);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000115D4 File Offset: 0x000105D4
		private static ILog[] WrapLoggers(ILogger[] loggers)
		{
			ILog[] array = new ILog[loggers.Length];
			for (int i = 0; i < loggers.Length; i++)
			{
				array[i] = LogManager.WrapLogger(loggers[i]);
			}
			return array;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00011604 File Offset: 0x00010604
		private static ILoggerWrapper WrapperCreationHandler(ILogger logger)
		{
			return new LogImpl(logger);
		}

		// Token: 0x040001FA RID: 506
		private static readonly WrapperMap s_wrapperMap = new WrapperMap(new WrapperCreationHandler(LogManager.WrapperCreationHandler));
	}
}
