using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D0 RID: 464
	[Guid("00024465-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISpellingOptions
	{
		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x0600202B RID: 8235
		// (set) Token: 0x0600202C RID: 8236
		[DispId(2220)]
		int DictLang { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x0600202D RID: 8237
		// (set) Token: 0x0600202E RID: 8238
		[DispId(2221)]
		string UserDict { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x0600202F RID: 8239
		// (set) Token: 0x06002030 RID: 8240
		[DispId(2222)]
		bool IgnoreCaps { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06002031 RID: 8241
		// (set) Token: 0x06002032 RID: 8242
		[DispId(2223)]
		bool SuggestMainOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06002033 RID: 8243
		// (set) Token: 0x06002034 RID: 8244
		[DispId(2224)]
		bool IgnoreMixedDigits { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06002035 RID: 8245
		// (set) Token: 0x06002036 RID: 8246
		[DispId(2225)]
		bool IgnoreFileNames { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06002037 RID: 8247
		// (set) Token: 0x06002038 RID: 8248
		[DispId(2226)]
		bool GermanPostReform { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06002039 RID: 8249
		// (set) Token: 0x0600203A RID: 8250
		[DispId(2227)]
		bool KoreanCombineAux { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600203B RID: 8251
		// (set) Token: 0x0600203C RID: 8252
		[DispId(2228)]
		bool KoreanUseAutoChangeList { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x0600203D RID: 8253
		// (set) Token: 0x0600203E RID: 8254
		[DispId(2229)]
		bool KoreanProcessCompound { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x0600203F RID: 8255
		// (set) Token: 0x06002040 RID: 8256
		[DispId(2230)]
		XlHebrewModes HebrewModes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06002041 RID: 8257
		// (set) Token: 0x06002042 RID: 8258
		[DispId(2231)]
		XlArabicModes ArabicModes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
