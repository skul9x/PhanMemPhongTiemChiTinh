using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200015C RID: 348
	[Guid("000208A8-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDrawing
	{
		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600156E RID: 5486
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600156F RID: 5487
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001570 RID: 5488
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001571 RID: 5489
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001572 RID: 5490
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06001573 RID: 5491
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06001574 RID: 5492
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06001575 RID: 5493
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06001576 RID: 5494
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001577 RID: 5495
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001578 RID: 5496
		// (set) Token: 0x06001579 RID: 5497
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x0600157A RID: 5498
		// (set) Token: 0x0600157B RID: 5499
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600157C RID: 5500
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x0600157D RID: 5501
		// (set) Token: 0x0600157E RID: 5502
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x0600157F RID: 5503
		// (set) Token: 0x06001580 RID: 5504
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001581 RID: 5505
		// (set) Token: 0x06001582 RID: 5506
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001583 RID: 5507
		// (set) Token: 0x06001584 RID: 5508
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001585 RID: 5509
		// (set) Token: 0x06001586 RID: 5510
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001587 RID: 5511
		// (set) Token: 0x06001588 RID: 5512
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001589 RID: 5513
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x0600158A RID: 5514
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x0600158B RID: 5515
		// (set) Token: 0x0600158C RID: 5516
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x0600158D RID: 5517
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x0600158E RID: 5518
		// (set) Token: 0x0600158F RID: 5519
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001590 RID: 5520
		// (set) Token: 0x06001591 RID: 5521
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001592 RID: 5522
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001593 RID: 5523
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001594 RID: 5524
		// (set) Token: 0x06001595 RID: 5525
		[DispId(1063)]
		bool AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001596 RID: 5526
		// (set) Token: 0x06001597 RID: 5527
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001598 RID: 5528
		// (set) Token: 0x06001599 RID: 5529
		[DispId(614)]
		bool AutoSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600159A RID: 5530
		// (set) Token: 0x0600159B RID: 5531
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600159C RID: 5532
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600159D RID: 5533
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600159E RID: 5534
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600159F RID: 5535
		// (set) Token: 0x060015A0 RID: 5536
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060015A1 RID: 5537
		// (set) Token: 0x060015A2 RID: 5538
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060015A3 RID: 5539
		// (set) Token: 0x060015A4 RID: 5540
		[DispId(616)]
		bool LockedText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060015A5 RID: 5541
		// (set) Token: 0x060015A6 RID: 5542
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060015A7 RID: 5543
		// (set) Token: 0x060015A8 RID: 5544
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060015A9 RID: 5545
		// (set) Token: 0x060015AA RID: 5546
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060015AB RID: 5547
		// (set) Token: 0x060015AC RID: 5548
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060015AD RID: 5549
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x060015AE RID: 5550
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x060015AF RID: 5551
		// (set) Token: 0x060015B0 RID: 5552
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060015B1 RID: 5553
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddVertex([In] double Left, [In] double Top);

		// Token: 0x060015B2 RID: 5554
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reshape([In] int Vertex, [In] bool Insert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top);

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x060015B3 RID: 5555
		[DispId(621)]
		object Vertices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
