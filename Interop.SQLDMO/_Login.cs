using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000112 RID: 274
	[TypeLibType(4288)]
	[Guid("10021306-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Login : _IVSQLDMOStdObject
	{
		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060010DF RID: 4319
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x060010E0 RID: 4320
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060010E1 RID: 4321
		// (set) Token: 0x060010E2 RID: 4322
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060010E3 RID: 4323
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060010E4 RID: 4324
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x060010E5 RID: 4325
		// (set) Token: 0x060010E6 RID: 4326
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x060010E7 RID: 4327
		[DispId(12)]
		bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x060010E8 RID: 4328
		// (set) Token: 0x060010E9 RID: 4329
		[DispId(15)]
		string Language { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060010EA RID: 4330
		// (set) Token: 0x060010EB RID: 4331
		[DispId(16)]
		string Database { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060010EC RID: 4332
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060010ED RID: 4333
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060010EE RID: 4334
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x060010EF RID: 4335
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDatabaseMappings();

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060010F0 RID: 4336
		// (set) Token: 0x060010F1 RID: 4337
		[DispId(20)]
		SQLDMO_LOGIN_TYPE Type { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x060010F2 RID: 4338
		// (set) Token: 0x060010F3 RID: 4339
		[DispId(21)]
		bool DenyNTLogin { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060010F4 RID: 4340
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMembers();

		// Token: 0x060010F5 RID: 4341
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x060010F6 RID: 4342
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x060010F7 RID: 4343
		[TypeLibFunc(64)]
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x060010F8 RID: 4344
		[DispId(22)]
		string LanguageAlias { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x060010F9 RID: 4345
		[DispId(23)]
		SQLDMO_NTACCESS_TYPE NTLoginAccessType { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
