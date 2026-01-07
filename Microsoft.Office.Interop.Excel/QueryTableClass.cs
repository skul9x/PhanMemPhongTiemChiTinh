using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000335 RID: 821
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.RefreshEvents\0\0")]
	[ClassInterface(0)]
	[Guid("59191DA1-EA47-11CE-A51F-00AA0061507F")]
	[TypeLibType(2)]
	[ComImport]
	public class QueryTableClass : _QueryTable, QueryTable, RefreshEvents_Event
	{
		// Token: 0x06004149 RID: 16713
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern QueryTableClass();

		// Token: 0x1700216A RID: 8554
		// (get) Token: 0x0600414A RID: 16714
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700216B RID: 8555
		// (get) Token: 0x0600414B RID: 16715
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700216C RID: 8556
		// (get) Token: 0x0600414C RID: 16716
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700216D RID: 8557
		// (get) Token: 0x0600414D RID: 16717
		// (set) Token: 0x0600414E RID: 16718
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700216E RID: 8558
		// (get) Token: 0x0600414F RID: 16719
		// (set) Token: 0x06004150 RID: 16720
		[DispId(1584)]
		public virtual extern bool FieldNames { [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700216F RID: 8559
		// (get) Token: 0x06004151 RID: 16721
		// (set) Token: 0x06004152 RID: 16722
		[DispId(1585)]
		public virtual extern bool RowNumbers { [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002170 RID: 8560
		// (get) Token: 0x06004153 RID: 16723
		// (set) Token: 0x06004154 RID: 16724
		[DispId(1586)]
		public virtual extern bool FillAdjacentFormulas { [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1586)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002171 RID: 8561
		// (get) Token: 0x06004155 RID: 16725
		// (set) Token: 0x06004156 RID: 16726
		[DispId(695)]
		public virtual extern bool HasAutoFormat { [DispId(695)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(695)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002172 RID: 8562
		// (get) Token: 0x06004157 RID: 16727
		// (set) Token: 0x06004158 RID: 16728
		[DispId(1479)]
		public virtual extern bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002173 RID: 8563
		// (get) Token: 0x06004159 RID: 16729
		[DispId(1587)]
		public virtual extern bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002174 RID: 8564
		// (get) Token: 0x0600415A RID: 16730
		[DispId(1588)]
		public virtual extern bool FetchedRowOverflow { [DispId(1588)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002175 RID: 8565
		// (get) Token: 0x0600415B RID: 16731
		// (set) Token: 0x0600415C RID: 16732
		[DispId(1427)]
		public virtual extern bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600415D RID: 16733
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void CancelRefresh();

		// Token: 0x17002176 RID: 8566
		// (get) Token: 0x0600415E RID: 16734
		// (set) Token: 0x0600415F RID: 16735
		[DispId(1590)]
		public virtual extern XlCellInsertionMode RefreshStyle { [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1590)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002177 RID: 8567
		// (get) Token: 0x06004160 RID: 16736
		// (set) Token: 0x06004161 RID: 16737
		[DispId(1477)]
		public virtual extern bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002178 RID: 8568
		// (get) Token: 0x06004162 RID: 16738
		// (set) Token: 0x06004163 RID: 16739
		[DispId(1481)]
		public virtual extern bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002179 RID: 8569
		// (get) Token: 0x06004164 RID: 16740
		[DispId(681)]
		public virtual extern Range Destination { [DispId(681)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700217A RID: 8570
		// (get) Token: 0x06004165 RID: 16741
		// (set) Token: 0x06004166 RID: 16742
		[DispId(1432)]
		public virtual extern object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700217B RID: 8571
		// (get) Token: 0x06004167 RID: 16743
		// (set) Token: 0x06004168 RID: 16744
		[DispId(1480)]
		public virtual extern object Sql { [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700217C RID: 8572
		// (get) Token: 0x06004169 RID: 16745
		// (set) Token: 0x0600416A RID: 16746
		[DispId(1591)]
		public virtual extern string PostText { [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700217D RID: 8573
		// (get) Token: 0x0600416B RID: 16747
		[DispId(1592)]
		public virtual extern Range ResultRange { [DispId(1592)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600416C RID: 16748
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x0600416D RID: 16749
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x1700217E RID: 8574
		// (get) Token: 0x0600416E RID: 16750
		[DispId(1593)]
		public virtual extern Parameters Parameters { [DispId(1593)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700217F RID: 8575
		// (get) Token: 0x0600416F RID: 16751
		// (set) Token: 0x06004170 RID: 16752
		[DispId(1165)]
		public virtual extern object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17002180 RID: 8576
		// (get) Token: 0x06004171 RID: 16753
		// (set) Token: 0x06004172 RID: 16754
		[DispId(692)]
		public virtual extern bool SaveData { [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002181 RID: 8577
		// (get) Token: 0x06004173 RID: 16755
		// (set) Token: 0x06004174 RID: 16756
		[DispId(1594)]
		public virtual extern bool TablesOnlyFromHTML { [DispId(1594)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1594)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002182 RID: 8578
		// (get) Token: 0x06004175 RID: 16757
		// (set) Token: 0x06004176 RID: 16758
		[DispId(1595)]
		public virtual extern bool EnableEditing { [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1595)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002183 RID: 8579
		// (get) Token: 0x06004177 RID: 16759
		// (set) Token: 0x06004178 RID: 16760
		[DispId(1855)]
		public virtual extern int TextFilePlatform { [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002184 RID: 8580
		// (get) Token: 0x06004179 RID: 16761
		// (set) Token: 0x0600417A RID: 16762
		[DispId(1856)]
		public virtual extern int TextFileStartRow { [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1856)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002185 RID: 8581
		// (get) Token: 0x0600417B RID: 16763
		// (set) Token: 0x0600417C RID: 16764
		[DispId(1857)]
		public virtual extern XlTextParsingType TextFileParseType { [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002186 RID: 8582
		// (get) Token: 0x0600417D RID: 16765
		// (set) Token: 0x0600417E RID: 16766
		[DispId(1858)]
		public virtual extern XlTextQualifier TextFileTextQualifier { [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002187 RID: 8583
		// (get) Token: 0x0600417F RID: 16767
		// (set) Token: 0x06004180 RID: 16768
		[DispId(1859)]
		public virtual extern bool TextFileConsecutiveDelimiter { [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002188 RID: 8584
		// (get) Token: 0x06004181 RID: 16769
		// (set) Token: 0x06004182 RID: 16770
		[DispId(1860)]
		public virtual extern bool TextFileTabDelimiter { [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002189 RID: 8585
		// (get) Token: 0x06004183 RID: 16771
		// (set) Token: 0x06004184 RID: 16772
		[DispId(1861)]
		public virtual extern bool TextFileSemicolonDelimiter { [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700218A RID: 8586
		// (get) Token: 0x06004185 RID: 16773
		// (set) Token: 0x06004186 RID: 16774
		[DispId(1862)]
		public virtual extern bool TextFileCommaDelimiter { [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700218B RID: 8587
		// (get) Token: 0x06004187 RID: 16775
		// (set) Token: 0x06004188 RID: 16776
		[DispId(1863)]
		public virtual extern bool TextFileSpaceDelimiter { [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1863)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700218C RID: 8588
		// (get) Token: 0x06004189 RID: 16777
		// (set) Token: 0x0600418A RID: 16778
		[DispId(1864)]
		public virtual extern string TextFileOtherDelimiter { [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1864)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700218D RID: 8589
		// (get) Token: 0x0600418B RID: 16779
		// (set) Token: 0x0600418C RID: 16780
		[DispId(1865)]
		public virtual extern object TextFileColumnDataTypes { [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1865)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700218E RID: 8590
		// (get) Token: 0x0600418D RID: 16781
		// (set) Token: 0x0600418E RID: 16782
		[DispId(1866)]
		public virtual extern object TextFileFixedColumnWidths { [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1866)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700218F RID: 8591
		// (get) Token: 0x0600418F RID: 16783
		// (set) Token: 0x06004190 RID: 16784
		[DispId(1867)]
		public virtual extern bool PreserveColumnInfo { [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1867)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002190 RID: 8592
		// (get) Token: 0x06004191 RID: 16785
		// (set) Token: 0x06004192 RID: 16786
		[DispId(1500)]
		public virtual extern bool PreserveFormatting { [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1500)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002191 RID: 8593
		// (get) Token: 0x06004193 RID: 16787
		// (set) Token: 0x06004194 RID: 16788
		[DispId(1868)]
		public virtual extern bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002192 RID: 8594
		// (get) Token: 0x06004195 RID: 16789
		// (set) Token: 0x06004196 RID: 16790
		[DispId(1829)]
		public virtual extern object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002193 RID: 8595
		// (get) Token: 0x06004197 RID: 16791
		// (set) Token: 0x06004198 RID: 16792
		[DispId(1830)]
		public virtual extern XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002194 RID: 8596
		// (get) Token: 0x06004199 RID: 16793
		// (set) Token: 0x0600419A RID: 16794
		[DispId(1869)]
		public virtual extern bool TextFilePromptOnRefresh { [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1869)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002195 RID: 8597
		// (get) Token: 0x0600419B RID: 16795
		[DispId(1831)]
		public virtual extern XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002196 RID: 8598
		// (get) Token: 0x0600419C RID: 16796
		// (set) Token: 0x0600419D RID: 16797
		[DispId(1832)]
		public virtual extern bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002197 RID: 8599
		// (get) Token: 0x0600419E RID: 16798
		// (set) Token: 0x0600419F RID: 16799
		[DispId(1870)]
		public virtual extern string TextFileDecimalSeparator { [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1870)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002198 RID: 8600
		// (get) Token: 0x060041A0 RID: 16800
		// (set) Token: 0x060041A1 RID: 16801
		[DispId(1871)]
		public virtual extern string TextFileThousandsSeparator { [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1871)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002199 RID: 8601
		// (get) Token: 0x060041A2 RID: 16802
		// (set) Token: 0x060041A3 RID: 16803
		[DispId(1833)]
		public virtual extern int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060041A4 RID: 16804
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void ResetTimer();

		// Token: 0x1700219A RID: 8602
		// (get) Token: 0x060041A5 RID: 16805
		// (set) Token: 0x060041A6 RID: 16806
		[DispId(1872)]
		public virtual extern XlWebSelectionType WebSelectionType { [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1872)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700219B RID: 8603
		// (get) Token: 0x060041A7 RID: 16807
		// (set) Token: 0x060041A8 RID: 16808
		[DispId(1873)]
		public virtual extern XlWebFormatting WebFormatting { [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1873)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700219C RID: 8604
		// (get) Token: 0x060041A9 RID: 16809
		// (set) Token: 0x060041AA RID: 16810
		[DispId(1874)]
		public virtual extern string WebTables { [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1874)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700219D RID: 8605
		// (get) Token: 0x060041AB RID: 16811
		// (set) Token: 0x060041AC RID: 16812
		[DispId(1875)]
		public virtual extern bool WebPreFormattedTextToColumns { [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1875)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700219E RID: 8606
		// (get) Token: 0x060041AD RID: 16813
		// (set) Token: 0x060041AE RID: 16814
		[DispId(1876)]
		public virtual extern bool WebSingleBlockTextImport { [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1876)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700219F RID: 8607
		// (get) Token: 0x060041AF RID: 16815
		// (set) Token: 0x060041B0 RID: 16816
		[DispId(1877)]
		public virtual extern bool WebDisableDateRecognition { [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1877)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021A0 RID: 8608
		// (get) Token: 0x060041B1 RID: 16817
		// (set) Token: 0x060041B2 RID: 16818
		[DispId(1878)]
		public virtual extern bool WebConsecutiveDelimitersAsOne { [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1878)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021A1 RID: 8609
		// (get) Token: 0x060041B3 RID: 16819
		// (set) Token: 0x060041B4 RID: 16820
		[DispId(2162)]
		public virtual extern bool WebDisableRedirections { [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021A2 RID: 8610
		// (get) Token: 0x060041B5 RID: 16821
		// (set) Token: 0x060041B6 RID: 16822
		[DispId(2163)]
		public virtual extern object EditWebPage { [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2163)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170021A3 RID: 8611
		// (get) Token: 0x060041B7 RID: 16823
		// (set) Token: 0x060041B8 RID: 16824
		[DispId(2079)]
		public virtual extern string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170021A4 RID: 8612
		// (get) Token: 0x060041B9 RID: 16825
		// (set) Token: 0x060041BA RID: 16826
		[DispId(2080)]
		public virtual extern string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170021A5 RID: 8613
		// (get) Token: 0x060041BB RID: 16827
		// (set) Token: 0x060041BC RID: 16828
		[DispId(2081)]
		public virtual extern XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021A6 RID: 8614
		// (get) Token: 0x060041BD RID: 16829
		// (set) Token: 0x060041BE RID: 16830
		[DispId(2164)]
		public virtual extern bool TextFileTrailingMinusNumbers { [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2164)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060041BF RID: 16831
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x170021A7 RID: 8615
		// (get) Token: 0x060041C0 RID: 16832
		[DispId(2257)]
		public virtual extern ListObject ListObject { [DispId(2257)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021A8 RID: 8616
		// (get) Token: 0x060041C1 RID: 16833
		// (set) Token: 0x060041C2 RID: 16834
		[DispId(2245)]
		public virtual extern XlTextVisualLayoutType TextFileVisualLayout { [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2245)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021A9 RID: 8617
		// (get) Token: 0x060041C3 RID: 16835
		[DispId(2544)]
		public virtual extern WorkbookConnection WorkbookConnection { [DispId(2544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021AA RID: 8618
		// (get) Token: 0x060041C4 RID: 16836
		[DispId(880)]
		public virtual extern Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060041C5 RID: 16837
		// (remove) Token: 0x060041C6 RID: 16838
		public virtual extern event RefreshEvents_BeforeRefreshEventHandler BeforeRefresh;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060041C7 RID: 16839
		// (remove) Token: 0x060041C8 RID: 16840
		public virtual extern event RefreshEvents_AfterRefreshEventHandler AfterRefresh;
	}
}
