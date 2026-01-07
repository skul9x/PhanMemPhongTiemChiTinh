using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000121 RID: 289
	[TypeLibType(4112)]
	[Guid("0002086F-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IDrawingObjects : IEnumerable
	{
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060009A6 RID: 2470
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060009A7 RID: 2471
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060009A8 RID: 2472
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060009A9 RID: 2473
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x060009AA RID: 2474
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x060009AB RID: 2475
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060009AC RID: 2476
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x060009AD RID: 2477
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x060009AE RID: 2478
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060009AF RID: 2479
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060009B0 RID: 2480
		// (set) Token: 0x060009B1 RID: 2481
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060009B2 RID: 2482
		// (set) Token: 0x060009B3 RID: 2483
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009B4 RID: 2484
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060009B5 RID: 2485
		// (set) Token: 0x060009B6 RID: 2486
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060009B7 RID: 2487
		// (set) Token: 0x060009B8 RID: 2488
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009B9 RID: 2489
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060009BA RID: 2490
		// (set) Token: 0x060009BB RID: 2491
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060009BC RID: 2492
		// (set) Token: 0x060009BD RID: 2493
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060009BE RID: 2494
		// (set) Token: 0x060009BF RID: 2495
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009C0 RID: 2496
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060009C1 RID: 2497
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060009C2 RID: 2498
		// (set) Token: 0x060009C3 RID: 2499
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009C4 RID: 2500
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060009C5 RID: 2501
		// (set) Token: 0x060009C6 RID: 2502
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060009C7 RID: 2503
		// (set) Token: 0x060009C8 RID: 2504
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060009C9 RID: 2505
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060009CA RID: 2506
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060009CB RID: 2507
		// (set) Token: 0x060009CC RID: 2508
		[DispId(846)]
		object Accelerator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060009CD RID: 2509
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy28();

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060009CE RID: 2510
		// (set) Token: 0x060009CF RID: 2511
		[DispId(1063)]
		bool AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009D0 RID: 2512
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddItem([MarshalAs(UnmanagedType.Struct)] [In] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060009D1 RID: 2513
		// (set) Token: 0x060009D2 RID: 2514
		[DispId(611)]
		object ArrowHeadLength { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060009D3 RID: 2515
		// (set) Token: 0x060009D4 RID: 2516
		[DispId(612)]
		object ArrowHeadStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060009D5 RID: 2517
		// (set) Token: 0x060009D6 RID: 2518
		[DispId(613)]
		object ArrowHeadWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060009D7 RID: 2519
		// (set) Token: 0x060009D8 RID: 2520
		[DispId(614)]
		bool AutoSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060009D9 RID: 2521
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060009DA RID: 2522
		// (set) Token: 0x060009DB RID: 2523
		[DispId(858)]
		bool CancelButton { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060009DC RID: 2524
		// (set) Token: 0x060009DD RID: 2525
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060009DE RID: 2526
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009DF RID: 2527
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060009E0 RID: 2528
		// (set) Token: 0x060009E1 RID: 2529
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060009E2 RID: 2530
		// (set) Token: 0x060009E3 RID: 2531
		[DispId(857)]
		bool DefaultButton { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060009E4 RID: 2532
		// (set) Token: 0x060009E5 RID: 2533
		[DispId(859)]
		bool DismissButton { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060009E6 RID: 2534
		// (set) Token: 0x060009E7 RID: 2535
		[DispId(1122)]
		bool Display3DShading { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060009E8 RID: 2536
		// (set) Token: 0x060009E9 RID: 2537
		[DispId(922)]
		bool DisplayVerticalScrollBar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060009EA RID: 2538
		// (set) Token: 0x060009EB RID: 2539
		[DispId(848)]
		int DropDownLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060009EC RID: 2540
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009ED RID: 2541
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy47();

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060009EE RID: 2542
		// (set) Token: 0x060009EF RID: 2543
		[DispId(860)]
		bool HelpButton { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060009F0 RID: 2544
		// (set) Token: 0x060009F1 RID: 2545
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060009F2 RID: 2546
		// (set) Token: 0x060009F3 RID: 2547
		[DispId(854)]
		int InputType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060009F4 RID: 2548
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060009F5 RID: 2549
		// (set) Token: 0x060009F6 RID: 2550
		[DispId(845)]
		int LargeChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060009F7 RID: 2551
		// (set) Token: 0x060009F8 RID: 2552
		[DispId(1058)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009F9 RID: 2553
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy54();

		// Token: 0x060009FA RID: 2554
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object List([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060009FB RID: 2555
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060009FC RID: 2556
		// (set) Token: 0x060009FD RID: 2557
		[DispId(847)]
		string ListFillRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060009FE RID: 2558
		// (set) Token: 0x060009FF RID: 2559
		[DispId(850)]
		int ListIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000A00 RID: 2560
		// (set) Token: 0x06000A01 RID: 2561
		[DispId(616)]
		bool LockedText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000A02 RID: 2562
		// (set) Token: 0x06000A03 RID: 2563
		[DispId(842)]
		int Max { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000A04 RID: 2564
		// (set) Token: 0x06000A05 RID: 2565
		[DispId(843)]
		int Min { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000A06 RID: 2566
		// (set) Token: 0x06000A07 RID: 2567
		[DispId(855)]
		bool MultiLine { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000A08 RID: 2568
		// (set) Token: 0x06000A09 RID: 2569
		[DispId(32)]
		bool MultiSelect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000A0A RID: 2570
		// (set) Token: 0x06000A0B RID: 2571
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000A0C RID: 2572
		// (set) Token: 0x06000A0D RID: 2573
		[DispId(1121)]
		object PhoneticAccelerator { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000A0E RID: 2574
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveAllItems();

		// Token: 0x06000A0F RID: 2575
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x06000A10 RID: 2576
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reshape([In] int Vertex, [MarshalAs(UnmanagedType.Struct)] [In] object Insert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top);

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000A11 RID: 2577
		// (set) Token: 0x06000A12 RID: 2578
		[DispId(619)]
		bool RoundedCorners { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A13 RID: 2579
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Selected([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000A14 RID: 2580
		// (set) Token: 0x06000A15 RID: 2581
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000A16 RID: 2582
		// (set) Token: 0x06000A17 RID: 2583
		[DispId(844)]
		int SmallChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000A18 RID: 2584
		// (set) Token: 0x06000A19 RID: 2585
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000A1A RID: 2586
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ungroup();

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000A1B RID: 2587
		// (set) Token: 0x06000A1C RID: 2588
		[DispId(6)]
		int Value { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000A1D RID: 2589
		// (set) Token: 0x06000A1E RID: 2590
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000A1F RID: 2591
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Vertices([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index2);

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000A20 RID: 2592
		// (set) Token: 0x06000A21 RID: 2593
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000A22 RID: 2594
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A23 RID: 2595
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000A24 RID: 2596
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x06000A25 RID: 2597
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkCombo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06000A26 RID: 2598
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
