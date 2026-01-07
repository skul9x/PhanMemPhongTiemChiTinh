using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000239 RID: 569
	[TypeLibType(4288)]
	[Guid("799A6814-EA41-11D3-87CC-00105AA31A34")]
	[ComImport]
	public interface MappedDataFields : IEnumerable
	{
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06001CEC RID: 7404
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06001CED RID: 7405
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06001CEE RID: 7406
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06001CEF RID: 7407
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001CF0 RID: 7408
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E88 RID: 3720
		[DispId(0)]
		MappedDataField this[[In] WdMappedDataFields Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
