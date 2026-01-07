using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AC RID: 684
	[Guid("6E47678B-A879-4E56-8698-3B7CF169FAD4")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Categories
	{
		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060020A8 RID: 8360
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060020A9 RID: 8361
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060020AA RID: 8362
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060020AB RID: 8363
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020AC RID: 8364
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Category Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
