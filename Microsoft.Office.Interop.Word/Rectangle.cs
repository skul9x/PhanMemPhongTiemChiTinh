using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000264 RID: 612
	[Guid("ADD4EDF3-2F33-4734-9CE6-D476097C5ADA")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Rectangle
	{
		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06001DDA RID: 7642
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06001DDB RID: 7643
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06001DDC RID: 7644
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06001DDD RID: 7645
		[DispId(2)]
		WdRectangleType RectangleType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06001DDE RID: 7646
		[DispId(3)]
		int Left { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06001DDF RID: 7647
		[DispId(4)]
		int Top { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06001DE0 RID: 7648
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06001DE1 RID: 7649
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06001DE2 RID: 7650
		[DispId(7)]
		Range Range { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06001DE3 RID: 7651
		[DispId(8)]
		Lines Lines { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
