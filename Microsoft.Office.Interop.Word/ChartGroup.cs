using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000306 RID: 774
	[Guid("86488FB4-9633-4C93-8057-FC1FA7A847AE")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ChartGroup
	{
		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x0600251F RID: 9503
		// (set) Token: 0x06002520 RID: 9504
		[DispId(1610743808)]
		XlAxisGroup AxisGroup { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06002521 RID: 9505
		// (set) Token: 0x06002522 RID: 9506
		[DispId(1610743810)]
		int DoughnutHoleSize { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06002523 RID: 9507
		[DispId(1610743812)]
		DownBars DownBars { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06002524 RID: 9508
		[DispId(1610743813)]
		DropLines DropLines { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06002525 RID: 9509
		// (set) Token: 0x06002526 RID: 9510
		[DispId(1610743814)]
		int FirstSliceAngle { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06002527 RID: 9511
		// (set) Token: 0x06002528 RID: 9512
		[DispId(1610743816)]
		int GapWidth { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06002529 RID: 9513
		// (set) Token: 0x0600252A RID: 9514
		[DispId(1610743818)]
		bool HasDropLines { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600252B RID: 9515
		// (set) Token: 0x0600252C RID: 9516
		[DispId(1610743820)]
		bool HasHiLoLines { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600252D RID: 9517
		// (set) Token: 0x0600252E RID: 9518
		[DispId(1610743822)]
		bool HasRadarAxisLabels { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x0600252F RID: 9519
		// (set) Token: 0x06002530 RID: 9520
		[DispId(1610743824)]
		bool HasSeriesLines { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06002531 RID: 9521
		// (set) Token: 0x06002532 RID: 9522
		[DispId(1610743826)]
		bool HasUpDownBars { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06002533 RID: 9523
		[DispId(1610743828)]
		HiLoLines HiLoLines { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06002534 RID: 9524
		[DispId(1610743829)]
		int Index { [DispId(1610743829)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06002535 RID: 9525
		// (set) Token: 0x06002536 RID: 9526
		[DispId(1610743830)]
		int Overlap { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06002537 RID: 9527
		[DispId(1610743832)]
		TickLabels RadarAxisLabels { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002538 RID: 9528
		[DispId(1610743833)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object SeriesCollection([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06002539 RID: 9529
		[DispId(1610743834)]
		SeriesLines SeriesLines { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x0600253A RID: 9530
		// (set) Token: 0x0600253B RID: 9531
		[DispId(1610743835)]
		int SubType { [TypeLibFunc(64)] [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x0600253C RID: 9532
		// (set) Token: 0x0600253D RID: 9533
		[DispId(1610743837)]
		int Type { [DispId(1610743837)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743837)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x0600253E RID: 9534
		[DispId(1610743839)]
		UpBars UpBars { [DispId(1610743839)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x0600253F RID: 9535
		// (set) Token: 0x06002540 RID: 9536
		[DispId(1610743840)]
		bool VaryByCategories { [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06002541 RID: 9537
		// (set) Token: 0x06002542 RID: 9538
		[DispId(1610743842)]
		XlSizeRepresents SizeRepresents { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06002543 RID: 9539
		// (set) Token: 0x06002544 RID: 9540
		[DispId(1610743844)]
		int BubbleScale { [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06002545 RID: 9541
		// (set) Token: 0x06002546 RID: 9542
		[DispId(1610743846)]
		bool ShowNegativeBubbles { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06002547 RID: 9543
		// (set) Token: 0x06002548 RID: 9544
		[DispId(1610743848)]
		XlChartSplitType SplitType { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06002549 RID: 9545
		// (set) Token: 0x0600254A RID: 9546
		[DispId(1610743850)]
		object SplitValue { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x0600254B RID: 9547
		// (set) Token: 0x0600254C RID: 9548
		[DispId(1610743852)]
		int SecondPlotSize { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x0600254D RID: 9549
		// (set) Token: 0x0600254E RID: 9550
		[DispId(1610743854)]
		bool Has3DShading { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x0600254F RID: 9551
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x06002550 RID: 9552
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06002551 RID: 9553
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
