using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000110 RID: 272
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10021300-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class LoginClass : _Login, Login, _Login2
	{
		// Token: 0x060010A7 RID: 4263
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LoginClass();

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060010A8 RID: 4264
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060010A9 RID: 4265
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060010AA RID: 4266
		// (set) Token: 0x060010AB RID: 4267
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060010AC RID: 4268
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060010AD RID: 4269
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060010AE RID: 4270
		// (set) Token: 0x060010AF RID: 4271
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060010B0 RID: 4272
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060010B1 RID: 4273
		// (set) Token: 0x060010B2 RID: 4274
		[DispId(15)]
		public virtual extern string Language { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060010B3 RID: 4275
		// (set) Token: 0x060010B4 RID: 4276
		[DispId(16)]
		public virtual extern string Database { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060010B5 RID: 4277
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060010B6 RID: 4278
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060010B7 RID: 4279
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x060010B8 RID: 4280
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDatabaseMappings();

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060010B9 RID: 4281
		// (set) Token: 0x060010BA RID: 4282
		[DispId(20)]
		public virtual extern SQLDMO_LOGIN_TYPE Type { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060010BB RID: 4283
		// (set) Token: 0x060010BC RID: 4284
		[DispId(21)]
		public virtual extern bool DenyNTLogin { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060010BD RID: 4285
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers();

		// Token: 0x060010BE RID: 4286
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x060010BF RID: 4287
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x060010C0 RID: 4288
		[TypeLibFunc(64)]
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060010C1 RID: 4289
		[DispId(22)]
		public virtual extern string LanguageAlias { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060010C2 RID: 4290
		[DispId(23)]
		public virtual extern SQLDMO_NTACCESS_TYPE NTLoginAccessType { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060010C3 RID: 4291
		public virtual extern Application _Login2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060010C4 RID: 4292
		public virtual extern _IVSQLDMOStdObject _Login2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060010C5 RID: 4293
		// (set) Token: 0x060010C6 RID: 4294
		public virtual extern int _Login2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060010C7 RID: 4295
		public virtual extern SQLDMO_OBJECT_TYPE _Login2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060010C8 RID: 4296
		public virtual extern Properties _Login2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060010C9 RID: 4297
		// (set) Token: 0x060010CA RID: 4298
		public virtual extern string _Login2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060010CB RID: 4299
		public virtual extern bool _Login2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060010CC RID: 4300
		// (set) Token: 0x060010CD RID: 4301
		public virtual extern string _Login2_Language { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060010CE RID: 4302
		// (set) Token: 0x060010CF RID: 4303
		public virtual extern string _Login2_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060010D0 RID: 4304
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Login2_Remove();

		// Token: 0x060010D1 RID: 4305
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060010D2 RID: 4306
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Login2_SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x060010D3 RID: 4307
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Login2_EnumDatabaseMappings();

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060010D4 RID: 4308
		// (set) Token: 0x060010D5 RID: 4309
		public virtual extern SQLDMO_LOGIN_TYPE _Login2_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060010D6 RID: 4310
		// (set) Token: 0x060010D7 RID: 4311
		public virtual extern bool _Login2_DenyNTLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060010D8 RID: 4312
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Login2_ListMembers();

		// Token: 0x060010D9 RID: 4313
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Login2_IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x060010DA RID: 4314
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login2_GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x060010DB RID: 4315
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login2_GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060010DC RID: 4316
		public virtual extern string _Login2_LanguageAlias { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060010DD RID: 4317
		public virtual extern SQLDMO_NTACCESS_TYPE _Login2_NTLoginAccessType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060010DE RID: 4318
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
