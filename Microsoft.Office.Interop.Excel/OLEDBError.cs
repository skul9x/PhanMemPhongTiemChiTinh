using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002CC RID: 716
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024445-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEDBError
	{
		// Token: 0x17001E23 RID: 7715
		// (get) Token: 0x06003C72 RID: 15474
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E24 RID: 7716
		// (get) Token: 0x06003C73 RID: 15475
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x06003C74 RID: 15476
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x06003C75 RID: 15477
		[DispId(1603)]
		string SqlState { [DispId(1603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x06003C76 RID: 15478
		[DispId(1490)]
		string ErrorString { [DispId(1490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x06003C77 RID: 15479
		[DispId(1897)]
		int Native { [DispId(1897)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x06003C78 RID: 15480
		[DispId(451)]
		int Number { [DispId(451)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x06003C79 RID: 15481
		[DispId(1898)]
		int Stage { [DispId(1898)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
