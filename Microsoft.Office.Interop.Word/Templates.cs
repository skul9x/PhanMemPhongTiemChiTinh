using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CA RID: 202
	[Guid("000209A2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Templates : IEnumerable
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000340 RID: 832
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000341 RID: 833
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000342 RID: 834
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000343 RID: 835
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000344 RID: 836
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170001BA RID: 442
		[DispId(0)]
		Template this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000346 RID: 838
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadBuildingBlocks();
	}
}
