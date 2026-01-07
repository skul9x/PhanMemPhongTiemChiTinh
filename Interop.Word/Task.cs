using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000138 RID: 312
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("00020982-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Task
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000C1E RID: 3102
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000C1F RID: 3103
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000C20 RID: 3104
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000C21 RID: 3105
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000C22 RID: 3106
		// (set) Token: 0x06000C23 RID: 3107
		[DispId(1)]
		int Left { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000C24 RID: 3108
		// (set) Token: 0x06000C25 RID: 3109
		[DispId(2)]
		int Top { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000C26 RID: 3110
		// (set) Token: 0x06000C27 RID: 3111
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000C28 RID: 3112
		// (set) Token: 0x06000C29 RID: 3113
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000C2A RID: 3114
		// (set) Token: 0x06000C2B RID: 3115
		[DispId(5)]
		WdWindowState WindowState { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000C2C RID: 3116
		// (set) Token: 0x06000C2D RID: 3117
		[DispId(6)]
		bool Visible { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C2E RID: 3118
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wait);

		// Token: 0x06000C2F RID: 3119
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06000C30 RID: 3120
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int Left, [In] int Top);

		// Token: 0x06000C31 RID: 3121
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([In] int Width, [In] int Height);

		// Token: 0x06000C32 RID: 3122
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendWindowMessage([In] int Message, [In] int wParam, [In] int lParam);
	}
}
