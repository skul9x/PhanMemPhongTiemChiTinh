using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002D8 RID: 728
	[InterfaceType(2)]
	[Guid("00024457-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Watch
	{
		// Token: 0x17001E9A RID: 7834
		// (get) Token: 0x06003D1E RID: 15646
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E9B RID: 7835
		// (get) Token: 0x06003D1F RID: 15647
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x06003D20 RID: 15648
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003D21 RID: 15649
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x06003D22 RID: 15650
		[DispId(222)]
		object Source { [DispId(222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
