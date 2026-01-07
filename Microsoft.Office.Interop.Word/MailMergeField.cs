using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000117 RID: 279
	[DefaultMember("Type")]
	[TypeLibType(4288)]
	[Guid("0002091E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMergeField
	{
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000B40 RID: 2880
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000B41 RID: 2881
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000B42 RID: 2882
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000B43 RID: 2883
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000B44 RID: 2884
		// (set) Token: 0x06000B45 RID: 2885
		[DispId(3)]
		bool Locked { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000B46 RID: 2886
		// (set) Token: 0x06000B47 RID: 2887
		[DispId(5)]
		Range Code { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000B48 RID: 2888
		[DispId(8)]
		MailMergeField Next { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000B49 RID: 2889
		[DispId(9)]
		MailMergeField Previous { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000B4A RID: 2890
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000B4B RID: 2891
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000B4C RID: 2892
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000B4D RID: 2893
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
