using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000059 RID: 89
	[TypeLibType(4304)]
	[Guid("000C0313-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ConnectorFormat : _IMsoDispObj
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000257 RID: 599
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000258 RID: 600
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000259 RID: 601
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600025A RID: 602
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x0600025B RID: 603
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x0600025C RID: 604
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] [In] Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x0600025D RID: 605
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600025E RID: 606
		[DispId(100)]
		MsoTriState BeginConnected { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600025F RID: 607
		[DispId(101)]
		Shape BeginConnectedShape { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000260 RID: 608
		[DispId(102)]
		int BeginConnectionSite { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000261 RID: 609
		[DispId(103)]
		MsoTriState EndConnected { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000262 RID: 610
		[DispId(104)]
		Shape EndConnectedShape { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000263 RID: 611
		[DispId(105)]
		int EndConnectionSite { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000264 RID: 612
		// (set) Token: 0x06000265 RID: 613
		[DispId(106)]
		MsoConnectorType Type { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
