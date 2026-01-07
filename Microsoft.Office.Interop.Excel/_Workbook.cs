using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000118 RID: 280
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface _Workbook
	{
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000847 RID: 2119
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000848 RID: 2120
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000849 RID: 2121
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600084A RID: 2122
		// (set) Token: 0x0600084B RID: 2123
		[DispId(1441)]
		bool AcceptLabelsInFormulas { [TypeLibFunc(64)] [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600084C RID: 2124
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600084D RID: 2125
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600084E RID: 2126
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600084F RID: 2127
		// (set) Token: 0x06000850 RID: 2128
		[DispId(574)]
		string Author { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(574)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(574)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000851 RID: 2129
		// (set) Token: 0x06000852 RID: 2130
		[DispId(1442)]
		int AutoUpdateFrequency { [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000853 RID: 2131
		// (set) Token: 0x06000854 RID: 2132
		[DispId(1443)]
		bool AutoUpdateSaveChanges { [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000855 RID: 2133
		// (set) Token: 0x06000856 RID: 2134
		[DispId(1444)]
		int ChangeHistoryDuration { [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000857 RID: 2135
		[DispId(1176)]
		object BuiltinDocumentProperties { [DispId(1176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000858 RID: 2136
		[DispId(989)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeFileAccess([In] XlFileAccess Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify);

		// Token: 0x06000859 RID: 2137
		[DispId(802)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] XlLinkType Type = XlLinkType.xlLinkTypeExcelLinks);

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600085A RID: 2138
		[DispId(121)]
		Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600085B RID: 2139
		[LCIDConversion(3)]
		[DispId(277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600085C RID: 2140
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600085D RID: 2141
		// (set) Token: 0x0600085E RID: 2142
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600085F RID: 2143
		// (set) Token: 0x06000860 RID: 2144
		[DispId(286)]
		object Colors { [LCIDConversion(1)] [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(286)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000861 RID: 2145
		[DispId(1439)]
		CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000862 RID: 2146
		// (set) Token: 0x06000863 RID: 2147
		[DispId(575)]
		string Comments { [LCIDConversion(0)] [DispId(575)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(575)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000864 RID: 2148
		// (set) Token: 0x06000865 RID: 2149
		[DispId(1175)]
		XlSaveConflictResolution ConflictResolution { [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000866 RID: 2150
		[DispId(1190)]
		object Container { [DispId(1190)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000867 RID: 2151
		[DispId(287)]
		bool CreateBackup { [DispId(287)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000868 RID: 2152
		[DispId(1177)]
		object CustomDocumentProperties { [DispId(1177)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000869 RID: 2153
		// (set) Token: 0x0600086A RID: 2154
		[DispId(403)]
		bool Date1904 { [LCIDConversion(0)] [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600086B RID: 2155
		[DispId(397)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteNumberFormat([MarshalAs(UnmanagedType.BStr)] [In] string NumberFormat);

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600086C RID: 2156
		[DispId(764)]
		Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600086D RID: 2157
		// (set) Token: 0x0600086E RID: 2158
		[DispId(404)]
		XlDisplayDrawingObjects DisplayDrawingObjects { [LCIDConversion(0)] [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600086F RID: 2159
		[LCIDConversion(0)]
		[DispId(1168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ExclusiveAccess();

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000870 RID: 2160
		[DispId(288)]
		XlFileFormat FileFormat { [DispId(288)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000871 RID: 2161
		[LCIDConversion(0)]
		[DispId(973)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ForwardMailer();

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000872 RID: 2162
		[DispId(289)]
		string FullName { [DispId(289)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000873 RID: 2163
		// (set) Token: 0x06000874 RID: 2164
		[DispId(976)]
		bool HasMailer { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(976)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(976)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000875 RID: 2165
		[DispId(290)]
		bool HasPassword { [DispId(290)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000876 RID: 2166
		// (set) Token: 0x06000877 RID: 2167
		[DispId(950)]
		bool HasRoutingSlip { [LCIDConversion(0)] [DispId(950)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(950)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000878 RID: 2168
		// (set) Token: 0x06000879 RID: 2169
		[DispId(1445)]
		bool IsAddin { [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x0600087A RID: 2170
		// (set) Token: 0x0600087B RID: 2171
		[DispId(577)]
		string Keywords { [LCIDConversion(0)] [DispId(577)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(577)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600087C RID: 2172
		[LCIDConversion(4)]
		[DispId(807)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkInfo([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkInfo LinkInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EditionRef);

		// Token: 0x0600087D RID: 2173
		[LCIDConversion(1)]
		[DispId(808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkSources([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x0600087E RID: 2174
		[DispId(979)]
		Mailer Mailer { [DispId(979)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600087F RID: 2175
		[DispId(1446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MergeWorkbook([MarshalAs(UnmanagedType.Struct)] [In] object Filename);

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000880 RID: 2176
		[DispId(582)]
		Sheets Modules { [TypeLibFunc(64)] [DispId(582)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000881 RID: 2177
		[DispId(1169)]
		bool MultiUserEditing { [DispId(1169)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000882 RID: 2178
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000883 RID: 2179
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000884 RID: 2180
		[DispId(280)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000885 RID: 2181
		// (set) Token: 0x06000886 RID: 2182
		[DispId(1178)]
		string OnSave { [DispId(1178)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1178)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000887 RID: 2183
		// (set) Token: 0x06000888 RID: 2184
		[DispId(1031)]
		string OnSheetActivate { [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1031)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000889 RID: 2185
		// (set) Token: 0x0600088A RID: 2186
		[DispId(1081)]
		string OnSheetDeactivate { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1081)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600088B RID: 2187
		[DispId(803)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenLinks([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600088C RID: 2188
		[DispId(291)]
		string Path { [LCIDConversion(0)] [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600088D RID: 2189
		// (set) Token: 0x0600088E RID: 2190
		[DispId(1447)]
		bool PersonalViewListSettings { [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x0600088F RID: 2191
		// (set) Token: 0x06000890 RID: 2192
		[DispId(1448)]
		bool PersonalViewPrintSettings { [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000891 RID: 2193
		[DispId(1449)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotCaches PivotCaches();

		// Token: 0x06000892 RID: 2194
		[DispId(1166)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Post([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DestName);

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000893 RID: 2195
		// (set) Token: 0x06000894 RID: 2196
		[DispId(405)]
		bool PrecisionAsDisplayed { [DispId(405)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000895 RID: 2197
		[TypeLibFunc(1088)]
		[LCIDConversion(7)]
		[DispId(905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06000896 RID: 2198
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x06000897 RID: 2199
		[TypeLibFunc(1088)]
		[DispId(282)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x06000898 RID: 2200
		[DispId(1450)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000899 RID: 2201
		[DispId(588)]
		bool ProtectStructure { [DispId(588)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600089A RID: 2202
		[DispId(295)]
		bool ProtectWindows { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600089B RID: 2203
		[DispId(296)]
		bool ReadOnly { [LCIDConversion(0)] [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600089C RID: 2204
		[DispId(297)]
		bool _ReadOnlyRecommended { [DispId(297)] [TypeLibFunc(1088)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600089D RID: 2205
		[DispId(1452)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshAll();

		// Token: 0x0600089E RID: 2206
		[LCIDConversion(0)]
		[DispId(977)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x0600089F RID: 2207
		[LCIDConversion(0)]
		[DispId(978)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x060008A0 RID: 2208
		[DispId(1453)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveUser([In] int Index);

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060008A1 RID: 2209
		[DispId(1172)]
		int RevisionNumber { [DispId(1172)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008A2 RID: 2210
		[LCIDConversion(0)]
		[DispId(946)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Route();

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060008A3 RID: 2211
		[DispId(951)]
		bool Routed { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060008A4 RID: 2212
		[DispId(949)]
		RoutingSlip RoutingSlip { [DispId(949)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060008A5 RID: 2213
		[DispId(634)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunAutoMacros([In] XlRunAutoMacro Which);

		// Token: 0x060008A6 RID: 2214
		[DispId(283)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x060008A7 RID: 2215
		[TypeLibFunc(1088)]
		[DispId(284)]
		[LCIDConversion(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060008A8 RID: 2216
		[DispId(175)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveCopyAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060008A9 RID: 2217
		// (set) Token: 0x060008AA RID: 2218
		[DispId(298)]
		bool Saved { [DispId(298)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060008AB RID: 2219
		// (set) Token: 0x060008AC RID: 2220
		[DispId(406)]
		bool SaveLinkValues { [DispId(406)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008AD RID: 2221
		[DispId(947)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMail([MarshalAs(UnmanagedType.Struct)] [In] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReturnReceipt);

		// Token: 0x060008AE RID: 2222
		[DispId(980)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [In] XlPriority Priority = XlPriority.xlPriorityNormal);

		// Token: 0x060008AF RID: 2223
		[DispId(809)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLinkOnData([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060008B0 RID: 2224
		[DispId(485)]
		Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060008B1 RID: 2225
		// (set) Token: 0x060008B2 RID: 2226
		[DispId(1171)]
		bool ShowConflictHistory { [LCIDConversion(0)] [DispId(1171)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060008B3 RID: 2227
		[DispId(493)]
		Styles Styles { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060008B4 RID: 2228
		// (set) Token: 0x060008B5 RID: 2229
		[DispId(953)]
		string Subject { [LCIDConversion(0)] [DispId(953)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(953)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060008B6 RID: 2230
		// (set) Token: 0x060008B7 RID: 2231
		[DispId(199)]
		string Title { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(199)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060008B8 RID: 2232
		[LCIDConversion(1)]
		[DispId(285)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x060008B9 RID: 2233
		[DispId(1455)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnprotectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x060008BA RID: 2234
		[LCIDConversion(0)]
		[DispId(995)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateFromFile();

		// Token: 0x060008BB RID: 2235
		[DispId(804)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateLink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060008BC RID: 2236
		// (set) Token: 0x060008BD RID: 2237
		[DispId(411)]
		bool UpdateRemoteReferences { [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060008BE RID: 2238
		// (set) Token: 0x060008BF RID: 2239
		[DispId(1210)]
		bool UserControl { [TypeLibFunc(64)] [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060008C0 RID: 2240
		[DispId(1173)]
		object UserStatus { [LCIDConversion(0)] [DispId(1173)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060008C1 RID: 2241
		[DispId(1456)]
		CustomViews CustomViews { [DispId(1456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060008C2 RID: 2242
		[DispId(430)]
		Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060008C3 RID: 2243
		[DispId(494)]
		Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060008C4 RID: 2244
		[DispId(299)]
		bool WriteReserved { [LCIDConversion(0)] [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060008C5 RID: 2245
		[DispId(300)]
		string WriteReservedBy { [LCIDConversion(0)] [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060008C6 RID: 2246
		[DispId(581)]
		Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060008C7 RID: 2247
		[DispId(579)]
		Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060008C8 RID: 2248
		// (set) Token: 0x060008C9 RID: 2249
		[DispId(1457)]
		bool TemplateRemoveExtData { [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008CA RID: 2250
		[DispId(1458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HighlightChangesOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060008CB RID: 2251
		// (set) Token: 0x060008CC RID: 2252
		[DispId(1461)]
		bool HighlightChangesOnScreen { [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060008CD RID: 2253
		// (set) Token: 0x060008CE RID: 2254
		[DispId(1462)]
		bool KeepChangeHistory { [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060008CF RID: 2255
		// (set) Token: 0x060008D0 RID: 2256
		[DispId(1463)]
		bool ListChangesOnNewSheet { [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008D1 RID: 2257
		[DispId(1464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PurgeChangeHistoryNow([In] int Days, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x060008D2 RID: 2258
		[DispId(1466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060008D3 RID: 2259
		[DispId(1467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060008D4 RID: 2260
		[DispId(684)]
		[LCIDConversion(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x060008D5 RID: 2261
		[DispId(1468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetColors();

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060008D6 RID: 2262
		[DispId(1469)]
		VBProject VBProject { [DispId(1469)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060008D7 RID: 2263
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x060008D8 RID: 2264
		[DispId(1476)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060008D9 RID: 2265
		[DispId(1769)]
		bool IsInplace { [DispId(1769)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008DA RID: 2266
		[TypeLibFunc(1088)]
		[LCIDConversion(8)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060008DB RID: 2267
		[DispId(1818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WebPagePreview();

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060008DC RID: 2268
		[DispId(1819)]
		PublishObjects PublishObjects { [DispId(1819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060008DD RID: 2269
		[DispId(1820)]
		WebOptions WebOptions { [DispId(1820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060008DE RID: 2270
		[DispId(1821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060008DF RID: 2271
		[DispId(1823)]
		HTMLProject HTMLProject { [DispId(1823)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060008E0 RID: 2272
		// (set) Token: 0x060008E1 RID: 2273
		[DispId(1824)]
		bool EnvelopeVisible { [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060008E2 RID: 2274
		[DispId(1806)]
		int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008E3 RID: 2275
		[TypeLibFunc(64)]
		[DispId(2044)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy17([In] int calcid);

		// Token: 0x060008E4 RID: 2276
		[DispId(1826)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060008E5 RID: 2277
		[DispId(1828)]
		bool VBASigned { [DispId(1828)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060008E6 RID: 2278
		// (set) Token: 0x060008E7 RID: 2279
		[DispId(2046)]
		bool ShowPivotTableFieldList { [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060008E8 RID: 2280
		// (set) Token: 0x060008E9 RID: 2281
		[DispId(864)]
		XlUpdateLinks UpdateLinks { [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008EA RID: 2282
		[DispId(2047)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkType Type);

		// Token: 0x060008EB RID: 2283
		[TypeLibFunc(64)]
		[DispId(2048)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy16();

		// Token: 0x060008EC RID: 2284
		[DispId(1925)]
		[LCIDConversion(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060008ED RID: 2285
		// (set) Token: 0x060008EE RID: 2286
		[DispId(2049)]
		bool EnableAutoRecover { [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060008EF RID: 2287
		// (set) Token: 0x060008F0 RID: 2288
		[DispId(2050)]
		bool RemovePersonalInformation { [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060008F1 RID: 2289
		[DispId(1927)]
		string FullNameURLEncoded { [DispId(1927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008F2 RID: 2290
		[DispId(2051)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIn([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic);

		// Token: 0x060008F3 RID: 2291
		[DispId(2053)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CanCheckIn();

		// Token: 0x060008F4 RID: 2292
		[DispId(2054)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAttachment);

		// Token: 0x060008F5 RID: 2293
		[DispId(2057)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x060008F6 RID: 2294
		[DispId(2058)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndReview();

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060008F7 RID: 2295
		// (set) Token: 0x060008F8 RID: 2296
		[DispId(429)]
		string Password { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060008F9 RID: 2297
		// (set) Token: 0x060008FA RID: 2298
		[DispId(1128)]
		string WritePassword { [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060008FB RID: 2299
		[DispId(2059)]
		string PasswordEncryptionProvider { [DispId(2059)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060008FC RID: 2300
		[DispId(2060)]
		string PasswordEncryptionAlgorithm { [DispId(2060)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060008FD RID: 2301
		[DispId(2061)]
		int PasswordEncryptionKeyLength { [DispId(2061)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008FE RID: 2302
		[DispId(2062)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionProvider, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionAlgorithm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionFileProperties);

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060008FF RID: 2303
		[DispId(2063)]
		bool PasswordEncryptionFileProperties { [DispId(2063)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000900 RID: 2304
		// (set) Token: 0x06000901 RID: 2305
		[DispId(2005)]
		bool ReadOnlyRecommended { [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000902 RID: 2306
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000903 RID: 2307
		[DispId(2064)]
		SmartTagOptions SmartTagOptions { [DispId(2064)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000904 RID: 2308
		[DispId(2065)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecheckSmartTags();

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000905 RID: 2309
		[DispId(2264)]
		Permission Permission { [DispId(2264)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000906 RID: 2310
		[DispId(2265)]
		SharedWorkspace SharedWorkspace { [DispId(2265)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000907 RID: 2311
		[DispId(2266)]
		Sync Sync { [DispId(2266)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000908 RID: 2312
		[DispId(2267)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000909 RID: 2313
		[DispId(2268)]
		XmlNamespaces XmlNamespaces { [DispId(2268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600090A RID: 2314
		[DispId(2269)]
		XmlMaps XmlMaps { [DispId(2269)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600090B RID: 2315
		[DispId(2270)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult XmlImport([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600090C RID: 2316
		[DispId(2273)]
		SmartDocument SmartDocument { [DispId(2273)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600090D RID: 2317
		[DispId(2274)]
		DocumentLibraryVersions DocumentLibraryVersions { [DispId(2274)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600090E RID: 2318
		// (set) Token: 0x0600090F RID: 2319
		[DispId(2275)]
		bool InactiveListBorderVisible { [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000910 RID: 2320
		// (set) Token: 0x06000911 RID: 2321
		[DispId(2276)]
		bool DisplayInkComments { [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000912 RID: 2322
		[DispId(2277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult XmlImportXml([MarshalAs(UnmanagedType.BStr)] [In] string Data, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x06000913 RID: 2323
		[DispId(2278)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsXMLData([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map);

		// Token: 0x06000914 RID: 2324
		[DispId(2279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleFormsDesign();

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000915 RID: 2325
		[DispId(2512)]
		MetaProperties ContentTypeProperties { [DispId(2512)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000916 RID: 2326
		[DispId(2513)]
		Connections Connections { [DispId(2513)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000917 RID: 2327
		[DispId(2514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDocumentInformation([In] XlRemoveDocInfoType RemoveDocInfoType);

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000918 RID: 2328
		[DispId(2516)]
		SignatureSet Signatures { [DispId(2516)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000919 RID: 2329
		[DispId(2517)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckInWithVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VersionType);

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600091A RID: 2330
		[DispId(2519)]
		ServerPolicy ServerPolicy { [DispId(2519)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600091B RID: 2331
		[DispId(2520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LockServerFile();

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600091C RID: 2332
		[DispId(2521)]
		DocumentInspectors DocumentInspectors { [DispId(2521)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600091D RID: 2333
		[DispId(2522)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkflowTasks GetWorkflowTasks();

		// Token: 0x0600091E RID: 2334
		[DispId(2523)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkflowTemplates GetWorkflowTemplates();

		// Token: 0x0600091F RID: 2335
		[DispId(2361)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas);

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000920 RID: 2336
		[DispId(2524)]
		ServerViewableItems ServerViewableItems { [DispId(2524)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000921 RID: 2337
		[DispId(2525)]
		TableStyles TableStyles { [DispId(2525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000922 RID: 2338
		// (set) Token: 0x06000923 RID: 2339
		[DispId(2526)]
		object DefaultTableStyle { [DispId(2526)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(2526)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000924 RID: 2340
		// (set) Token: 0x06000925 RID: 2341
		[DispId(2527)]
		object DefaultPivotTableStyle { [DispId(2527)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2527)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000926 RID: 2342
		// (set) Token: 0x06000927 RID: 2343
		[DispId(2528)]
		bool CheckCompatibility { [DispId(2528)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2528)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000928 RID: 2344
		[DispId(2529)]
		bool HasVBProject { [DispId(2529)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000929 RID: 2345
		[DispId(2530)]
		CustomXMLParts CustomXMLParts { [DispId(2530)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x0600092A RID: 2346
		// (set) Token: 0x0600092B RID: 2347
		[DispId(2531)]
		bool Final { [DispId(2531)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2531)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x0600092C RID: 2348
		[DispId(2532)]
		Research Research { [DispId(2532)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x0600092D RID: 2349
		[DispId(2533)]
		OfficeTheme Theme { [DispId(2533)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600092E RID: 2350
		[DispId(2534)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x0600092F RID: 2351
		[DispId(2535)]
		bool Excel8CompatibilityMode { [DispId(2535)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000930 RID: 2352
		[DispId(2536)]
		bool ConnectionsDisabled { [DispId(2536)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000931 RID: 2353
		[DispId(2537)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnableConnections();

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000932 RID: 2354
		// (set) Token: 0x06000933 RID: 2355
		[DispId(2538)]
		bool ShowPivotChartActiveFields { [DispId(2538)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2538)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000934 RID: 2356
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000935 RID: 2357
		[DispId(2539)]
		IconSets IconSets { [DispId(2539)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000936 RID: 2358
		// (set) Token: 0x06000937 RID: 2359
		[DispId(2540)]
		string EncryptionProvider { [DispId(2540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2540)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000938 RID: 2360
		// (set) Token: 0x06000939 RID: 2361
		[DispId(2541)]
		bool DoNotPromptForConvert { [DispId(2541)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2541)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600093A RID: 2362
		// (set) Token: 0x0600093B RID: 2363
		[DispId(2542)]
		bool ForceFullCalculation { [DispId(2542)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2542)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600093C RID: 2364
		[DispId(2543)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ProtectSharingEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat);
	}
}
