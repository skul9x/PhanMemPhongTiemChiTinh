using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000221 RID: 545
	[Guid("000209DB-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailOptions
	{
		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001B86 RID: 7046
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001B87 RID: 7047
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001B88 RID: 7048
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06001B89 RID: 7049
		// (set) Token: 0x06001B8A RID: 7050
		[DispId(103)]
		bool UseThemeStyle { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06001B8B RID: 7051
		// (set) Token: 0x06001B8C RID: 7052
		[DispId(106)]
		string MarkCommentsWith { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06001B8D RID: 7053
		// (set) Token: 0x06001B8E RID: 7054
		[DispId(107)]
		bool MarkComments { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06001B8F RID: 7055
		[DispId(108)]
		EmailSignature EmailSignature { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06001B90 RID: 7056
		[DispId(109)]
		Style ComposeStyle { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001B91 RID: 7057
		[DispId(110)]
		Style ReplyStyle { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001B92 RID: 7058
		// (set) Token: 0x06001B93 RID: 7059
		[DispId(114)]
		string ThemeName { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001B94 RID: 7060
		[DispId(111)]
		bool Dummy1 { [TypeLibFunc(64)] [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06001B95 RID: 7061
		[DispId(112)]
		bool Dummy2 { [DispId(112)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B96 RID: 7062
		[DispId(113)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dummy3();

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06001B97 RID: 7063
		// (set) Token: 0x06001B98 RID: 7064
		[DispId(116)]
		bool NewColorOnReply { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06001B99 RID: 7065
		[DispId(117)]
		Style PlainTextStyle { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06001B9A RID: 7066
		// (set) Token: 0x06001B9B RID: 7067
		[DispId(118)]
		bool UseThemeStyleOnReply { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001B9C RID: 7068
		// (set) Token: 0x06001B9D RID: 7069
		[DispId(260)]
		bool AutoFormatAsYouTypeApplyHeadings { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001B9E RID: 7070
		// (set) Token: 0x06001B9F RID: 7071
		[DispId(261)]
		bool AutoFormatAsYouTypeApplyBorders { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001BA0 RID: 7072
		// (set) Token: 0x06001BA1 RID: 7073
		[DispId(262)]
		bool AutoFormatAsYouTypeApplyBulletedLists { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001BA2 RID: 7074
		// (set) Token: 0x06001BA3 RID: 7075
		[DispId(263)]
		bool AutoFormatAsYouTypeApplyNumberedLists { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06001BA4 RID: 7076
		// (set) Token: 0x06001BA5 RID: 7077
		[DispId(264)]
		bool AutoFormatAsYouTypeReplaceQuotes { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06001BA6 RID: 7078
		// (set) Token: 0x06001BA7 RID: 7079
		[DispId(265)]
		bool AutoFormatAsYouTypeReplaceSymbols { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06001BA8 RID: 7080
		// (set) Token: 0x06001BA9 RID: 7081
		[DispId(266)]
		bool AutoFormatAsYouTypeReplaceOrdinals { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06001BAA RID: 7082
		// (set) Token: 0x06001BAB RID: 7083
		[DispId(267)]
		bool AutoFormatAsYouTypeReplaceFractions { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06001BAC RID: 7084
		// (set) Token: 0x06001BAD RID: 7085
		[DispId(268)]
		bool AutoFormatAsYouTypeReplacePlainTextEmphasis { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06001BAE RID: 7086
		// (set) Token: 0x06001BAF RID: 7087
		[DispId(269)]
		bool AutoFormatAsYouTypeFormatListItemBeginning { [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06001BB0 RID: 7088
		// (set) Token: 0x06001BB1 RID: 7089
		[DispId(270)]
		bool AutoFormatAsYouTypeDefineStyles { [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06001BB2 RID: 7090
		// (set) Token: 0x06001BB3 RID: 7091
		[DispId(272)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06001BB4 RID: 7092
		// (set) Token: 0x06001BB5 RID: 7093
		[DispId(290)]
		bool AutoFormatAsYouTypeApplyTables { [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06001BB6 RID: 7094
		// (set) Token: 0x06001BB7 RID: 7095
		[DispId(297)]
		bool AutoFormatAsYouTypeApplyFirstIndents { [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06001BB8 RID: 7096
		// (set) Token: 0x06001BB9 RID: 7097
		[DispId(298)]
		bool AutoFormatAsYouTypeApplyDates { [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06001BBA RID: 7098
		// (set) Token: 0x06001BBB RID: 7099
		[DispId(299)]
		bool AutoFormatAsYouTypeApplyClosings { [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06001BBC RID: 7100
		// (set) Token: 0x06001BBD RID: 7101
		[DispId(300)]
		bool AutoFormatAsYouTypeMatchParentheses { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06001BBE RID: 7102
		// (set) Token: 0x06001BBF RID: 7103
		[DispId(301)]
		bool AutoFormatAsYouTypeReplaceFarEastDashes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06001BC0 RID: 7104
		// (set) Token: 0x06001BC1 RID: 7105
		[DispId(302)]
		bool AutoFormatAsYouTypeDeleteAutoSpaces { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06001BC2 RID: 7106
		// (set) Token: 0x06001BC3 RID: 7107
		[DispId(303)]
		bool AutoFormatAsYouTypeInsertClosings { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06001BC4 RID: 7108
		// (set) Token: 0x06001BC5 RID: 7109
		[DispId(304)]
		bool AutoFormatAsYouTypeAutoLetterWizard { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001BC6 RID: 7110
		// (set) Token: 0x06001BC7 RID: 7111
		[DispId(305)]
		bool AutoFormatAsYouTypeInsertOvers { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001BC8 RID: 7112
		// (set) Token: 0x06001BC9 RID: 7113
		[DispId(306)]
		bool RelyOnCSS { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001BCA RID: 7114
		// (set) Token: 0x06001BCB RID: 7115
		[DispId(307)]
		WdEmailHTMLFidelity HTMLFidelity { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06001BCC RID: 7116
		// (set) Token: 0x06001BCD RID: 7117
		[DispId(308)]
		bool EmbedSmartTag { [DispId(308)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06001BCE RID: 7118
		// (set) Token: 0x06001BCF RID: 7119
		[DispId(309)]
		bool TabIndentKey { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
