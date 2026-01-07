using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000093 RID: 147
	[Guid("55F88897-7708-11D1-ACEB-006008961DA5")]
	[ComSourceInterfaces("Microsoft.Office.Core._CommandBarComboBoxEvents\0\0")]
	[ClassInterface(0)]
	[ComImport]
	public class CommandBarComboBoxClass : _CommandBarComboBox, CommandBarComboBox, _CommandBarComboBoxEvents_Event
	{
		// Token: 0x06000538 RID: 1336
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarComboBoxClass();

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000539 RID: 1337
		[DispId(-5000)]
		public virtual extern object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600053A RID: 1338
		[DispId(-5001)]
		public virtual extern int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600053B RID: 1339
		[DispId(-5002)]
		public virtual extern object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600053C RID: 1340
		// (set) Token: 0x0600054C RID: 1356
		[DispId(-5003)]
		public virtual extern string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600053D RID: 1341
		// (set) Token: 0x0600054D RID: 1357
		[DispId(-5004)]
		public virtual extern string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600053E RID: 1342
		[DispId(-5005)]
		public virtual extern string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600053F RID: 1343
		[DispId(-5006)]
		public virtual extern object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000540 RID: 1344
		[DispId(-5007)]
		public virtual extern object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000541 RID: 1345
		[DispId(-5008)]
		public virtual extern string accHelp { [DispId(-5008)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000542 RID: 1346
		[DispId(-5009)]
		public virtual extern int accHelpTopic { [TypeLibFunc(1088)] [DispId(-5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000543 RID: 1347
		[DispId(-5010)]
		public virtual extern string accKeyboardShortcut { [DispId(-5010)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000544 RID: 1348
		[DispId(-5011)]
		public virtual extern object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000545 RID: 1349
		[DispId(-5012)]
		public virtual extern object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000546 RID: 1350
		[DispId(-5013)]
		public virtual extern string accDefaultAction { [TypeLibFunc(1088)] [DispId(-5013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000547 RID: 1351
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000548 RID: 1352
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x06000549 RID: 1353
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x0600054A RID: 1354
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x0600054B RID: 1355
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600054E RID: 1358
		[DispId(1610809344)]
		public virtual extern object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600054F RID: 1359
		[DispId(1610809345)]
		public virtual extern int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000550 RID: 1360
		// (set) Token: 0x06000551 RID: 1361
		[DispId(1610874880)]
		public virtual extern bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000552 RID: 1362
		[DispId(1610874882)]
		public virtual extern bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000553 RID: 1363
		// (set) Token: 0x06000554 RID: 1364
		[DispId(1610874883)]
		public virtual extern string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000555 RID: 1365
		[DispId(1610874885)]
		public virtual extern object Control { [DispId(1610874885)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000556 RID: 1366
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x06000557 RID: 1367
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000558 RID: 1368
		// (set) Token: 0x06000559 RID: 1369
		[DispId(1610874888)]
		public virtual extern string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600055A RID: 1370
		// (set) Token: 0x0600055B RID: 1371
		[DispId(1610874890)]
		public virtual extern bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600055C RID: 1372
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Execute();

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600055D RID: 1373
		// (set) Token: 0x0600055E RID: 1374
		[DispId(1610874893)]
		public virtual extern int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600055F RID: 1375
		// (set) Token: 0x06000560 RID: 1376
		[DispId(1610874895)]
		public virtual extern int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000561 RID: 1377
		// (set) Token: 0x06000562 RID: 1378
		[DispId(1610874897)]
		public virtual extern string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000563 RID: 1379
		[DispId(1610874899)]
		public virtual extern int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000564 RID: 1380
		[DispId(1610874900)]
		public virtual extern int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000565 RID: 1381
		[DispId(1610874901)]
		public virtual extern int InstanceId { [TypeLibFunc(64)] [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000566 RID: 1382
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000567 RID: 1383
		[DispId(1610874903)]
		public virtual extern int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000568 RID: 1384
		// (set) Token: 0x06000569 RID: 1385
		[DispId(1610874904)]
		public virtual extern MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600056A RID: 1386
		// (set) Token: 0x0600056B RID: 1387
		[DispId(1610874906)]
		public virtual extern string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600056C RID: 1388
		[DispId(1610874908)]
		public virtual extern CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600056D RID: 1389
		// (set) Token: 0x0600056E RID: 1390
		[DispId(1610874909)]
		public virtual extern string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600056F RID: 1391
		// (set) Token: 0x06000570 RID: 1392
		[DispId(1610874911)]
		public virtual extern int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000571 RID: 1393
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x06000572 RID: 1394
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFocus();

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000573 RID: 1395
		// (set) Token: 0x06000574 RID: 1396
		[DispId(1610874915)]
		public virtual extern string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000575 RID: 1397
		// (set) Token: 0x06000576 RID: 1398
		[DispId(1610874917)]
		public virtual extern string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000577 RID: 1399
		[DispId(1610874919)]
		public virtual extern int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000578 RID: 1400
		[DispId(1610874920)]
		public virtual extern MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000579 RID: 1401
		// (set) Token: 0x0600057A RID: 1402
		[DispId(1610874921)]
		public virtual extern bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600057B RID: 1403
		// (set) Token: 0x0600057C RID: 1404
		[DispId(1610874923)]
		public virtual extern int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600057D RID: 1405
		[DispId(1610874925)]
		public virtual extern bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600057E RID: 1406
		[DispId(1610874926)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved1();

		// Token: 0x0600057F RID: 1407
		[DispId(1610874927)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved2();

		// Token: 0x06000580 RID: 1408
		[DispId(1610874928)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved3();

		// Token: 0x06000581 RID: 1409
		[DispId(1610874929)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved4();

		// Token: 0x06000582 RID: 1410
		[TypeLibFunc(64)]
		[DispId(1610874930)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved5();

		// Token: 0x06000583 RID: 1411
		[DispId(1610874931)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved6();

		// Token: 0x06000584 RID: 1412
		[TypeLibFunc(64)]
		[DispId(1610874932)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reserved7();

		// Token: 0x06000585 RID: 1413
		[DispId(1610940416)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000586 RID: 1414
		[DispId(1610940417)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Clear();

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000587 RID: 1415
		// (set) Token: 0x06000588 RID: 1416
		[DispId(1610940418)]
		public virtual extern int DropDownLines { [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000589 RID: 1417
		// (set) Token: 0x0600058A RID: 1418
		[DispId(1610940420)]
		public virtual extern int DropDownWidth { [DispId(1610940420)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940420)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600058B RID: 1419
		// (set) Token: 0x0600058C RID: 1420
		[DispId(1610940422)]
		public virtual extern string List { [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940422)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600058D RID: 1421
		[DispId(1610940424)]
		public virtual extern int ListCount { [DispId(1610940424)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600058E RID: 1422
		// (set) Token: 0x0600058F RID: 1423
		[DispId(1610940425)]
		public virtual extern int ListHeaderCount { [DispId(1610940425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000590 RID: 1424
		// (set) Token: 0x06000591 RID: 1425
		[DispId(1610940427)]
		public virtual extern int ListIndex { [DispId(1610940427)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940427)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000592 RID: 1426
		[DispId(1610940429)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveItem([In] int Index);

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000593 RID: 1427
		// (set) Token: 0x06000594 RID: 1428
		[DispId(1610940430)]
		public virtual extern MsoComboStyle Style { [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610940430)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000595 RID: 1429
		// (set) Token: 0x06000596 RID: 1430
		[DispId(1610940432)]
		public virtual extern string Text { [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940432)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000597 RID: 1431
		// (remove) Token: 0x06000598 RID: 1432
		public virtual extern event _CommandBarComboBoxEvents_ChangeEventHandler Change;
	}
}
