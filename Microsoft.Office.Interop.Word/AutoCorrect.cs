using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EE RID: 238
	[Guid("00020949-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCorrect
	{
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000882 RID: 2178
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000883 RID: 2179
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000884 RID: 2180
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000885 RID: 2181
		// (set) Token: 0x06000886 RID: 2182
		[DispId(1)]
		bool CorrectDays { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000887 RID: 2183
		// (set) Token: 0x06000888 RID: 2184
		[DispId(2)]
		bool CorrectInitialCaps { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000889 RID: 2185
		// (set) Token: 0x0600088A RID: 2186
		[DispId(3)]
		bool CorrectSentenceCaps { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600088B RID: 2187
		// (set) Token: 0x0600088C RID: 2188
		[DispId(4)]
		bool ReplaceText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600088D RID: 2189
		[DispId(6)]
		AutoCorrectEntries Entries { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600088E RID: 2190
		[DispId(7)]
		FirstLetterExceptions FirstLetterExceptions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600088F RID: 2191
		// (set) Token: 0x06000890 RID: 2192
		[DispId(8)]
		bool FirstLetterAutoAdd { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000891 RID: 2193
		[DispId(9)]
		TwoInitialCapsExceptions TwoInitialCapsExceptions { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000892 RID: 2194
		// (set) Token: 0x06000893 RID: 2195
		[DispId(10)]
		bool TwoInitialCapsAutoAdd { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000894 RID: 2196
		// (set) Token: 0x06000895 RID: 2197
		[DispId(11)]
		bool CorrectCapsLock { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000896 RID: 2198
		// (set) Token: 0x06000897 RID: 2199
		[DispId(12)]
		bool CorrectHangulAndAlphabet { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000898 RID: 2200
		[DispId(13)]
		HangulAndAlphabetExceptions HangulAndAlphabetExceptions { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000899 RID: 2201
		// (set) Token: 0x0600089A RID: 2202
		[DispId(14)]
		bool HangulAndAlphabetAutoAdd { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600089B RID: 2203
		// (set) Token: 0x0600089C RID: 2204
		[DispId(15)]
		bool ReplaceTextFromSpellingChecker { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600089D RID: 2205
		// (set) Token: 0x0600089E RID: 2206
		[DispId(16)]
		bool OtherCorrectionsAutoAdd { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600089F RID: 2207
		[DispId(17)]
		OtherCorrectionsExceptions OtherCorrectionsExceptions { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060008A0 RID: 2208
		// (set) Token: 0x060008A1 RID: 2209
		[DispId(18)]
		bool CorrectKeyboardSetting { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060008A2 RID: 2210
		// (set) Token: 0x060008A3 RID: 2211
		[DispId(19)]
		bool CorrectTableCells { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060008A4 RID: 2212
		// (set) Token: 0x060008A5 RID: 2213
		[DispId(20)]
		bool DisplayAutoCorrectOptions { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
