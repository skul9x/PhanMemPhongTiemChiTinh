using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000166 RID: 358
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("000208B8-0001-0000-C000-000000000046")]
	[ComImport]
	public interface INames : IEnumerable
	{
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001767 RID: 5991
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001768 RID: 5992
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001769 RID: 5993
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600176A RID: 5994
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MacroType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NameLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersToR1C1Local);

		// Token: 0x0600176B RID: 5995
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x0600176C RID: 5996
		[TypeLibFunc(1024)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Name _Default([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexLocal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RefersTo);

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x0600176D RID: 5997
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600176E RID: 5998
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
