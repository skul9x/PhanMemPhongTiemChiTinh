using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C6 RID: 198
	[TypeLibType(4288)]
	[Guid("0002096D-0000-0000-C000-000000000046")]
	[DefaultMember("NameLocal")]
	[ComImport]
	public interface Language
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600014D RID: 333
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600014E RID: 334
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600014F RID: 335
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000150 RID: 336
		[DispId(10)]
		WdLanguageID ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000151 RID: 337
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000152 RID: 338
		[DispId(12)]
		string Name { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000153 RID: 339
		[DispId(13)]
		Dictionary ActiveGrammarDictionary { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000154 RID: 340
		[DispId(14)]
		Dictionary ActiveHyphenationDictionary { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000155 RID: 341
		[DispId(15)]
		Dictionary ActiveSpellingDictionary { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000156 RID: 342
		[DispId(16)]
		Dictionary ActiveThesaurusDictionary { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000157 RID: 343
		// (set) Token: 0x06000158 RID: 344
		[DispId(17)]
		string DefaultWritingStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000159 RID: 345
		[DispId(18)]
		object WritingStyleList { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600015A RID: 346
		// (set) Token: 0x0600015B RID: 347
		[DispId(19)]
		WdDictionaryType SpellingDictionaryType { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
