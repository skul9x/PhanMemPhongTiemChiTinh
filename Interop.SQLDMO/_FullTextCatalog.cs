using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F6 RID: 246
	[TypeLibType(4288)]
	[Guid("10023506-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _FullTextCatalog : _IVSQLDMOStdObject
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06000E9B RID: 3739
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06000E9C RID: 3740
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000E9D RID: 3741
		// (set) Token: 0x06000E9E RID: 3742
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000E9F RID: 3743
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000EA0 RID: 3744
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000EA1 RID: 3745
		// (set) Token: 0x06000EA2 RID: 3746
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000EA3 RID: 3747
		// (set) Token: 0x06000EA4 RID: 3748
		[DispId(10)]
		string RootPath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06000EA5 RID: 3749
		[DispId(11)]
		int ItemCount { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06000EA6 RID: 3750
		[DispId(12)]
		SQLDMO_FULLTEXTSTATUS_TYPE PopulateStatus { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06000EA7 RID: 3751
		[DispId(13)]
		int FullTextIndexSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06000EA8 RID: 3752
		[DispId(14)]
		int UniqueKeyCount { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06000EA9 RID: 3753
		[DispId(15)]
		string PopulateCompletionDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06000EAA RID: 3754
		[DispId(16)]
		int ErrorLogSize { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06000EAB RID: 3755
		[DispId(17)]
		bool HasFullTextIndexedTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EAC RID: 3756
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000EAD RID: 3757
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06000EAE RID: 3758
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x06000EAF RID: 3759
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x06000EB0 RID: 3760
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000EB1 RID: 3761
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebuild();

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000EB2 RID: 3762
		[DispId(18)]
		int FullTextCatalogID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000EB3 RID: 3763
		[DispId(19)]
		int PopulateCompletionAge { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
