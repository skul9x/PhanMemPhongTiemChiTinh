using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000FF RID: 255
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020937-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoTextEntries : IEnumerable
	{
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000805 RID: 2053
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000806 RID: 2054
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000807 RID: 2055
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000808 RID: 2056
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000809 RID: 2057
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600080A RID: 2058
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x0600080B RID: 2059
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x0600080C RID: 2060
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AutoTextEntry AppendToSpike([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
