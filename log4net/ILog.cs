using System;
using log4net.Core;

namespace log4net
{
	// Token: 0x020000B3 RID: 179
	public interface ILog : ILoggerWrapper
	{
		// Token: 0x060004CB RID: 1227
		void Debug(object message);

		// Token: 0x060004CC RID: 1228
		void Debug(object message, Exception exception);

		// Token: 0x060004CD RID: 1229
		void DebugFormat(string format, params object[] args);

		// Token: 0x060004CE RID: 1230
		void DebugFormat(string format, object arg0);

		// Token: 0x060004CF RID: 1231
		void DebugFormat(string format, object arg0, object arg1);

		// Token: 0x060004D0 RID: 1232
		void DebugFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060004D1 RID: 1233
		void DebugFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060004D2 RID: 1234
		void Info(object message);

		// Token: 0x060004D3 RID: 1235
		void Info(object message, Exception exception);

		// Token: 0x060004D4 RID: 1236
		void InfoFormat(string format, params object[] args);

		// Token: 0x060004D5 RID: 1237
		void InfoFormat(string format, object arg0);

		// Token: 0x060004D6 RID: 1238
		void InfoFormat(string format, object arg0, object arg1);

		// Token: 0x060004D7 RID: 1239
		void InfoFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060004D8 RID: 1240
		void InfoFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060004D9 RID: 1241
		void Warn(object message);

		// Token: 0x060004DA RID: 1242
		void Warn(object message, Exception exception);

		// Token: 0x060004DB RID: 1243
		void WarnFormat(string format, params object[] args);

		// Token: 0x060004DC RID: 1244
		void WarnFormat(string format, object arg0);

		// Token: 0x060004DD RID: 1245
		void WarnFormat(string format, object arg0, object arg1);

		// Token: 0x060004DE RID: 1246
		void WarnFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060004DF RID: 1247
		void WarnFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060004E0 RID: 1248
		void Error(object message);

		// Token: 0x060004E1 RID: 1249
		void Error(object message, Exception exception);

		// Token: 0x060004E2 RID: 1250
		void ErrorFormat(string format, params object[] args);

		// Token: 0x060004E3 RID: 1251
		void ErrorFormat(string format, object arg0);

		// Token: 0x060004E4 RID: 1252
		void ErrorFormat(string format, object arg0, object arg1);

		// Token: 0x060004E5 RID: 1253
		void ErrorFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060004E6 RID: 1254
		void ErrorFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060004E7 RID: 1255
		void Fatal(object message);

		// Token: 0x060004E8 RID: 1256
		void Fatal(object message, Exception exception);

		// Token: 0x060004E9 RID: 1257
		void FatalFormat(string format, params object[] args);

		// Token: 0x060004EA RID: 1258
		void FatalFormat(string format, object arg0);

		// Token: 0x060004EB RID: 1259
		void FatalFormat(string format, object arg0, object arg1);

		// Token: 0x060004EC RID: 1260
		void FatalFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060004ED RID: 1261
		void FatalFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004EE RID: 1262
		bool IsDebugEnabled { get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004EF RID: 1263
		bool IsInfoEnabled { get; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004F0 RID: 1264
		bool IsWarnEnabled { get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004F1 RID: 1265
		bool IsErrorEnabled { get; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004F2 RID: 1266
		bool IsFatalEnabled { get; }
	}
}
