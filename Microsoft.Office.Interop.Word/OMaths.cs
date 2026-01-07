using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000284 RID: 644
	[TypeLibType(4288)]
	[Guid("873E774B-926A-4CB1-878D-635A45187595")]
	[ComImport]
	public interface OMaths : IEnumerable
	{
		// Token: 0x06001EF6 RID: 7926
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06001EF7 RID: 7927
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06001EF8 RID: 7928
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06001EF9 RID: 7929
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06001EFA RID: 7930
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F9C RID: 3996
		[DispId(0)]
		OMath this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001EFC RID: 7932
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Linearize();

		// Token: 0x06001EFD RID: 7933
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BuildUp();

		// Token: 0x06001EFE RID: 7934
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
