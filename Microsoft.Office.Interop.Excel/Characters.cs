using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200024A RID: 586
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020878-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Characters
	{
		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06002A26 RID: 10790
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06002A27 RID: 10791
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06002A28 RID: 10792
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06002A29 RID: 10793
		// (set) Token: 0x06002A2A RID: 10794
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06002A2B RID: 10795
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002A2C RID: 10796
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06002A2D RID: 10797
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002A2E RID: 10798
		[DispId(252)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06002A2F RID: 10799
		// (set) Token: 0x06002A30 RID: 10800
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06002A31 RID: 10801
		// (set) Token: 0x06002A32 RID: 10802
		[DispId(1522)]
		string PhoneticCharacters { [DispId(1522)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1522)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
