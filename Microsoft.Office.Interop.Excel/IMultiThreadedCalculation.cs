using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021B RID: 539
	[TypeLibType(4112)]
	[Guid("000244B1-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IMultiThreadedCalculation
	{
		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06002396 RID: 9110
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06002397 RID: 9111
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06002398 RID: 9112
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06002399 RID: 9113
		// (set) Token: 0x0600239A RID: 9114
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x0600239B RID: 9115
		// (set) Token: 0x0600239C RID: 9116
		[DispId(2766)]
		XlThreadMode ThreadMode { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x0600239D RID: 9117
		// (set) Token: 0x0600239E RID: 9118
		[DispId(2767)]
		int ThreadCount { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
