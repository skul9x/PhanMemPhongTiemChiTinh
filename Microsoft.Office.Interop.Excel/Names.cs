using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000282 RID: 642
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("000208B8-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Names
	{
		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x0600358A RID: 13706
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x0600358B RID: 13707
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x0600358C RID: 13708
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600358D RID: 13709
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MacroType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NameLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1Local);

		// Token: 0x0600358E RID: 13710
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x0600358F RID: 13711
		[TypeLibFunc(1024)]
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x06003590 RID: 13712
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003591 RID: 13713
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
