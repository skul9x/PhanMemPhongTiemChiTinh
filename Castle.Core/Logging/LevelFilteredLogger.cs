using System;

namespace Castle.Core.Logging
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public abstract class LevelFilteredLogger : MarshalByRefObject, ILogger
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00002CA4 File Offset: 0x00001CA4
		public LevelFilteredLogger()
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002CB7 File Offset: 0x00001CB7
		public LevelFilteredLogger(string name)
		{
			this.ChangeName(name);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002CD1 File Offset: 0x00001CD1
		public LevelFilteredLogger(LoggerLevel level)
		{
			this.level = level;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002CEB File Offset: 0x00001CEB
		public LevelFilteredLogger(string name, LoggerLevel level) : this(level)
		{
			this.ChangeName(name);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002CFB File Offset: 0x00001CFB
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060000CF RID: 207
		public abstract ILogger CreateChildLogger(string name);

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002CFE File Offset: 0x00001CFE
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002D06 File Offset: 0x00001D06
		public LoggerLevel Level
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002D0F File Offset: 0x00001D0F
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002D17 File Offset: 0x00001D17
		public void Debug(string message)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, message, null);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002D2B File Offset: 0x00001D2B
		public void Debug(string message, Exception exception)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, message, exception);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002D3F File Offset: 0x00001D3F
		public void DebugFormat(string format, params object[] args)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, string.Format(format, args), null);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002D59 File Offset: 0x00001D59
		public void DebugFormat(Exception exception, string format, params object[] args)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, string.Format(format, args), exception);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002D73 File Offset: 0x00001D73
		public void DebugFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, string.Format(formatProvider, format, args), null);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002D8E File Offset: 0x00001D8E
		public void DebugFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, string.Format(formatProvider, format, args), exception);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002DAA File Offset: 0x00001DAA
		public void Debug(string format, params object[] args)
		{
			if (!this.IsDebugEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Debug, string.Format(format, args), null);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002DC4 File Offset: 0x00001DC4
		public void Info(string message)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, message, null);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002DD8 File Offset: 0x00001DD8
		public void Info(string message, Exception exception)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, message, exception);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002DEC File Offset: 0x00001DEC
		public void InfoFormat(string format, params object[] args)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, string.Format(format, args), null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002E06 File Offset: 0x00001E06
		public void InfoFormat(Exception exception, string format, params object[] args)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, string.Format(format, args), exception);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002E20 File Offset: 0x00001E20
		public void InfoFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, string.Format(formatProvider, format, args), null);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002E3B File Offset: 0x00001E3B
		public void InfoFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, string.Format(formatProvider, format, args), exception);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002E57 File Offset: 0x00001E57
		public void Info(string format, params object[] args)
		{
			if (!this.IsInfoEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Info, string.Format(format, args), null);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002E71 File Offset: 0x00001E71
		public void Warn(string message)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, message, null);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00002E85 File Offset: 0x00001E85
		public void Warn(string message, Exception exception)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, message, exception);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002E99 File Offset: 0x00001E99
		public void WarnFormat(string format, params object[] args)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, string.Format(format, args), null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002EB3 File Offset: 0x00001EB3
		public void WarnFormat(Exception exception, string format, params object[] args)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, string.Format(format, args), exception);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002ECD File Offset: 0x00001ECD
		public void WarnFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, string.Format(formatProvider, format, args), null);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002EE8 File Offset: 0x00001EE8
		public void WarnFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, string.Format(formatProvider, format, args), exception);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002F04 File Offset: 0x00001F04
		public void Warn(string format, params object[] args)
		{
			if (!this.IsWarnEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Warn, string.Format(format, args), null);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002F1E File Offset: 0x00001F1E
		public void Error(string message)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, message, null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002F32 File Offset: 0x00001F32
		public void Error(string message, Exception exception)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, message, exception);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002F46 File Offset: 0x00001F46
		public void ErrorFormat(string format, params object[] args)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, string.Format(format, args), null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002F60 File Offset: 0x00001F60
		public void ErrorFormat(Exception exception, string format, params object[] args)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, string.Format(format, args), exception);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002F7A File Offset: 0x00001F7A
		public void ErrorFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, string.Format(formatProvider, format, args), null);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002F95 File Offset: 0x00001F95
		public void ErrorFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, string.Format(formatProvider, format, args), exception);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002FB1 File Offset: 0x00001FB1
		public void Error(string format, params object[] args)
		{
			if (!this.IsErrorEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Error, string.Format(format, args), null);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002FCB File Offset: 0x00001FCB
		public void Fatal(string message)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, message, null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002FDF File Offset: 0x00001FDF
		public void Fatal(string message, Exception exception)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, message, exception);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002FF3 File Offset: 0x00001FF3
		public void FatalFormat(string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(format, args), null);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000300D File Offset: 0x0000200D
		public void FatalFormat(Exception exception, string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(format, args), exception);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003027 File Offset: 0x00002027
		public void FatalFormat(IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(formatProvider, format, args), null);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003042 File Offset: 0x00002042
		public void FatalFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(formatProvider, format, args), exception);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000305E File Offset: 0x0000205E
		public void Fatal(string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(format, args), null);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003078 File Offset: 0x00002078
		[Obsolete("Use Fatal instead")]
		public void FatalError(string message)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, message, null);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000308C File Offset: 0x0000208C
		[Obsolete("Use Fatal instead")]
		public void FatalError(string message, Exception exception)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, message, exception);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000030A0 File Offset: 0x000020A0
		[Obsolete("Use Fatal or FatalFormat instead")]
		public void FatalError(string format, params object[] args)
		{
			if (!this.IsFatalEnabled)
			{
				return;
			}
			this.Log(LoggerLevel.Fatal, string.Format(format, args), null);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000030BA File Offset: 0x000020BA
		public bool IsDebugEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Debug;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000030C8 File Offset: 0x000020C8
		public bool IsInfoEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Info;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000030D6 File Offset: 0x000020D6
		public bool IsWarnEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Warn;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000030E4 File Offset: 0x000020E4
		public bool IsErrorEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Error;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000030F2 File Offset: 0x000020F2
		public bool IsFatalEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Fatal;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00003100 File Offset: 0x00002100
		[Obsolete("Use IsFatalEnabled instead")]
		public bool IsFatalErrorEnabled
		{
			get
			{
				return this.Level >= LoggerLevel.Fatal;
			}
		}

		// Token: 0x060000FF RID: 255
		protected abstract void Log(LoggerLevel level, string name, string message, Exception exception);

		// Token: 0x06000100 RID: 256 RVA: 0x0000310E File Offset: 0x0000210E
		protected void ChangeName(string newName)
		{
			if (newName == null)
			{
				throw new ArgumentNullException("newName");
			}
			this.name = newName;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00003125 File Offset: 0x00002125
		private void Log(LoggerLevel level, string message, Exception exception)
		{
			this.Log(level, this.Name, message, exception);
		}

		// Token: 0x04000021 RID: 33
		private LoggerLevel level;

		// Token: 0x04000022 RID: 34
		private string name = "unnamed";
	}
}
