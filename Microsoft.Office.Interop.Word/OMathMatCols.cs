using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000296 RID: 662
	[Guid("EFC71F9C-7F42-4CD4-A7A7-970D7A48CD27")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathMatCols : IEnumerable
	{
		// Token: 0x06001FC9 RID: 8137
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06001FCA RID: 8138
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06001FCB RID: 8139
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06001FCC RID: 8140
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06001FCD RID: 8141
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001034 RID: 4148
		[DispId(0)]
		OMathMatCol this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001FCF RID: 8143
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathMatCol Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeCol);
	}
}
