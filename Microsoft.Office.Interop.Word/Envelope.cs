using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011D RID: 285
	[DefaultMember("DefaultSize")]
	[Guid("00020918-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Envelope
	{
		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000B85 RID: 2949
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000B86 RID: 2950
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000B87 RID: 2951
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000B88 RID: 2952
		[DispId(1)]
		Range Address { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000B89 RID: 2953
		[DispId(2)]
		Range ReturnAddress { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000B8A RID: 2954
		// (set) Token: 0x06000B8B RID: 2955
		[DispId(4)]
		bool DefaultPrintBarCode { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000B8C RID: 2956
		// (set) Token: 0x06000B8D RID: 2957
		[DispId(5)]
		bool DefaultPrintFIMA { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000B8E RID: 2958
		// (set) Token: 0x06000B8F RID: 2959
		[DispId(6)]
		float DefaultHeight { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000B90 RID: 2960
		// (set) Token: 0x06000B91 RID: 2961
		[DispId(7)]
		float DefaultWidth { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000B92 RID: 2962
		// (set) Token: 0x06000B93 RID: 2963
		[DispId(0)]
		[IndexerName("DefaultSize")]
		string DefaultSize { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000B94 RID: 2964
		// (set) Token: 0x06000B95 RID: 2965
		[DispId(9)]
		bool DefaultOmitReturnAddress { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000B96 RID: 2966
		// (set) Token: 0x06000B97 RID: 2967
		[DispId(12)]
		WdPaperTray FeedSource { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000B98 RID: 2968
		// (set) Token: 0x06000B99 RID: 2969
		[DispId(13)]
		float AddressFromLeft { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000B9A RID: 2970
		// (set) Token: 0x06000B9B RID: 2971
		[DispId(14)]
		float AddressFromTop { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000B9C RID: 2972
		// (set) Token: 0x06000B9D RID: 2973
		[DispId(15)]
		float ReturnAddressFromLeft { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000B9E RID: 2974
		// (set) Token: 0x06000B9F RID: 2975
		[DispId(16)]
		float ReturnAddressFromTop { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000BA0 RID: 2976
		[DispId(17)]
		Style AddressStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000BA1 RID: 2977
		[DispId(18)]
		Style ReturnAddressStyle { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000BA2 RID: 2978
		// (set) Token: 0x06000BA3 RID: 2979
		[DispId(19)]
		WdEnvelopeOrientation DefaultOrientation { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000BA4 RID: 2980
		// (set) Token: 0x06000BA5 RID: 2981
		[DispId(20)]
		bool DefaultFaceUp { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BA6 RID: 2982
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x06000BA7 RID: 2983
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation);

		// Token: 0x06000BA8 RID: 2984
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateDocument();

		// Token: 0x06000BA9 RID: 2985
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Options();

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000BAA RID: 2986
		// (set) Token: 0x06000BAB RID: 2987
		[DispId(22)]
		bool Vertical { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000BAC RID: 2988
		// (set) Token: 0x06000BAD RID: 2989
		[DispId(23)]
		float RecipientNamefromLeft { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000BAE RID: 2990
		// (set) Token: 0x06000BAF RID: 2991
		[DispId(24)]
		float RecipientNamefromTop { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000BB0 RID: 2992
		// (set) Token: 0x06000BB1 RID: 2993
		[DispId(25)]
		float RecipientPostalfromLeft { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000BB2 RID: 2994
		// (set) Token: 0x06000BB3 RID: 2995
		[DispId(26)]
		float RecipientPostalfromTop { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000BB4 RID: 2996
		// (set) Token: 0x06000BB5 RID: 2997
		[DispId(27)]
		float SenderNamefromLeft { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000BB6 RID: 2998
		// (set) Token: 0x06000BB7 RID: 2999
		[DispId(28)]
		float SenderNamefromTop { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000BB8 RID: 3000
		// (set) Token: 0x06000BB9 RID: 3001
		[DispId(29)]
		float SenderPostalfromLeft { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000BBA RID: 3002
		// (set) Token: 0x06000BBB RID: 3003
		[DispId(30)]
		float SenderPostalfromTop { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BBC RID: 3004
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromTop);

		// Token: 0x06000BBD RID: 3005
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtractAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OmitReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintBarCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintFIMA, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Size, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FeedSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressFromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultFaceUp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultOrientation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintEPostage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Vertical, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientPostalfromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderNamefromTop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromLeft, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderPostalfromTop);
	}
}
