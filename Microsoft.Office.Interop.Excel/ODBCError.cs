using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000292 RID: 658
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002442C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ODBCError
	{
		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x0600371C RID: 14108
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x0600371D RID: 14109
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x0600371E RID: 14110
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x0600371F RID: 14111
		[DispId(1603)]
		string SqlState { [DispId(1603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06003720 RID: 14112
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
