using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001D6 RID: 470
	[TypeLibType(4288)]
	[Guid("000209DB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EmailOptions
	{
		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x0600153B RID: 5435
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600153C RID: 5436
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600153D RID: 5437
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x0600153E RID: 5438
		// (set) Token: 0x0600153F RID: 5439
		[DispId(103)]
		bool UseThemeStyle { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001540 RID: 5440
		// (set) Token: 0x06001541 RID: 5441
		[DispId(106)]
		string MarkCommentsWith { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001542 RID: 5442
		// (set) Token: 0x06001543 RID: 5443
		[DispId(107)]
		bool MarkComments { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001544 RID: 5444
		[DispId(108)]
		EmailSignature EmailSignature { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001545 RID: 5445
		[DispId(109)]
		Style ComposeStyle { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001546 RID: 5446
		[DispId(110)]
		Style ReplyStyle { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001547 RID: 5447
		// (set) Token: 0x06001548 RID: 5448
		[DispId(114)]
		string ThemeName { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
