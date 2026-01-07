using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EA RID: 234
	[TypeLibType(4288)]
	[Guid("0002094D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Tables : IEnumerable
	{
		// Token: 0x0600080A RID: 2058
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600080B RID: 2059
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600080C RID: 2060
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600080D RID: 2061
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600080E RID: 2062
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000431 RID: 1073
		[DispId(0)]
		Table this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000810 RID: 2064
		[TypeLibFunc(64)]
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns);

		// Token: 0x06000811 RID: 2065
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior);

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000812 RID: 2066
		[DispId(100)]
		int NestingLevel { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
