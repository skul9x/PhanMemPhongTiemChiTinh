using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013A RID: 314
	[DefaultMember("Item")]
	[Guid("00020984-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HeadersFooters : IEnumerable
	{
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000C3B RID: 3131
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000C3C RID: 3132
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000C3D RID: 3133
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C3E RID: 3134
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000C3F RID: 3135
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C40 RID: 3136
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HeaderFooter Item([In] WdHeaderFooterIndex Index);
	}
}
