using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000320 RID: 800
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000244A0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Ranges
	{
		// Token: 0x170020F1 RID: 8433
		// (get) Token: 0x0600408B RID: 16523
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020F2 RID: 8434
		// (get) Token: 0x0600408C RID: 16524
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020F3 RID: 8435
		// (get) Token: 0x0600408D RID: 16525
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170020F4 RID: 8436
		[DispId(0)]
		[IndexerName("_Default")]
		Range this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600408F RID: 16527
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170020F5 RID: 8437
		// (get) Token: 0x06004090 RID: 16528
		[DispId(170)]
		Range Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020F6 RID: 8438
		// (get) Token: 0x06004091 RID: 16529
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
