using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000230 RID: 560
	[Guid("000209EB-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface DiagramNodes : IEnumerable
	{
		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06001C99 RID: 7321
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06001C9A RID: 7322
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001C9B RID: 7323
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06001C9C RID: 7324
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06001C9D RID: 7325
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E4C RID: 3660
		[DispId(0)]
		DiagramNode this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001C9F RID: 7327
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
