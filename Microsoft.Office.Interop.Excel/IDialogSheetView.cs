using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F5 RID: 501
	[Guid("0002448A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDialogSheetView
	{
		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060021B1 RID: 8625
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060021B2 RID: 8626
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060021B3 RID: 8627
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060021B4 RID: 8628
		[DispId(751)]
		object Sheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
