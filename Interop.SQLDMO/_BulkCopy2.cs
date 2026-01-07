using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A5 RID: 165
	[Guid("10021C16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _BulkCopy2 : _BulkCopy
	{
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000760 RID: 1888
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000761 RID: 1889
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000762 RID: 1890
		// (set) Token: 0x06000763 RID: 1891
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000764 RID: 1892
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000765 RID: 1893
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000766 RID: 1894
		// (set) Token: 0x06000767 RID: 1895
		[DispId(10)]
		string DataFilePath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000768 RID: 1896
		// (set) Token: 0x06000769 RID: 1897
		[DispId(11)]
		string FormatFilePath { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600076A RID: 1898
		// (set) Token: 0x0600076B RID: 1899
		[DispId(12)]
		string ErrorFilePath { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600076C RID: 1900
		// (set) Token: 0x0600076D RID: 1901
		[DispId(13)]
		string LogFilePath { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600076E RID: 1902
		// (set) Token: 0x0600076F RID: 1903
		[DispId(14)]
		string ColumnDelimiter { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000770 RID: 1904
		// (set) Token: 0x06000771 RID: 1905
		[DispId(15)]
		string RowDelimiter { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000772 RID: 1906
		// (set) Token: 0x06000773 RID: 1907
		[DispId(16)]
		SQLDMO_DATAFILE_TYPE DataFileType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000774 RID: 1908
		// (set) Token: 0x06000775 RID: 1909
		[DispId(17)]
		int FirstRow { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000776 RID: 1910
		// (set) Token: 0x06000777 RID: 1911
		[DispId(18)]
		int LastRow { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000778 RID: 1912
		// (set) Token: 0x06000779 RID: 1913
		[DispId(19)]
		int MaximumErrorsBeforeAbort { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600077A RID: 1914
		// (set) Token: 0x0600077B RID: 1915
		[DispId(20)]
		bool IncludeIdentityValues { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600077C RID: 1916
		// (set) Token: 0x0600077D RID: 1917
		[DispId(21)]
		int ImportRowsPerBatch { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600077E RID: 1918
		// (set) Token: 0x0600077F RID: 1919
		[DispId(22)]
		bool UseBulkCopyOption { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000780 RID: 1920
		// (set) Token: 0x06000781 RID: 1921
		[DispId(23)]
		bool SuspendIndexing { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000782 RID: 1922
		// (set) Token: 0x06000783 RID: 1923
		[DispId(24)]
		bool TruncateLog { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000784 RID: 1924
		// (set) Token: 0x06000785 RID: 1925
		[DispId(25)]
		bool UseExistingConnection { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000786 RID: 1926
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000787 RID: 1927
		// (set) Token: 0x06000788 RID: 1928
		[DispId(26)]
		bool Use6xCompatible { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000789 RID: 1929
		[DispId(27)]
		int CodePage { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600078A RID: 1930
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600078B RID: 1931
		// (set) Token: 0x0600078C RID: 1932
		[DispId(28)]
		bool UseServerSideBCP { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600078D RID: 1933
		// (set) Token: 0x0600078E RID: 1934
		[DispId(29)]
		SQLDMO_SERVERBCP_DATAFILE_TYPE ServerBCPDataFileType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600078F RID: 1935
		// (set) Token: 0x06000790 RID: 1936
		[DispId(30)]
		bool ServerBCPKeepIdentity { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000791 RID: 1937
		// (set) Token: 0x06000792 RID: 1938
		[DispId(31)]
		bool ServerBCPKeepNulls { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000793 RID: 1939
		// (set) Token: 0x06000794 RID: 1940
		[DispId(32)]
		bool ExportWideChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000795 RID: 1941
		// (set) Token: 0x06000796 RID: 1942
		[DispId(33)]
		bool TableLock { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
