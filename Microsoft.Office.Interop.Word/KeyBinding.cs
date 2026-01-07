using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014E RID: 334
	[Guid("00020998-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface KeyBinding
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06000F04 RID: 3844
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06000F05 RID: 3845
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06000F06 RID: 3846
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06000F07 RID: 3847
		[DispId(1)]
		string Command { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06000F08 RID: 3848
		[DispId(2)]
		string KeyString { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06000F09 RID: 3849
		[DispId(3)]
		bool Protected { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06000F0A RID: 3850
		[DispId(4)]
		WdKeyCategory KeyCategory { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06000F0B RID: 3851
		[DispId(6)]
		int KeyCode { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06000F0C RID: 3852
		[DispId(7)]
		int KeyCode2 { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06000F0D RID: 3853
		[DispId(8)]
		string CommandParameter { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06000F0E RID: 3854
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F0F RID: 3855
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x06000F10 RID: 3856
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disable();

		// Token: 0x06000F11 RID: 3857
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000F12 RID: 3858
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebind([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);
	}
}
