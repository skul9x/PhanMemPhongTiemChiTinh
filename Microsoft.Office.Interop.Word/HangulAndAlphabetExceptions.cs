using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016D RID: 365
	[TypeLibType(4288)]
	[Guid("000209D1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HangulAndAlphabetExceptions : IEnumerable
	{
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060013F4 RID: 5108
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060013F5 RID: 5109
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x060013F6 RID: 5110
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060013F7 RID: 5111
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x060013F8 RID: 5112
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE0 RID: 2784
		[DispId(0)]
		HangulAndAlphabetException this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060013FA RID: 5114
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HangulAndAlphabetException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
