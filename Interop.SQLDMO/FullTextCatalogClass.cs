using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F4 RID: 244
	[ClassInterface(0)]
	[Guid("10023500-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class FullTextCatalogClass : _FullTextCatalog, FullTextCatalog, _FullTextCatalog2
	{
		// Token: 0x06000E67 RID: 3687
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FullTextCatalogClass();

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000E68 RID: 3688
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000E69 RID: 3689
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000E6A RID: 3690
		// (set) Token: 0x06000E6B RID: 3691
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000E6C RID: 3692
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000E6D RID: 3693
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000E6E RID: 3694
		// (set) Token: 0x06000E6F RID: 3695
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000E70 RID: 3696
		// (set) Token: 0x06000E71 RID: 3697
		[DispId(10)]
		public virtual extern string RootPath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000E72 RID: 3698
		[DispId(11)]
		public virtual extern int ItemCount { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06000E73 RID: 3699
		[DispId(12)]
		public virtual extern SQLDMO_FULLTEXTSTATUS_TYPE PopulateStatus { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06000E74 RID: 3700
		[DispId(13)]
		public virtual extern int FullTextIndexSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06000E75 RID: 3701
		[DispId(14)]
		public virtual extern int UniqueKeyCount { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000E76 RID: 3702
		[DispId(15)]
		public virtual extern string PopulateCompletionDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000E77 RID: 3703
		[DispId(16)]
		public virtual extern int ErrorLogSize { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000E78 RID: 3704
		[DispId(17)]
		public virtual extern bool HasFullTextIndexedTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E79 RID: 3705
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000E7A RID: 3706
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06000E7B RID: 3707
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Stop();

		// Token: 0x06000E7C RID: 3708
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x06000E7D RID: 3709
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E7E RID: 3710
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Rebuild();

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000E7F RID: 3711
		[DispId(18)]
		public virtual extern int FullTextCatalogID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000E80 RID: 3712
		[DispId(19)]
		public virtual extern int PopulateCompletionAge { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000E81 RID: 3713
		public virtual extern Application _FullTextCatalog2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000E82 RID: 3714
		public virtual extern _IVSQLDMOStdObject _FullTextCatalog2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000E83 RID: 3715
		// (set) Token: 0x06000E84 RID: 3716
		public virtual extern int _FullTextCatalog2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000E85 RID: 3717
		public virtual extern SQLDMO_OBJECT_TYPE _FullTextCatalog2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000E86 RID: 3718
		public virtual extern Properties _FullTextCatalog2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000E87 RID: 3719
		// (set) Token: 0x06000E88 RID: 3720
		public virtual extern string _FullTextCatalog2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000E89 RID: 3721
		// (set) Token: 0x06000E8A RID: 3722
		public virtual extern string _FullTextCatalog2_RootPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000E8B RID: 3723
		public virtual extern int _FullTextCatalog2_ItemCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000E8C RID: 3724
		public virtual extern SQLDMO_FULLTEXTSTATUS_TYPE _FullTextCatalog2_PopulateStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000E8D RID: 3725
		public virtual extern int _FullTextCatalog2_FullTextIndexSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000E8E RID: 3726
		public virtual extern int _FullTextCatalog2_UniqueKeyCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000E8F RID: 3727
		public virtual extern string _FullTextCatalog2_PopulateCompletionDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000E90 RID: 3728
		public virtual extern int _FullTextCatalog2_ErrorLogSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000E91 RID: 3729
		public virtual extern bool _FullTextCatalog2_HasFullTextIndexedTables { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E92 RID: 3730
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog2_Remove();

		// Token: 0x06000E93 RID: 3731
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog2_Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06000E94 RID: 3732
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog2_Stop();

		// Token: 0x06000E95 RID: 3733
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FullTextCatalog2_GenerateSQL();

		// Token: 0x06000E96 RID: 3734
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FullTextCatalog2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E97 RID: 3735
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog2_Rebuild();

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000E98 RID: 3736
		public virtual extern int _FullTextCatalog2_FullTextCatalogID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06000E99 RID: 3737
		public virtual extern int _FullTextCatalog2_PopulateCompletionAge { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E9A RID: 3738
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();
	}
}
