using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F7 RID: 247
	[TypeLibType(4288)]
	[Guid("10023516-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _FullTextCatalog2 : _FullTextCatalog
	{
		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000EB4 RID: 3764
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000EB5 RID: 3765
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000EB6 RID: 3766
		// (set) Token: 0x06000EB7 RID: 3767
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000EB8 RID: 3768
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000EB9 RID: 3769
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000EBA RID: 3770
		// (set) Token: 0x06000EBB RID: 3771
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000EBC RID: 3772
		// (set) Token: 0x06000EBD RID: 3773
		[DispId(10)]
		string RootPath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000EBE RID: 3774
		[DispId(11)]
		int ItemCount { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06000EBF RID: 3775
		[DispId(12)]
		SQLDMO_FULLTEXTSTATUS_TYPE PopulateStatus { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000EC0 RID: 3776
		[DispId(13)]
		int FullTextIndexSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000EC1 RID: 3777
		[DispId(14)]
		int UniqueKeyCount { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000EC2 RID: 3778
		[DispId(15)]
		string PopulateCompletionDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000EC3 RID: 3779
		[DispId(16)]
		int ErrorLogSize { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000EC4 RID: 3780
		[DispId(17)]
		bool HasFullTextIndexedTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EC5 RID: 3781
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000EC6 RID: 3782
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06000EC7 RID: 3783
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x06000EC8 RID: 3784
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();

		// Token: 0x06000EC9 RID: 3785
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000ECA RID: 3786
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebuild();

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000ECB RID: 3787
		[DispId(18)]
		int FullTextCatalogID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000ECC RID: 3788
		[DispId(19)]
		int PopulateCompletionAge { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000ECD RID: 3789
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
