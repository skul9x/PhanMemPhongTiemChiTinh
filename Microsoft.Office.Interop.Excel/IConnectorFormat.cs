using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AA RID: 426
	[Guid("0002443E-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IConnectorFormat
	{
		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06001DFD RID: 7677
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06001DFE RID: 7678
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06001DFF RID: 7679
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E00 RID: 7680
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001E01 RID: 7681
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06001E02 RID: 7682
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001E03 RID: 7683
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06001E04 RID: 7684
		[DispId(1756)]
		MsoTriState BeginConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06001E05 RID: 7685
		[DispId(1757)]
		Shape BeginConnectedShape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06001E06 RID: 7686
		[DispId(1758)]
		int BeginConnectionSite { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06001E07 RID: 7687
		[DispId(1759)]
		MsoTriState EndConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06001E08 RID: 7688
		[DispId(1760)]
		Shape EndConnectedShape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06001E09 RID: 7689
		[DispId(1761)]
		int EndConnectionSite { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06001E0A RID: 7690
		// (set) Token: 0x06001E0B RID: 7691
		[DispId(108)]
		MsoConnectorType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
