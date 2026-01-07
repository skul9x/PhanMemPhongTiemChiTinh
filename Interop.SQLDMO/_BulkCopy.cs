using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A4 RID: 164
	[Guid("10021C06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _BulkCopy : _IVSQLDMOStdObject
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600072B RID: 1835
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600072C RID: 1836
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600072D RID: 1837
		// (set) Token: 0x0600072E RID: 1838
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600072F RID: 1839
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000730 RID: 1840
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000731 RID: 1841
		// (set) Token: 0x06000732 RID: 1842
		[DispId(10)]
		string DataFilePath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000733 RID: 1843
		// (set) Token: 0x06000734 RID: 1844
		[DispId(11)]
		string FormatFilePath { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000735 RID: 1845
		// (set) Token: 0x06000736 RID: 1846
		[DispId(12)]
		string ErrorFilePath { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000737 RID: 1847
		// (set) Token: 0x06000738 RID: 1848
		[DispId(13)]
		string LogFilePath { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000739 RID: 1849
		// (set) Token: 0x0600073A RID: 1850
		[DispId(14)]
		string ColumnDelimiter { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600073B RID: 1851
		// (set) Token: 0x0600073C RID: 1852
		[DispId(15)]
		string RowDelimiter { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600073D RID: 1853
		// (set) Token: 0x0600073E RID: 1854
		[DispId(16)]
		SQLDMO_DATAFILE_TYPE DataFileType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600073F RID: 1855
		// (set) Token: 0x06000740 RID: 1856
		[DispId(17)]
		int FirstRow { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000741 RID: 1857
		// (set) Token: 0x06000742 RID: 1858
		[DispId(18)]
		int LastRow { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000743 RID: 1859
		// (set) Token: 0x06000744 RID: 1860
		[DispId(19)]
		int MaximumErrorsBeforeAbort { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000745 RID: 1861
		// (set) Token: 0x06000746 RID: 1862
		[DispId(20)]
		bool IncludeIdentityValues { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000747 RID: 1863
		// (set) Token: 0x06000748 RID: 1864
		[DispId(21)]
		int ImportRowsPerBatch { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000749 RID: 1865
		// (set) Token: 0x0600074A RID: 1866
		[DispId(22)]
		bool UseBulkCopyOption { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600074B RID: 1867
		// (set) Token: 0x0600074C RID: 1868
		[DispId(23)]
		bool SuspendIndexing { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600074D RID: 1869
		// (set) Token: 0x0600074E RID: 1870
		[DispId(24)]
		bool TruncateLog { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600074F RID: 1871
		// (set) Token: 0x06000750 RID: 1872
		[DispId(25)]
		bool UseExistingConnection { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000751 RID: 1873
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000752 RID: 1874
		// (set) Token: 0x06000753 RID: 1875
		[DispId(26)]
		bool Use6xCompatible { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000754 RID: 1876
		[DispId(27)]
		int CodePage { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000755 RID: 1877
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000756 RID: 1878
		// (set) Token: 0x06000757 RID: 1879
		[DispId(28)]
		bool UseServerSideBCP { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000758 RID: 1880
		// (set) Token: 0x06000759 RID: 1881
		[DispId(29)]
		SQLDMO_SERVERBCP_DATAFILE_TYPE ServerBCPDataFileType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600075A RID: 1882
		// (set) Token: 0x0600075B RID: 1883
		[DispId(30)]
		bool ServerBCPKeepIdentity { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600075C RID: 1884
		// (set) Token: 0x0600075D RID: 1885
		[DispId(31)]
		bool ServerBCPKeepNulls { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600075E RID: 1886
		// (set) Token: 0x0600075F RID: 1887
		[DispId(32)]
		bool ExportWideChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
