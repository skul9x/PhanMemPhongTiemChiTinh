using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001DB RID: 475
	[ClassInterface(0)]
	[Guid("100213C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class Login2Class : _Login2, Login2, _Login
	{
		// Token: 0x06002849 RID: 10313
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Login2Class();

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600284A RID: 10314
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600284B RID: 10315
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x0600284C RID: 10316
		// (set) Token: 0x0600284D RID: 10317
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x0600284E RID: 10318
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x0600284F RID: 10319
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06002850 RID: 10320
		// (set) Token: 0x06002851 RID: 10321
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06002852 RID: 10322
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06002853 RID: 10323
		// (set) Token: 0x06002854 RID: 10324
		[DispId(15)]
		public virtual extern string Language { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06002855 RID: 10325
		// (set) Token: 0x06002856 RID: 10326
		[DispId(16)]
		public virtual extern string Database { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002857 RID: 10327
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002858 RID: 10328
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002859 RID: 10329
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x0600285A RID: 10330
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDatabaseMappings();

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600285B RID: 10331
		// (set) Token: 0x0600285C RID: 10332
		[DispId(20)]
		public virtual extern SQLDMO_LOGIN_TYPE Type { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x0600285D RID: 10333
		// (set) Token: 0x0600285E RID: 10334
		[DispId(21)]
		public virtual extern bool DenyNTLogin { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600285F RID: 10335
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers();

		// Token: 0x06002860 RID: 10336
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x06002861 RID: 10337
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x06002862 RID: 10338
		[DispId(109)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06002863 RID: 10339
		[DispId(22)]
		public virtual extern string LanguageAlias { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06002864 RID: 10340
		[DispId(23)]
		public virtual extern SQLDMO_NTACCESS_TYPE NTLoginAccessType { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06002865 RID: 10341
		[DispId(24)]
		public virtual extern bool IsDeleted { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06002866 RID: 10342
		public virtual extern Application _Login_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06002867 RID: 10343
		public virtual extern _IVSQLDMOStdObject _Login_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06002868 RID: 10344
		// (set) Token: 0x06002869 RID: 10345
		public virtual extern int _Login_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600286A RID: 10346
		public virtual extern SQLDMO_OBJECT_TYPE _Login_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x0600286B RID: 10347
		public virtual extern Properties _Login_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x0600286C RID: 10348
		// (set) Token: 0x0600286D RID: 10349
		public virtual extern string _Login_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x0600286E RID: 10350
		public virtual extern bool _Login_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x0600286F RID: 10351
		// (set) Token: 0x06002870 RID: 10352
		public virtual extern string _Login_Language { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x06002871 RID: 10353
		// (set) Token: 0x06002872 RID: 10354
		public virtual extern string _Login_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002873 RID: 10355
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Login_Remove();

		// Token: 0x06002874 RID: 10356
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002875 RID: 10357
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Login_SetPassword([MarshalAs(UnmanagedType.BStr)] [In] string OldPassword, [MarshalAs(UnmanagedType.BStr)] [In] string NewPassword);

		// Token: 0x06002876 RID: 10358
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Login_EnumDatabaseMappings();

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x06002877 RID: 10359
		// (set) Token: 0x06002878 RID: 10360
		public virtual extern SQLDMO_LOGIN_TYPE _Login_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x06002879 RID: 10361
		// (set) Token: 0x0600287A RID: 10362
		public virtual extern bool _Login_DenyNTLogin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600287B RID: 10363
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Login_ListMembers();

		// Token: 0x0600287C RID: 10364
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _Login_IsMember([MarshalAs(UnmanagedType.BStr)] [In] string ServerRole);

		// Token: 0x0600287D RID: 10365
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login_GetUserName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x0600287E RID: 10366
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Login_GetAliasName([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseName);

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x0600287F RID: 10367
		public virtual extern string _Login_LanguageAlias { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06002880 RID: 10368
		public virtual extern SQLDMO_NTACCESS_TYPE _Login_NTLoginAccessType { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
