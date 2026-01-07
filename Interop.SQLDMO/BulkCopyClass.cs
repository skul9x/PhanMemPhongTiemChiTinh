using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200009F RID: 159
	[Guid("10021C00-E260-11CF-AE68-00AA004A34D5")]
	[ComSourceInterfaces("SQLDMO.BulkCopySink\0\0")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class BulkCopyClass : _BulkCopy, BulkCopy, BulkCopySink_Event, _BulkCopy2
	{
		// Token: 0x060006B2 RID: 1714
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern BulkCopyClass();

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060006B3 RID: 1715
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060006B4 RID: 1716
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060006B5 RID: 1717
		// (set) Token: 0x060006B6 RID: 1718
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060006B7 RID: 1719
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060006B8 RID: 1720
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060006B9 RID: 1721
		// (set) Token: 0x060006BA RID: 1722
		[DispId(10)]
		public virtual extern string DataFilePath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060006BB RID: 1723
		// (set) Token: 0x060006BC RID: 1724
		[DispId(11)]
		public virtual extern string FormatFilePath { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060006BD RID: 1725
		// (set) Token: 0x060006BE RID: 1726
		[DispId(12)]
		public virtual extern string ErrorFilePath { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060006BF RID: 1727
		// (set) Token: 0x060006C0 RID: 1728
		[DispId(13)]
		public virtual extern string LogFilePath { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060006C1 RID: 1729
		// (set) Token: 0x060006C2 RID: 1730
		[DispId(14)]
		public virtual extern string ColumnDelimiter { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060006C3 RID: 1731
		// (set) Token: 0x060006C4 RID: 1732
		[DispId(15)]
		public virtual extern string RowDelimiter { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060006C5 RID: 1733
		// (set) Token: 0x060006C6 RID: 1734
		[DispId(16)]
		public virtual extern SQLDMO_DATAFILE_TYPE DataFileType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060006C7 RID: 1735
		// (set) Token: 0x060006C8 RID: 1736
		[DispId(17)]
		public virtual extern int FirstRow { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060006C9 RID: 1737
		// (set) Token: 0x060006CA RID: 1738
		[DispId(18)]
		public virtual extern int LastRow { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060006CB RID: 1739
		// (set) Token: 0x060006CC RID: 1740
		[DispId(19)]
		public virtual extern int MaximumErrorsBeforeAbort { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060006CD RID: 1741
		// (set) Token: 0x060006CE RID: 1742
		[DispId(20)]
		public virtual extern bool IncludeIdentityValues { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060006CF RID: 1743
		// (set) Token: 0x060006D0 RID: 1744
		[DispId(21)]
		public virtual extern int ImportRowsPerBatch { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060006D1 RID: 1745
		// (set) Token: 0x060006D2 RID: 1746
		[DispId(22)]
		public virtual extern bool UseBulkCopyOption { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060006D3 RID: 1747
		// (set) Token: 0x060006D4 RID: 1748
		[DispId(23)]
		public virtual extern bool SuspendIndexing { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060006D5 RID: 1749
		// (set) Token: 0x060006D6 RID: 1750
		[DispId(24)]
		public virtual extern bool TruncateLog { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060006D7 RID: 1751
		// (set) Token: 0x060006D8 RID: 1752
		[DispId(25)]
		public virtual extern bool UseExistingConnection { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006D9 RID: 1753
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060006DA RID: 1754
		// (set) Token: 0x060006DB RID: 1755
		[DispId(26)]
		public virtual extern bool Use6xCompatible { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060006DC RID: 1756
		[DispId(27)]
		public virtual extern int CodePage { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006DD RID: 1757
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060006DE RID: 1758
		// (set) Token: 0x060006DF RID: 1759
		[DispId(28)]
		public virtual extern bool UseServerSideBCP { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060006E0 RID: 1760
		// (set) Token: 0x060006E1 RID: 1761
		[DispId(29)]
		public virtual extern SQLDMO_SERVERBCP_DATAFILE_TYPE ServerBCPDataFileType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060006E2 RID: 1762
		// (set) Token: 0x060006E3 RID: 1763
		[DispId(30)]
		public virtual extern bool ServerBCPKeepIdentity { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060006E4 RID: 1764
		// (set) Token: 0x060006E5 RID: 1765
		[DispId(31)]
		public virtual extern bool ServerBCPKeepNulls { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060006E6 RID: 1766
		// (set) Token: 0x060006E7 RID: 1767
		[DispId(32)]
		public virtual extern bool ExportWideChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060006E8 RID: 1768
		public virtual extern Application _BulkCopy2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060006E9 RID: 1769
		public virtual extern _IVSQLDMOStdObject _BulkCopy2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060006EA RID: 1770
		// (set) Token: 0x060006EB RID: 1771
		public virtual extern int _BulkCopy2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060006EC RID: 1772
		public virtual extern SQLDMO_OBJECT_TYPE _BulkCopy2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060006ED RID: 1773
		public virtual extern Properties _BulkCopy2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060006EE RID: 1774
		// (set) Token: 0x060006EF RID: 1775
		public virtual extern string _BulkCopy2_DataFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060006F0 RID: 1776
		// (set) Token: 0x060006F1 RID: 1777
		public virtual extern string _BulkCopy2_FormatFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060006F2 RID: 1778
		// (set) Token: 0x060006F3 RID: 1779
		public virtual extern string _BulkCopy2_ErrorFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060006F4 RID: 1780
		// (set) Token: 0x060006F5 RID: 1781
		public virtual extern string _BulkCopy2_LogFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060006F6 RID: 1782
		// (set) Token: 0x060006F7 RID: 1783
		public virtual extern string _BulkCopy2_ColumnDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060006F8 RID: 1784
		// (set) Token: 0x060006F9 RID: 1785
		public virtual extern string _BulkCopy2_RowDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060006FA RID: 1786
		// (set) Token: 0x060006FB RID: 1787
		public virtual extern SQLDMO_DATAFILE_TYPE _BulkCopy2_DataFileType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060006FC RID: 1788
		// (set) Token: 0x060006FD RID: 1789
		public virtual extern int _BulkCopy2_FirstRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060006FE RID: 1790
		// (set) Token: 0x060006FF RID: 1791
		public virtual extern int _BulkCopy2_LastRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000700 RID: 1792
		// (set) Token: 0x06000701 RID: 1793
		public virtual extern int _BulkCopy2_MaximumErrorsBeforeAbort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000702 RID: 1794
		// (set) Token: 0x06000703 RID: 1795
		public virtual extern bool _BulkCopy2_IncludeIdentityValues { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000704 RID: 1796
		// (set) Token: 0x06000705 RID: 1797
		public virtual extern int _BulkCopy2_ImportRowsPerBatch { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000706 RID: 1798
		// (set) Token: 0x06000707 RID: 1799
		public virtual extern bool _BulkCopy2_UseBulkCopyOption { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000708 RID: 1800
		// (set) Token: 0x06000709 RID: 1801
		public virtual extern bool _BulkCopy2_SuspendIndexing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600070A RID: 1802
		// (set) Token: 0x0600070B RID: 1803
		public virtual extern bool _BulkCopy2_TruncateLog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600070C RID: 1804
		// (set) Token: 0x0600070D RID: 1805
		public virtual extern bool _BulkCopy2_UseExistingConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600070E RID: 1806
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _BulkCopy2_Abort();

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600070F RID: 1807
		// (set) Token: 0x06000710 RID: 1808
		public virtual extern bool _BulkCopy2_Use6xCompatible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000711 RID: 1809
		public virtual extern int _BulkCopy2_CodePage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000712 RID: 1810
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _BulkCopy2_SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000713 RID: 1811
		// (set) Token: 0x06000714 RID: 1812
		public virtual extern bool _BulkCopy2_UseServerSideBCP { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000715 RID: 1813
		// (set) Token: 0x06000716 RID: 1814
		public virtual extern SQLDMO_SERVERBCP_DATAFILE_TYPE _BulkCopy2_ServerBCPDataFileType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000717 RID: 1815
		// (set) Token: 0x06000718 RID: 1816
		public virtual extern bool _BulkCopy2_ServerBCPKeepIdentity { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		public virtual extern bool _BulkCopy2_ServerBCPKeepNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600071B RID: 1819
		// (set) Token: 0x0600071C RID: 1820
		public virtual extern bool _BulkCopy2_ExportWideChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600071D RID: 1821
		// (set) Token: 0x0600071E RID: 1822
		public virtual extern bool TableLock { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600071F RID: 1823
		// (remove) Token: 0x06000720 RID: 1824
		public virtual extern event BulkCopySink_RowsCopiedEventHandler RowsCopied;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000721 RID: 1825
		// (remove) Token: 0x06000722 RID: 1826
		public virtual extern event BulkCopySink_BatchImportedEventHandler BatchImported;
	}
}
