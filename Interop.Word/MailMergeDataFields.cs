using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200011B RID: 283
	[Guid("0002091A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface MailMergeDataFields : IEnumerable
	{
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060009CE RID: 2510
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060009CF RID: 2511
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060009D0 RID: 2512
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060009D1 RID: 2513
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060009D2 RID: 2514
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009D3 RID: 2515
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeDataField Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
