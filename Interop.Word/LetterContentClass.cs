using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001A1 RID: 417
	[ClassInterface(0)]
	[Guid("000209F1-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class LetterContentClass : _LetterContent, LetterContent
	{
		// Token: 0x060014D7 RID: 5335
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LetterContentClass();

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x060014D8 RID: 5336
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060014D9 RID: 5337
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060014DA RID: 5338
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060014DB RID: 5339
		[DispId(10)]
		public virtual extern LetterContent Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060014DC RID: 5340
		// (set) Token: 0x060014DD RID: 5341
		[DispId(101)]
		public virtual extern string DateFormat { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x060014DE RID: 5342
		// (set) Token: 0x060014DF RID: 5343
		[DispId(102)]
		public virtual extern bool IncludeHeaderFooter { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x060014E0 RID: 5344
		// (set) Token: 0x060014E1 RID: 5345
		[DispId(103)]
		public virtual extern string PageDesign { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x060014E2 RID: 5346
		// (set) Token: 0x060014E3 RID: 5347
		[DispId(104)]
		public virtual extern WdLetterStyle LetterStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x060014E4 RID: 5348
		// (set) Token: 0x060014E5 RID: 5349
		[DispId(105)]
		public virtual extern bool Letterhead { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x060014E6 RID: 5350
		// (set) Token: 0x060014E7 RID: 5351
		[DispId(106)]
		public virtual extern WdLetterheadLocation LetterheadLocation { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060014E8 RID: 5352
		// (set) Token: 0x060014E9 RID: 5353
		[DispId(107)]
		public virtual extern float LetterheadSize { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060014EA RID: 5354
		// (set) Token: 0x060014EB RID: 5355
		[DispId(108)]
		public virtual extern string RecipientName { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060014EC RID: 5356
		// (set) Token: 0x060014ED RID: 5357
		[DispId(109)]
		public virtual extern string RecipientAddress { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060014EE RID: 5358
		// (set) Token: 0x060014EF RID: 5359
		[DispId(110)]
		public virtual extern string Salutation { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060014F0 RID: 5360
		// (set) Token: 0x060014F1 RID: 5361
		[DispId(111)]
		public virtual extern WdSalutationType SalutationType { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060014F2 RID: 5362
		// (set) Token: 0x060014F3 RID: 5363
		[DispId(112)]
		public virtual extern string RecipientReference { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060014F4 RID: 5364
		// (set) Token: 0x060014F5 RID: 5365
		[DispId(114)]
		public virtual extern string MailingInstructions { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060014F6 RID: 5366
		// (set) Token: 0x060014F7 RID: 5367
		[DispId(115)]
		public virtual extern string AttentionLine { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060014F8 RID: 5368
		// (set) Token: 0x060014F9 RID: 5369
		[DispId(116)]
		public virtual extern string Subject { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060014FA RID: 5370
		// (set) Token: 0x060014FB RID: 5371
		[DispId(117)]
		public virtual extern int EnclosureNumber { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060014FC RID: 5372
		// (set) Token: 0x060014FD RID: 5373
		[DispId(118)]
		public virtual extern string CCList { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060014FE RID: 5374
		// (set) Token: 0x060014FF RID: 5375
		[DispId(119)]
		public virtual extern string ReturnAddress { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001500 RID: 5376
		// (set) Token: 0x06001501 RID: 5377
		[DispId(120)]
		public virtual extern string SenderName { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001502 RID: 5378
		// (set) Token: 0x06001503 RID: 5379
		[DispId(121)]
		public virtual extern string Closing { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001504 RID: 5380
		// (set) Token: 0x06001505 RID: 5381
		[DispId(122)]
		public virtual extern string SenderCompany { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001506 RID: 5382
		// (set) Token: 0x06001507 RID: 5383
		[DispId(123)]
		public virtual extern string SenderJobTitle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001508 RID: 5384
		// (set) Token: 0x06001509 RID: 5385
		[DispId(124)]
		public virtual extern string SenderInitials { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x0600150A RID: 5386
		// (set) Token: 0x0600150B RID: 5387
		[DispId(125)]
		public virtual extern bool InfoBlock { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x0600150C RID: 5388
		// (set) Token: 0x0600150D RID: 5389
		[DispId(126)]
		public virtual extern string RecipientCode { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x0600150E RID: 5390
		// (set) Token: 0x0600150F RID: 5391
		[DispId(127)]
		public virtual extern WdSalutationGender RecipientGender { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001510 RID: 5392
		// (set) Token: 0x06001511 RID: 5393
		[DispId(128)]
		public virtual extern string ReturnAddressShortForm { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06001512 RID: 5394
		// (set) Token: 0x06001513 RID: 5395
		[DispId(129)]
		public virtual extern string SenderCity { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001514 RID: 5396
		// (set) Token: 0x06001515 RID: 5397
		[DispId(130)]
		public virtual extern string SenderCode { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001516 RID: 5398
		// (set) Token: 0x06001517 RID: 5399
		[DispId(131)]
		public virtual extern WdSalutationGender SenderGender { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001518 RID: 5400
		// (set) Token: 0x06001519 RID: 5401
		[DispId(132)]
		public virtual extern string SenderReference { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
