using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F1 RID: 241
	[TypeLibType(4288)]
	[Guid("00020946-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface FirstLetterExceptions : IEnumerable
	{
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600073C RID: 1852
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600073D RID: 1853
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600073E RID: 1854
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600073F RID: 1855
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000740 RID: 1856
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000741 RID: 1857
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FirstLetterException Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000742 RID: 1858
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FirstLetterException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
