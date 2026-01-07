using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000122 RID: 290
	[TypeLibType(4288)]
	[Guid("00020913-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TableOfContents
	{
		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000A37 RID: 2615
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000A38 RID: 2616
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000A39 RID: 2617
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000A3A RID: 2618
		// (set) Token: 0x06000A3B RID: 2619
		[DispId(1)]
		bool UseHeadingStyles { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000A3C RID: 2620
		// (set) Token: 0x06000A3D RID: 2621
		[DispId(2)]
		bool UseFields { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000A3E RID: 2622
		// (set) Token: 0x06000A3F RID: 2623
		[DispId(3)]
		int UpperHeadingLevel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000A40 RID: 2624
		// (set) Token: 0x06000A41 RID: 2625
		[DispId(4)]
		int LowerHeadingLevel { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000A42 RID: 2626
		// (set) Token: 0x06000A43 RID: 2627
		[DispId(5)]
		string TableID { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000A44 RID: 2628
		[DispId(6)]
		HeadingStyles HeadingStyles { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000A45 RID: 2629
		// (set) Token: 0x06000A46 RID: 2630
		[DispId(7)]
		bool RightAlignPageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000A47 RID: 2631
		// (set) Token: 0x06000A48 RID: 2632
		[DispId(8)]
		bool IncludePageNumbers { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000A49 RID: 2633
		[DispId(9)]
		Range Range { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000A4A RID: 2634
		// (set) Token: 0x06000A4B RID: 2635
		[DispId(10)]
		WdTabLeader TabLeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A4C RID: 2636
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000A4D RID: 2637
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x06000A4E RID: 2638
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000A4F RID: 2639
		// (set) Token: 0x06000A50 RID: 2640
		[DispId(11)]
		bool UseHyperlinks { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000A51 RID: 2641
		// (set) Token: 0x06000A52 RID: 2642
		[DispId(12)]
		bool HidePageNumbersInWeb { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
