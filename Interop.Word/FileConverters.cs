using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000150 RID: 336
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002099A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileConverters : IEnumerable
	{
		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000D23 RID: 3363
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000D24 RID: 3364
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000D25 RID: 3365
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000D26 RID: 3366
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D27 RID: 3367
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000D28 RID: 3368
		// (set) Token: 0x06000D29 RID: 3369
		[DispId(2)]
		WdChevronConvertRule ConvertMacWordChevrons { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D2A RID: 3370
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FileConverter Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
