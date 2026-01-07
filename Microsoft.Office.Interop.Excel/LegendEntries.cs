using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002AC RID: 684
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208BB-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface LegendEntries
	{
		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x060039D7 RID: 14807
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C96 RID: 7318
		// (get) Token: 0x060039D8 RID: 14808
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x060039D9 RID: 14809
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x060039DA RID: 14810
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060039DB RID: 14811
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060039DC RID: 14812
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060039DD RID: 14813
		[TypeLibFunc(1024)]
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
