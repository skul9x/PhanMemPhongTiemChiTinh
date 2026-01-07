using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000150 RID: 336
	[Guid("0002099A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FileConverters : IEnumerable
	{
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06000F1F RID: 3871
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06000F20 RID: 3872
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06000F21 RID: 3873
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06000F22 RID: 3874
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F23 RID: 3875
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06000F24 RID: 3876
		// (set) Token: 0x06000F25 RID: 3877
		[DispId(2)]
		WdChevronConvertRule ConvertMacWordChevrons { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000837 RID: 2103
		[DispId(0)]
		FileConverter this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
