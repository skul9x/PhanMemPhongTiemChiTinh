using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000273 RID: 627
	[Guid("C774F5EA-A539-4284-A1BE-30AEC052D899")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XSLTransforms : IEnumerable
	{
		// Token: 0x06001E75 RID: 7797
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06001E76 RID: 7798
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06001E77 RID: 7799
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06001E78 RID: 7800
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06001E79 RID: 7801
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F7B RID: 3963
		[DispId(0)]
		XSLTransform this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E7B RID: 7803
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XSLTransform Add([MarshalAs(UnmanagedType.BStr)] [In] string Location, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [In] bool InstallForAllUsers = false);
	}
}
