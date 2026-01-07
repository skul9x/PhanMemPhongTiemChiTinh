using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000C6 RID: 198
	[DefaultMember("NameLocal")]
	[Guid("0002096D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Language
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000115 RID: 277
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000116 RID: 278
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000117 RID: 279
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000118 RID: 280
		[DispId(10)]
		WdLanguageID ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000119 RID: 281
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600011A RID: 282
		[DispId(12)]
		string Name { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600011B RID: 283
		[DispId(13)]
		Dictionary ActiveGrammarDictionary { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600011C RID: 284
		[DispId(14)]
		Dictionary ActiveHyphenationDictionary { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600011D RID: 285
		[DispId(15)]
		Dictionary ActiveSpellingDictionary { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600011E RID: 286
		[DispId(16)]
		Dictionary ActiveThesaurusDictionary { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600011F RID: 287
		// (set) Token: 0x06000120 RID: 288
		[DispId(17)]
		string DefaultWritingStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000121 RID: 289
		[DispId(18)]
		object WritingStyleList { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000122 RID: 290
		// (set) Token: 0x06000123 RID: 291
		[DispId(19)]
		WdDictionaryType SpellingDictionaryType { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
