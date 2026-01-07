using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000321 RID: 801
	[InterfaceType(2)]
	[Guid("000244A1-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface HeaderFooter
	{
		// Token: 0x170020F7 RID: 8439
		// (get) Token: 0x06004092 RID: 16530
		// (set) Token: 0x06004093 RID: 16531
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170020F8 RID: 8440
		// (get) Token: 0x06004094 RID: 16532
		[DispId(479)]
		Graphic Picture { [DispId(479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
