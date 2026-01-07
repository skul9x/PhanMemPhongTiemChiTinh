using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200010C RID: 268
	[Guid("00020929-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FormFields : IEnumerable
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060008EE RID: 2286
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060008EF RID: 2287
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060008F0 RID: 2288
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060008F1 RID: 2289
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060008F2 RID: 2290
		// (set) Token: 0x060008F3 RID: 2291
		[DispId(2)]
		bool Shaded { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008F4 RID: 2292
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060008F5 RID: 2293
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FormField Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060008F6 RID: 2294
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FormField Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] WdFieldType Type);
	}
}
