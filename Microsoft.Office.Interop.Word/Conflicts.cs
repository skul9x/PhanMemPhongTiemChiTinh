using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200033F RID: 831
	[Guid("C2B83A65-B061-4469-83B6-8877437CB8A0")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Conflicts : IEnumerable
	{
		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060025AB RID: 9643
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060025AC RID: 9644
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060025AD RID: 9645
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060025AE RID: 9646
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060025AF RID: 9647
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013DE RID: 5086
		[DispId(0)]
		Conflict this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060025B1 RID: 9649
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAll();

		// Token: 0x060025B2 RID: 9650
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAll();
	}
}
