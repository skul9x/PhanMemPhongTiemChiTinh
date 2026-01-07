using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F3 RID: 243
	[Guid("00020944-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TwoInitialCapsExceptions : IEnumerable
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060008C6 RID: 2246
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060008C7 RID: 2247
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060008C8 RID: 2248
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060008C9 RID: 2249
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060008CA RID: 2250
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049A RID: 1178
		[DispId(0)]
		TwoInitialCapsException this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060008CC RID: 2252
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TwoInitialCapsException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
