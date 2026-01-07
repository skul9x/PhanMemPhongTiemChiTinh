using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000EE RID: 238
	[Guid("00020949-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCorrect
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000709 RID: 1801
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600070A RID: 1802
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600070B RID: 1803
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600070C RID: 1804
		// (set) Token: 0x0600070D RID: 1805
		[DispId(1)]
		bool CorrectDays { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600070E RID: 1806
		// (set) Token: 0x0600070F RID: 1807
		[DispId(2)]
		bool CorrectInitialCaps { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000710 RID: 1808
		// (set) Token: 0x06000711 RID: 1809
		[DispId(3)]
		bool CorrectSentenceCaps { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000712 RID: 1810
		// (set) Token: 0x06000713 RID: 1811
		[DispId(4)]
		bool ReplaceText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000714 RID: 1812
		[DispId(6)]
		AutoCorrectEntries Entries { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000715 RID: 1813
		[DispId(7)]
		FirstLetterExceptions FirstLetterExceptions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000716 RID: 1814
		// (set) Token: 0x06000717 RID: 1815
		[DispId(8)]
		bool FirstLetterAutoAdd { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000718 RID: 1816
		[DispId(9)]
		TwoInitialCapsExceptions TwoInitialCapsExceptions { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		[DispId(10)]
		bool TwoInitialCapsAutoAdd { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600071B RID: 1819
		// (set) Token: 0x0600071C RID: 1820
		[DispId(11)]
		bool CorrectCapsLock { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600071D RID: 1821
		// (set) Token: 0x0600071E RID: 1822
		[DispId(12)]
		bool CorrectHangulAndAlphabet { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600071F RID: 1823
		[DispId(13)]
		HangulAndAlphabetExceptions HangulAndAlphabetExceptions { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000720 RID: 1824
		// (set) Token: 0x06000721 RID: 1825
		[DispId(14)]
		bool HangulAndAlphabetAutoAdd { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000722 RID: 1826
		// (set) Token: 0x06000723 RID: 1827
		[DispId(15)]
		bool ReplaceTextFromSpellingChecker { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000724 RID: 1828
		// (set) Token: 0x06000725 RID: 1829
		[DispId(16)]
		bool OtherCorrectionsAutoAdd { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000726 RID: 1830
		[DispId(17)]
		OtherCorrectionsExceptions OtherCorrectionsExceptions { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000727 RID: 1831
		// (set) Token: 0x06000728 RID: 1832
		[DispId(18)]
		bool CorrectKeyboardSetting { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
