using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000135 RID: 309
	[TypeLibType(4288)]
	[Guid("0002097F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AddIns : IEnumerable
	{
		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000DF8 RID: 3576
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000DF9 RID: 3577
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000DFA RID: 3578
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000DFB RID: 3579
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000DFC RID: 3580
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000770 RID: 1904
		[DispId(0)]
		AddIn this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000DFE RID: 3582
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AddIn Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Install);

		// Token: 0x06000DFF RID: 3583
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unload([In] bool RemoveFromList);
	}
}
