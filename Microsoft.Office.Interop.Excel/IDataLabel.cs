using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018D RID: 397
	[Guid("000208B2-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDataLabel
	{
		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06001B31 RID: 6961
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06001B32 RID: 6962
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06001B33 RID: 6963
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06001B34 RID: 6964
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001B35 RID: 6965
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06001B36 RID: 6966
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B37 RID: 6967
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06001B38 RID: 6968
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06001B39 RID: 6969
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06001B3A RID: 6970
		// (set) Token: 0x06001B3B RID: 6971
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06001B3C RID: 6972
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06001B3D RID: 6973
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06001B3E RID: 6974
		// (set) Token: 0x06001B3F RID: 6975
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06001B40 RID: 6976
		// (set) Token: 0x06001B41 RID: 6977
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06001B42 RID: 6978
		// (set) Token: 0x06001B43 RID: 6979
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06001B44 RID: 6980
		// (set) Token: 0x06001B45 RID: 6981
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06001B46 RID: 6982
		// (set) Token: 0x06001B47 RID: 6983
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06001B48 RID: 6984
		// (set) Token: 0x06001B49 RID: 6985
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06001B4A RID: 6986
		// (set) Token: 0x06001B4B RID: 6987
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06001B4C RID: 6988
		// (set) Token: 0x06001B4D RID: 6989
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06001B4E RID: 6990
		// (set) Token: 0x06001B4F RID: 6991
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06001B50 RID: 6992
		// (set) Token: 0x06001B51 RID: 6993
		[DispId(135)]
		bool AutoText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06001B52 RID: 6994
		// (set) Token: 0x06001B53 RID: 6995
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06001B54 RID: 6996
		// (set) Token: 0x06001B55 RID: 6997
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06001B56 RID: 6998
		// (set) Token: 0x06001B57 RID: 6999
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06001B58 RID: 7000
		// (set) Token: 0x06001B59 RID: 7001
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06001B5A RID: 7002
		// (set) Token: 0x06001B5B RID: 7003
		[DispId(108)]
		object Type { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06001B5C RID: 7004
		// (set) Token: 0x06001B5D RID: 7005
		[DispId(133)]
		XlDataLabelPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06001B5E RID: 7006
		// (set) Token: 0x06001B5F RID: 7007
		[DispId(2022)]
		bool ShowSeriesName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06001B60 RID: 7008
		// (set) Token: 0x06001B61 RID: 7009
		[DispId(2023)]
		bool ShowCategoryName { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06001B62 RID: 7010
		// (set) Token: 0x06001B63 RID: 7011
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06001B64 RID: 7012
		// (set) Token: 0x06001B65 RID: 7013
		[DispId(2025)]
		bool ShowPercentage { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06001B66 RID: 7014
		// (set) Token: 0x06001B67 RID: 7015
		[DispId(2026)]
		bool ShowBubbleSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06001B68 RID: 7016
		// (set) Token: 0x06001B69 RID: 7017
		[DispId(2027)]
		object Separator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06001B6A RID: 7018
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
