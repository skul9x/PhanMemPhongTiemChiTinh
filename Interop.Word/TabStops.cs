using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000E2 RID: 226
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020955-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TabStops : IEnumerable
	{
		// Token: 0x06000535 RID: 1333
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000536 RID: 1334
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000537 RID: 1335
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000538 RID: 1336
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000539 RID: 1337
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600053A RID: 1338
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x0600053B RID: 1339
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Add([In] float Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Leader);

		// Token: 0x0600053C RID: 1340
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x0600053D RID: 1341
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop Before([In] float Position);

		// Token: 0x0600053E RID: 1342
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TabStop After([In] float Position);
	}
}
