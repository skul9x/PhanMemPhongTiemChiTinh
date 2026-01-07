using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200031A RID: 794
	[TypeLibType(4096)]
	[Guid("0002449A-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface Icon
	{
		// Token: 0x170020B1 RID: 8369
		// (get) Token: 0x06004029 RID: 16425
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020B2 RID: 8370
		// (get) Token: 0x0600402A RID: 16426
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020B3 RID: 8371
		// (get) Token: 0x0600402B RID: 16427
		[DispId(150)]
		IconSet Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020B4 RID: 8372
		// (get) Token: 0x0600402C RID: 16428
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
