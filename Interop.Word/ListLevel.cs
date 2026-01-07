using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000143 RID: 323
	[TypeLibType(4288)]
	[Guid("0002098D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListLevel
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000C9D RID: 3229
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000C9E RID: 3230
		// (set) Token: 0x06000C9F RID: 3231
		[DispId(2)]
		string NumberFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000CA0 RID: 3232
		// (set) Token: 0x06000CA1 RID: 3233
		[DispId(3)]
		WdTrailingCharacter TrailingCharacter { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000CA2 RID: 3234
		// (set) Token: 0x06000CA3 RID: 3235
		[DispId(4)]
		WdListNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000CA4 RID: 3236
		// (set) Token: 0x06000CA5 RID: 3237
		[DispId(5)]
		float NumberPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000CA6 RID: 3238
		// (set) Token: 0x06000CA7 RID: 3239
		[DispId(6)]
		WdListLevelAlignment Alignment { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000CA8 RID: 3240
		// (set) Token: 0x06000CA9 RID: 3241
		[DispId(7)]
		float TextPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000CAA RID: 3242
		// (set) Token: 0x06000CAB RID: 3243
		[DispId(8)]
		float TabPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000CAC RID: 3244
		// (set) Token: 0x06000CAD RID: 3245
		[DispId(9)]
		bool ResetOnHigherOld { [DispId(9)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000CAE RID: 3246
		// (set) Token: 0x06000CAF RID: 3247
		[DispId(10)]
		int StartAt { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000CB0 RID: 3248
		// (set) Token: 0x06000CB1 RID: 3249
		[DispId(11)]
		string LinkedStyle { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000CB2 RID: 3250
		// (set) Token: 0x06000CB3 RID: 3251
		[DispId(12)]
		Font Font { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000CB4 RID: 3252
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000CB5 RID: 3253
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000CB6 RID: 3254
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000CB7 RID: 3255
		// (set) Token: 0x06000CB8 RID: 3256
		[DispId(13)]
		int ResetOnHigher { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
