using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000C5 RID: 197
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002096E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Languages : IEnumerable
	{
		// Token: 0x0600010F RID: 271
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000110 RID: 272
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000111 RID: 273
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000112 RID: 274
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000113 RID: 275
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000114 RID: 276
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Language Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
