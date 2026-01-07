using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000283 RID: 643
	[TypeLibType(4288)]
	[Guid("3834F60F-EE8C-455D-A441-D766675D6D3B")]
	[ComImport]
	public interface Bibliography
	{
		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06001EEF RID: 7919
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06001EF0 RID: 7920
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06001EF1 RID: 7921
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06001EF2 RID: 7922
		[DispId(103)]
		Sources Sources { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06001EF3 RID: 7923
		// (set) Token: 0x06001EF4 RID: 7924
		[DispId(105)]
		string BibliographyStyle { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001EF5 RID: 7925
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateUniqueTag();
	}
}
