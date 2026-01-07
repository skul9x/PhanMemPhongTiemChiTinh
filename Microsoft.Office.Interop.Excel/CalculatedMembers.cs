using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002D5 RID: 725
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024454-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalculatedMembers
	{
		// Token: 0x17001E84 RID: 7812
		// (get) Token: 0x06003D02 RID: 15618
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E85 RID: 7813
		// (get) Token: 0x06003D03 RID: 15619
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E86 RID: 7814
		// (get) Token: 0x06003D04 RID: 15620
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E87 RID: 7815
		// (get) Token: 0x06003D05 RID: 15621
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E88 RID: 7816
		// (get) Token: 0x06003D06 RID: 15622
		[DispId(170)]
		CalculatedMember Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E89 RID: 7817
		[DispId(0)]
		[IndexerName("_Default")]
		CalculatedMember this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003D08 RID: 15624
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003D09 RID: 15625
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedMember Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SolveOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);
	}
}
