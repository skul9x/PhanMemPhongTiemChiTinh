using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D2 RID: 210
	[DefaultMember("Caption")]
	[TypeLibType(4288)]
	[Guid("00020962-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Window
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600029C RID: 668
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600029D RID: 669
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600029E RID: 670
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600029F RID: 671
		[DispId(1)]
		Pane ActivePane { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060002A0 RID: 672
		[DispId(2)]
		Document Document { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060002A1 RID: 673
		[DispId(3)]
		Panes Panes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060002A2 RID: 674
		[DispId(4)]
		Selection Selection { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060002A3 RID: 675
		// (set) Token: 0x060002A4 RID: 676
		[DispId(5)]
		int Left { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060002A5 RID: 677
		// (set) Token: 0x060002A6 RID: 678
		[DispId(6)]
		int Top { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060002A7 RID: 679
		// (set) Token: 0x060002A8 RID: 680
		[DispId(7)]
		int Width { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060002A9 RID: 681
		// (set) Token: 0x060002AA RID: 682
		[DispId(8)]
		int Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060002AB RID: 683
		// (set) Token: 0x060002AC RID: 684
		[DispId(9)]
		bool Split { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060002AD RID: 685
		// (set) Token: 0x060002AE RID: 686
		[DispId(10)]
		int SplitVertical { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060002AF RID: 687
		// (set) Token: 0x060002B0 RID: 688
		[DispId(0)]
		[IndexerName("Caption")]
		string Caption { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060002B1 RID: 689
		// (set) Token: 0x060002B2 RID: 690
		[DispId(11)]
		WdWindowState WindowState { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060002B3 RID: 691
		// (set) Token: 0x060002B4 RID: 692
		[DispId(12)]
		bool DisplayRulers { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060002B5 RID: 693
		// (set) Token: 0x060002B6 RID: 694
		[DispId(13)]
		bool DisplayVerticalRuler { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060002B7 RID: 695
		[DispId(14)]
		View View { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002B8 RID: 696
		[DispId(15)]
		WdWindowType Type { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002B9 RID: 697
		[DispId(16)]
		Window Next { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060002BA RID: 698
		[DispId(17)]
		Window Previous { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002BB RID: 699
		[DispId(18)]
		int WindowNumber { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002BC RID: 700
		// (set) Token: 0x060002BD RID: 701
		[DispId(19)]
		bool DisplayVerticalScrollBar { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060002BE RID: 702
		// (set) Token: 0x060002BF RID: 703
		[DispId(20)]
		bool DisplayHorizontalScrollBar { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060002C0 RID: 704
		// (set) Token: 0x060002C1 RID: 705
		[DispId(21)]
		float StyleAreaWidth { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060002C2 RID: 706
		// (set) Token: 0x060002C3 RID: 707
		[DispId(22)]
		bool DisplayScreenTips { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060002C4 RID: 708
		// (set) Token: 0x060002C5 RID: 709
		[DispId(23)]
		int HorizontalPercentScrolled { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060002C6 RID: 710
		// (set) Token: 0x060002C7 RID: 711
		[DispId(24)]
		int VerticalPercentScrolled { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060002C8 RID: 712
		// (set) Token: 0x060002C9 RID: 713
		[DispId(25)]
		bool DocumentMap { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060002CA RID: 714
		[DispId(26)]
		bool Active { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060002CB RID: 715
		// (set) Token: 0x060002CC RID: 716
		[DispId(27)]
		int DocumentMapPercentWidth { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060002CD RID: 717
		[DispId(28)]
		int Index { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060002CE RID: 718
		// (set) Token: 0x060002CF RID: 719
		[DispId(30)]
		WdIMEMode IMEMode { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060002D0 RID: 720
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060002D1 RID: 721
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060002D2 RID: 722
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x060002D3 RID: 723
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ToLeft);

		// Token: 0x060002D4 RID: 724
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x060002D5 RID: 725
		[TypeLibFunc(64)]
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060002D6 RID: 726
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PageScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Up);

		// Token: 0x060002D7 RID: 727
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x060002D8 RID: 728
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x060002D9 RID: 729
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScrollIntoView([MarshalAs(UnmanagedType.IDispatch)] [In] object obj, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start);

		// Token: 0x060002DA RID: 730
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetPoint(out int ScreenPixelsLeft, out int ScreenPixelsTop, out int ScreenPixelsWidth, out int ScreenPixelsHeight, [MarshalAs(UnmanagedType.IDispatch)] [In] object obj);

		// Token: 0x060002DB RID: 731
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060002DC RID: 732
		[DispId(31)]
		int UsableWidth { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060002DD RID: 733
		[DispId(32)]
		int UsableHeight { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060002DE RID: 734
		// (set) Token: 0x060002DF RID: 735
		[DispId(33)]
		bool EnvelopeVisible { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060002E0 RID: 736
		// (set) Token: 0x060002E1 RID: 737
		[DispId(35)]
		bool DisplayRightRuler { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060002E2 RID: 738
		// (set) Token: 0x060002E3 RID: 739
		[DispId(34)]
		bool DisplayLeftScrollBar { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060002E4 RID: 740
		// (set) Token: 0x060002E5 RID: 741
		[DispId(36)]
		bool Visible { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
