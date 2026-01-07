using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000274 RID: 628
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("AED7E08C-14F0-4F33-921D-4C5353137BF6")]
	[ComImport]
	public interface Editors
	{
		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06001E7C RID: 7804
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06001E7D RID: 7805
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06001E7E RID: 7806
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06001E7F RID: 7807
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001E80 RID: 7808
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Editor Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06001E81 RID: 7809
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Editor Add([MarshalAs(UnmanagedType.Struct)] [In] ref object EditorID);
	}
}
