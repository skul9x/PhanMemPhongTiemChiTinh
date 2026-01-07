using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000219 RID: 537
	[Guid("000244AF-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILinearGradient
	{
		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06002384 RID: 9092
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06002385 RID: 9093
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06002386 RID: 9094
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06002387 RID: 9095
		[DispId(2761)]
		ColorStops ColorStops { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06002388 RID: 9096
		// (set) Token: 0x06002389 RID: 9097
		[DispId(1623)]
		double Degree { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
