using System;
using System.Globalization;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x020000B4 RID: 180
	public class LogImpl : LoggerWrapperImpl, ILog, ILoggerWrapper
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x0000FD0C File Offset: 0x0000ED0C
		public LogImpl(ILogger logger) : base(logger)
		{
			logger.Repository.ConfigurationChanged += this.LoggerRepositoryConfigurationChanged;
			this.ReloadLevels(logger.Repository);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0000FD38 File Offset: 0x0000ED38
		protected virtual void ReloadLevels(ILoggerRepository repository)
		{
			LevelMap levelMap = repository.LevelMap;
			this.m_levelDebug = levelMap.LookupWithDefault(Level.Debug);
			this.m_levelInfo = levelMap.LookupWithDefault(Level.Info);
			this.m_levelWarn = levelMap.LookupWithDefault(Level.Warn);
			this.m_levelError = levelMap.LookupWithDefault(Level.Error);
			this.m_levelFatal = levelMap.LookupWithDefault(Level.Fatal);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000FDA1 File Offset: 0x0000EDA1
		public virtual void Debug(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, null);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000FDBB File Offset: 0x0000EDBB
		public virtual void Debug(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, exception);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000FDD5 File Offset: 0x0000EDD5
		public virtual void DebugFormat(string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000FE04 File Offset: 0x0000EE04
		public virtual void DebugFormat(string format, object arg0)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000FE48 File Offset: 0x0000EE48
		public virtual void DebugFormat(string format, object arg0, object arg1)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000FE90 File Offset: 0x0000EE90
		public virtual void DebugFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0000FEDC File Offset: 0x0000EEDC
		public virtual void DebugFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000FF05 File Offset: 0x0000EF05
		public virtual void Info(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, null);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0000FF1F File Offset: 0x0000EF1F
		public virtual void Info(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, exception);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000FF39 File Offset: 0x0000EF39
		public virtual void InfoFormat(string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000FF68 File Offset: 0x0000EF68
		public virtual void InfoFormat(string format, object arg0)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000FFAC File Offset: 0x0000EFAC
		public virtual void InfoFormat(string format, object arg0, object arg1)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000FFF4 File Offset: 0x0000EFF4
		public virtual void InfoFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00010040 File Offset: 0x0000F040
		public virtual void InfoFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00010069 File Offset: 0x0000F069
		public virtual void Warn(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, null);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00010083 File Offset: 0x0000F083
		public virtual void Warn(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, exception);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001009D File Offset: 0x0000F09D
		public virtual void WarnFormat(string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000100CC File Offset: 0x0000F0CC
		public virtual void WarnFormat(string format, object arg0)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00010110 File Offset: 0x0000F110
		public virtual void WarnFormat(string format, object arg0, object arg1)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00010158 File Offset: 0x0000F158
		public virtual void WarnFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000101A4 File Offset: 0x0000F1A4
		public virtual void WarnFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000101CD File Offset: 0x0000F1CD
		public virtual void Error(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, null);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000101E7 File Offset: 0x0000F1E7
		public virtual void Error(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, exception);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00010201 File Offset: 0x0000F201
		public virtual void ErrorFormat(string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00010230 File Offset: 0x0000F230
		public virtual void ErrorFormat(string format, object arg0)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00010274 File Offset: 0x0000F274
		public virtual void ErrorFormat(string format, object arg0, object arg1)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000102BC File Offset: 0x0000F2BC
		public virtual void ErrorFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00010308 File Offset: 0x0000F308
		public virtual void ErrorFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00010331 File Offset: 0x0000F331
		public virtual void Fatal(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, null);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001034B File Offset: 0x0000F34B
		public virtual void Fatal(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, exception);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00010365 File Offset: 0x0000F365
		public virtual void FatalFormat(string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00010394 File Offset: 0x0000F394
		public virtual void FatalFormat(string format, object arg0)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000103D8 File Offset: 0x0000F3D8
		public virtual void FatalFormat(string format, object arg0, object arg1)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00010420 File Offset: 0x0000F420
		public virtual void FatalFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001046C File Offset: 0x0000F46C
		public virtual void FatalFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00010495 File Offset: 0x0000F495
		public virtual bool IsDebugEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelDebug);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x000104A8 File Offset: 0x0000F4A8
		public virtual bool IsInfoEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelInfo);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000104BB File Offset: 0x0000F4BB
		public virtual bool IsWarnEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelWarn);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x000104CE File Offset: 0x0000F4CE
		public virtual bool IsErrorEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelError);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x000104E1 File Offset: 0x0000F4E1
		public virtual bool IsFatalEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelFatal);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000104F4 File Offset: 0x0000F4F4
		private void LoggerRepositoryConfigurationChanged(object sender, EventArgs e)
		{
			ILoggerRepository loggerRepository = sender as ILoggerRepository;
			if (loggerRepository != null)
			{
				this.ReloadLevels(loggerRepository);
			}
		}

		// Token: 0x040001DF RID: 479
		private static readonly Type ThisDeclaringType = typeof(LogImpl);

		// Token: 0x040001E0 RID: 480
		private Level m_levelDebug;

		// Token: 0x040001E1 RID: 481
		private Level m_levelInfo;

		// Token: 0x040001E2 RID: 482
		private Level m_levelWarn;

		// Token: 0x040001E3 RID: 483
		private Level m_levelError;

		// Token: 0x040001E4 RID: 484
		private Level m_levelFatal;
	}
}
