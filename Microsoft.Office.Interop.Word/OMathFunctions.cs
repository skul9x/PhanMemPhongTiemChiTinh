using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000286 RID: 646
	[TypeLibType(4288)]
	[Guid("497142A4-16FD-42C6-BC58-15D89345FC21")]
	[ComImport]
	public interface OMathFunctions : IEnumerable
	{
		// Token: 0x06001F1A RID: 7962
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06001F1B RID: 7963
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06001F1C RID: 7964
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06001F1D RID: 7965
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06001F1E RID: 7966
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB2 RID: 4018
		[DispId(0)]
		OMathFunction this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001F20 RID: 7968
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] WdOMathFunctionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumArgs, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumCols);
	}
}
