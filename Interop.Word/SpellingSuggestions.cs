using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200015F RID: 351
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000209AA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SpellingSuggestions : IEnumerable
	{
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06000EE8 RID: 3816
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06000EE9 RID: 3817
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06000EEA RID: 3818
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000EEB RID: 3819
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06000EEC RID: 3820
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06000EED RID: 3821
		[DispId(2)]
		WdSpellingErrorType SpellingErrorType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EEE RID: 3822
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestion Item([In] int Index);
	}
}
