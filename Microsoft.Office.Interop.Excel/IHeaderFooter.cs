using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200020B RID: 523
	[TypeLibType(4112)]
	[Guid("000244A1-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHeaderFooter
	{
		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06002301 RID: 8961
		// (set) Token: 0x06002302 RID: 8962
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06002303 RID: 8963
		[DispId(479)]
		Graphic Picture { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
