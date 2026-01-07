using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029E RID: 670
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024436-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ChartColorFormat
	{
		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x060037D5 RID: 14293
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x060037D6 RID: 14294
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x060037D7 RID: 14295
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x060037D8 RID: 14296
		// (set) Token: 0x060037D9 RID: 14297
		[DispId(1646)]
		int SchemeColor { [DispId(1646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x060037DA RID: 14298
		[DispId(1055)]
		int RGB { [DispId(1055)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x060037DB RID: 14299
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x060037DC RID: 14300
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
