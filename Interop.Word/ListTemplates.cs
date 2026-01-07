using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000146 RID: 326
	[TypeLibType(4288)]
	[Guid("00020990-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface ListTemplates : IEnumerable
	{
		// Token: 0x06000CC8 RID: 3272
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000CC9 RID: 3273
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000CCA RID: 3274
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000CCB RID: 3275
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000CCC RID: 3276
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CCD RID: 3277
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListTemplate Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000CCE RID: 3278
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListTemplate Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutlineNumbered, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);
	}
}
