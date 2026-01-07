using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001CB RID: 459
	[ClassInterface(0)]
	[Guid("100207C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class View2Class : _View2, View2, _View
	{
		// Token: 0x06002665 RID: 9829
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern View2Class();

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06002666 RID: 9830
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06002667 RID: 9831
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x06002668 RID: 9832
		// (set) Token: 0x06002669 RID: 9833
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x0600266A RID: 9834
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600266B RID: 9835
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x0600266C RID: 9836
		// (set) Token: 0x0600266D RID: 9837
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x0600266E RID: 9838
		// (set) Token: 0x0600266F RID: 9839
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06002670 RID: 9840
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x06002671 RID: 9841
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x06002672 RID: 9842
		// (set) Token: 0x06002673 RID: 9843
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x06002674 RID: 9844
		[DispId(22)]
		public virtual extern bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002675 RID: 9845
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06002676 RID: 9846
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06002677 RID: 9847
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002678 RID: 9848
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002679 RID: 9849
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600267A RID: 9850
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x0600267B RID: 9851
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x0600267C RID: 9852
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumns();

		// Token: 0x0600267D RID: 9853
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x0600267E RID: 9854
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600267F RID: 9855
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06002680 RID: 9856
		[DispId(23)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06002681 RID: 9857
		// (set) Token: 0x06002682 RID: 9858
		[DispId(24)]
		public virtual extern bool AnsiNullsStatus { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002683 RID: 9859
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06002684 RID: 9860
		[DispId(25)]
		public virtual extern Indexes Indexes { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06002685 RID: 9861
		[DispId(26)]
		public virtual extern _Index ClusteredIndex { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06002686 RID: 9862
		[DispId(27)]
		public virtual extern bool IsSchemaBound { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06002687 RID: 9863
		[DispId(28)]
		public virtual extern Triggers Triggers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06002688 RID: 9864
		[DispId(30)]
		public virtual extern bool IsDeleted { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002689 RID: 9865
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumnPermissions();

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x0600268A RID: 9866
		[DispId(31)]
		public virtual extern bool Encrypted { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x0600268B RID: 9867
		public virtual extern Application _View_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x0600268C RID: 9868
		public virtual extern _IVSQLDMOStdObject _View_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x0600268D RID: 9869
		// (set) Token: 0x0600268E RID: 9870
		public virtual extern int _View_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x0600268F RID: 9871
		public virtual extern SQLDMO_OBJECT_TYPE _View_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06002690 RID: 9872
		public virtual extern Properties _View_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06002691 RID: 9873
		// (set) Token: 0x06002692 RID: 9874
		public virtual extern string _View_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06002693 RID: 9875
		// (set) Token: 0x06002694 RID: 9876
		public virtual extern string _View_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06002695 RID: 9877
		public virtual extern string _View_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06002696 RID: 9878
		public virtual extern int _View_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06002697 RID: 9879
		// (set) Token: 0x06002698 RID: 9880
		public virtual extern string _View_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06002699 RID: 9881
		public virtual extern bool _View_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600269A RID: 9882
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x0600269B RID: 9883
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x0600269C RID: 9884
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View_Remove();

		// Token: 0x0600269D RID: 9885
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _View_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600269E RID: 9886
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _View_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600269F RID: 9887
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060026A0 RID: 9888
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060026A1 RID: 9889
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View_ListColumns();

		// Token: 0x060026A2 RID: 9890
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _View_ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060026A3 RID: 9891
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060026A4 RID: 9892
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x060026A5 RID: 9893
		public virtual extern bool _View_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x060026A6 RID: 9894
		public virtual extern bool _View_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
