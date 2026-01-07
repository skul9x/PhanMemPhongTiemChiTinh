using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C6 RID: 710
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002443E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ConnectorFormat
	{
		// Token: 0x17001DF3 RID: 7667
		// (get) Token: 0x06003C20 RID: 15392
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DF4 RID: 7668
		// (get) Token: 0x06003C21 RID: 15393
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DF5 RID: 7669
		// (get) Token: 0x06003C22 RID: 15394
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C23 RID: 15395
		[DispId(1750)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06003C24 RID: 15396
		[DispId(1753)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06003C25 RID: 15397
		[DispId(1754)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06003C26 RID: 15398
		[DispId(1755)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17001DF6 RID: 7670
		// (get) Token: 0x06003C27 RID: 15399
		[DispId(1756)]
		MsoTriState BeginConnected { [DispId(1756)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DF7 RID: 7671
		// (get) Token: 0x06003C28 RID: 15400
		[DispId(1757)]
		Shape BeginConnectedShape { [DispId(1757)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x06003C29 RID: 15401
		[DispId(1758)]
		int BeginConnectionSite { [DispId(1758)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x06003C2A RID: 15402
		[DispId(1759)]
		MsoTriState EndConnected { [DispId(1759)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x06003C2B RID: 15403
		[DispId(1760)]
		Shape EndConnectedShape { [DispId(1760)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x06003C2C RID: 15404
		[DispId(1761)]
		int EndConnectionSite { [DispId(1761)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x06003C2D RID: 15405
		// (set) Token: 0x06003C2E RID: 15406
		[DispId(108)]
		MsoConnectorType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
