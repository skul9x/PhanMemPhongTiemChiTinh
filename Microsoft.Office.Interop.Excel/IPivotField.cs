using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000128 RID: 296
	[Guid("00020874-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IPivotField
	{
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000B3D RID: 2877
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000B3E RID: 2878
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000B3F RID: 2879
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000B40 RID: 2880
		// (set) Token: 0x06000B41 RID: 2881
		[DispId(316)]
		XlPivotFieldCalculation Calculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000B42 RID: 2882
		[DispId(736)]
		PivotField ChildField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000B43 RID: 2883
		[DispId(730)]
		object ChildItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000B44 RID: 2884
		// (set) Token: 0x06000B45 RID: 2885
		[DispId(738)]
		object CurrentPage { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000B46 RID: 2886
		[DispId(720)]
		Range DataRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000B47 RID: 2887
		[DispId(722)]
		XlPivotFieldDataType DataType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000B48 RID: 2888
		// (set) Token: 0x06000B49 RID: 2889
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000B4A RID: 2890
		// (set) Token: 0x06000B4B RID: 2891
		[DispId(899)]
		XlConsolidationFunction Function { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000B4C RID: 2892
		[DispId(723)]
		object GroupLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000B4D RID: 2893
		[DispId(728)]
		object HiddenItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000B4E RID: 2894
		[DispId(719)]
		Range LabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000B4F RID: 2895
		// (set) Token: 0x06000B50 RID: 2896
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000B51 RID: 2897
		// (set) Token: 0x06000B52 RID: 2898
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000B53 RID: 2899
		// (set) Token: 0x06000B54 RID: 2900
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000B55 RID: 2901
		// (set) Token: 0x06000B56 RID: 2902
		[DispId(452)]
		bool ShowAllItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000B57 RID: 2903
		[DispId(732)]
		PivotField ParentField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000B58 RID: 2904
		[DispId(729)]
		object ParentItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000B59 RID: 2905
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PivotItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000B5A RID: 2906
		// (set) Token: 0x06000B5B RID: 2907
		[DispId(133)]
		object Position { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000B5C RID: 2908
		[DispId(721)]
		string SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000B5D RID: 2909
		// (set) Token: 0x06000B5E RID: 2910
		[DispId(733)]
		object Subtotals { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000B5F RID: 2911
		// (set) Token: 0x06000B60 RID: 2912
		[DispId(734)]
		object BaseField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000B61 RID: 2913
		// (set) Token: 0x06000B62 RID: 2914
		[DispId(735)]
		object BaseItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000B63 RID: 2915
		[DispId(724)]
		object TotalLevels { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000B64 RID: 2916
		// (set) Token: 0x06000B65 RID: 2917
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000B66 RID: 2918
		[DispId(727)]
		object VisibleItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000B67 RID: 2919
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedItems CalculatedItems();

		// Token: 0x06000B68 RID: 2920
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000B69 RID: 2921
		// (set) Token: 0x06000B6A RID: 2922
		[DispId(1508)]
		bool DragToColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000B6B RID: 2923
		// (set) Token: 0x06000B6C RID: 2924
		[DispId(1509)]
		bool DragToHide { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000B6D RID: 2925
		// (set) Token: 0x06000B6E RID: 2926
		[DispId(1510)]
		bool DragToPage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000B6F RID: 2927
		// (set) Token: 0x06000B70 RID: 2928
		[DispId(1511)]
		bool DragToRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000B71 RID: 2929
		// (set) Token: 0x06000B72 RID: 2930
		[DispId(1844)]
		bool DragToData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000B73 RID: 2931
		// (set) Token: 0x06000B74 RID: 2932
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000B75 RID: 2933
		[DispId(1512)]
		bool IsCalculated { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000B76 RID: 2934
		[DispId(372)]
		int MemoryUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000B77 RID: 2935
		// (set) Token: 0x06000B78 RID: 2936
		[DispId(1513)]
		bool ServerBased { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B79 RID: 2937
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSort([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x06000B7A RID: 2938
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoShow([In] int Type, [In] int Range, [In] int Count, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000B7B RID: 2939
		[DispId(1516)]
		int AutoSortOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000B7C RID: 2940
		[DispId(1517)]
		string AutoSortField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000B7D RID: 2941
		[DispId(1518)]
		int AutoShowType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000B7E RID: 2942
		[DispId(1519)]
		int AutoShowRange { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000B7F RID: 2943
		[DispId(1520)]
		int AutoShowCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000B80 RID: 2944
		[DispId(1521)]
		string AutoShowField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000B81 RID: 2945
		// (set) Token: 0x06000B82 RID: 2946
		[DispId(1845)]
		bool LayoutBlankLine { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000B83 RID: 2947
		// (set) Token: 0x06000B84 RID: 2948
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000B85 RID: 2949
		// (set) Token: 0x06000B86 RID: 2950
		[DispId(1847)]
		bool LayoutPageBreak { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000B87 RID: 2951
		// (set) Token: 0x06000B88 RID: 2952
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000B89 RID: 2953
		// (set) Token: 0x06000B8A RID: 2954
		[DispId(1849)]
		string SubtotalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000B8B RID: 2955
		// (set) Token: 0x06000B8C RID: 2956
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000B8D RID: 2957
		// (set) Token: 0x06000B8E RID: 2958
		[DispId(1850)]
		bool DrilledDown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000B8F RID: 2959
		[DispId(1851)]
		CubeField CubeField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000B90 RID: 2960
		// (set) Token: 0x06000B91 RID: 2961
		[DispId(1852)]
		string CurrentPageName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000B92 RID: 2962
		// (set) Token: 0x06000B93 RID: 2963
		[DispId(2084)]
		string StandardFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000B94 RID: 2964
		// (set) Token: 0x06000B95 RID: 2965
		[DispId(2139)]
		object HiddenItemsList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000B96 RID: 2966
		// (set) Token: 0x06000B97 RID: 2967
		[DispId(2140)]
		bool DatabaseSort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000B98 RID: 2968
		[DispId(2141)]
		bool IsMemberProperty { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000B99 RID: 2969
		[DispId(2142)]
		PivotField PropertyParentField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000B9A RID: 2970
		// (set) Token: 0x06000B9B RID: 2971
		[DispId(2143)]
		int PropertyOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000B9C RID: 2972
		// (set) Token: 0x06000B9D RID: 2973
		[DispId(2144)]
		bool EnableItemSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000B9E RID: 2974
		// (set) Token: 0x06000B9F RID: 2975
		[DispId(2145)]
		object CurrentPageList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000BA0 RID: 2976
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddPageItem([MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ClearList);

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000BA1 RID: 2977
		// (set) Token: 0x06000BA2 RID: 2978
		[DispId(268)]
		bool Hidden { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BA3 RID: 2979
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DrillTo([MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000BA4 RID: 2980
		// (set) Token: 0x06000BA5 RID: 2981
		[DispId(2581)]
		bool UseMemberPropertyAsCaption { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000BA6 RID: 2982
		// (set) Token: 0x06000BA7 RID: 2983
		[DispId(2582)]
		string MemberPropertyCaption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000BA8 RID: 2984
		// (set) Token: 0x06000BA9 RID: 2985
		[DispId(2583)]
		bool DisplayAsTooltip { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000BAA RID: 2986
		// (set) Token: 0x06000BAB RID: 2987
		[DispId(2584)]
		bool DisplayInReport { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000BAC RID: 2988
		[DispId(2585)]
		bool DisplayAsCaption { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000BAD RID: 2989
		// (set) Token: 0x06000BAE RID: 2990
		[DispId(2586)]
		bool LayoutCompactRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000BAF RID: 2991
		// (set) Token: 0x06000BB0 RID: 2992
		[DispId(2587)]
		bool IncludeNewItemsInFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000BB1 RID: 2993
		// (set) Token: 0x06000BB2 RID: 2994
		[DispId(2588)]
		object VisibleItemsList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000BB3 RID: 2995
		[DispId(2589)]
		PivotFilters PivotFilters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000BB4 RID: 2996
		[DispId(2590)]
		PivotLine AutoSortPivotLine { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000BB5 RID: 2997
		[DispId(2591)]
		int AutoSortCustomSubtotal { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000BB6 RID: 2998
		[DispId(2592)]
		bool ShowingInAxis { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000BB7 RID: 2999
		// (set) Token: 0x06000BB8 RID: 3000
		[DispId(2184)]
		bool EnableMultiplePageItems { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000BB9 RID: 3001
		[DispId(2593)]
		bool AllItemsVisible { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BBA RID: 3002
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearManualFilter();

		// Token: 0x06000BBB RID: 3003
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAllFilters();

		// Token: 0x06000BBC RID: 3004
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearValueFilters();

		// Token: 0x06000BBD RID: 3005
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearLabelFilters();

		// Token: 0x06000BBE RID: 3006
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoSortEx([In] int Order, [MarshalAs(UnmanagedType.BStr)] [In] string Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PivotLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomSubtotal);

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000BBF RID: 3007
		[DispId(2599)]
		string SourceCaption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000BC0 RID: 3008
		// (set) Token: 0x06000BC1 RID: 3009
		[DispId(585)]
		bool ShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
