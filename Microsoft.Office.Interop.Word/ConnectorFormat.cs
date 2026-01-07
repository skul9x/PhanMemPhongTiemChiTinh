using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000172 RID: 370
	[TypeLibType(4304)]
	[Guid("000209C7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ConnectorFormat
	{
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600143B RID: 5179
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x0600143C RID: 5180
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600143D RID: 5181
		[DispId(100)]
		MsoTriState BeginConnected { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600143E RID: 5182
		[DispId(101)]
		Shape BeginConnectedShape { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x0600143F RID: 5183
		[DispId(102)]
		int BeginConnectionSite { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001440 RID: 5184
		[DispId(103)]
		MsoTriState EndConnected { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001441 RID: 5185
		[DispId(104)]
		Shape EndConnectedShape { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001442 RID: 5186
		[DispId(105)]
		int EndConnectionSite { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001443 RID: 5187
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001444 RID: 5188
		// (set) Token: 0x06001445 RID: 5189
		[DispId(106)]
		MsoConnectorType Type { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001446 RID: 5190
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginConnect([MarshalAs(UnmanagedType.Interface)] out Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001447 RID: 5191
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginDisconnect();

		// Token: 0x06001448 RID: 5192
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndConnect([MarshalAs(UnmanagedType.Interface)] out Shape ConnectedShape, [In] int ConnectionSite);

		// Token: 0x06001449 RID: 5193
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndDisconnect();
	}
}
