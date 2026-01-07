using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000161 RID: 353
	[ClassInterface(0)]
	[Guid("10033100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionArticleClass : _DistributionArticle, DistributionArticle, _DistributionArticle2
	{
		// Token: 0x06001797 RID: 6039
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionArticleClass();

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001798 RID: 6040
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001799 RID: 6041
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x0600179A RID: 6042
		// (set) Token: 0x0600179B RID: 6043
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x0600179C RID: 6044
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x0600179D RID: 6045
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600179E RID: 6046
		// (set) Token: 0x0600179F RID: 6047
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060017A0 RID: 6048
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x060017A1 RID: 6049
		// (set) Token: 0x060017A2 RID: 6050
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x060017A3 RID: 6051
		// (set) Token: 0x060017A4 RID: 6052
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x060017A5 RID: 6053
		// (set) Token: 0x060017A6 RID: 6054
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060017A7 RID: 6055
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060017A8 RID: 6056
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060017A9 RID: 6057
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060017AA RID: 6058
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x060017AB RID: 6059
		public virtual extern Application _DistributionArticle2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x060017AC RID: 6060
		public virtual extern _IVSQLDMOStdObject _DistributionArticle2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x060017AD RID: 6061
		// (set) Token: 0x060017AE RID: 6062
		public virtual extern int _DistributionArticle2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x060017AF RID: 6063
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionArticle2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x060017B0 RID: 6064
		public virtual extern Properties _DistributionArticle2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x060017B1 RID: 6065
		// (set) Token: 0x060017B2 RID: 6066
		public virtual extern string _DistributionArticle2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x060017B3 RID: 6067
		public virtual extern int _DistributionArticle2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x060017B4 RID: 6068
		// (set) Token: 0x060017B5 RID: 6069
		public virtual extern string _DistributionArticle2_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x060017B6 RID: 6070
		// (set) Token: 0x060017B7 RID: 6071
		public virtual extern string _DistributionArticle2_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x060017B8 RID: 6072
		// (set) Token: 0x060017B9 RID: 6073
		public virtual extern string _DistributionArticle2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060017BA RID: 6074
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle2_Remove();

		// Token: 0x060017BB RID: 6075
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle2_BeginAlter();

		// Token: 0x060017BC RID: 6076
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle2_DoAlter();

		// Token: 0x060017BD RID: 6077
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle2_CancelAlter();

		// Token: 0x17000BC3 RID: 3011
		// (set) Token: 0x060017BE RID: 6078
		public virtual extern int _DistributionArticle2_ID_2 { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
