using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000228 RID: 552
	[Guid("000209DF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OtherCorrectionsExceptions : IEnumerable
	{
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06001C49 RID: 7241
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06001C4A RID: 7242
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06001C4B RID: 7243
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C4C RID: 7244
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06001C4D RID: 7245
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E18 RID: 3608
		[DispId(0)]
		OtherCorrectionsException this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001C4F RID: 7247
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OtherCorrectionsException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
