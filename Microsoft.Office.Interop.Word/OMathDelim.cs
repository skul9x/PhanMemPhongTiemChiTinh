using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028D RID: 653
	[Guid("C94688A6-A2A7-4133-A26D-726CD569D5F3")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathDelim
	{
		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06001F6C RID: 8044
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06001F6D RID: 8045
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06001F6E RID: 8046
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06001F6F RID: 8047
		[DispId(103)]
		OMathArgs E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06001F70 RID: 8048
		// (set) Token: 0x06001F71 RID: 8049
		[DispId(104)]
		short BegChar { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06001F72 RID: 8050
		// (set) Token: 0x06001F73 RID: 8051
		[DispId(105)]
		short SepChar { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06001F74 RID: 8052
		// (set) Token: 0x06001F75 RID: 8053
		[DispId(106)]
		short EndChar { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06001F76 RID: 8054
		// (set) Token: 0x06001F77 RID: 8055
		[DispId(107)]
		bool Grow { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06001F78 RID: 8056
		// (set) Token: 0x06001F79 RID: 8057
		[DispId(108)]
		WdOMathShapeType Shape { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06001F7A RID: 8058
		// (set) Token: 0x06001F7B RID: 8059
		[DispId(109)]
		bool NoLeftChar { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06001F7C RID: 8060
		// (set) Token: 0x06001F7D RID: 8061
		[DispId(110)]
		bool NoRightChar { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
