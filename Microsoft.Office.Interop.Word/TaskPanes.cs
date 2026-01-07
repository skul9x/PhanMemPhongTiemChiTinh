using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000242 RID: 578
	[Guid("E6AAEC05-E543-4085-BA92-9BF7D2474F5C")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TaskPanes : IEnumerable
	{
		// Token: 0x06001D5C RID: 7516
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06001D5D RID: 7517
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06001D5E RID: 7518
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06001D5F RID: 7519
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06001D60 RID: 7520
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC9 RID: 3785
		[DispId(0)]
		TaskPane this[[In] WdTaskPanes Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
