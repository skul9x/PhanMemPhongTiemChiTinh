using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000099 RID: 153
	[ClassInterface(0)]
	[ComSourceInterfaces("Office._CommandBarButtonEvents\0\0")]
	[Guid("55F88891-7708-11D1-ACEB-006008961DA5")]
	[ComImport]
	public class CommandBarButtonClass : _CommandBarButton, CommandBarButton, _CommandBarButtonEvents_Event
	{
		// Token: 0x0600056B RID: 1387
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarButtonClass();

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600056C RID: 1388
		[DispId(-5000)]
		public virtual extern object accParent { [TypeLibFunc(1088)] [DispId(-5000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600056D RID: 1389
		[DispId(-5001)]
		public virtual extern int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600056E RID: 1390
		[DispId(-5002)]
		public virtual extern object accChild { [DispId(-5002)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600056F RID: 1391
		// (set) Token: 0x0600057F RID: 1407
		[DispId(-5003)]
		public virtual extern string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000570 RID: 1392
		// (set) Token: 0x06000580 RID: 1408
		[DispId(-5004)]
		public virtual extern string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000571 RID: 1393
		[DispId(-5005)]
		public virtual extern string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000572 RID: 1394
		[DispId(-5006)]
		public virtual extern object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000573 RID: 1395
		[DispId(-5007)]
		public virtual extern object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000574 RID: 1396
		[DispId(-5008)]
		public virtual extern string accHelp { [DispId(-5008)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000575 RID: 1397
		[DispId(-5009)]
		public virtual extern int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000576 RID: 1398
		[DispId(-5010)]
		public virtual extern string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000577 RID: 1399
		[DispId(-5011)]
		public virtual extern object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000578 RID: 1400
		[DispId(-5012)]
		public virtual extern object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000579 RID: 1401
		[DispId(-5013)]
		public virtual extern string accDefaultAction { [TypeLibFunc(1088)] [DispId(-5013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600057A RID: 1402
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600057B RID: 1403
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600057C RID: 1404
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x0600057D RID: 1405
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x0600057E RID: 1406
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000581 RID: 1409
		[DispId(1610809344)]
		public virtual extern object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000582 RID: 1410
		[DispId(1610809345)]
		public virtual extern int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000583 RID: 1411
		// (set) Token: 0x06000584 RID: 1412
		[DispId(1610874880)]
		public virtual extern bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000585 RID: 1413
		[DispId(1610874882)]
		public virtual extern bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000586 RID: 1414
		// (set) Token: 0x06000587 RID: 1415
		[DispId(1610874883)]
		public virtual extern string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000588 RID: 1416
		[DispId(1610874885)]
		public virtual extern object Control { [TypeLibFunc(64)] [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000589 RID: 1417
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x0600058A RID: 1418
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600058B RID: 1419
		// (set) Token: 0x0600058C RID: 1420
		[DispId(1610874888)]
		public virtual extern string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600058D RID: 1421
		// (set) Token: 0x0600058E RID: 1422
		[DispId(1610874890)]
		public virtual extern bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600058F RID: 1423
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Execute();

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000590 RID: 1424
		// (set) Token: 0x06000591 RID: 1425
		[DispId(1610874893)]
		public virtual extern int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000592 RID: 1426
		// (set) Token: 0x06000593 RID: 1427
		[DispId(1610874895)]
		public virtual extern int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000594 RID: 1428
		// (set) Token: 0x06000595 RID: 1429
		[DispId(1610874897)]
		public virtual extern string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000596 RID: 1430
		[DispId(1610874899)]
		public virtual extern int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000597 RID: 1431
		[DispId(1610874900)]
		public virtual extern int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000598 RID: 1432
		[DispId(1610874901)]
		public virtual extern int InstanceId { [TypeLibFunc(64)] [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000599 RID: 1433
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600059A RID: 1434
		[DispId(1610874903)]
		public virtual extern int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600059B RID: 1435
		// (set) Token: 0x0600059C RID: 1436
		[DispId(1610874904)]
		public virtual extern MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600059D RID: 1437
		// (set) Token: 0x0600059E RID: 1438
		[DispId(1610874906)]
		public virtual extern string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600059F RID: 1439
		[DispId(1610874908)]
		public virtual extern CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060005A0 RID: 1440
		// (set) Token: 0x060005A1 RID: 1441
		[DispId(1610874909)]
		public virtual extern string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060005A2 RID: 1442
		// (set) Token: 0x060005A3 RID: 1443
		[DispId(1610874911)]
		public virtual extern int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005A4 RID: 1444
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x060005A5 RID: 1445
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFocus();

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060005A6 RID: 1446
		// (set) Token: 0x060005A7 RID: 1447
		[DispId(1610874915)]
		public virtual extern string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060005A8 RID: 1448
		// (set) Token: 0x060005A9 RID: 1449
		[DispId(1610874917)]
		public virtual extern string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060005AA RID: 1450
		[DispId(1610874919)]
		public virtual extern int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060005AB RID: 1451
		[DispId(1610874920)]
		public virtual extern MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060005AC RID: 1452
		// (set) Token: 0x060005AD RID: 1453
		[DispId(1610874921)]
		public virtual extern bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060005AE RID: 1454
		// (set) Token: 0x060005AF RID: 1455
		[DispId(1610874923)]
		public virtual extern int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060005B0 RID: 1456
		[DispId(1610874925)]
		public virtual extern bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005B1 RID: 1457
		[TypeLibFunc(64)]
		[DispId(1610874926)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved1();

		// Token: 0x060005B2 RID: 1458
		[TypeLibFunc(64)]
		[DispId(1610874927)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved2();

		// Token: 0x060005B3 RID: 1459
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved3();

		// Token: 0x060005B4 RID: 1460
		[TypeLibFunc(64)]
		[DispId(1610874929)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved4();

		// Token: 0x060005B5 RID: 1461
		[TypeLibFunc(64)]
		[DispId(1610874930)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved5();

		// Token: 0x060005B6 RID: 1462
		[TypeLibFunc(64)]
		[DispId(1610874931)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved6();

		// Token: 0x060005B7 RID: 1463
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved7();

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060005B8 RID: 1464
		// (set) Token: 0x060005B9 RID: 1465
		[DispId(1610940416)]
		public virtual extern bool BuiltInFace { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005BA RID: 1466
		[DispId(1610940418)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyFace();

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060005BB RID: 1467
		// (set) Token: 0x060005BC RID: 1468
		[DispId(1610940419)]
		public virtual extern int FaceId { [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005BD RID: 1469
		[DispId(1610940421)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PasteFace();

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060005BE RID: 1470
		// (set) Token: 0x060005BF RID: 1471
		[DispId(1610940422)]
		public virtual extern string ShortcutText { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060005C0 RID: 1472
		// (set) Token: 0x060005C1 RID: 1473
		[DispId(1610940424)]
		public virtual extern MsoButtonState State { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060005C2 RID: 1474
		// (set) Token: 0x060005C3 RID: 1475
		[DispId(1610940426)]
		public virtual extern MsoButtonStyle Style { [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940426)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060005C4 RID: 1476
		// (set) Token: 0x060005C5 RID: 1477
		[DispId(1610940428)]
		public virtual extern MsoCommandBarButtonHyperlinkType HyperlinkType { [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940428)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005C6 RID: 1478
		// (remove) Token: 0x060005C7 RID: 1479
		public virtual extern event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
