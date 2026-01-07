using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000107 RID: 263
	[Guid("10021500-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class RemoteServerClass : _RemoteServer, RemoteServer, _RemoteServer2
	{
		// Token: 0x0600101F RID: 4127
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RemoteServerClass();

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001020 RID: 4128
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001021 RID: 4129
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001022 RID: 4130
		// (set) Token: 0x06001023 RID: 4131
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001024 RID: 4132
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001025 RID: 4133
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001026 RID: 4134
		// (set) Token: 0x06001027 RID: 4135
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001028 RID: 4136
		[DispId(14)]
		public virtual extern int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001029 RID: 4137
		// (set) Token: 0x0600102A RID: 4138
		[DispId(15)]
		public virtual extern string NetName { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600102B RID: 4139
		[DispId(17)]
		public virtual extern RemoteLogins RemoteLogins { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600102C RID: 4140
		[DispId(19)]
		public virtual extern SQLDMO_SRVOPTION_TYPE Options { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x0600102D RID: 4141
		[DispId(20)]
		public virtual extern int TopologyX { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600102E RID: 4142
		[DispId(21)]
		public virtual extern int TopologyY { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600102F RID: 4143
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001030 RID: 4144
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06001031 RID: 4145
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06001032 RID: 4146
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x06001033 RID: 4147
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetTopologyXY([In] int X, [In] int Y);

		// Token: 0x06001034 RID: 4148
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001035 RID: 4149
		public virtual extern Application _RemoteServer2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001036 RID: 4150
		public virtual extern _IVSQLDMOStdObject _RemoteServer2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001037 RID: 4151
		// (set) Token: 0x06001038 RID: 4152
		public virtual extern int _RemoteServer2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001039 RID: 4153
		public virtual extern SQLDMO_OBJECT_TYPE _RemoteServer2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600103A RID: 4154
		public virtual extern Properties _RemoteServer2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x0600103B RID: 4155
		// (set) Token: 0x0600103C RID: 4156
		public virtual extern string _RemoteServer2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600103D RID: 4157
		public virtual extern int _RemoteServer2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600103E RID: 4158
		// (set) Token: 0x0600103F RID: 4159
		public virtual extern string _RemoteServer2_NetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001040 RID: 4160
		public virtual extern RemoteLogins _RemoteServer2_RemoteLogins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001041 RID: 4161
		public virtual extern SQLDMO_SRVOPTION_TYPE _RemoteServer2_Options { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001042 RID: 4162
		public virtual extern int _RemoteServer2_TopologyX { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001043 RID: 4163
		public virtual extern int _RemoteServer2_TopologyY { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001044 RID: 4164
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer2_Remove();

		// Token: 0x06001045 RID: 4165
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer2_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06001046 RID: 4166
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _RemoteServer2_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06001047 RID: 4167
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer2_SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x06001048 RID: 4168
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer2_SetTopologyXY([In] int X, [In] int Y);

		// Token: 0x06001049 RID: 4169
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _RemoteServer2_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x0600104A RID: 4170
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);
	}
}
