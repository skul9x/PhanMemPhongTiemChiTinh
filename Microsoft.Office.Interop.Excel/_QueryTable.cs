using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200028E RID: 654
	[Guid("00024428-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface _QueryTable
	{
		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x06003682 RID: 13954
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x06003683 RID: 13955
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x06003684 RID: 13956
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x06003685 RID: 13957
		// (set) Token: 0x06003686 RID: 13958
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x06003687 RID: 13959
		// (set) Token: 0x06003688 RID: 13960
		[DispId(1584)]
		bool FieldNames { [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x06003689 RID: 13961
		// (set) Token: 0x0600368A RID: 13962
		[DispId(1585)]
		bool RowNumbers { [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x0600368B RID: 13963
		// (set) Token: 0x0600368C RID: 13964
		[DispId(1586)]
		bool FillAdjacentFormulas { [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x0600368D RID: 13965
		// (set) Token: 0x0600368E RID: 13966
		[DispId(695)]
		bool HasAutoFormat { [TypeLibFunc(64)] [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x0600368F RID: 13967
		// (set) Token: 0x06003690 RID: 13968
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x06003691 RID: 13969
		[DispId(1587)]
		bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x06003692 RID: 13970
		[DispId(1588)]
		bool FetchedRowOverflow { [DispId(1588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x06003693 RID: 13971
		// (set) Token: 0x06003694 RID: 13972
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003695 RID: 13973
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x06003696 RID: 13974
		// (set) Token: 0x06003697 RID: 13975
		[DispId(1590)]
		XlCellInsertionMode RefreshStyle { [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x06003698 RID: 13976
		// (set) Token: 0x06003699 RID: 13977
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x0600369A RID: 13978
		// (set) Token: 0x0600369B RID: 13979
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x0600369C RID: 13980
		[DispId(681)]
		Range Destination { [DispId(681)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x0600369D RID: 13981
		// (set) Token: 0x0600369E RID: 13982
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001ABB RID: 6843
		// (get) Token: 0x0600369F RID: 13983
		// (set) Token: 0x060036A0 RID: 13984
		[DispId(1480)]
		object Sql { [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001ABC RID: 6844
		// (get) Token: 0x060036A1 RID: 13985
		// (set) Token: 0x060036A2 RID: 13986
		[DispId(1591)]
		string PostText { [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x060036A3 RID: 13987
		[DispId(1592)]
		Range ResultRange { [DispId(1592)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060036A4 RID: 13988
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060036A5 RID: 13989
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x060036A6 RID: 13990
		[DispId(1593)]
		Parameters Parameters { [DispId(1593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x060036A7 RID: 13991
		// (set) Token: 0x060036A8 RID: 13992
		[DispId(1165)]
		object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x060036A9 RID: 13993
		// (set) Token: 0x060036AA RID: 13994
		[DispId(692)]
		bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x060036AB RID: 13995
		// (set) Token: 0x060036AC RID: 13996
		[DispId(1594)]
		bool TablesOnlyFromHTML { [TypeLibFunc(64)] [DispId(1594)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1594)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x060036AD RID: 13997
		// (set) Token: 0x060036AE RID: 13998
		[DispId(1595)]
		bool EnableEditing { [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x060036AF RID: 13999
		// (set) Token: 0x060036B0 RID: 14000
		[DispId(1855)]
		int TextFilePlatform { [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x060036B1 RID: 14001
		// (set) Token: 0x060036B2 RID: 14002
		[DispId(1856)]
		int TextFileStartRow { [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x060036B3 RID: 14003
		// (set) Token: 0x060036B4 RID: 14004
		[DispId(1857)]
		XlTextParsingType TextFileParseType { [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x060036B5 RID: 14005
		// (set) Token: 0x060036B6 RID: 14006
		[DispId(1858)]
		XlTextQualifier TextFileTextQualifier { [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x060036B7 RID: 14007
		// (set) Token: 0x060036B8 RID: 14008
		[DispId(1859)]
		bool TextFileConsecutiveDelimiter { [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x060036B9 RID: 14009
		// (set) Token: 0x060036BA RID: 14010
		[DispId(1860)]
		bool TextFileTabDelimiter { [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x060036BB RID: 14011
		// (set) Token: 0x060036BC RID: 14012
		[DispId(1861)]
		bool TextFileSemicolonDelimiter { [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x060036BD RID: 14013
		// (set) Token: 0x060036BE RID: 14014
		[DispId(1862)]
		bool TextFileCommaDelimiter { [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x060036BF RID: 14015
		// (set) Token: 0x060036C0 RID: 14016
		[DispId(1863)]
		bool TextFileSpaceDelimiter { [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x060036C1 RID: 14017
		// (set) Token: 0x060036C2 RID: 14018
		[DispId(1864)]
		string TextFileOtherDelimiter { [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x060036C3 RID: 14019
		// (set) Token: 0x060036C4 RID: 14020
		[DispId(1865)]
		object TextFileColumnDataTypes { [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x060036C5 RID: 14021
		// (set) Token: 0x060036C6 RID: 14022
		[DispId(1866)]
		object TextFileFixedColumnWidths { [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x060036C7 RID: 14023
		// (set) Token: 0x060036C8 RID: 14024
		[DispId(1867)]
		bool PreserveColumnInfo { [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x060036C9 RID: 14025
		// (set) Token: 0x060036CA RID: 14026
		[DispId(1500)]
		bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x060036CB RID: 14027
		// (set) Token: 0x060036CC RID: 14028
		[DispId(1868)]
		bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x060036CD RID: 14029
		// (set) Token: 0x060036CE RID: 14030
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x060036CF RID: 14031
		// (set) Token: 0x060036D0 RID: 14032
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x060036D1 RID: 14033
		// (set) Token: 0x060036D2 RID: 14034
		[DispId(1869)]
		bool TextFilePromptOnRefresh { [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x060036D3 RID: 14035
		[DispId(1831)]
		XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x060036D4 RID: 14036
		// (set) Token: 0x060036D5 RID: 14037
		[DispId(1832)]
		bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x060036D6 RID: 14038
		// (set) Token: 0x060036D7 RID: 14039
		[DispId(1870)]
		string TextFileDecimalSeparator { [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x060036D8 RID: 14040
		// (set) Token: 0x060036D9 RID: 14041
		[DispId(1871)]
		string TextFileThousandsSeparator { [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x060036DA RID: 14042
		// (set) Token: 0x060036DB RID: 14043
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060036DC RID: 14044
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x060036DD RID: 14045
		// (set) Token: 0x060036DE RID: 14046
		[DispId(1872)]
		XlWebSelectionType WebSelectionType { [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x060036DF RID: 14047
		// (set) Token: 0x060036E0 RID: 14048
		[DispId(1873)]
		XlWebFormatting WebFormatting { [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x060036E1 RID: 14049
		// (set) Token: 0x060036E2 RID: 14050
		[DispId(1874)]
		string WebTables { [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x060036E3 RID: 14051
		// (set) Token: 0x060036E4 RID: 14052
		[DispId(1875)]
		bool WebPreFormattedTextToColumns { [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x060036E5 RID: 14053
		// (set) Token: 0x060036E6 RID: 14054
		[DispId(1876)]
		bool WebSingleBlockTextImport { [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ADF RID: 6879
		// (get) Token: 0x060036E7 RID: 14055
		// (set) Token: 0x060036E8 RID: 14056
		[DispId(1877)]
		bool WebDisableDateRecognition { [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AE0 RID: 6880
		// (get) Token: 0x060036E9 RID: 14057
		// (set) Token: 0x060036EA RID: 14058
		[DispId(1878)]
		bool WebConsecutiveDelimitersAsOne { [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x060036EB RID: 14059
		// (set) Token: 0x060036EC RID: 14060
		[DispId(2162)]
		bool WebDisableRedirections { [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x060036ED RID: 14061
		// (set) Token: 0x060036EE RID: 14062
		[DispId(2163)]
		object EditWebPage { [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001AE3 RID: 6883
		// (get) Token: 0x060036EF RID: 14063
		// (set) Token: 0x060036F0 RID: 14064
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AE4 RID: 6884
		// (get) Token: 0x060036F1 RID: 14065
		// (set) Token: 0x060036F2 RID: 14066
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x060036F3 RID: 14067
		// (set) Token: 0x060036F4 RID: 14068
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x060036F5 RID: 14069
		// (set) Token: 0x060036F6 RID: 14070
		[DispId(2164)]
		bool TextFileTrailingMinusNumbers { [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060036F7 RID: 14071
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x060036F8 RID: 14072
		[DispId(2257)]
		ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x060036F9 RID: 14073
		// (set) Token: 0x060036FA RID: 14074
		[DispId(2245)]
		XlTextVisualLayoutType TextFileVisualLayout { [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x060036FB RID: 14075
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [DispId(2544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x060036FC RID: 14076
		[DispId(880)]
		Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
