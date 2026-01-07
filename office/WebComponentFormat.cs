using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DC RID: 220
	[Guid("000CD102-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface WebComponentFormat
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000736 RID: 1846
		[DispId(1)]
		object Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000737 RID: 1847
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000738 RID: 1848
		// (set) Token: 0x06000739 RID: 1849
		[DispId(3)]
		string URL { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600073A RID: 1850
		// (set) Token: 0x0600073B RID: 1851
		[DispId(4)]
		string HTML { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x0600073C RID: 1852
		// (set) Token: 0x0600073D RID: 1853
		[DispId(5)]
		string Name { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x0600073E RID: 1854
		// (set) Token: 0x0600073F RID: 1855
		[DispId(6)]
		int Width { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000740 RID: 1856
		// (set) Token: 0x06000741 RID: 1857
		[DispId(7)]
		int Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000742 RID: 1858
		// (set) Token: 0x06000743 RID: 1859
		[DispId(8)]
		string PreviewGraphic { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000744 RID: 1860
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LaunchPropertiesWindow();
	}
}
