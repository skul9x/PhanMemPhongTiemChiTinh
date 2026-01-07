using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C9 RID: 201
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10020B00-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class UserClass : _User, User, _User2
	{
		// Token: 0x06000AD7 RID: 2775
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern UserClass();

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000AD8 RID: 2776
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000AD9 RID: 2777
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000ADA RID: 2778
		// (set) Token: 0x06000ADB RID: 2779
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000ADC RID: 2780
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000ADD RID: 2781
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000ADE RID: 2782
		// (set) Token: 0x06000ADF RID: 2783
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000AE0 RID: 2784
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000AE1 RID: 2785
		// (set) Token: 0x06000AE2 RID: 2786
		[DispId(14)]
		public virtual extern string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000AE3 RID: 2787
		// (set) Token: 0x06000AE4 RID: 2788
		[DispId(15)]
		public virtual extern string Group { [DispId(15)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000AE5 RID: 2789
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000AE6 RID: 2790
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000AE7 RID: 2791
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000AE8 RID: 2792
		[DispId(102)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListAliases();

		// Token: 0x06000AE9 RID: 2793
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListOwnedObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06000AEA RID: 2794
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000AEB RID: 2795
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000AEC RID: 2796
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000AED RID: 2797
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000AEE RID: 2798
		// (set) Token: 0x06000AEF RID: 2799
		[DispId(17)]
		public virtual extern string Role { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000AF0 RID: 2800
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers();

		// Token: 0x06000AF1 RID: 2801
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseRole);

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000AF2 RID: 2802
		[DispId(18)]
		public virtual extern bool HasDBAccess { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000AF3 RID: 2803
		[DispId(111)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantNTUserDBAccess();

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000AF4 RID: 2804
		public virtual extern Application _User2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000AF5 RID: 2805
		public virtual extern _IVSQLDMOStdObject _User2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000AF6 RID: 2806
		// (set) Token: 0x06000AF7 RID: 2807
		public virtual extern int _User2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000AF8 RID: 2808
		public virtual extern SQLDMO_OBJECT_TYPE _User2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000AF9 RID: 2809
		public virtual extern Properties _User2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000AFA RID: 2810
		// (set) Token: 0x06000AFB RID: 2811
		public virtual extern string _User2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000AFC RID: 2812
		public virtual extern bool _User2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000AFD RID: 2813
		// (set) Token: 0x06000AFE RID: 2814
		public virtual extern string _User2_Login { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000AFF RID: 2815
		// (set) Token: 0x06000B00 RID: 2816
		public virtual extern string _User2_Group { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000B01 RID: 2817
		public virtual extern int _User2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B02 RID: 2818
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User2_AddAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000B03 RID: 2819
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User2_RemoveAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000B04 RID: 2820
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User2_ListAliases();

		// Token: 0x06000B05 RID: 2821
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User2_ListOwnedObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06000B06 RID: 2822
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User2_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000B07 RID: 2823
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User2_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000B08 RID: 2824
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User2_Remove();

		// Token: 0x06000B09 RID: 2825
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _User2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000B0A RID: 2826
		// (set) Token: 0x06000B0B RID: 2827
		public virtual extern string _User2_Role { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000B0C RID: 2828
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _User2_ListMembers();

		// Token: 0x06000B0D RID: 2829
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _User2_IsMember([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseRole);

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000B0E RID: 2830
		public virtual extern bool _User2_HasDBAccess { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B0F RID: 2831
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User2_GrantNTUserDBAccess();

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000B10 RID: 2832
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B11 RID: 2833
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ListObjectColumnPermissions();
	}
}
