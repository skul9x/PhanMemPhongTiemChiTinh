using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A3 RID: 675
	[Guid("44FEE887-6600-41AB-95A5-DE33C605116C")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathRecognizedFunctions : IEnumerable
	{
		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x0600203A RID: 8250
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x0600203B RID: 8251
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x0600203C RID: 8252
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600203D RID: 8253
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x0600203E RID: 8254
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001088 RID: 4232
		[DispId(0)]
		OMathRecognizedFunction this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002040 RID: 8256
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathRecognizedFunction Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
