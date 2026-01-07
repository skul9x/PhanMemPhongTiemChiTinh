using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000224 RID: 548
	[Guid("000209DE-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HorizontalLineFormat
	{
		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001BDC RID: 7132
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001BDD RID: 7133
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001BDE RID: 7134
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001BDF RID: 7135
		// (set) Token: 0x06001BE0 RID: 7136
		[DispId(2)]
		float PercentWidth { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06001BE1 RID: 7137
		// (set) Token: 0x06001BE2 RID: 7138
		[DispId(3)]
		bool NoShade { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06001BE3 RID: 7139
		// (set) Token: 0x06001BE4 RID: 7140
		[DispId(4)]
		WdHorizontalLineAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06001BE5 RID: 7141
		// (set) Token: 0x06001BE6 RID: 7142
		[DispId(5)]
		WdHorizontalLineWidthType WidthType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
