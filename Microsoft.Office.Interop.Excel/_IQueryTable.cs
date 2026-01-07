using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000172 RID: 370
	[Guid("00024428-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface _IQueryTable
	{
		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600185F RID: 6239
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001860 RID: 6240
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001861 RID: 6241
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001862 RID: 6242
		// (set) Token: 0x06001863 RID: 6243
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001864 RID: 6244
		// (set) Token: 0x06001865 RID: 6245
		[DispId(1584)]
		bool FieldNames { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001866 RID: 6246
		// (set) Token: 0x06001867 RID: 6247
		[DispId(1585)]
		bool RowNumbers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06001868 RID: 6248
		// (set) Token: 0x06001869 RID: 6249
		[DispId(1586)]
		bool FillAdjacentFormulas { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600186A RID: 6250
		// (set) Token: 0x0600186B RID: 6251
		[DispId(695)]
		bool HasAutoFormat { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600186C RID: 6252
		// (set) Token: 0x0600186D RID: 6253
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600186E RID: 6254
		[DispId(1587)]
		bool Refreshing { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x0600186F RID: 6255
		[DispId(1588)]
		bool FetchedRowOverflow { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001870 RID: 6256
		// (set) Token: 0x06001871 RID: 6257
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001872 RID: 6258
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001873 RID: 6259
		// (set) Token: 0x06001874 RID: 6260
		[DispId(1590)]
		XlCellInsertionMode RefreshStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001875 RID: 6261
		// (set) Token: 0x06001876 RID: 6262
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001877 RID: 6263
		// (set) Token: 0x06001878 RID: 6264
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001879 RID: 6265
		[DispId(681)]
		Range Destination { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600187A RID: 6266
		// (set) Token: 0x0600187B RID: 6267
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600187C RID: 6268
		// (set) Token: 0x0600187D RID: 6269
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600187E RID: 6270
		// (set) Token: 0x0600187F RID: 6271
		[DispId(1591)]
		string PostText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001880 RID: 6272
		[DispId(1592)]
		Range ResultRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001881 RID: 6273
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001882 RID: 6274
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery);

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001883 RID: 6275
		[DispId(1593)]
		Parameters Parameters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001884 RID: 6276
		// (set) Token: 0x06001885 RID: 6277
		[DispId(1165)]
		object Recordset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001886 RID: 6278
		// (set) Token: 0x06001887 RID: 6279
		[DispId(692)]
		bool SaveData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001888 RID: 6280
		// (set) Token: 0x06001889 RID: 6281
		[DispId(1594)]
		bool TablesOnlyFromHTML { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600188A RID: 6282
		// (set) Token: 0x0600188B RID: 6283
		[DispId(1595)]
		bool EnableEditing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x0600188C RID: 6284
		// (set) Token: 0x0600188D RID: 6285
		[DispId(1855)]
		int TextFilePlatform { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x0600188E RID: 6286
		// (set) Token: 0x0600188F RID: 6287
		[DispId(1856)]
		int TextFileStartRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06001890 RID: 6288
		// (set) Token: 0x06001891 RID: 6289
		[DispId(1857)]
		XlTextParsingType TextFileParseType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06001892 RID: 6290
		// (set) Token: 0x06001893 RID: 6291
		[DispId(1858)]
		XlTextQualifier TextFileTextQualifier { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001894 RID: 6292
		// (set) Token: 0x06001895 RID: 6293
		[DispId(1859)]
		bool TextFileConsecutiveDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001896 RID: 6294
		// (set) Token: 0x06001897 RID: 6295
		[DispId(1860)]
		bool TextFileTabDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001898 RID: 6296
		// (set) Token: 0x06001899 RID: 6297
		[DispId(1861)]
		bool TextFileSemicolonDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x0600189A RID: 6298
		// (set) Token: 0x0600189B RID: 6299
		[DispId(1862)]
		bool TextFileCommaDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x0600189C RID: 6300
		// (set) Token: 0x0600189D RID: 6301
		[DispId(1863)]
		bool TextFileSpaceDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x0600189E RID: 6302
		// (set) Token: 0x0600189F RID: 6303
		[DispId(1864)]
		string TextFileOtherDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060018A0 RID: 6304
		// (set) Token: 0x060018A1 RID: 6305
		[DispId(1865)]
		object TextFileColumnDataTypes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060018A2 RID: 6306
		// (set) Token: 0x060018A3 RID: 6307
		[DispId(1866)]
		object TextFileFixedColumnWidths { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060018A4 RID: 6308
		// (set) Token: 0x060018A5 RID: 6309
		[DispId(1867)]
		bool PreserveColumnInfo { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060018A6 RID: 6310
		// (set) Token: 0x060018A7 RID: 6311
		[DispId(1500)]
		bool PreserveFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060018A8 RID: 6312
		// (set) Token: 0x060018A9 RID: 6313
		[DispId(1868)]
		bool AdjustColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060018AA RID: 6314
		// (set) Token: 0x060018AB RID: 6315
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060018AC RID: 6316
		// (set) Token: 0x060018AD RID: 6317
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060018AE RID: 6318
		// (set) Token: 0x060018AF RID: 6319
		[DispId(1869)]
		bool TextFilePromptOnRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060018B0 RID: 6320
		[DispId(1831)]
		XlQueryType QueryType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060018B1 RID: 6321
		// (set) Token: 0x060018B2 RID: 6322
		[DispId(1832)]
		bool MaintainConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060018B3 RID: 6323
		// (set) Token: 0x060018B4 RID: 6324
		[DispId(1870)]
		string TextFileDecimalSeparator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060018B5 RID: 6325
		// (set) Token: 0x060018B6 RID: 6326
		[DispId(1871)]
		string TextFileThousandsSeparator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060018B7 RID: 6327
		// (set) Token: 0x060018B8 RID: 6328
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060018B9 RID: 6329
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060018BA RID: 6330
		// (set) Token: 0x060018BB RID: 6331
		[DispId(1872)]
		XlWebSelectionType WebSelectionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060018BC RID: 6332
		// (set) Token: 0x060018BD RID: 6333
		[DispId(1873)]
		XlWebFormatting WebFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060018BE RID: 6334
		// (set) Token: 0x060018BF RID: 6335
		[DispId(1874)]
		string WebTables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060018C0 RID: 6336
		// (set) Token: 0x060018C1 RID: 6337
		[DispId(1875)]
		bool WebPreFormattedTextToColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060018C2 RID: 6338
		// (set) Token: 0x060018C3 RID: 6339
		[DispId(1876)]
		bool WebSingleBlockTextImport { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060018C4 RID: 6340
		// (set) Token: 0x060018C5 RID: 6341
		[DispId(1877)]
		bool WebDisableDateRecognition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060018C6 RID: 6342
		// (set) Token: 0x060018C7 RID: 6343
		[DispId(1878)]
		bool WebConsecutiveDelimitersAsOne { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060018C8 RID: 6344
		// (set) Token: 0x060018C9 RID: 6345
		[DispId(2162)]
		bool WebDisableRedirections { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060018CA RID: 6346
		// (set) Token: 0x060018CB RID: 6347
		[DispId(2163)]
		object EditWebPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060018CC RID: 6348
		// (set) Token: 0x060018CD RID: 6349
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060018CE RID: 6350
		// (set) Token: 0x060018CF RID: 6351
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060018D0 RID: 6352
		// (set) Token: 0x060018D1 RID: 6353
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060018D2 RID: 6354
		// (set) Token: 0x060018D3 RID: 6355
		[DispId(2164)]
		bool TextFileTrailingMinusNumbers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060018D4 RID: 6356
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x060018D5 RID: 6357
		[DispId(2257)]
		ListObject ListObject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060018D6 RID: 6358
		// (set) Token: 0x060018D7 RID: 6359
		[DispId(2245)]
		XlTextVisualLayoutType TextFileVisualLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060018D8 RID: 6360
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060018D9 RID: 6361
		[DispId(880)]
		Sort Sort { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
