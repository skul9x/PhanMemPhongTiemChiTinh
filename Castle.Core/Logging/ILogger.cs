using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000029 RID: 41
	public interface ILogger
	{
		// Token: 0x0600009D RID: 157
		void Debug(string message);

		// Token: 0x0600009E RID: 158
		void Debug(string message, Exception exception);

		// Token: 0x0600009F RID: 159
		void Debug(string format, params object[] args);

		// Token: 0x060000A0 RID: 160
		void DebugFormat(string format, params object[] args);

		// Token: 0x060000A1 RID: 161
		void DebugFormat(Exception exception, string format, params object[] args);

		// Token: 0x060000A2 RID: 162
		void DebugFormat(IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x060000A3 RID: 163
		void DebugFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000A4 RID: 164
		bool IsDebugEnabled { get; }

		// Token: 0x060000A5 RID: 165
		void Info(string message);

		// Token: 0x060000A6 RID: 166
		void Info(string message, Exception exception);

		// Token: 0x060000A7 RID: 167
		void Info(string format, params object[] args);

		// Token: 0x060000A8 RID: 168
		void InfoFormat(string format, params object[] args);

		// Token: 0x060000A9 RID: 169
		void InfoFormat(Exception exception, string format, params object[] args);

		// Token: 0x060000AA RID: 170
		void InfoFormat(IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x060000AB RID: 171
		void InfoFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AC RID: 172
		bool IsInfoEnabled { get; }

		// Token: 0x060000AD RID: 173
		void Warn(string message);

		// Token: 0x060000AE RID: 174
		void Warn(string message, Exception exception);

		// Token: 0x060000AF RID: 175
		void Warn(string format, params object[] args);

		// Token: 0x060000B0 RID: 176
		void WarnFormat(string format, params object[] args);

		// Token: 0x060000B1 RID: 177
		void WarnFormat(Exception exception, string format, params object[] args);

		// Token: 0x060000B2 RID: 178
		void WarnFormat(IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x060000B3 RID: 179
		void WarnFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B4 RID: 180
		bool IsWarnEnabled { get; }

		// Token: 0x060000B5 RID: 181
		void Error(string message);

		// Token: 0x060000B6 RID: 182
		void Error(string message, Exception exception);

		// Token: 0x060000B7 RID: 183
		void Error(string format, params object[] args);

		// Token: 0x060000B8 RID: 184
		void ErrorFormat(string format, params object[] args);

		// Token: 0x060000B9 RID: 185
		void ErrorFormat(Exception exception, string format, params object[] args);

		// Token: 0x060000BA RID: 186
		void ErrorFormat(IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x060000BB RID: 187
		void ErrorFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BC RID: 188
		bool IsErrorEnabled { get; }

		// Token: 0x060000BD RID: 189
		void Fatal(string message);

		// Token: 0x060000BE RID: 190
		void Fatal(string message, Exception exception);

		// Token: 0x060000BF RID: 191
		void Fatal(string format, params object[] args);

		// Token: 0x060000C0 RID: 192
		void FatalFormat(string format, params object[] args);

		// Token: 0x060000C1 RID: 193
		void FatalFormat(Exception exception, string format, params object[] args);

		// Token: 0x060000C2 RID: 194
		void FatalFormat(IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x060000C3 RID: 195
		void FatalFormat(Exception exception, IFormatProvider formatProvider, string format, params object[] args);

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C4 RID: 196
		bool IsFatalEnabled { get; }

		// Token: 0x060000C5 RID: 197
		[Obsolete("Use Fatal instead")]
		void FatalError(string message);

		// Token: 0x060000C6 RID: 198
		[Obsolete("Use Fatal instead")]
		void FatalError(string message, Exception exception);

		// Token: 0x060000C7 RID: 199
		[Obsolete("Use Fatal or FatalFormat instead")]
		void FatalError(string format, params object[] args);

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C8 RID: 200
		[Obsolete("Use IsFatalEnabled instead")]
		bool IsFatalErrorEnabled { get; }

		// Token: 0x060000C9 RID: 201
		ILogger CreateChildLogger(string name);
	}
}
