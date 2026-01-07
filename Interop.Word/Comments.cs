using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F7 RID: 247
	[Guid("00020940-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Comments : IEnumerable
	{
		// Token: 0x06000784 RID: 1924
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000785 RID: 1925
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000786 RID: 1926
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000787 RID: 1927
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000788 RID: 1928
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000789 RID: 1929
		// (set) Token: 0x0600078A RID: 1930
		[DispId(1003)]
		string ShowBy { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600078B RID: 1931
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Item([In] int Index);

		// Token: 0x0600078C RID: 1932
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text);
	}
}
