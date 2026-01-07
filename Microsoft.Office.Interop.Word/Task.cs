using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000138 RID: 312
	[Guid("00020982-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Task
	{
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000E16 RID: 3606
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06000E17 RID: 3607
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000E18 RID: 3608
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000E19 RID: 3609
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000E1A RID: 3610
		// (set) Token: 0x06000E1B RID: 3611
		[DispId(1)]
		int Left { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000E1C RID: 3612
		// (set) Token: 0x06000E1D RID: 3613
		[DispId(2)]
		int Top { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000E1E RID: 3614
		// (set) Token: 0x06000E1F RID: 3615
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000E20 RID: 3616
		// (set) Token: 0x06000E21 RID: 3617
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000E22 RID: 3618
		// (set) Token: 0x06000E23 RID: 3619
		[DispId(5)]
		WdWindowState WindowState { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06000E24 RID: 3620
		// (set) Token: 0x06000E25 RID: 3621
		[DispId(6)]
		bool Visible { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E26 RID: 3622
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Wait);

		// Token: 0x06000E27 RID: 3623
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x06000E28 RID: 3624
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int Left, [In] int Top);

		// Token: 0x06000E29 RID: 3625
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([In] int Width, [In] int Height);

		// Token: 0x06000E2A RID: 3626
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendWindowMessage([In] int Message, [In] int wParam, [In] int lParam);
	}
}
