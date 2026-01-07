using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200024B RID: 587
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020879-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Dialogs
	{
		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06002A33 RID: 10803
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06002A34 RID: 10804
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06002A35 RID: 10805
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06002A36 RID: 10806
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06002A37 RID: 10807
		[DispId(170)]
		Dialog Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001513 RID: 5395
		[DispId(0)]
		[IndexerName("_Default")]
		Dialog this[[In] XlBuiltInDialog Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002A39 RID: 10809
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
