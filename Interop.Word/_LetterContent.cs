using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000159 RID: 345
	[Guid("000209A1-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _LetterContent
	{
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06000E1F RID: 3615
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06000E20 RID: 3616
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06000E21 RID: 3617
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06000E22 RID: 3618
		[DispId(10)]
		LetterContent Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06000E23 RID: 3619
		// (set) Token: 0x06000E24 RID: 3620
		[DispId(101)]
		string DateFormat { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06000E25 RID: 3621
		// (set) Token: 0x06000E26 RID: 3622
		[DispId(102)]
		bool IncludeHeaderFooter { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06000E27 RID: 3623
		// (set) Token: 0x06000E28 RID: 3624
		[DispId(103)]
		string PageDesign { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06000E29 RID: 3625
		// (set) Token: 0x06000E2A RID: 3626
		[DispId(104)]
		WdLetterStyle LetterStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06000E2B RID: 3627
		// (set) Token: 0x06000E2C RID: 3628
		[DispId(105)]
		bool Letterhead { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06000E2D RID: 3629
		// (set) Token: 0x06000E2E RID: 3630
		[DispId(106)]
		WdLetterheadLocation LetterheadLocation { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06000E2F RID: 3631
		// (set) Token: 0x06000E30 RID: 3632
		[DispId(107)]
		float LetterheadSize { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06000E31 RID: 3633
		// (set) Token: 0x06000E32 RID: 3634
		[DispId(108)]
		string RecipientName { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000E33 RID: 3635
		// (set) Token: 0x06000E34 RID: 3636
		[DispId(109)]
		string RecipientAddress { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000E35 RID: 3637
		// (set) Token: 0x06000E36 RID: 3638
		[DispId(110)]
		string Salutation { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000E37 RID: 3639
		// (set) Token: 0x06000E38 RID: 3640
		[DispId(111)]
		WdSalutationType SalutationType { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000E39 RID: 3641
		// (set) Token: 0x06000E3A RID: 3642
		[DispId(112)]
		string RecipientReference { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000E3B RID: 3643
		// (set) Token: 0x06000E3C RID: 3644
		[DispId(114)]
		string MailingInstructions { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000E3D RID: 3645
		// (set) Token: 0x06000E3E RID: 3646
		[DispId(115)]
		string AttentionLine { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000E3F RID: 3647
		// (set) Token: 0x06000E40 RID: 3648
		[DispId(116)]
		string Subject { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000E41 RID: 3649
		// (set) Token: 0x06000E42 RID: 3650
		[DispId(117)]
		int EnclosureNumber { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000E43 RID: 3651
		// (set) Token: 0x06000E44 RID: 3652
		[DispId(118)]
		string CCList { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000E45 RID: 3653
		// (set) Token: 0x06000E46 RID: 3654
		[DispId(119)]
		string ReturnAddress { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000E47 RID: 3655
		// (set) Token: 0x06000E48 RID: 3656
		[DispId(120)]
		string SenderName { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000E49 RID: 3657
		// (set) Token: 0x06000E4A RID: 3658
		[DispId(121)]
		string Closing { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000E4B RID: 3659
		// (set) Token: 0x06000E4C RID: 3660
		[DispId(122)]
		string SenderCompany { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000E4D RID: 3661
		// (set) Token: 0x06000E4E RID: 3662
		[DispId(123)]
		string SenderJobTitle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000E4F RID: 3663
		// (set) Token: 0x06000E50 RID: 3664
		[DispId(124)]
		string SenderInitials { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000E51 RID: 3665
		// (set) Token: 0x06000E52 RID: 3666
		[DispId(125)]
		bool InfoBlock { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000E53 RID: 3667
		// (set) Token: 0x06000E54 RID: 3668
		[DispId(126)]
		string RecipientCode { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000E55 RID: 3669
		// (set) Token: 0x06000E56 RID: 3670
		[DispId(127)]
		WdSalutationGender RecipientGender { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000E57 RID: 3671
		// (set) Token: 0x06000E58 RID: 3672
		[DispId(128)]
		string ReturnAddressShortForm { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000E59 RID: 3673
		// (set) Token: 0x06000E5A RID: 3674
		[DispId(129)]
		string SenderCity { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000E5B RID: 3675
		// (set) Token: 0x06000E5C RID: 3676
		[DispId(130)]
		string SenderCode { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000E5D RID: 3677
		// (set) Token: 0x06000E5E RID: 3678
		[DispId(131)]
		WdSalutationGender SenderGender { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000E5F RID: 3679
		// (set) Token: 0x06000E60 RID: 3680
		[DispId(132)]
		string SenderReference { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
