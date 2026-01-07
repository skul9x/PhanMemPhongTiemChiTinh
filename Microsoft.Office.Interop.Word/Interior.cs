using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002ED RID: 749
	[TypeLibType(4288)]
	[Guid("B184502B-587A-4C6A-8DC4-ECE4354883C6")]
	[ComImport]
	public interface Interior
	{
		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x0600221F RID: 8735
		// (set) Token: 0x06002220 RID: 8736
		[DispId(1610743808)]
		object Color { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06002221 RID: 8737
		// (set) Token: 0x06002222 RID: 8738
		[DispId(1610743810)]
		object ColorIndex { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06002223 RID: 8739
		// (set) Token: 0x06002224 RID: 8740
		[DispId(1610743812)]
		object InvertIfNegative { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06002225 RID: 8741
		// (set) Token: 0x06002226 RID: 8742
		[DispId(1610743814)]
		object Pattern { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06002227 RID: 8743
		// (set) Token: 0x06002228 RID: 8744
		[DispId(1610743816)]
		object PatternColor { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06002229 RID: 8745
		// (set) Token: 0x0600222A RID: 8746
		[DispId(1610743818)]
		object PatternColorIndex { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x0600222B RID: 8747
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x0600222C RID: 8748
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x0600222D RID: 8749
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
