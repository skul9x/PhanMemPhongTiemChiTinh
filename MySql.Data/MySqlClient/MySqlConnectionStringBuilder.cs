using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000063 RID: 99
	public sealed class MySqlConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0001D978 File Offset: 0x0001C978
		static MySqlConnectionStringBuilder()
		{
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionTimeout, 15);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Pooling, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Port, 3306);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Server, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.PersistSecurityInfo, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionLifetime, 0);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConnectionReset, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.MinimumPoolSize, 0);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.MaximumPoolSize, 100);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UserID, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Password, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseUsageAdvisor, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.CharacterSet, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Compress, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.PipeName, "MYSQL");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Logging, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.OldSyntax, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.SharedMemoryName, "MYSQL");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AllowBatch, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ConvertZeroDatetime, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Database, "");
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.DriverType, MySqlDriverType.Native);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.Protocol, MySqlConnectionProtocol.Sockets);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AllowZeroDatetime, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UsePerformanceMonitor, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.ProcedureCacheSize, 25);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseSSL, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.IgnorePrepare, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.UseProcedureBodies, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AutoEnlist, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.RespectBinaryFlags, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.BlobAsUTF8ExcludePattern, null);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.BlobAsUTF8IncludePattern, null);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.TreatBlobsAsUTF8, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.DefaultCommandTimeout, 30);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.TreatTinyAsBoolean, true);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.AllowUserVariables, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.InteractiveSession, false);
			MySqlConnectionStringBuilder.defaultValues.Add(Keyword.FunctionsReturnString, false);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001DC3B File Offset: 0x0001CC3B
		public MySqlConnectionStringBuilder()
		{
			this.persistConnString = new StringBuilder();
			this.Clear();
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001DC54 File Offset: 0x0001CC54
		public MySqlConnectionStringBuilder(string connectionString) : this()
		{
			this.originalConnectionString = connectionString;
			this.persistConnString = new StringBuilder();
			base.ConnectionString = connectionString;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0001DC75 File Offset: 0x0001CC75
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0001DC7D File Offset: 0x0001CC7D
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[Description("Server to connect to")]
		public string Server
		{
			get
			{
				return this.server;
			}
			set
			{
				this.SetValue("Server", value);
				this.server = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0001DC92 File Offset: 0x0001CC92
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0001DC9A File Offset: 0x0001CC9A
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[Description("Database to use initially")]
		public string Database
		{
			get
			{
				return this.database;
			}
			set
			{
				this.SetValue("Database", value);
				this.database = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0001DCAF File Offset: 0x0001CCAF
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0001DCB7 File Offset: 0x0001CCB7
		[Description("Protocol to use for connection to MySQL")]
		[Category("Connection")]
		[DisplayName("Connection Protocol")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(MySqlConnectionProtocol.Sockets)]
		public MySqlConnectionProtocol ConnectionProtocol
		{
			get
			{
				return this.protocol;
			}
			set
			{
				this.SetValue("Connection Protocol", value);
				this.protocol = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0001DCD1 File Offset: 0x0001CCD1
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0001DCD9 File Offset: 0x0001CCD9
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		[DisplayName("Pipe Name")]
		[Description("Name of pipe to use when connecting with named pipes (Win32 only)")]
		[DefaultValue("MYSQL")]
		public string PipeName
		{
			get
			{
				return this.pipeName;
			}
			set
			{
				this.SetValue("Pipe Name", value);
				this.pipeName = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001DCEE File Offset: 0x0001CCEE
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0001DCF6 File Offset: 0x0001CCF6
		[Description("Should the connection ues compression")]
		[Category("Connection")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Use Compression")]
		public bool UseCompression
		{
			get
			{
				return this.compress;
			}
			set
			{
				this.SetValue("Use Compression", value);
				this.compress = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0001DD10 File Offset: 0x0001CD10
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0001DD18 File Offset: 0x0001CD18
		[DisplayName("Allow Batch")]
		[Description("Allows execution of multiple SQL commands in a single statement")]
		[DefaultValue(true)]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		public bool AllowBatch
		{
			get
			{
				return this.allowBatch;
			}
			set
			{
				this.SetValue("Allow Batch", value);
				this.allowBatch = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0001DD32 File Offset: 0x0001CD32
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001DD3A File Offset: 0x0001CD3A
		[Category("Connection")]
		[Description("Enables output of diagnostic messages")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(false)]
		public bool Logging
		{
			get
			{
				return this.logging;
			}
			set
			{
				this.SetValue("Logging", value);
				this.logging = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0001DD54 File Offset: 0x0001CD54
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0001DD5C File Offset: 0x0001CD5C
		[DisplayName("Shared Memory Name")]
		[Description("Name of the shared memory object to use")]
		[DefaultValue("MYSQL")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Connection")]
		public string SharedMemoryName
		{
			get
			{
				return this.sharedMemName;
			}
			set
			{
				this.SetValue("Shared Memory Name", value);
				this.sharedMemName = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0001DD71 File Offset: 0x0001CD71
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0001DD79 File Offset: 0x0001CD79
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(false)]
		[Category("Connection")]
		[Obsolete("Use Old Syntax is no longer needed.  See documentation")]
		[DisplayName("Use Old Syntax")]
		[Description("Allows the use of old style @ syntax for parameters")]
		public bool UseOldSyntax
		{
			get
			{
				return this.oldSyntax;
			}
			set
			{
				this.SetValue("Use Old Syntax", value);
				this.oldSyntax = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001DD93 File Offset: 0x0001CD93
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0001DD9B File Offset: 0x0001CD9B
		[DisplayName("Driver Type")]
		[DefaultValue(MySqlDriverType.Native)]
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		[Category("Connection")]
		[Description("Specifies the type of driver to use for this connection")]
		public MySqlDriverType DriverType
		{
			get
			{
				return this.driverType;
			}
			set
			{
				this.SetValue("Driver Type", value);
				this.driverType = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001DDB5 File Offset: 0x0001CDB5
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0001DDBD File Offset: 0x0001CDBD
		[DefaultValue(3306)]
		[RefreshProperties(RefreshProperties.All)]
		[Description("Port to use for TCP/IP connections")]
		[Category("Connection")]
		public uint Port
		{
			get
			{
				return this.port;
			}
			set
			{
				this.SetValue("Port", value);
				this.port = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0001DDD7 File Offset: 0x0001CDD7
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001DDDF File Offset: 0x0001CDDF
		[Category("Connection")]
		[DisplayName("Connect Timeout")]
		[Description("The length of time (in seconds) to wait for a connection to the server before terminating the attempt and generating an error.")]
		[DefaultValue(15)]
		[RefreshProperties(RefreshProperties.All)]
		public uint ConnectionTimeout
		{
			get
			{
				return this.connectionTimeout;
			}
			set
			{
				this.SetValue("Connect Timeout", value);
				this.connectionTimeout = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001DDF9 File Offset: 0x0001CDF9
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001DE01 File Offset: 0x0001CE01
		[Description("The default timeout that MySqlCommand objects will use\r\n                     unless changed.")]
		[DisplayName("Default Command Timeout")]
		[Category("Connection")]
		[DefaultValue(30)]
		[RefreshProperties(RefreshProperties.All)]
		public uint DefaultCommandTimeout
		{
			get
			{
				return this.defaultCommandTimeout;
			}
			set
			{
				this.SetValue("Default Command Timeout", value);
				this.defaultCommandTimeout = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001DE1B File Offset: 0x0001CE1B
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0001DE23 File Offset: 0x0001CE23
		[DisplayName("User Id")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Security")]
		[Description("Indicates the user ID to be used when connecting to the data source.")]
		public string UserID
		{
			get
			{
				return this.userId;
			}
			set
			{
				this.SetValue("User Id", value);
				this.userId = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001DE38 File Offset: 0x0001CE38
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0001DE40 File Offset: 0x0001CE40
		[Description("Indicates the password to be used when connecting to the data source.")]
		[Category("Security")]
		[PasswordPropertyText(true)]
		[RefreshProperties(RefreshProperties.All)]
		public string Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.SetValue("Password", value);
				this.password = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001DE55 File Offset: 0x0001CE55
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001DE5D File Offset: 0x0001CE5D
		[DisplayName("Persist Security Info")]
		[Category("Security")]
		[RefreshProperties(RefreshProperties.All)]
		[Description("When false, security-sensitive information, such as the password, is not returned as part of the connection if the connection is open or has ever been in an open state.")]
		public bool PersistSecurityInfo
		{
			get
			{
				return this.persistSI;
			}
			set
			{
				this.SetValue("Persist Security Info", value);
				this.persistSI = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001DE77 File Offset: 0x0001CE77
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0001DE7F File Offset: 0x0001CE7F
		[Category("Authentication")]
		[DefaultValue(false)]
		[Description("Should the connection use SSL.  This currently has no effect.")]
		[RefreshProperties(RefreshProperties.All)]
		internal bool UseSSL
		{
			get
			{
				return this.useSSL;
			}
			set
			{
				this.SetValue("UseSSL", value);
				this.useSSL = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001DE99 File Offset: 0x0001CE99
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0001DEA1 File Offset: 0x0001CEA1
		[DefaultValue(false)]
		[Description("Should zero datetimes be supported")]
		[Category("Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Allow Zero Datetime")]
		public bool AllowZeroDateTime
		{
			get
			{
				return this.allowZeroDatetime;
			}
			set
			{
				this.SetValue("Allow Zero Datetime", value);
				this.allowZeroDatetime = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001DEBB File Offset: 0x0001CEBB
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0001DEC3 File Offset: 0x0001CEC3
		[DisplayName("Convert Zero Datetime")]
		[Description("Should illegal datetime values be converted to DateTime.MinValue")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Advanced")]
		public bool ConvertZeroDateTime
		{
			get
			{
				return this.convertZeroDatetime;
			}
			set
			{
				this.SetValue("Convert Zero Datetime", value);
				this.convertZeroDatetime = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001DEDD File Offset: 0x0001CEDD
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0001DEE5 File Offset: 0x0001CEE5
		[DefaultValue(false)]
		[Description("Logs inefficient database operations")]
		[Category("Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Use Usage Advisor")]
		public bool UseUsageAdvisor
		{
			get
			{
				return this.useUsageAdvisor;
			}
			set
			{
				this.SetValue("Use Usage Advisor", value);
				this.useUsageAdvisor = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001DEFF File Offset: 0x0001CEFF
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001DF07 File Offset: 0x0001CF07
		[RefreshProperties(RefreshProperties.All)]
		[Category("Advanced")]
		[DisplayName("Procedure Cache Size")]
		[Description("Indicates how many stored procedures can be cached at one time. A value of 0 effectively disables the procedure cache.")]
		[DefaultValue(25)]
		public uint ProcedureCacheSize
		{
			get
			{
				return this.procCacheSize;
			}
			set
			{
				this.SetValue("Procedure Cache Size", value);
				this.procCacheSize = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001DF21 File Offset: 0x0001CF21
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001DF29 File Offset: 0x0001CF29
		[Description("Indicates that performance counters should be updated during execution.")]
		[Category("Advanced")]
		[DisplayName("Use Performance Monitor")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(false)]
		public bool UsePerformanceMonitor
		{
			get
			{
				return this.usePerfMon;
			}
			set
			{
				this.SetValue("Use Performance Monitor", value);
				this.usePerfMon = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001DF43 File Offset: 0x0001CF43
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001DF4B File Offset: 0x0001CF4B
		[DefaultValue(true)]
		[Description("Instructs the provider to ignore any attempts to prepare a command.")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Ignore Prepare")]
		[Category("Advanced")]
		public bool IgnorePrepare
		{
			get
			{
				return this.ignorePrepare;
			}
			set
			{
				this.SetValue("Ignore Prepare", value);
				this.ignorePrepare = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001DF65 File Offset: 0x0001CF65
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001DF6D File Offset: 0x0001CF6D
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(true)]
		[Description("Indicates if stored procedure bodies will be available for parameter detection.")]
		[Category("Advanced")]
		[DisplayName("Use Procedure Bodies")]
		public bool UseProcedureBodies
		{
			get
			{
				return this.useProcedureBodies;
			}
			set
			{
				this.SetValue("Use Procedure Bodies", value);
				this.useProcedureBodies = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001DF87 File Offset: 0x0001CF87
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001DF8F File Offset: 0x0001CF8F
		[Category("Advanced")]
		[Description("Should the connetion automatically enlist in the active connection, if there are any.")]
		[DefaultValue(true)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Auto Enlist")]
		public bool AutoEnlist
		{
			get
			{
				return this.autoEnlist;
			}
			set
			{
				this.SetValue("Auto Enlist", value);
				this.autoEnlist = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001DFA9 File Offset: 0x0001CFA9
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001DFB1 File Offset: 0x0001CFB1
		[RefreshProperties(RefreshProperties.All)]
		[Description("Should binary flags on column metadata be respected.")]
		[DefaultValue(true)]
		[Category("Advanced")]
		[DisplayName("Respect Binary Flags")]
		public bool RespectBinaryFlags
		{
			get
			{
				return this.respectBinaryFlags;
			}
			set
			{
				this.SetValue("Respect Binary Flags", value);
				this.respectBinaryFlags = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001DFCB File Offset: 0x0001CFCB
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001DFD3 File Offset: 0x0001CFD3
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Treat Tiny As Boolean")]
		[Description("Should the provider treat TINYINT(1) columns as boolean.")]
		[DefaultValue(true)]
		[Category("Advanced")]
		public bool TreatTinyAsBoolean
		{
			get
			{
				return this.treatTinyAsBoolean;
			}
			set
			{
				this.SetValue("Treat Tiny As Boolean", value);
				this.treatTinyAsBoolean = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001DFED File Offset: 0x0001CFED
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001DFF5 File Offset: 0x0001CFF5
		[Category("Advanced")]
		[DisplayName("Allow User Variables")]
		[Description("Should the provider expect user variables to appear in the SQL.")]
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		public bool AllowUserVariables
		{
			get
			{
				return this.allowUserVariables;
			}
			set
			{
				this.SetValue("Allow User Variables", value);
				this.allowUserVariables = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001E00F File Offset: 0x0001D00F
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001E017 File Offset: 0x0001D017
		[DefaultValue(false)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Interactive Session")]
		[Description("Should this session be considered interactive?")]
		[Category("Advanced")]
		public bool InteractiveSession
		{
			get
			{
				return this.interactiveSession;
			}
			set
			{
				this.SetValue("Interactive Session", value);
				this.interactiveSession = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001E031 File Offset: 0x0001D031
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001E039 File Offset: 0x0001D039
		[Description("Should all server functions be treated as returning string?")]
		[DisplayName("Functions Return String")]
		[DefaultValue(false)]
		[Category("Advanced")]
		public bool FunctionsReturnString
		{
			get
			{
				return this.functionsReturnString;
			}
			set
			{
				this.SetValue("Functions Return String", value);
				this.functionsReturnString = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001E053 File Offset: 0x0001D053
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0001E05B File Offset: 0x0001D05B
		[DisplayName("Connection Lifetime")]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		[Description("The minimum amount of time (in seconds) for this connection to live in the pool before being destroyed.")]
		[DefaultValue(0)]
		public uint ConnectionLifeTime
		{
			get
			{
				return this.connectionLifetime;
			}
			set
			{
				this.SetValue("Connection Lifetime", value);
				this.connectionLifetime = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001E075 File Offset: 0x0001D075
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0001E07D File Offset: 0x0001D07D
		[Description("When true, the connection object is drawn from the appropriate pool, or if necessary, is created and added to the appropriate pool.")]
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(true)]
		public bool Pooling
		{
			get
			{
				return this.pooling;
			}
			set
			{
				this.SetValue("Pooling", value);
				this.pooling = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001E097 File Offset: 0x0001D097
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001E09F File Offset: 0x0001D09F
		[Description("The minimum number of connections allowed in the pool.")]
		[Category("Pooling")]
		[DefaultValue(0)]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Minimum Pool Size")]
		public uint MinimumPoolSize
		{
			get
			{
				return this.minPoolSize;
			}
			set
			{
				this.SetValue("Minimum Pool Size", value);
				this.minPoolSize = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001E0B9 File Offset: 0x0001D0B9
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001E0C1 File Offset: 0x0001D0C1
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(100)]
		[Category("Pooling")]
		[DisplayName("Maximum Pool Size")]
		[Description("The maximum number of connections allowed in the pool.")]
		public uint MaximumPoolSize
		{
			get
			{
				return this.maxPoolSize;
			}
			set
			{
				this.SetValue("Maximum Pool Size", value);
				this.maxPoolSize = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001E0DB File Offset: 0x0001D0DB
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0001E0E3 File Offset: 0x0001D0E3
		[Category("Pooling")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Connection Reset")]
		[Description("When true, indicates the connection state is reset when removed from the pool.")]
		[DefaultValue(true)]
		public bool ConnectionReset
		{
			get
			{
				return this.connectionReset;
			}
			set
			{
				this.SetValue("Connection Reset", value);
				this.connectionReset = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001E0FD File Offset: 0x0001D0FD
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001E105 File Offset: 0x0001D105
		[Category("Advanced")]
		[Description("Character set this connection should use")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Character Set")]
		public string CharacterSet
		{
			get
			{
				return this.charSet;
			}
			set
			{
				this.SetValue("Character Set", value);
				this.charSet = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001E11A File Offset: 0x0001D11A
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001E122 File Offset: 0x0001D122
		[Description("Should binary blobs be treated as UTF8")]
		[Category("Advanced")]
		[RefreshProperties(RefreshProperties.All)]
		[DisplayName("Treat Blobs As UTF8")]
		public bool TreatBlobsAsUTF8
		{
			get
			{
				return this.treatBlobsAsUTF8;
			}
			set
			{
				this.SetValue("TreatBlobsAsUTF8", value);
				this.treatBlobsAsUTF8 = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001E13C File Offset: 0x0001D13C
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001E144 File Offset: 0x0001D144
		[DisplayName("BlobAsUTF8IncludePattern")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Advanced")]
		[Description("Pattern that matches columns that should be treated as UTF8")]
		public string BlobAsUTF8IncludePattern
		{
			get
			{
				return this.blobAsUtf8IncludePattern;
			}
			set
			{
				this.SetValue("BlobAsUTF8IncludePattern", value);
				this.blobAsUtf8IncludePattern = value;
				this.blobAsUtf8IncludeRegex = null;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001E160 File Offset: 0x0001D160
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001E168 File Offset: 0x0001D168
		[DisplayName("BlobAsUTF8ExcludePattern")]
		[Category("Advanced")]
		[Description("Pattern that matches columns that should not be treated as UTF8")]
		[RefreshProperties(RefreshProperties.All)]
		public string BlobAsUTF8ExcludePattern
		{
			get
			{
				return this.blobAsUtf8ExcludePattern;
			}
			set
			{
				this.SetValue("BlobAsUTF8ExcludePattern", value);
				this.blobAsUtf8ExcludePattern = value;
				this.blobAsUtf8ExcludeRegex = null;
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001E184 File Offset: 0x0001D184
		private static uint ConvertToUInt(object value)
		{
			uint result;
			try
			{
				uint num = (value as IConvertible).ToUInt32(CultureInfo.InvariantCulture);
				result = num;
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
			}
			return result;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001E1CC File Offset: 0x0001D1CC
		private static bool ConvertToBool(object value)
		{
			if (!(value is string))
			{
				bool result;
				try
				{
					result = (value as IConvertible).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException)
				{
					throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
				}
				return result;
			}
			string a = value.ToString().ToLower();
			if (a == "yes" || a == "true")
			{
				return true;
			}
			if (a == "no" || a == "false")
			{
				return false;
			}
			throw new ArgumentException(Resources.ImproperValueFormat, (string)value);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001E26C File Offset: 0x0001D26C
		private static MySqlConnectionProtocol ConvertToProtocol(object value)
		{
			try
			{
				if (value is MySqlConnectionProtocol)
				{
					return (MySqlConnectionProtocol)value;
				}
				return (MySqlConnectionProtocol)Enum.Parse(typeof(MySqlConnectionProtocol), value.ToString(), true);
			}
			catch (Exception)
			{
				if (value is string)
				{
					string a = (value as string).ToLower();
					if (a == "socket" || a == "tcp")
					{
						return MySqlConnectionProtocol.Sockets;
					}
					if (a == "pipe")
					{
						return MySqlConnectionProtocol.NamedPipe;
					}
					if (a == "unix")
					{
						return MySqlConnectionProtocol.UnixSocket;
					}
					if (a == "memory")
					{
						return MySqlConnectionProtocol.SharedMemory;
					}
				}
			}
			throw new ArgumentException(Resources.ImproperValueFormat, value.ToString());
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001E338 File Offset: 0x0001D338
		private static MySqlDriverType ConvertToDriverType(object value)
		{
			if (value is MySqlDriverType)
			{
				return (MySqlDriverType)value;
			}
			return (MySqlDriverType)Enum.Parse(typeof(MySqlDriverType), value.ToString(), true);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001E364 File Offset: 0x0001D364
		internal Regex BlobAsUTF8IncludeRegex
		{
			get
			{
				if (this.blobAsUtf8IncludePattern == null)
				{
					return null;
				}
				if (this.blobAsUtf8IncludeRegex == null)
				{
					this.blobAsUtf8IncludeRegex = new Regex(this.blobAsUtf8IncludePattern);
				}
				return this.blobAsUtf8IncludeRegex;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001E38F File Offset: 0x0001D38F
		internal Regex BlobAsUTF8ExcludeRegex
		{
			get
			{
				if (this.blobAsUtf8ExcludePattern == null)
				{
					return null;
				}
				if (this.blobAsUtf8ExcludeRegex == null)
				{
					this.blobAsUtf8ExcludeRegex = new Regex(this.blobAsUtf8ExcludePattern);
				}
				return this.blobAsUtf8ExcludeRegex;
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001E3BC File Offset: 0x0001D3BC
		public string GetConnectionString(bool includePass)
		{
			if (includePass)
			{
				return this.originalConnectionString;
			}
			string text = this.persistConnString.ToString();
			return text.Remove(text.Length - 1, 1);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001E3F0 File Offset: 0x0001D3F0
		public override void Clear()
		{
			base.Clear();
			this.persistConnString.Remove(0, this.persistConnString.Length);
			this.clearing = true;
			foreach (KeyValuePair<Keyword, object> keyValuePair in MySqlConnectionStringBuilder.defaultValues)
			{
				this.SetValue(keyValuePair.Key, keyValuePair.Value);
			}
			this.clearing = false;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001E47C File Offset: 0x0001D47C
		private static Keyword GetKey(string key)
		{
			string text = key.ToLower(CultureInfo.InvariantCulture);
			string key2;
			switch (key2 = text)
			{
			case "uid":
			case "username":
			case "user id":
			case "user name":
			case "userid":
			case "user":
				return Keyword.UserID;
			case "host":
			case "server":
			case "data source":
			case "datasource":
			case "address":
			case "addr":
			case "network address":
				return Keyword.Server;
			case "password":
			case "pwd":
				return Keyword.Password;
			case "useusageadvisor":
			case "usage advisor":
			case "use usage advisor":
				return Keyword.UseUsageAdvisor;
			case "character set":
			case "charset":
				return Keyword.CharacterSet;
			case "use compression":
			case "compress":
				return Keyword.Compress;
			case "pipe name":
			case "pipe":
				return Keyword.PipeName;
			case "logging":
				return Keyword.Logging;
			case "use old syntax":
			case "old syntax":
			case "oldsyntax":
				return Keyword.OldSyntax;
			case "shared memory name":
				return Keyword.SharedMemoryName;
			case "allow batch":
				return Keyword.AllowBatch;
			case "convert zero datetime":
			case "convertzerodatetime":
				return Keyword.ConvertZeroDatetime;
			case "persist security info":
				return Keyword.PersistSecurityInfo;
			case "initial catalog":
			case "database":
				return Keyword.Database;
			case "connection timeout":
			case "connect timeout":
				return Keyword.ConnectionTimeout;
			case "port":
				return Keyword.Port;
			case "pooling":
				return Keyword.Pooling;
			case "min pool size":
			case "minimum pool size":
				return Keyword.MinimumPoolSize;
			case "max pool size":
			case "maximum pool size":
				return Keyword.MaximumPoolSize;
			case "connection lifetime":
				return Keyword.ConnectionLifetime;
			case "driver":
				return Keyword.DriverType;
			case "protocol":
			case "connection protocol":
				return Keyword.Protocol;
			case "allow zero datetime":
			case "allowzerodatetime":
				return Keyword.AllowZeroDatetime;
			case "useperformancemonitor":
			case "use performance monitor":
				return Keyword.UsePerformanceMonitor;
			case "procedure cache size":
			case "procedurecachesize":
			case "procedure cache":
			case "procedurecache":
				return Keyword.ProcedureCacheSize;
			case "connection reset":
				return Keyword.ConnectionReset;
			case "ignore prepare":
				return Keyword.IgnorePrepare;
			case "encrypt":
				return Keyword.UseSSL;
			case "procedure bodies":
			case "use procedure bodies":
				return Keyword.UseProcedureBodies;
			case "auto enlist":
				return Keyword.AutoEnlist;
			case "respect binary flags":
				return Keyword.RespectBinaryFlags;
			case "blobasutf8excludepattern":
				return Keyword.BlobAsUTF8ExcludePattern;
			case "blobasutf8includepattern":
				return Keyword.BlobAsUTF8IncludePattern;
			case "treatblobsasutf8":
			case "treat blobs as utf8":
				return Keyword.TreatBlobsAsUTF8;
			case "default command timeout":
				return Keyword.DefaultCommandTimeout;
			case "treat tiny as boolean":
				return Keyword.TreatTinyAsBoolean;
			case "allow user variables":
				return Keyword.AllowUserVariables;
			case "interactive":
			case "interactive session":
				return Keyword.InteractiveSession;
			case "functions return string":
				return Keyword.FunctionsReturnString;
			}
			throw new ArgumentException(Resources.KeywordNotSupported, key);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001EA0C File Offset: 0x0001DA0C
		private object GetValue(Keyword kw)
		{
			switch (kw)
			{
			case Keyword.UserID:
				return this.UserID;
			case Keyword.Password:
				return this.Password;
			case Keyword.Server:
				return this.Server;
			case Keyword.Port:
				return this.Port;
			case Keyword.UseUsageAdvisor:
				return this.UseUsageAdvisor;
			case Keyword.CharacterSet:
				return this.CharacterSet;
			case Keyword.Compress:
				return this.UseCompression;
			case Keyword.PipeName:
				return this.PipeName;
			case Keyword.Logging:
				return this.Logging;
			case Keyword.OldSyntax:
				return this.UseOldSyntax;
			case Keyword.SharedMemoryName:
				return this.SharedMemoryName;
			case Keyword.AllowBatch:
				return this.AllowBatch;
			case Keyword.ConvertZeroDatetime:
				return this.ConvertZeroDateTime;
			case Keyword.PersistSecurityInfo:
				return this.PersistSecurityInfo;
			case Keyword.Database:
				return this.Database;
			case Keyword.ConnectionTimeout:
				return this.ConnectionTimeout;
			case Keyword.Pooling:
				return this.Pooling;
			case Keyword.MinimumPoolSize:
				return this.MinimumPoolSize;
			case Keyword.MaximumPoolSize:
				return this.MaximumPoolSize;
			case Keyword.ConnectionLifetime:
				return this.ConnectionLifeTime;
			case Keyword.DriverType:
				return this.DriverType;
			case Keyword.Protocol:
				return this.ConnectionProtocol;
			case Keyword.ConnectionReset:
				return this.ConnectionReset;
			case Keyword.AllowZeroDatetime:
				return this.AllowZeroDateTime;
			case Keyword.UsePerformanceMonitor:
				return this.UsePerformanceMonitor;
			case Keyword.ProcedureCacheSize:
				return this.ProcedureCacheSize;
			case Keyword.IgnorePrepare:
				return this.IgnorePrepare;
			case Keyword.UseSSL:
				return this.UseSSL;
			case Keyword.UseProcedureBodies:
				return this.UseProcedureBodies;
			case Keyword.AutoEnlist:
				return this.AutoEnlist;
			case Keyword.RespectBinaryFlags:
				return this.RespectBinaryFlags;
			case Keyword.TreatBlobsAsUTF8:
				return this.TreatBlobsAsUTF8;
			case Keyword.BlobAsUTF8IncludePattern:
				return this.blobAsUtf8IncludePattern;
			case Keyword.BlobAsUTF8ExcludePattern:
				return this.blobAsUtf8ExcludePattern;
			case Keyword.DefaultCommandTimeout:
				return this.defaultCommandTimeout;
			case Keyword.TreatTinyAsBoolean:
				return this.treatTinyAsBoolean;
			case Keyword.AllowUserVariables:
				return this.allowUserVariables;
			case Keyword.InteractiveSession:
				return this.interactiveSession;
			case Keyword.FunctionsReturnString:
				return this.functionsReturnString;
			default:
				return null;
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001EC6C File Offset: 0x0001DC6C
		private void SetValue(string keyword, object value)
		{
			if (value == null)
			{
				throw new ArgumentException(Resources.KeywordNoNull, keyword);
			}
			object obj;
			this.TryGetValue(keyword, out obj);
			Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
			this.SetValue(key, value);
			base[keyword] = value;
			if (key != Keyword.Password)
			{
				this.persistConnString.Replace(string.Concat(new object[]
				{
					keyword,
					"=",
					obj,
					";"
				}), "");
				this.persistConnString.AppendFormat(CultureInfo.InvariantCulture, "{0}={1};", new object[]
				{
					keyword,
					value
				});
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001ED0C File Offset: 0x0001DD0C
		private void SetValue(Keyword kw, object value)
		{
			switch (kw)
			{
			case Keyword.UserID:
				this.userId = (string)value;
				return;
			case Keyword.Password:
				this.password = (string)value;
				return;
			case Keyword.Server:
				this.server = (string)value;
				return;
			case Keyword.Port:
				this.port = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.UseUsageAdvisor:
				this.useUsageAdvisor = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.CharacterSet:
				this.charSet = (string)value;
				return;
			case Keyword.Compress:
				this.compress = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.PipeName:
				this.pipeName = (string)value;
				return;
			case Keyword.Logging:
				this.logging = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.OldSyntax:
				this.oldSyntax = MySqlConnectionStringBuilder.ConvertToBool(value);
				if (!this.clearing)
				{
					Logger.LogWarning("Use Old Syntax is now obsolete.  Please see documentation");
					return;
				}
				break;
			case Keyword.SharedMemoryName:
				this.sharedMemName = (string)value;
				return;
			case Keyword.AllowBatch:
				this.allowBatch = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.ConvertZeroDatetime:
				this.convertZeroDatetime = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.PersistSecurityInfo:
				this.persistSI = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.Database:
				this.database = (string)value;
				return;
			case Keyword.ConnectionTimeout:
				this.connectionTimeout = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.Pooling:
				this.pooling = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.MinimumPoolSize:
				this.minPoolSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.MaximumPoolSize:
				this.maxPoolSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.ConnectionLifetime:
				this.connectionLifetime = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.DriverType:
				this.driverType = MySqlConnectionStringBuilder.ConvertToDriverType(value);
				return;
			case Keyword.Protocol:
				this.protocol = MySqlConnectionStringBuilder.ConvertToProtocol(value);
				return;
			case Keyword.ConnectionReset:
				this.connectionReset = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.AllowZeroDatetime:
				this.allowZeroDatetime = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UsePerformanceMonitor:
				this.usePerfMon = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.ProcedureCacheSize:
				this.procCacheSize = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.IgnorePrepare:
				this.ignorePrepare = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UseSSL:
				this.useSSL = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.UseProcedureBodies:
				this.useProcedureBodies = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.AutoEnlist:
				this.autoEnlist = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.RespectBinaryFlags:
				this.respectBinaryFlags = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.TreatBlobsAsUTF8:
				this.treatBlobsAsUTF8 = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.BlobAsUTF8IncludePattern:
				this.blobAsUtf8IncludePattern = (string)value;
				return;
			case Keyword.BlobAsUTF8ExcludePattern:
				this.blobAsUtf8ExcludePattern = (string)value;
				return;
			case Keyword.DefaultCommandTimeout:
				this.defaultCommandTimeout = MySqlConnectionStringBuilder.ConvertToUInt(value);
				return;
			case Keyword.TreatTinyAsBoolean:
				this.treatTinyAsBoolean = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.AllowUserVariables:
				this.allowUserVariables = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.InteractiveSession:
				this.interactiveSession = MySqlConnectionStringBuilder.ConvertToBool(value);
				return;
			case Keyword.FunctionsReturnString:
				this.functionsReturnString = MySqlConnectionStringBuilder.ConvertToBool(value);
				break;
			default:
				return;
			}
		}

		// Token: 0x1700015C RID: 348
		public override object this[string keyword]
		{
			get
			{
				Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
				return this.GetValue(key);
			}
			set
			{
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				this.SetValue(keyword, value);
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001F004 File Offset: 0x0001E004
		protected override void GetProperties(Hashtable propertyDescriptors)
		{
			base.GetProperties(propertyDescriptors);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)propertyDescriptors["Connection Protocol"];
			Attribute[] array = new Attribute[propertyDescriptor.Attributes.Count];
			propertyDescriptor.Attributes.CopyTo(array, 0);
			ConnectionProtocolDescriptor value = new ConnectionProtocolDescriptor(propertyDescriptor.Name, array);
			propertyDescriptors["Connection Protocol"] = value;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001F060 File Offset: 0x0001E060
		public override bool Remove(string keyword)
		{
			Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
			this.SetValue(key, MySqlConnectionStringBuilder.defaultValues[key]);
			return base.Remove(keyword);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001F090 File Offset: 0x0001E090
		public override bool TryGetValue(string keyword, out object value)
		{
			try
			{
				Keyword key = MySqlConnectionStringBuilder.GetKey(keyword);
				value = this.GetValue(key);
				return true;
			}
			catch (ArgumentException)
			{
			}
			value = null;
			return false;
		}

		// Token: 0x04000313 RID: 787
		private static Dictionary<Keyword, object> defaultValues = new Dictionary<Keyword, object>();

		// Token: 0x04000314 RID: 788
		private string userId;

		// Token: 0x04000315 RID: 789
		private string password;

		// Token: 0x04000316 RID: 790
		private string server;

		// Token: 0x04000317 RID: 791
		private string database;

		// Token: 0x04000318 RID: 792
		private string sharedMemName;

		// Token: 0x04000319 RID: 793
		private string pipeName;

		// Token: 0x0400031A RID: 794
		private string charSet;

		// Token: 0x0400031B RID: 795
		private readonly string originalConnectionString;

		// Token: 0x0400031C RID: 796
		private readonly StringBuilder persistConnString;

		// Token: 0x0400031D RID: 797
		private uint port;

		// Token: 0x0400031E RID: 798
		private uint connectionTimeout;

		// Token: 0x0400031F RID: 799
		private uint minPoolSize;

		// Token: 0x04000320 RID: 800
		private uint maxPoolSize;

		// Token: 0x04000321 RID: 801
		private uint procCacheSize;

		// Token: 0x04000322 RID: 802
		private uint connectionLifetime;

		// Token: 0x04000323 RID: 803
		private MySqlConnectionProtocol protocol;

		// Token: 0x04000324 RID: 804
		private MySqlDriverType driverType;

		// Token: 0x04000325 RID: 805
		private bool compress;

		// Token: 0x04000326 RID: 806
		private bool connectionReset;

		// Token: 0x04000327 RID: 807
		private bool allowBatch;

		// Token: 0x04000328 RID: 808
		private bool logging;

		// Token: 0x04000329 RID: 809
		private bool oldSyntax;

		// Token: 0x0400032A RID: 810
		private bool persistSI;

		// Token: 0x0400032B RID: 811
		private bool usePerfMon;

		// Token: 0x0400032C RID: 812
		private bool pooling;

		// Token: 0x0400032D RID: 813
		private bool allowZeroDatetime;

		// Token: 0x0400032E RID: 814
		private bool convertZeroDatetime;

		// Token: 0x0400032F RID: 815
		private bool useUsageAdvisor;

		// Token: 0x04000330 RID: 816
		private bool useSSL;

		// Token: 0x04000331 RID: 817
		private bool ignorePrepare;

		// Token: 0x04000332 RID: 818
		private bool useProcedureBodies;

		// Token: 0x04000333 RID: 819
		private bool autoEnlist;

		// Token: 0x04000334 RID: 820
		private bool respectBinaryFlags;

		// Token: 0x04000335 RID: 821
		private bool treatBlobsAsUTF8;

		// Token: 0x04000336 RID: 822
		private string blobAsUtf8IncludePattern;

		// Token: 0x04000337 RID: 823
		private string blobAsUtf8ExcludePattern;

		// Token: 0x04000338 RID: 824
		private Regex blobAsUtf8ExcludeRegex;

		// Token: 0x04000339 RID: 825
		private Regex blobAsUtf8IncludeRegex;

		// Token: 0x0400033A RID: 826
		private uint defaultCommandTimeout;

		// Token: 0x0400033B RID: 827
		private bool treatTinyAsBoolean;

		// Token: 0x0400033C RID: 828
		private bool allowUserVariables;

		// Token: 0x0400033D RID: 829
		private bool clearing;

		// Token: 0x0400033E RID: 830
		private bool interactiveSession;

		// Token: 0x0400033F RID: 831
		private bool functionsReturnString;
	}
}
