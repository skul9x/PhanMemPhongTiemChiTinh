using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000059 RID: 89
	[TypeLibType(4304)]
	[Guid("000C0313-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ConnectorFormat : _IMsoDispObj
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000262 RID: 610
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000263 RID: 611
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000264 RID: 612
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000265 RID: 613
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06000266 RID: 614
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06000267 RID: 615
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06000268 RID: 616
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000269 RID: 617
		[DispId(100)]
		MsoTriState BeginConnected { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600026A RID: 618
		[DispId(101)]
		Shape BeginConnectedShape { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600026B RID: 619
		[DispId(102)]
		int BeginConnectionSite { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600026C RID: 620
		[DispId(103)]
		MsoTriState EndConnected { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600026D RID: 621
		[DispId(104)]
		Shape EndConnectedShape { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600026E RID: 622
		[DispId(105)]
		int EndConnectionSite { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600026F RID: 623
		// (set) Token: 0x06000270 RID: 624
		[DispId(106)]
		MsoConnectorType Type { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
