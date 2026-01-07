using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F3 RID: 499
	[Guid("00024488-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartView
	{
		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060021A9 RID: 8617
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060021AA RID: 8618
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060021AB RID: 8619
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060021AC RID: 8620
		[DispId(751)]
		object Sheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
