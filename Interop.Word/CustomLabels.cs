using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200011F RID: 287
	[Guid("00020916-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface CustomLabels : IEnumerable
	{
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000A0A RID: 2570
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000A0B RID: 2571
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000A0C RID: 2572
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A0D RID: 2573
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000A0E RID: 2574
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A0F RID: 2575
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomLabel Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000A10 RID: 2576
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomLabel Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DotMatrix);
	}
}
