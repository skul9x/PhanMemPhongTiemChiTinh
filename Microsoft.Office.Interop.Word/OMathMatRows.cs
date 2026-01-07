using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000295 RID: 661
	[Guid("1B426348-607D-433C-9216-C5D2BF0EF31F")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathMatRows : IEnumerable
	{
		// Token: 0x06001FC2 RID: 8130
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06001FC3 RID: 8131
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06001FC4 RID: 8132
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06001FC5 RID: 8133
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06001FC6 RID: 8134
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700102F RID: 4143
		[DispId(0)]
		OMathMatRow this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001FC8 RID: 8136
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathMatRow Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeRow);
	}
}
