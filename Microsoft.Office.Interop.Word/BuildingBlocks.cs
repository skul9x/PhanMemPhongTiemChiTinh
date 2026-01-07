using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AE RID: 686
	[Guid("C6D50987-25D7-408A-BFF2-90BF86A24E93")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface BuildingBlocks
	{
		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060020B4 RID: 8372
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060020B5 RID: 8373
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060020B6 RID: 8374
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060020B7 RID: 8375
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020B8 RID: 8376
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		BuildingBlock Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060020B9 RID: 8377
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		BuildingBlock Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Description, [In] WdDocPartInsertOptions InsertOptions = WdDocPartInsertOptions.wdInsertContent);
	}
}
