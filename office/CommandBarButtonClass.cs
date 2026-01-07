using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using stdole;

namespace Microsoft.Office.Core
{
	// Token: 0x02000099 RID: 153
	[ComSourceInterfaces("Microsoft.Office.Core._CommandBarButtonEvents\0\0")]
	[Guid("55F88891-7708-11D1-ACEB-006008961DA5")]
	[ClassInterface(0)]
	[ComImport]
	public class CommandBarButtonClass : _CommandBarButton, CommandBarButton, _CommandBarButtonEvents_Event
	{
		// Token: 0x0600059F RID: 1439
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarButtonClass();

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060005A0 RID: 1440
		[DispId(-5000)]
		public virtual extern object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060005A1 RID: 1441
		[DispId(-5001)]
		public virtual extern int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060005A2 RID: 1442
		[DispId(-5002)]
		public virtual extern object accChild { [DispId(-5002)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060005A3 RID: 1443
		// (set) Token: 0x060005B3 RID: 1459
		[DispId(-5003)]
		public virtual extern string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060005A4 RID: 1444
		// (set) Token: 0x060005B4 RID: 1460
		[DispId(-5004)]
		public virtual extern string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060005A5 RID: 1445
		[DispId(-5005)]
		public virtual extern string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060005A6 RID: 1446
		[DispId(-5006)]
		public virtual extern object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060005A7 RID: 1447
		[DispId(-5007)]
		public virtual extern object accState { [DispId(-5007)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060005A8 RID: 1448
		[DispId(-5008)]
		public virtual extern string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060005A9 RID: 1449
		[DispId(-5009)]
		public virtual extern int accHelpTopic { [TypeLibFunc(1088)] [DispId(-5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060005AA RID: 1450
		[DispId(-5010)]
		public virtual extern string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060005AB RID: 1451
		[DispId(-5011)]
		public virtual extern object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060005AC RID: 1452
		[DispId(-5012)]
		public virtual extern object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060005AD RID: 1453
		[DispId(-5013)]
		public virtual extern string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060005AE RID: 1454
		[TypeLibFunc(1088)]
		[DispId(-5014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060005AF RID: 1455
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060005B0 RID: 1456
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x060005B1 RID: 1457
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x060005B2 RID: 1458
		[TypeLibFunc(1088)]
		[DispId(-5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060005B5 RID: 1461
		[DispId(1610809344)]
		public virtual extern object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060005B6 RID: 1462
		[DispId(1610809345)]
		public virtual extern int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060005B7 RID: 1463
		// (set) Token: 0x060005B8 RID: 1464
		[DispId(1610874880)]
		public virtual extern bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060005B9 RID: 1465
		[DispId(1610874882)]
		public virtual extern bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060005BA RID: 1466
		// (set) Token: 0x060005BB RID: 1467
		[DispId(1610874883)]
		public virtual extern string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060005BC RID: 1468
		[DispId(1610874885)]
		public virtual extern object Control { [DispId(1610874885)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005BD RID: 1469
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x060005BE RID: 1470
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060005BF RID: 1471
		// (set) Token: 0x060005C0 RID: 1472
		[DispId(1610874888)]
		public virtual extern string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060005C1 RID: 1473
		// (set) Token: 0x060005C2 RID: 1474
		[DispId(1610874890)]
		public virtual extern bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005C3 RID: 1475
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Execute();

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060005C4 RID: 1476
		// (set) Token: 0x060005C5 RID: 1477
		[DispId(1610874893)]
		public virtual extern int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060005C6 RID: 1478
		// (set) Token: 0x060005C7 RID: 1479
		[DispId(1610874895)]
		public virtual extern int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060005C8 RID: 1480
		// (set) Token: 0x060005C9 RID: 1481
		[DispId(1610874897)]
		public virtual extern string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060005CA RID: 1482
		[DispId(1610874899)]
		public virtual extern int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060005CB RID: 1483
		[DispId(1610874900)]
		public virtual extern int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060005CC RID: 1484
		[DispId(1610874901)]
		public virtual extern int InstanceId { [DispId(1610874901)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005CD RID: 1485
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060005CE RID: 1486
		[DispId(1610874903)]
		public virtual extern int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060005CF RID: 1487
		// (set) Token: 0x060005D0 RID: 1488
		[DispId(1610874904)]
		public virtual extern MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060005D1 RID: 1489
		// (set) Token: 0x060005D2 RID: 1490
		[DispId(1610874906)]
		public virtual extern string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060005D3 RID: 1491
		[DispId(1610874908)]
		public virtual extern CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060005D4 RID: 1492
		// (set) Token: 0x060005D5 RID: 1493
		[DispId(1610874909)]
		public virtual extern string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060005D6 RID: 1494
		// (set) Token: 0x060005D7 RID: 1495
		[DispId(1610874911)]
		public virtual extern int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005D8 RID: 1496
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x060005D9 RID: 1497
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFocus();

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060005DA RID: 1498
		// (set) Token: 0x060005DB RID: 1499
		[DispId(1610874915)]
		public virtual extern string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060005DC RID: 1500
		// (set) Token: 0x060005DD RID: 1501
		[DispId(1610874917)]
		public virtual extern string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060005DE RID: 1502
		[DispId(1610874919)]
		public virtual extern int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060005DF RID: 1503
		[DispId(1610874920)]
		public virtual extern MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060005E0 RID: 1504
		// (set) Token: 0x060005E1 RID: 1505
		[DispId(1610874921)]
		public virtual extern bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060005E2 RID: 1506
		// (set) Token: 0x060005E3 RID: 1507
		[DispId(1610874923)]
		public virtual extern int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060005E4 RID: 1508
		[DispId(1610874925)]
		public virtual extern bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005E5 RID: 1509
		[DispId(1610874926)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved1();

		// Token: 0x060005E6 RID: 1510
		[DispId(1610874927)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved2();

		// Token: 0x060005E7 RID: 1511
		[TypeLibFunc(64)]
		[DispId(1610874928)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved3();

		// Token: 0x060005E8 RID: 1512
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved4();

		// Token: 0x060005E9 RID: 1513
		[TypeLibFunc(64)]
		[DispId(1610874930)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved5();

		// Token: 0x060005EA RID: 1514
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved6();

		// Token: 0x060005EB RID: 1515
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved7();

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060005EC RID: 1516
		// (set) Token: 0x060005ED RID: 1517
		[DispId(1610940416)]
		public virtual extern bool BuiltInFace { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005EE RID: 1518
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyFace();

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060005EF RID: 1519
		// (set) Token: 0x060005F0 RID: 1520
		[DispId(1610940419)]
		public virtual extern int FaceId { [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005F1 RID: 1521
		[DispId(1610940421)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PasteFace();

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060005F2 RID: 1522
		// (set) Token: 0x060005F3 RID: 1523
		[DispId(1610940422)]
		public virtual extern string ShortcutText { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060005F4 RID: 1524
		// (set) Token: 0x060005F5 RID: 1525
		[DispId(1610940424)]
		public virtual extern MsoButtonState State { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060005F6 RID: 1526
		// (set) Token: 0x060005F7 RID: 1527
		[DispId(1610940426)]
		public virtual extern MsoButtonStyle Style { [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060005F8 RID: 1528
		// (set) Token: 0x060005F9 RID: 1529
		[DispId(1610940428)]
		public virtual extern MsoCommandBarButtonHyperlinkType HyperlinkType { [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060005FA RID: 1530
		// (set) Token: 0x060005FB RID: 1531
		[ComAliasName("stdole.IPictureDisp")]
		[DispId(1610940430)]
		public virtual extern IPictureDisp Picture { [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060005FC RID: 1532
		// (set) Token: 0x060005FD RID: 1533
		[ComAliasName("stdole.IPictureDisp")]
		[DispId(1610940432)]
		public virtual extern IPictureDisp Mask { [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("stdole.IPictureDisp")] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("stdole.IPictureDisp")] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005FE RID: 1534
		// (remove) Token: 0x060005FF RID: 1535
		public virtual extern event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
