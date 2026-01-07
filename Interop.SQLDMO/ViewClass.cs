using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200009C RID: 156
	[Guid("10020700-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ViewClass : _View, View, _View2
	{
		// Token: 0x06000654 RID: 1620
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ViewClass();

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000655 RID: 1621
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000656 RID: 1622
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000657 RID: 1623
		// (set) Token: 0x06000658 RID: 1624
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000659 RID: 1625
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600065A RID: 1626
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600065B RID: 1627
		// (set) Token: 0x0600065C RID: 1628
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600065D RID: 1629
		// (set) Token: 0x0600065E RID: 1630
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600065F RID: 1631
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000660 RID: 1632
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000661 RID: 1633
		// (set) Token: 0x06000662 RID: 1634
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000663 RID: 1635
		[DispId(22)]
		public virtual extern bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000664 RID: 1636
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000665 RID: 1637
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000666 RID: 1638
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000667 RID: 1639
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000668 RID: 1640
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000669 RID: 1641
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x0600066A RID: 1642
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x0600066B RID: 1643
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumns();

		// Token: 0x0600066C RID: 1644
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x0600066D RID: 1645
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600066E RID: 1646
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600066F RID: 1647
		[DispId(23)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000670 RID: 1648
		[DispId(24)]
		public virtual extern bool AnsiNullsStatus { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000671 RID: 1649
		public virtual extern Application _View2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000672 RID: 1650
		public virtual extern _IVSQLDMOStdObject _View2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000673 RID: 1651
		// (set) Token: 0x06000674 RID: 1652
		public virtual extern int _View2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000675 RID: 1653
		public virtual extern SQLDMO_OBJECT_TYPE _View2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000676 RID: 1654
		public virtual extern Properties _View2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000677 RID: 1655
		// (set) Token: 0x06000678 RID: 1656
		public virtual extern string _View2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000679 RID: 1657
		// (set) Token: 0x0600067A RID: 1658
		public virtual extern string _View2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600067B RID: 1659
		public virtual extern string _View2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600067C RID: 1660
		public virtual extern int _View2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600067D RID: 1661
		// (set) Token: 0x0600067E RID: 1662
		public virtual extern string _View2_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600067F RID: 1663
		public virtual extern bool _View2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000680 RID: 1664
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View2_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000681 RID: 1665
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View2_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000682 RID: 1666
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View2_Remove();

		// Token: 0x06000683 RID: 1667
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _View2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000684 RID: 1668
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _View2_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000685 RID: 1669
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View2_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000686 RID: 1670
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View2_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000687 RID: 1671
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _View2_ListColumns();

		// Token: 0x06000688 RID: 1672
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int _View2_ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x06000689 RID: 1673
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View2_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600068A RID: 1674
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _View2_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600068B RID: 1675
		public virtual extern bool _View2_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600068C RID: 1676
		// (set) Token: 0x0600068D RID: 1677
		public virtual extern bool _View2_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600068E RID: 1678
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600068F RID: 1679
		public virtual extern Indexes Indexes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000690 RID: 1680
		public virtual extern _Index ClusteredIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000691 RID: 1681
		public virtual extern bool IsSchemaBound { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000692 RID: 1682
		public virtual extern Triggers Triggers { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000693 RID: 1683
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000694 RID: 1684
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListColumnPermissions();

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000695 RID: 1685
		public virtual extern bool Encrypted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
