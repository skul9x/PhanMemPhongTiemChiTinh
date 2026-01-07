using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001EC RID: 492
	[ClassInterface(0)]
	[Guid("000209F1-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class LetterContentClass : _LetterContent, LetterContent
	{
		// Token: 0x06001B22 RID: 6946
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LetterContentClass();

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06001B23 RID: 6947
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06001B24 RID: 6948
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06001B25 RID: 6949
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06001B26 RID: 6950
		[DispId(10)]
		public virtual extern LetterContent Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06001B27 RID: 6951
		// (set) Token: 0x06001B28 RID: 6952
		[DispId(101)]
		public virtual extern string DateFormat { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06001B29 RID: 6953
		// (set) Token: 0x06001B2A RID: 6954
		[DispId(102)]
		public virtual extern bool IncludeHeaderFooter { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06001B2B RID: 6955
		// (set) Token: 0x06001B2C RID: 6956
		[DispId(103)]
		public virtual extern string PageDesign { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06001B2D RID: 6957
		// (set) Token: 0x06001B2E RID: 6958
		[DispId(104)]
		public virtual extern WdLetterStyle LetterStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06001B2F RID: 6959
		// (set) Token: 0x06001B30 RID: 6960
		[DispId(105)]
		public virtual extern bool Letterhead { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06001B31 RID: 6961
		// (set) Token: 0x06001B32 RID: 6962
		[DispId(106)]
		public virtual extern WdLetterheadLocation LetterheadLocation { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06001B33 RID: 6963
		// (set) Token: 0x06001B34 RID: 6964
		[DispId(107)]
		public virtual extern float LetterheadSize { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06001B35 RID: 6965
		// (set) Token: 0x06001B36 RID: 6966
		[DispId(108)]
		public virtual extern string RecipientName { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06001B37 RID: 6967
		// (set) Token: 0x06001B38 RID: 6968
		[DispId(109)]
		public virtual extern string RecipientAddress { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06001B39 RID: 6969
		// (set) Token: 0x06001B3A RID: 6970
		[DispId(110)]
		public virtual extern string Salutation { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001B3B RID: 6971
		// (set) Token: 0x06001B3C RID: 6972
		[DispId(111)]
		public virtual extern WdSalutationType SalutationType { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001B3D RID: 6973
		// (set) Token: 0x06001B3E RID: 6974
		[DispId(112)]
		public virtual extern string RecipientReference { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06001B3F RID: 6975
		// (set) Token: 0x06001B40 RID: 6976
		[DispId(114)]
		public virtual extern string MailingInstructions { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001B41 RID: 6977
		// (set) Token: 0x06001B42 RID: 6978
		[DispId(115)]
		public virtual extern string AttentionLine { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001B43 RID: 6979
		// (set) Token: 0x06001B44 RID: 6980
		[DispId(116)]
		public virtual extern string Subject { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001B45 RID: 6981
		// (set) Token: 0x06001B46 RID: 6982
		[DispId(117)]
		public virtual extern int EnclosureNumber { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06001B47 RID: 6983
		// (set) Token: 0x06001B48 RID: 6984
		[DispId(118)]
		public virtual extern string CCList { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06001B49 RID: 6985
		// (set) Token: 0x06001B4A RID: 6986
		[DispId(119)]
		public virtual extern string ReturnAddress { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06001B4B RID: 6987
		// (set) Token: 0x06001B4C RID: 6988
		[DispId(120)]
		public virtual extern string SenderName { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06001B4D RID: 6989
		// (set) Token: 0x06001B4E RID: 6990
		[DispId(121)]
		public virtual extern string Closing { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06001B4F RID: 6991
		// (set) Token: 0x06001B50 RID: 6992
		[DispId(122)]
		public virtual extern string SenderCompany { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06001B51 RID: 6993
		// (set) Token: 0x06001B52 RID: 6994
		[DispId(123)]
		public virtual extern string SenderJobTitle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001B53 RID: 6995
		// (set) Token: 0x06001B54 RID: 6996
		[DispId(124)]
		public virtual extern string SenderInitials { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001B55 RID: 6997
		// (set) Token: 0x06001B56 RID: 6998
		[DispId(125)]
		public virtual extern bool InfoBlock { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001B57 RID: 6999
		// (set) Token: 0x06001B58 RID: 7000
		[DispId(126)]
		public virtual extern string RecipientCode { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001B59 RID: 7001
		// (set) Token: 0x06001B5A RID: 7002
		[DispId(127)]
		public virtual extern WdSalutationGender RecipientGender { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001B5B RID: 7003
		// (set) Token: 0x06001B5C RID: 7004
		[DispId(128)]
		public virtual extern string ReturnAddressShortForm { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06001B5D RID: 7005
		// (set) Token: 0x06001B5E RID: 7006
		[DispId(129)]
		public virtual extern string SenderCity { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06001B5F RID: 7007
		// (set) Token: 0x06001B60 RID: 7008
		[DispId(130)]
		public virtual extern string SenderCode { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001B61 RID: 7009
		// (set) Token: 0x06001B62 RID: 7010
		[DispId(131)]
		public virtual extern WdSalutationGender SenderGender { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06001B63 RID: 7011
		// (set) Token: 0x06001B64 RID: 7012
		[DispId(132)]
		public virtual extern string SenderReference { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
