using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200014E RID: 334
	[Guid("00020998-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface KeyBinding
	{
		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000D08 RID: 3336
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000D09 RID: 3337
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000D0A RID: 3338
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000D0B RID: 3339
		[DispId(1)]
		string Command { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000D0C RID: 3340
		[DispId(2)]
		string KeyString { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000D0D RID: 3341
		[DispId(3)]
		bool Protected { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000D0E RID: 3342
		[DispId(4)]
		WdKeyCategory KeyCategory { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000D0F RID: 3343
		[DispId(6)]
		int KeyCode { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000D10 RID: 3344
		[DispId(7)]
		int KeyCode2 { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000D11 RID: 3345
		[DispId(8)]
		string CommandParameter { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000D12 RID: 3346
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000D13 RID: 3347
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x06000D14 RID: 3348
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disable();

		// Token: 0x06000D15 RID: 3349
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000D16 RID: 3350
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebind([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);
	}
}
