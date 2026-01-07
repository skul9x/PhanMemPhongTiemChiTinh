using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000113 RID: 275
	[TypeLibType(4288)]
	[Guid("10021316-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Login2 : _Login
	{
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x060010FA RID: 4346
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x060010FB RID: 4347
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x060010FC RID: 4348
		// (set) Token: 0x060010FD RID: 4349
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x060010FE RID: 4350
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x060010FF RID: 4351
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001100 RID: 4352
		// (set) Token: 0x06001101 RID: 4353
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001102 RID: 4354
		[DispId(12)]
		bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001103 RID: 4355
		// (set) Token: 0x06001104 RID: 4356
		[DispId(15)]
		string Language { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001105 RID: 4357
		// (set) Token: 0x06001106 RID: 4358
		[DispId(16)]
		string Database { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001107 RID: 4359
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001108 RID: 4360
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06001109 RID: 4361
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x0600110A RID: 4362
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDatabaseMappings();

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x0600110B RID: 4363
		// (set) Token: 0x0600110C RID: 4364
		[DispId(20)]
		SQLDMO_LOGIN_TYPE Type { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x0600110D RID: 4365
		// (set) Token: 0x0600110E RID: 4366
		[DispId(21)]
		bool DenyNTLogin { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600110F RID: 4367
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMembers();

		// Token: 0x06001110 RID: 4368
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x06001111 RID: 4369
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06001112 RID: 4370
		[TypeLibFunc(64)]
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001113 RID: 4371
		[DispId(22)]
		string LanguageAlias { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001114 RID: 4372
		[DispId(23)]
		SQLDMO_NTACCESS_TYPE NTLoginAccessType { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001115 RID: 4373
		[DispId(24)]
		bool IsDeleted { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
