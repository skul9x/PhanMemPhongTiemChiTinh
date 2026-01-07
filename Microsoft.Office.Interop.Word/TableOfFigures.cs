using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000114 RID: 276
	[TypeLibType(4288)]
	[Guid("00020921-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TableOfFigures
	{
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000AE7 RID: 2791
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000AE8 RID: 2792
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000AE9 RID: 2793
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000AEA RID: 2794
		// (set) Token: 0x06000AEB RID: 2795
		[DispId(1)]
		string Caption { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000AEC RID: 2796
		// (set) Token: 0x06000AED RID: 2797
		[DispId(2)]
		bool IncludeLabel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000AEE RID: 2798
		// (set) Token: 0x06000AEF RID: 2799
		[DispId(3)]
		bool RightAlignPageNumbers { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000AF0 RID: 2800
		// (set) Token: 0x06000AF1 RID: 2801
		[DispId(4)]
		bool UseHeadingStyles { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000AF2 RID: 2802
		// (set) Token: 0x06000AF3 RID: 2803
		[DispId(5)]
		int LowerHeadingLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000AF4 RID: 2804
		// (set) Token: 0x06000AF5 RID: 2805
		[DispId(6)]
		int UpperHeadingLevel { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000AF6 RID: 2806
		// (set) Token: 0x06000AF7 RID: 2807
		[DispId(7)]
		bool IncludePageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000AF8 RID: 2808
		[DispId(8)]
		Range Range { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000AF9 RID: 2809
		// (set) Token: 0x06000AFA RID: 2810
		[DispId(9)]
		bool UseFields { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000AFB RID: 2811
		// (set) Token: 0x06000AFC RID: 2812
		[DispId(10)]
		string TableID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000AFD RID: 2813
		[DispId(11)]
		HeadingStyles HeadingStyles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000AFE RID: 2814
		// (set) Token: 0x06000AFF RID: 2815
		[DispId(12)]
		WdTabLeader TabLeader { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B00 RID: 2816
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000B01 RID: 2817
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x06000B02 RID: 2818
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000B03 RID: 2819
		// (set) Token: 0x06000B04 RID: 2820
		[DispId(13)]
		bool UseHyperlinks { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000B05 RID: 2821
		// (set) Token: 0x06000B06 RID: 2822
		[DispId(14)]
		bool HidePageNumbersInWeb { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
