using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000128 RID: 296
	[TypeLibType(4288)]
	[Guid("00020972-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LineNumbering
	{
		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06000C9C RID: 3228
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000C9D RID: 3229
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000C9E RID: 3230
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000C9F RID: 3231
		// (set) Token: 0x06000CA0 RID: 3232
		[DispId(100)]
		WdNumberingRule RestartMode { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000CA1 RID: 3233
		// (set) Token: 0x06000CA2 RID: 3234
		[DispId(101)]
		int StartingNumber { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000CA3 RID: 3235
		// (set) Token: 0x06000CA4 RID: 3236
		[DispId(102)]
		float DistanceFromText { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000CA5 RID: 3237
		// (set) Token: 0x06000CA6 RID: 3238
		[DispId(103)]
		int CountBy { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06000CA7 RID: 3239
		// (set) Token: 0x06000CA8 RID: 3240
		[DispId(104)]
		int Active { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
