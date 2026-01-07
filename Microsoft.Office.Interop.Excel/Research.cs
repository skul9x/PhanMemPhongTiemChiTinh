using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200032C RID: 812
	[InterfaceType(2)]
	[Guid("000244AC-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Research
	{
		// Token: 0x1700213C RID: 8508
		// (get) Token: 0x060040FA RID: 16634
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700213D RID: 8509
		// (get) Token: 0x060040FB RID: 16635
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700213E RID: 8510
		// (get) Token: 0x060040FC RID: 16636
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060040FD RID: 16637
		[DispId(2751)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Query([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object QueryString, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object QueryLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseSelection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LaunchQuery);

		// Token: 0x060040FE RID: 16638
		[DispId(2757)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool IsResearchService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID);

		// Token: 0x060040FF RID: 16639
		[DispId(2758)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SetLanguagePair([In] int LanguageFrom, [In] int LanguageTo);
	}
}
