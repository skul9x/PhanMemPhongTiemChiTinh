using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000CB RID: 203
	[TypeLibType(4288)]
	[Guid("10020B06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _User : _IVSQLDMOStdObject
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000B12 RID: 2834
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000B13 RID: 2835
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000B14 RID: 2836
		// (set) Token: 0x06000B15 RID: 2837
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000B16 RID: 2838
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000B17 RID: 2839
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000B18 RID: 2840
		// (set) Token: 0x06000B19 RID: 2841
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000B1A RID: 2842
		[DispId(12)]
		bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000B1B RID: 2843
		// (set) Token: 0x06000B1C RID: 2844
		[DispId(14)]
		string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000B1D RID: 2845
		// (set) Token: 0x06000B1E RID: 2846
		[DispId(15)]
		string Group { [DispId(15)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000B1F RID: 2847
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B20 RID: 2848
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000B21 RID: 2849
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x06000B22 RID: 2850
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListAliases();

		// Token: 0x06000B23 RID: 2851
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListOwnedObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x06000B24 RID: 2852
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000B25 RID: 2853
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000B26 RID: 2854
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000B27 RID: 2855
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000B28 RID: 2856
		// (set) Token: 0x06000B29 RID: 2857
		[DispId(17)]
		string Role { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000B2A RID: 2858
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMembers();

		// Token: 0x06000B2B RID: 2859
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseRole);

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000B2C RID: 2860
		[DispId(18)]
		bool HasDBAccess { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B2D RID: 2861
		[DispId(111)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GrantNTUserDBAccess();
	}
}
