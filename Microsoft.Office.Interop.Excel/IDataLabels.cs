using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018E RID: 398
	[TypeLibType(4112)]
	[Guid("000208B3-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IDataLabels : IEnumerable
	{
		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06001B6B RID: 7019
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06001B6C RID: 7020
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06001B6D RID: 7021
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06001B6E RID: 7022
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001B6F RID: 7023
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06001B70 RID: 7024
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B71 RID: 7025
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06001B72 RID: 7026
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06001B73 RID: 7027
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B74 RID: 7028
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy9();

		// Token: 0x06001B75 RID: 7029
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy10();

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06001B76 RID: 7030
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06001B77 RID: 7031
		// (set) Token: 0x06001B78 RID: 7032
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001B79 RID: 7033
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy13();

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06001B7A RID: 7034
		// (set) Token: 0x06001B7B RID: 7035
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06001B7C RID: 7036
		// (set) Token: 0x06001B7D RID: 7037
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001B7E RID: 7038
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy16();

		// Token: 0x06001B7F RID: 7039
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy17();

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06001B80 RID: 7040
		// (set) Token: 0x06001B81 RID: 7041
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06001B82 RID: 7042
		// (set) Token: 0x06001B83 RID: 7043
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06001B84 RID: 7044
		// (set) Token: 0x06001B85 RID: 7045
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06001B86 RID: 7046
		// (set) Token: 0x06001B87 RID: 7047
		[DispId(135)]
		bool AutoText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06001B88 RID: 7048
		// (set) Token: 0x06001B89 RID: 7049
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06001B8A RID: 7050
		// (set) Token: 0x06001B8B RID: 7051
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06001B8C RID: 7052
		// (set) Token: 0x06001B8D RID: 7053
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06001B8E RID: 7054
		// (set) Token: 0x06001B8F RID: 7055
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06001B90 RID: 7056
		// (set) Token: 0x06001B91 RID: 7057
		[DispId(108)]
		object Type { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06001B92 RID: 7058
		// (set) Token: 0x06001B93 RID: 7059
		[DispId(133)]
		XlDataLabelPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06001B94 RID: 7060
		// (set) Token: 0x06001B95 RID: 7061
		[DispId(2022)]
		bool ShowSeriesName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06001B96 RID: 7062
		// (set) Token: 0x06001B97 RID: 7063
		[DispId(2023)]
		bool ShowCategoryName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06001B98 RID: 7064
		// (set) Token: 0x06001B99 RID: 7065
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06001B9A RID: 7066
		// (set) Token: 0x06001B9B RID: 7067
		[DispId(2025)]
		bool ShowPercentage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06001B9C RID: 7068
		// (set) Token: 0x06001B9D RID: 7069
		[DispId(2026)]
		bool ShowBubbleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06001B9E RID: 7070
		// (set) Token: 0x06001B9F RID: 7071
		[DispId(2027)]
		object Separator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06001BA0 RID: 7072
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001BA1 RID: 7073
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001BA2 RID: 7074
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001BA3 RID: 7075
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06001BA4 RID: 7076
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
