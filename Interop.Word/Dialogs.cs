using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000125 RID: 293
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020910-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Dialogs : IEnumerable
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000A7B RID: 2683
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000A7C RID: 2684
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000A7D RID: 2685
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A7E RID: 2686
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000A7F RID: 2687
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A80 RID: 2688
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dialog Item([In] WdWordDialog Index);
	}
}
