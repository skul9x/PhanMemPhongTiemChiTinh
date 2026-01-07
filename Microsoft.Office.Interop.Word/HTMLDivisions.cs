using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022D RID: 557
	[Guid("000209E8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HTMLDivisions : IEnumerable
	{
		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06001C74 RID: 7284
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06001C75 RID: 7285
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06001C76 RID: 7286
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C77 RID: 7287
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06001C78 RID: 7288
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06001C79 RID: 7289
		[DispId(2)]
		int NestingLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001C7A RID: 7290
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLDivision Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x17000E37 RID: 3639
		[DispId(0)]
		HTMLDivision this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
