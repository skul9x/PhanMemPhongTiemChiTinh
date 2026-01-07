using System;

namespace Castle.Core.Logging
{
	// Token: 0x0200002E RID: 46
	public class NullLogger : IExtendedLogger, ILogger
	{
		// Token: 0x06000116 RID: 278 RVA: 0x000033EA File Offset: 0x000023EA
		public void Debug(string message)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000033EC File Offset: 0x000023EC
		public void Debug(string message, Exception exception)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000033EE File Offset: 0x000023EE
		public void Debug(string format, params object[] args)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000033F0 File Offset: 0x000023F0
		public void DebugFormat(string format, params object[] args)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000033F2 File Offset: 0x000023F2
		public void DebugFormat(Exception exception, string format, params object[] args)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000033F4 File Offset: 0x000023F4
		public void DebugFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000033F6 File Offset: 0x000023F6
		public void DebugFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000033F8 File Offset: 0x000023F8
		public bool IsDebugEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000033FB File Offset: 0x000023FB
		public void Info(string message)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000033FD File Offset: 0x000023FD
		public void Info(string message, Exception exception)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000033FF File Offset: 0x000023FF
		public void Info(string format, params object[] args)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00003401 File Offset: 0x00002401
		public void InfoFormat(string format, params object[] args)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00003403 File Offset: 0x00002403
		public void InfoFormat(Exception exception, string format, params object[] args)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00003405 File Offset: 0x00002405
		public void InfoFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00003407 File Offset: 0x00002407
		public void InfoFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003409 File Offset: 0x00002409
		public bool IsInfoEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000340C File Offset: 0x0000240C
		public void Warn(string message)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000340E File Offset: 0x0000240E
		public void Warn(string message, Exception exception)
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00003410 File Offset: 0x00002410
		public void Warn(string format, params object[] args)
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00003412 File Offset: 0x00002412
		public void WarnFormat(string format, params object[] args)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00003414 File Offset: 0x00002414
		public void WarnFormat(Exception exception, string format, params object[] args)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00003416 File Offset: 0x00002416
		public void WarnFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00003418 File Offset: 0x00002418
		public void WarnFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000341A File Offset: 0x0000241A
		public bool IsWarnEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000341D File Offset: 0x0000241D
		public void Error(string message)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000341F File Offset: 0x0000241F
		public void Error(string message, Exception exception)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003421 File Offset: 0x00002421
		public void Error(string format, params object[] args)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00003423 File Offset: 0x00002423
		public void ErrorFormat(string format, params object[] args)
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00003425 File Offset: 0x00002425
		public void ErrorFormat(Exception exception, string format, params object[] args)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00003427 File Offset: 0x00002427
		public void ErrorFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00003429 File Offset: 0x00002429
		public void ErrorFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000342B File Offset: 0x0000242B
		public bool IsErrorEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000342E File Offset: 0x0000242E
		public void Fatal(string message)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00003430 File Offset: 0x00002430
		public void Fatal(string message, Exception exception)
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00003432 File Offset: 0x00002432
		public void Fatal(string format, params object[] args)
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00003434 File Offset: 0x00002434
		public void FatalFormat(string format, params object[] args)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00003436 File Offset: 0x00002436
		public void FatalFormat(Exception exception, string format, params object[] args)
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00003438 File Offset: 0x00002438
		public void FatalFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000343A File Offset: 0x0000243A
		public void FatalFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000343C File Offset: 0x0000243C
		public bool IsFatalEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000343F File Offset: 0x0000243F
		[Obsolete("Use Fatal instead")]
		public void FatalError(string message)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00003441 File Offset: 0x00002441
		[Obsolete("Use Fatal instead")]
		public void FatalError(string message, Exception exception)
		{
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00003443 File Offset: 0x00002443
		[Obsolete("Use Fatal or FatalFormat instead")]
		public void FatalError(string format, params object[] args)
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00003445 File Offset: 0x00002445
		[Obsolete("Use IsFatalEnabled instead")]
		public bool IsFatalErrorEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00003448 File Offset: 0x00002448
		public ILogger CreateChildLogger(string name)
		{
			return this;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000344B File Offset: 0x0000244B
		public IContextProperties GlobalProperties
		{
			get
			{
				return NullLogger.NullContextProperties.Instance;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00003452 File Offset: 0x00002452
		public IContextProperties ThreadProperties
		{
			get
			{
				return NullLogger.NullContextProperties.Instance;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00003459 File Offset: 0x00002459
		public IContextStacks ThreadStacks
		{
			get
			{
				return NullLogger.NullContextStacks.Instance;
			}
		}

		// Token: 0x04000024 RID: 36
		public static readonly NullLogger Instance = new NullLogger();

		// Token: 0x02000030 RID: 48
		private class NullContextProperties : IContextProperties
		{
			// Token: 0x17000040 RID: 64
			public object this[string key]
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			// Token: 0x04000025 RID: 37
			public static readonly NullLogger.NullContextProperties Instance = new NullLogger.NullContextProperties();
		}

		// Token: 0x02000032 RID: 50
		private class NullContextStack : IContextStack, IDisposable
		{
			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000151 RID: 337 RVA: 0x00003485 File Offset: 0x00002485
			public int Count
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x06000152 RID: 338 RVA: 0x00003488 File Offset: 0x00002488
			public void Clear()
			{
			}

			// Token: 0x06000153 RID: 339 RVA: 0x0000348A File Offset: 0x0000248A
			public string Pop()
			{
				return null;
			}

			// Token: 0x06000154 RID: 340 RVA: 0x0000348D File Offset: 0x0000248D
			public IDisposable Push(string message)
			{
				return this;
			}

			// Token: 0x06000155 RID: 341 RVA: 0x00003490 File Offset: 0x00002490
			public void Dispose()
			{
			}

			// Token: 0x04000026 RID: 38
			public static readonly NullLogger.NullContextStack Instance = new NullLogger.NullContextStack();
		}

		// Token: 0x02000034 RID: 52
		private class NullContextStacks : IContextStacks
		{
			// Token: 0x17000044 RID: 68
			public IContextStack this[string key]
			{
				get
				{
					return NullLogger.NullContextStack.Instance;
				}
			}

			// Token: 0x04000027 RID: 39
			public static readonly NullLogger.NullContextStacks Instance = new NullLogger.NullContextStacks();
		}
	}
}
