using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000055 RID: 85
	[TypeLibType(4288)]
	[Guid("000C030D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _CommandBarActiveX : CommandBarControl
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060001E0 RID: 480
		[DispId(-5000)]
		object accParent { [DispId(-5000)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001E1 RID: 481
		[DispId(-5001)]
		int accChildCount { [TypeLibFunc(1088)] [DispId(-5001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060001E2 RID: 482
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060001E3 RID: 483
		// (set) Token: 0x060001F3 RID: 499
		[DispId(-5003)]
		string accName { [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060001E4 RID: 484
		// (set) Token: 0x060001F4 RID: 500
		[DispId(-5004)]
		string accValue { [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060001E5 RID: 485
		[DispId(-5005)]
		string accDescription { [DispId(-5005)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060001E6 RID: 486
		[DispId(-5006)]
		object accRole { [TypeLibFunc(1088)] [DispId(-5006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060001E7 RID: 487
		[DispId(-5007)]
		object accState { [TypeLibFunc(1088)] [DispId(-5007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060001E8 RID: 488
		[DispId(-5008)]
		string accHelp { [TypeLibFunc(1088)] [DispId(-5008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060001E9 RID: 489
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060001EA RID: 490
		[DispId(-5010)]
		string accKeyboardShortcut { [DispId(-5010)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060001EB RID: 491
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060001EC RID: 492
		[DispId(-5012)]
		object accSelection { [DispId(-5012)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060001ED RID: 493
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060001EE RID: 494
		[TypeLibFunc(1088)]
		[DispId(-5014)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060001EF RID: 495
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x060001F0 RID: 496
		[DispId(-5016)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x060001F1 RID: 497
		[TypeLibFunc(1088)]
		[DispId(-5017)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x060001F2 RID: 498
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060001F5 RID: 501
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060001F6 RID: 502
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060001F7 RID: 503
		// (set) Token: 0x060001F8 RID: 504
		[DispId(1610874880)]
		bool BeginGroup { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060001F9 RID: 505
		[DispId(1610874882)]
		bool BuiltIn { [DispId(1610874882)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060001FA RID: 506
		// (set) Token: 0x060001FB RID: 507
		[DispId(1610874883)]
		string Caption { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060001FC RID: 508
		[DispId(1610874885)]
		object Control { [TypeLibFunc(64)] [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001FD RID: 509
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x060001FE RID: 510
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060001FF RID: 511
		// (set) Token: 0x06000200 RID: 512
		[DispId(1610874888)]
		string DescriptionText { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000201 RID: 513
		// (set) Token: 0x06000202 RID: 514
		[DispId(1610874890)]
		bool Enabled { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000203 RID: 515
		[DispId(1610874892)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000204 RID: 516
		// (set) Token: 0x06000205 RID: 517
		[DispId(1610874893)]
		int Height { [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000206 RID: 518
		// (set) Token: 0x06000207 RID: 519
		[DispId(1610874895)]
		int HelpContextId { [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874895)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000208 RID: 520
		// (set) Token: 0x06000209 RID: 521
		[DispId(1610874897)]
		string HelpFile { [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874897)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600020A RID: 522
		[DispId(1610874899)]
		int Id { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600020B RID: 523
		[DispId(1610874900)]
		int Index { [DispId(1610874900)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600020C RID: 524
		[DispId(1610874901)]
		int InstanceId { [TypeLibFunc(64)] [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600020D RID: 525
		[DispId(1610874902)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before);

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600020E RID: 526
		[DispId(1610874903)]
		int Left { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600020F RID: 527
		// (set) Token: 0x06000210 RID: 528
		[DispId(1610874904)]
		MsoControlOLEUsage OLEUsage { [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000211 RID: 529
		// (set) Token: 0x06000212 RID: 530
		[DispId(1610874906)]
		string OnAction { [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000213 RID: 531
		[DispId(1610874908)]
		CommandBar Parent { [DispId(1610874908)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000214 RID: 532
		// (set) Token: 0x06000215 RID: 533
		[DispId(1610874909)]
		string Parameter { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000216 RID: 534
		// (set) Token: 0x06000217 RID: 535
		[DispId(1610874911)]
		int Priority { [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000218 RID: 536
		[DispId(1610874913)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000219 RID: 537
		[DispId(1610874914)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFocus();

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600021A RID: 538
		// (set) Token: 0x0600021B RID: 539
		[DispId(1610874915)]
		string Tag { [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874915)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600021C RID: 540
		// (set) Token: 0x0600021D RID: 541
		[DispId(1610874917)]
		string TooltipText { [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600021E RID: 542
		[DispId(1610874919)]
		int Top { [DispId(1610874919)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600021F RID: 543
		[DispId(1610874920)]
		MsoControlType Type { [DispId(1610874920)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000220 RID: 544
		// (set) Token: 0x06000221 RID: 545
		[DispId(1610874921)]
		bool Visible { [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874921)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000222 RID: 546
		// (set) Token: 0x06000223 RID: 547
		[DispId(1610874923)]
		int Width { [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874923)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000224 RID: 548
		[DispId(1610874925)]
		bool IsPriorityDropped { [DispId(1610874925)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000225 RID: 549
		[DispId(1610874926)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved1();

		// Token: 0x06000226 RID: 550
		[DispId(1610874927)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved2();

		// Token: 0x06000227 RID: 551
		[TypeLibFunc(64)]
		[DispId(1610874928)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved3();

		// Token: 0x06000228 RID: 552
		[TypeLibFunc(64)]
		[DispId(1610874929)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved4();

		// Token: 0x06000229 RID: 553
		[DispId(1610874930)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved5();

		// Token: 0x0600022A RID: 554
		[DispId(1610874931)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved6();

		// Token: 0x0600022B RID: 555
		[DispId(1610874932)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reserved7();

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600022C RID: 556
		// (set) Token: 0x0600022D RID: 557
		[DispId(1610940416)]
		string ControlCLSID { [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610940416)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600022E RID: 558
		[DispId(1610940418)]
		object QueryControlInterface { [DispId(1610940418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IUnknown)] get; }

		// Token: 0x0600022F RID: 559
		[DispId(1610940419)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetInnerObjectFactory([MarshalAs(UnmanagedType.IUnknown)] [In] object pUnk);

		// Token: 0x06000230 RID: 560
		[DispId(1610940420)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EnsureControl();

		// Token: 0x17000138 RID: 312
		// (set) Token: 0x06000231 RID: 561
		[DispId(1610940421)]
		object InitWith { [DispId(1610940421)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IUnknown)] [param: In] set; }
	}
}
