using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DA RID: 218
	[TypeLibType(4304)]
	[Guid("000CD100-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebComponent
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000722 RID: 1826
		[DispId(1)]
		object Shape { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000723 RID: 1827
		// (set) Token: 0x06000724 RID: 1828
		[DispId(2)]
		string URL { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000725 RID: 1829
		// (set) Token: 0x06000726 RID: 1830
		[DispId(3)]
		string HTML { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000727 RID: 1831
		// (set) Token: 0x06000728 RID: 1832
		[DispId(4)]
		string Name { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000729 RID: 1833
		// (set) Token: 0x0600072A RID: 1834
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600072B RID: 1835
		// (set) Token: 0x0600072C RID: 1836
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600072D RID: 1837
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPlaceHolderGraphic([MarshalAs(UnmanagedType.BStr)] [In] string PlaceHolderGraphic);

		// Token: 0x0600072E RID: 1838
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Commit();

		// Token: 0x0600072F RID: 1839
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revert();
	}
}
