using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000079 RID: 121
	[Guid("10020200-E260-11CF-AE68-00AA004A34D5")]
	[ComSourceInterfaces("SQLDMO.ServerSink\0\0")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[DefaultMember("Databases")]
	[ComImport]
	public class SQLServerClass : _SQLServer, SQLServer, ServerSink_Event, _SQLServer2
	{
		// Token: 0x06000051 RID: 81
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern SQLServerClass();

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000052 RID: 82
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000053 RID: 83
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000054 RID: 84
		// (set) Token: 0x06000055 RID: 85
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000056 RID: 86
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000057 RID: 87
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000058 RID: 88
		[DispId(0)]
		[IndexerName("Databases")]
		public virtual extern Databases Databases { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000059 RID: 89
		// (set) Token: 0x0600005A RID: 90
		[DispId(12)]
		public virtual extern string Password { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600005B RID: 91
		// (set) Token: 0x0600005C RID: 92
		[DispId(13)]
		public virtual extern string Name { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600005D RID: 93
		// (set) Token: 0x0600005E RID: 94
		[DispId(14)]
		public virtual extern string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600005F RID: 95
		[DispId(15)]
		public virtual extern string VersionString { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000060 RID: 96
		[DispId(16)]
		public virtual extern BackupDevices BackupDevices { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000061 RID: 97
		[DispId(17)]
		public virtual extern int VersionMajor { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000062 RID: 98
		[DispId(18)]
		public virtual extern int VersionMinor { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000063 RID: 99
		// (set) Token: 0x06000064 RID: 100
		[DispId(19)]
		public virtual extern string CommandTerminator { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000065 RID: 101
		[DispId(20)]
		public virtual extern string TrueName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000066 RID: 102
		[DispId(21)]
		public virtual extern int ConnectionID { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000067 RID: 103
		[DispId(22)]
		public virtual extern string TrueLogin { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000068 RID: 104
		[DispId(26)]
		public virtual extern IntegratedSecurity IntegratedSecurity { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000069 RID: 105
		[DispId(27)]
		public virtual extern Languages Languages { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600006A RID: 106
		[DispId(28)]
		public virtual extern RemoteServers RemoteServers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600006B RID: 107
		[DispId(29)]
		public virtual extern Logins Logins { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600006C RID: 108
		[DispId(30)]
		public virtual extern SQLDMO_SRVUSERPROFILE_TYPE UserProfile { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600006D RID: 109
		[DispId(31)]
		public virtual extern int MaxNumericPrecision { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600006E RID: 110
		[DispId(32)]
		public virtual extern int NextDeviceNumber { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600006F RID: 111
		// (set) Token: 0x06000070 RID: 112
		[DispId(33)]
		public virtual extern int QueryTimeout { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000071 RID: 113
		// (set) Token: 0x06000072 RID: 114
		[DispId(34)]
		public virtual extern int LoginTimeout { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000073 RID: 115
		// (set) Token: 0x06000074 RID: 116
		[DispId(35)]
		public virtual extern int NetPacketSize { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000075 RID: 117
		// (set) Token: 0x06000076 RID: 118
		[DispId(36)]
		public virtual extern string HostName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000077 RID: 119
		// (set) Token: 0x06000078 RID: 120
		[DispId(37)]
		public virtual extern string ApplicationName { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000079 RID: 121
		// (set) Token: 0x0600007A RID: 122
		[DispId(38)]
		public virtual extern bool LoginSecure { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600007B RID: 123
		[DispId(39)]
		public virtual extern int ProcessID { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600007C RID: 124
		[DispId(40)]
		public virtual extern SQLDMO_SVCSTATUS_TYPE Status { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600007D RID: 125
		[DispId(43)]
		public virtual extern Registry Registry { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600007E RID: 126
		[DispId(44)]
		public virtual extern Configuration Configuration { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600007F RID: 127
		[DispId(45)]
		public virtual extern JobServer JobServer { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000080 RID: 128
		[DispId(46)]
		public virtual extern string ProcessInputBuffer { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000081 RID: 129
		[DispId(47)]
		public virtual extern string ProcessOutputBuffer { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000082 RID: 130
		// (set) Token: 0x06000083 RID: 131
		[DispId(49)]
		public virtual extern string Language { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000084 RID: 132
		// (set) Token: 0x06000085 RID: 133
		[DispId(50)]
		public virtual extern bool AutoReConnect { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000086 RID: 134
		// (set) Token: 0x06000087 RID: 135
		[DispId(51)]
		public virtual extern int StatusInfoRefetchInterval { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000088 RID: 136
		[DispId(52)]
		public virtual extern bool SaLogin { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000089 RID: 137
		// (set) Token: 0x0600008A RID: 138
		[DispId(57)]
		public virtual extern bool AnsiNulls { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600008B RID: 139
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600008C RID: 140
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close();

		// Token: 0x0600008D RID: 141
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisConnect();

		// Token: 0x0600008E RID: 142
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KillProcess([In] int lProcessID);

		// Token: 0x0600008F RID: 143
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000090 RID: 144
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReConnect();

		// Token: 0x06000091 RID: 145
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x06000092 RID: 146
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06000093 RID: 147
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x06000094 RID: 148
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06000095 RID: 149
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000096 RID: 150
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListStartupProcedures();

		// Token: 0x06000097 RID: 151
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06000098 RID: 152
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x06000099 RID: 153
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x0600009A RID: 154
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x0600009B RID: 155
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x0600009C RID: 156
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x0600009D RID: 157
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumErrorLogs();

		// Token: 0x0600009E RID: 158
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x0600009F RID: 159
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x060000A0 RID: 160
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumServerAttributes();

		// Token: 0x060000A1 RID: 161
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x060000A2 RID: 162
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x060000A3 RID: 163
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060000A4 RID: 164
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x060000A5 RID: 165
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x060000A6 RID: 166
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Pause();

		// Token: 0x060000A7 RID: 167
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Continue();

		// Token: 0x060000A8 RID: 168
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x060000A9 RID: 169
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x060000AA RID: 170
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000AB RID: 171
		[DispId(53)]
		public virtual extern string NetName { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060000AC RID: 172
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060000AD RID: 173
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLoginMappings();

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000AE RID: 174
		[DispId(54)]
		public virtual extern _Replication Replication { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000AF RID: 175
		// (set) Token: 0x060000B0 RID: 176
		[DispId(55)]
		public virtual extern bool EnableBcp { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000B1 RID: 177
		// (set) Token: 0x060000B2 RID: 178
		[DispId(56)]
		public virtual extern int BlockingTimeout { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000B3 RID: 179
		[DispId(58)]
		public virtual extern ServerRoles ServerRoles { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000B4 RID: 180
		[DispId(59)]
		public virtual extern bool Isdbcreator { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000B5 RID: 181
		[DispId(60)]
		public virtual extern bool Isdiskadmin { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000B6 RID: 182
		[DispId(61)]
		public virtual extern bool Isprocessadmin { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000B7 RID: 183
		[DispId(62)]
		public virtual extern bool Issecurityadmin { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000B8 RID: 184
		[DispId(63)]
		public virtual extern bool Isserveradmin { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000B9 RID: 185
		[DispId(64)]
		public virtual extern bool Issetupadmin { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000BA RID: 186
		[DispId(65)]
		public virtual extern bool Issysadmin { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000BB RID: 187
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x060000BC RID: 188
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x060000BD RID: 189
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x060000BE RID: 190
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x060000BF RID: 191
		[DispId(146)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x060000C0 RID: 192
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x060000C1 RID: 193
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000C2 RID: 194
		// (set) Token: 0x060000C3 RID: 195
		[DispId(66)]
		public virtual extern bool QuotedIdentifier { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000C4 RID: 196
		[DispId(67)]
		public virtual extern LinkedServers LinkedServers { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000071 RID: 113
		// (set) Token: 0x060000C5 RID: 197
		[DispId(68)]
		public virtual extern int CodePageOverride { [TypeLibFunc(64)] [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000C6 RID: 198
		[DispId(69)]
		public virtual extern FullTextService FullTextService { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000C7 RID: 199
		// (set) Token: 0x060000C8 RID: 200
		[DispId(70)]
		public virtual extern bool ODBCPrefix { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000C9 RID: 201
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Stop();

		// Token: 0x060000CA RID: 202
		[DispId(152)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SQL_VER PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060000CB RID: 203
		[DispId(153)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_PACKAGE_TYPE IsPackage();

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000CC RID: 204
		// (set) Token: 0x060000CD RID: 205
		[DispId(71)]
		public virtual extern bool RegionalSetting { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000CE RID: 206
		[DispId(72)]
		public virtual extern int CodePage { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000CF RID: 207
		[DispId(154)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x060000D0 RID: 208
		[DispId(155)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000D1 RID: 209
		[DispId(73)]
		public virtual extern string ServerTime { [DispId(73)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000D2 RID: 210
		// (set) Token: 0x060000D3 RID: 211
		[DispId(74)]
		public virtual extern bool TranslateChar { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000D4 RID: 212
		public virtual extern Application _SQLServer2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000D5 RID: 213
		public virtual extern _IVSQLDMOStdObject _SQLServer2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000D6 RID: 214
		// (set) Token: 0x060000D7 RID: 215
		public virtual extern int _SQLServer2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000D8 RID: 216
		public virtual extern SQLDMO_OBJECT_TYPE _SQLServer2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000D9 RID: 217
		public virtual extern Properties _SQLServer2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000DA RID: 218
		public virtual extern Databases _SQLServer2_Databases { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000DB RID: 219
		// (set) Token: 0x060000DC RID: 220
		public virtual extern string _SQLServer2_Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000DD RID: 221
		// (set) Token: 0x060000DE RID: 222
		public virtual extern string _SQLServer2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000DF RID: 223
		// (set) Token: 0x060000E0 RID: 224
		public virtual extern string _SQLServer2_Login { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000E1 RID: 225
		public virtual extern string _SQLServer2_VersionString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000E2 RID: 226
		public virtual extern BackupDevices _SQLServer2_BackupDevices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060000E3 RID: 227
		public virtual extern int _SQLServer2_VersionMajor { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000E4 RID: 228
		public virtual extern int _SQLServer2_VersionMinor { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000E5 RID: 229
		// (set) Token: 0x060000E6 RID: 230
		public virtual extern string _SQLServer2_CommandTerminator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000E7 RID: 231
		public virtual extern string _SQLServer2_TrueName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000E8 RID: 232
		public virtual extern int _SQLServer2_ConnectionID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000E9 RID: 233
		public virtual extern string _SQLServer2_TrueLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000EA RID: 234
		public virtual extern IntegratedSecurity _SQLServer2_IntegratedSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000EB RID: 235
		public virtual extern Languages _SQLServer2_Languages { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060000EC RID: 236
		public virtual extern RemoteServers _SQLServer2_RemoteServers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060000ED RID: 237
		public virtual extern Logins _SQLServer2_Logins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060000EE RID: 238
		public virtual extern SQLDMO_SRVUSERPROFILE_TYPE _SQLServer2_UserProfile { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060000EF RID: 239
		public virtual extern int _SQLServer2_MaxNumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060000F0 RID: 240
		public virtual extern int _SQLServer2_NextDeviceNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060000F1 RID: 241
		// (set) Token: 0x060000F2 RID: 242
		public virtual extern int _SQLServer2_QueryTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060000F3 RID: 243
		// (set) Token: 0x060000F4 RID: 244
		public virtual extern int _SQLServer2_LoginTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060000F5 RID: 245
		// (set) Token: 0x060000F6 RID: 246
		public virtual extern int _SQLServer2_NetPacketSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060000F7 RID: 247
		// (set) Token: 0x060000F8 RID: 248
		public virtual extern string _SQLServer2_HostName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060000F9 RID: 249
		// (set) Token: 0x060000FA RID: 250
		public virtual extern string _SQLServer2_ApplicationName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060000FB RID: 251
		// (set) Token: 0x060000FC RID: 252
		public virtual extern bool _SQLServer2_LoginSecure { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060000FD RID: 253
		public virtual extern int _SQLServer2_ProcessID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060000FE RID: 254
		public virtual extern SQLDMO_SVCSTATUS_TYPE _SQLServer2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060000FF RID: 255
		public virtual extern Registry _SQLServer2_Registry { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000100 RID: 256
		public virtual extern Configuration _SQLServer2_Configuration { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000101 RID: 257
		public virtual extern JobServer _SQLServer2_JobServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000102 RID: 258
		public virtual extern string _SQLServer2_ProcessInputBuffer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000103 RID: 259
		public virtual extern string _SQLServer2_ProcessOutputBuffer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000104 RID: 260
		// (set) Token: 0x06000105 RID: 261
		public virtual extern string _SQLServer2_Language { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000106 RID: 262
		// (set) Token: 0x06000107 RID: 263
		public virtual extern bool _SQLServer2_AutoReConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000108 RID: 264
		// (set) Token: 0x06000109 RID: 265
		public virtual extern int _SQLServer2_StatusInfoRefetchInterval { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600010A RID: 266
		public virtual extern bool _SQLServer2_SaLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600010B RID: 267
		// (set) Token: 0x0600010C RID: 268
		public virtual extern bool _SQLServer2_AnsiNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600010D RID: 269
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Connect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600010E RID: 270
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Close();

		// Token: 0x0600010F RID: 271
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_DisConnect();

		// Token: 0x06000110 RID: 272
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_KillProcess([In] int lProcessID);

		// Token: 0x06000111 RID: 273
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] SQLDMO_EXEC_TYPE ExecType = SQLDMO_EXEC_TYPE.SQLDMOExec_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000112 RID: 274
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_ReConnect();

		// Token: 0x06000113 RID: 275
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Shutdown([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x06000114 RID: 276
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Start([In] bool StartMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Server, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x06000115 RID: 277
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_UnloadODSDLL([MarshalAs(UnmanagedType.BStr)] [In] string DLLName);

		// Token: 0x06000116 RID: 278
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_KillDatabase([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06000117 RID: 279
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000118 RID: 280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _SQLServer2_ListStartupProcedures();

		// Token: 0x06000119 RID: 281
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_BeginTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x0600011A RID: 282
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_CommitTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionName);

		// Token: 0x0600011B RID: 283
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_SaveTransaction([MarshalAs(UnmanagedType.BStr)] [In] string SavepointName);

		// Token: 0x0600011C RID: 284
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_RollbackTransaction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TransactionOrSavepointName);

		// Token: 0x0600011D RID: 285
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_CommandShellImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x0600011E RID: 286
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_ReadErrorLog([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LogNumber);

		// Token: 0x0600011F RID: 287
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumErrorLogs();

		// Token: 0x06000120 RID: 288
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumAvailableMedia([In] SQLDMO_MEDIA_TYPE MediaType = SQLDMO_MEDIA_TYPE.SQLDMOMedia_All);

		// Token: 0x06000121 RID: 289
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumDirectories([MarshalAs(UnmanagedType.BStr)] [In] string PathName);

		// Token: 0x06000122 RID: 290
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumServerAttributes();

		// Token: 0x06000123 RID: 291
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumVersionInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Prefixes);

		// Token: 0x06000124 RID: 292
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumLocks([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByID);

		// Token: 0x06000125 RID: 293
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_CommandShellWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x06000126 RID: 294
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_ReadBackupHeader([MarshalAs(UnmanagedType.Interface)] [In] _Restore LoadSpec);

		// Token: 0x06000127 RID: 295
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumProcesses([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WhoByNameOrID);

		// Token: 0x06000128 RID: 296
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Pause();

		// Token: 0x06000129 RID: 297
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Continue();

		// Token: 0x0600012A RID: 298
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer2_VerifyConnection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReconnectIfDead);

		// Token: 0x0600012B RID: 299
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer2_IsOS([In] SQLDMO_OS_TYPE lType);

		// Token: 0x0600012C RID: 300
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_AddStartParameter([MarshalAs(UnmanagedType.BStr)] [In] string NewParam);

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600012D RID: 301
		public virtual extern string _SQLServer2_NetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600012E RID: 302
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x0600012F RID: 303
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumLoginMappings();

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000130 RID: 304
		public virtual extern _Replication _SQLServer2_Replication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000131 RID: 305
		// (set) Token: 0x06000132 RID: 306
		public virtual extern bool _SQLServer2_EnableBcp { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000133 RID: 307
		// (set) Token: 0x06000134 RID: 308
		public virtual extern int _SQLServer2_BlockingTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000135 RID: 309
		public virtual extern ServerRoles _SQLServer2_ServerRoles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000136 RID: 310
		public virtual extern bool _SQLServer2_Isdbcreator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000137 RID: 311
		public virtual extern bool _SQLServer2_Isdiskadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000138 RID: 312
		public virtual extern bool _SQLServer2_Isprocessadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000139 RID: 313
		public virtual extern bool _SQLServer2_Issecurityadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600013A RID: 314
		public virtual extern bool _SQLServer2_Isserveradmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600013B RID: 315
		public virtual extern bool _SQLServer2_Issetupadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600013C RID: 316
		public virtual extern bool _SQLServer2_Issysadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600013D RID: 317
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumNTDomainGroups([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Domain);

		// Token: 0x0600013E RID: 318
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _SQLServer2_EnumAccountInfo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Account, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ListAll);

		// Token: 0x0600013F RID: 319
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _SQLServer2_ListMembers([In] SQLDMO_ROLE_TYPE Type);

		// Token: 0x06000140 RID: 320
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer2_IsLogin([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x06000141 RID: 321
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Abort();

		// Token: 0x06000142 RID: 322
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer2_DetachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [In] [Optional] bool bCheck);

		// Token: 0x06000143 RID: 323
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer2_AttachDB([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFiles);

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000144 RID: 324
		// (set) Token: 0x06000145 RID: 325
		public virtual extern bool _SQLServer2_QuotedIdentifier { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000146 RID: 326
		public virtual extern LinkedServers _SQLServer2_LinkedServers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B0 RID: 176
		// (set) Token: 0x06000147 RID: 327
		public virtual extern int _SQLServer2_CodePageOverride { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000148 RID: 328
		public virtual extern FullTextService _SQLServer2_FullTextService { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000149 RID: 329
		// (set) Token: 0x0600014A RID: 330
		public virtual extern bool _SQLServer2_ODBCPrefix { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600014B RID: 331
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SQLServer2_Stop();

		// Token: 0x0600014C RID: 332
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SQL_VER _SQLServer2_PingSQLServerVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Login, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600014D RID: 333
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_PACKAGE_TYPE _SQLServer2_IsPackage();

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600014E RID: 334
		// (set) Token: 0x0600014F RID: 335
		public virtual extern bool _SQLServer2_RegionalSetting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000150 RID: 336
		public virtual extern int _SQLServer2_CodePage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000151 RID: 337
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _SQLServer2_AttachDBWithSingleFile([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x06000152 RID: 338
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _SQLServer2_IsNTGroupMember([MarshalAs(UnmanagedType.BStr)] [In] string NTGroup, [MarshalAs(UnmanagedType.BStr)] [In] string NTUser);

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000153 RID: 339
		public virtual extern string _SQLServer2_ServerTime { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000154 RID: 340
		// (set) Token: 0x06000155 RID: 341
		public virtual extern bool _SQLServer2_TranslateChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000156 RID: 342
		// (set) Token: 0x06000157 RID: 343
		public virtual extern bool AutoStart { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000158 RID: 344
		public virtual extern string StartupAccount { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000159 RID: 345
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsDetachedPrimaryFile([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x0600015A RID: 346
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListDetachedDBFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x0600015B RID: 347
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults DetachedDBInfo([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x0600015C RID: 348
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListCompatibilityLevels();

		// Token: 0x0600015D RID: 349
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListCollations();

		// Token: 0x0600015E RID: 350
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListDetachedLogFiles([MarshalAs(UnmanagedType.BStr)] [In] string MDFName);

		// Token: 0x0600015F RID: 351
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern SQLDMO_SECURITY_TYPE ServerLoginMode([MarshalAs(UnmanagedType.BStr)] [In] string ServerName);

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000160 RID: 352
		public virtual extern string InstanceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000161 RID: 353
		public virtual extern string ServiceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000162 RID: 354
		public virtual extern int PID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000163 RID: 355
		public virtual extern bool IsClustered { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000164 RID: 356
		public virtual extern string Collation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000165 RID: 357
		public virtual extern bool IsFullTextInstalled { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000166 RID: 358
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool AttachDBWithSingleFile2([MarshalAs(UnmanagedType.BStr)] [In] string DBName, [MarshalAs(UnmanagedType.BStr)] [In] string DataFile);

		// Token: 0x06000167 RID: 359
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListInstalledInstances([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ServerName);

		// Token: 0x06000168 RID: 360
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06000169 RID: 361
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCollations();

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600016A RID: 362
		public virtual extern string ProductLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600016B RID: 363
		public virtual extern bool Isbulkadmin { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600016C RID: 364
		// (remove) Token: 0x0600016D RID: 365
		public virtual extern event ServerSink_QueryTimeoutEventHandler ServerSink_Event_QueryTimeout;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600016E RID: 366
		// (remove) Token: 0x0600016F RID: 367
		public virtual extern event ServerSink_ServerMessageEventHandler ServerMessage;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000170 RID: 368
		// (remove) Token: 0x06000171 RID: 369
		public virtual extern event ServerSink_ConnectionBrokenEventHandler ConnectionBroken;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000172 RID: 370
		// (remove) Token: 0x06000173 RID: 371
		public virtual extern event ServerSink_RemoteLoginFailedEventHandler RemoteLoginFailed;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000174 RID: 372
		// (remove) Token: 0x06000175 RID: 373
		public virtual extern event ServerSink_CommandSentEventHandler CommandSent;
	}
}
