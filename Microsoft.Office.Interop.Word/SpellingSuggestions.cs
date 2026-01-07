using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015F RID: 351
	[TypeLibType(4288)]
	[Guid("000209AA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SpellingSuggestions : IEnumerable
	{
		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06001191 RID: 4497
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06001192 RID: 4498
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06001193 RID: 4499
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001194 RID: 4500
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001195 RID: 4501
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001196 RID: 4502
		[DispId(2)]
		WdSpellingErrorType SpellingErrorType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000998 RID: 2456
		[DispId(0)]
		SpellingSuggestion this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
