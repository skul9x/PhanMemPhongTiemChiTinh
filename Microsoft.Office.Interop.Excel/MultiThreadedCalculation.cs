using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000331 RID: 817
	[InterfaceType(2)]
	[Guid("000244B1-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface MultiThreadedCalculation
	{
		// Token: 0x17002158 RID: 8536
		// (get) Token: 0x06004127 RID: 16679
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002159 RID: 8537
		// (get) Token: 0x06004128 RID: 16680
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700215A RID: 8538
		// (get) Token: 0x06004129 RID: 16681
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700215B RID: 8539
		// (get) Token: 0x0600412A RID: 16682
		// (set) Token: 0x0600412B RID: 16683
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700215C RID: 8540
		// (get) Token: 0x0600412C RID: 16684
		// (set) Token: 0x0600412D RID: 16685
		[DispId(2766)]
		XlThreadMode ThreadMode { [DispId(2766)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2766)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700215D RID: 8541
		// (get) Token: 0x0600412E RID: 16686
		// (set) Token: 0x0600412F RID: 16687
		[DispId(2767)]
		int ThreadCount { [DispId(2767)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2767)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
