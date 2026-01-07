using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000118 RID: 280
	[Guid("0002091D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeDataSource
	{
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000B4E RID: 2894
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000B4F RID: 2895
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000B50 RID: 2896
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000B51 RID: 2897
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000B52 RID: 2898
		[DispId(2)]
		string HeaderSourceName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000B53 RID: 2899
		[DispId(3)]
		WdMailMergeDataSource Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000B54 RID: 2900
		[DispId(4)]
		WdMailMergeDataSource HeaderSourceType { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000B55 RID: 2901
		[DispId(5)]
		string ConnectString { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000B56 RID: 2902
		// (set) Token: 0x06000B57 RID: 2903
		[DispId(6)]
		string QueryString { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000B58 RID: 2904
		// (set) Token: 0x06000B59 RID: 2905
		[DispId(7)]
		WdMailMergeActiveRecord ActiveRecord { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000B5A RID: 2906
		// (set) Token: 0x06000B5B RID: 2907
		[DispId(8)]
		int FirstRecord { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000B5C RID: 2908
		// (set) Token: 0x06000B5D RID: 2909
		[DispId(9)]
		int LastRecord { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000B5E RID: 2910
		[DispId(10)]
		MailMergeFieldNames FieldNames { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000B5F RID: 2911
		[DispId(11)]
		MailMergeDataFields DataFields { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000B60 RID: 2912
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindRecord2000([MarshalAs(UnmanagedType.BStr)] [In] string FindText, [MarshalAs(UnmanagedType.BStr)] [In] string Field);

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000B61 RID: 2913
		[DispId(12)]
		int RecordCount { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000B62 RID: 2914
		// (set) Token: 0x06000B63 RID: 2915
		[DispId(13)]
		bool Included { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000B64 RID: 2916
		// (set) Token: 0x06000B65 RID: 2917
		[DispId(14)]
		bool InvalidAddress { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000B66 RID: 2918
		// (set) Token: 0x06000B67 RID: 2919
		[DispId(15)]
		string InvalidComments { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06000B68 RID: 2920
		[DispId(16)]
		MappedDataFields MappedDataFields { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000B69 RID: 2921
		[DispId(17)]
		string TableName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000B6A RID: 2922
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindRecord([MarshalAs(UnmanagedType.BStr)] [In] string FindText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Field);

		// Token: 0x06000B6B RID: 2923
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllIncludedFlags([In] bool Included);

		// Token: 0x06000B6C RID: 2924
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAllErrorFlags([In] bool Invalid, [MarshalAs(UnmanagedType.BStr)] [In] string InvalidComment);

		// Token: 0x06000B6D RID: 2925
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();
	}
}
