using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A4 RID: 420
	[TypeLibType(4112)]
	[Guid("00024438-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPhonetic
	{
		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06001CFC RID: 7420
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06001CFD RID: 7421
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06001CFE RID: 7422
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06001CFF RID: 7423
		// (set) Token: 0x06001D00 RID: 7424
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06001D01 RID: 7425
		// (set) Token: 0x06001D02 RID: 7426
		[DispId(1674)]
		int CharacterType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06001D03 RID: 7427
		// (set) Token: 0x06001D04 RID: 7428
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06001D05 RID: 7429
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06001D06 RID: 7430
		// (set) Token: 0x06001D07 RID: 7431
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
