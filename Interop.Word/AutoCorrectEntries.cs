using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000EF RID: 239
	[Guid("00020948-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface AutoCorrectEntries : IEnumerable
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000729 RID: 1833
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x0600072A RID: 1834
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x0600072B RID: 1835
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600072C RID: 1836
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x0600072D RID: 1837
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600072E RID: 1838
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoCorrectEntry Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x0600072F RID: 1839
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoCorrectEntry Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Value);

		// Token: 0x06000730 RID: 1840
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoCorrectEntry AddRichText([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
