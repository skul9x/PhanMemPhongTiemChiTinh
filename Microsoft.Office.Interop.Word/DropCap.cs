using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E1 RID: 225
	[TypeLibType(4288)]
	[Guid("00020956-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DropCap
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000673 RID: 1651
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000674 RID: 1652
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000675 RID: 1653
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000676 RID: 1654
		// (set) Token: 0x06000677 RID: 1655
		[DispId(10)]
		WdDropPosition Position { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000678 RID: 1656
		// (set) Token: 0x06000679 RID: 1657
		[DispId(11)]
		string FontName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600067A RID: 1658
		// (set) Token: 0x0600067B RID: 1659
		[DispId(12)]
		int LinesToDrop { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600067C RID: 1660
		// (set) Token: 0x0600067D RID: 1661
		[DispId(13)]
		float DistanceFromText { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600067E RID: 1662
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x0600067F RID: 1663
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Enable();
	}
}
