using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000139 RID: 313
	[Guid("00020983-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Tasks : IEnumerable
	{
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06000E2B RID: 3627
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06000E2C RID: 3628
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06000E2D RID: 3629
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E2E RID: 3630
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06000E2F RID: 3631
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000790 RID: 1936
		[DispId(0)]
		Task this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E31 RID: 3633
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000E32 RID: 3634
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExitWindows();
	}
}
