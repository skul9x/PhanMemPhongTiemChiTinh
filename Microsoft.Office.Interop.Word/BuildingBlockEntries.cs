using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B0 RID: 688
	[Guid("39709229-56A0-4E29-9112-B31DD067EBFD")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BuildingBlockEntries
	{
		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x060020CB RID: 8395
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x060020CC RID: 8396
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x060020CD RID: 8397
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x060020CE RID: 8398
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020CF RID: 8399
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		BuildingBlock Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060020D0 RID: 8400
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		BuildingBlock Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] WdBuildingBlockTypes Type, [MarshalAs(UnmanagedType.BStr)] [In] string Category, [MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Description, [In] WdDocPartInsertOptions InsertOptions = WdDocPartInsertOptions.wdInsertContent);
	}
}
