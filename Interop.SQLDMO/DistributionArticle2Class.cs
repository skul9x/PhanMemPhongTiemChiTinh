using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200021D RID: 541
	[Guid("100331C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionArticle2Class : _DistributionArticle2, DistributionArticle2, _DistributionArticle
	{
		// Token: 0x0600321A RID: 12826
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionArticle2Class();

		// Token: 0x170018F7 RID: 6391
		// (get) Token: 0x0600321B RID: 12827
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x0600321C RID: 12828
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x0600321D RID: 12829
		// (set) Token: 0x0600321E RID: 12830
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x0600321F RID: 12831
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x06003220 RID: 12832
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x06003221 RID: 12833
		// (set) Token: 0x06003222 RID: 12834
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018FD RID: 6397
		// (get) Token: 0x06003223 RID: 12835
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x06003224 RID: 12836
		// (set) Token: 0x06003225 RID: 12837
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018FF RID: 6399
		// (get) Token: 0x06003226 RID: 12838
		// (set) Token: 0x06003227 RID: 12839
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001900 RID: 6400
		// (get) Token: 0x06003228 RID: 12840
		// (set) Token: 0x06003229 RID: 12841
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600322A RID: 12842
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600322B RID: 12843
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600322C RID: 12844
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600322D RID: 12845
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x17001901 RID: 6401
		// (set) Token: 0x0600322E RID: 12846
		[DispId(14)]
		public virtual extern int _DistributionArticle2_ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x0600322F RID: 12847
		public virtual extern Application _DistributionArticle_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x06003230 RID: 12848
		public virtual extern _IVSQLDMOStdObject _DistributionArticle_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x06003231 RID: 12849
		// (set) Token: 0x06003232 RID: 12850
		public virtual extern int _DistributionArticle_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x06003233 RID: 12851
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionArticle_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x06003234 RID: 12852
		public virtual extern Properties _DistributionArticle_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x06003235 RID: 12853
		// (set) Token: 0x06003236 RID: 12854
		public virtual extern string _DistributionArticle_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x06003237 RID: 12855
		public virtual extern int _DistributionArticle_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x06003238 RID: 12856
		// (set) Token: 0x06003239 RID: 12857
		public virtual extern string _DistributionArticle_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x0600323A RID: 12858
		// (set) Token: 0x0600323B RID: 12859
		public virtual extern string _DistributionArticle_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x0600323C RID: 12860
		// (set) Token: 0x0600323D RID: 12861
		public virtual extern string _DistributionArticle_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600323E RID: 12862
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle_Remove();

		// Token: 0x0600323F RID: 12863
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle_BeginAlter();

		// Token: 0x06003240 RID: 12864
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle_DoAlter();

		// Token: 0x06003241 RID: 12865
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionArticle_CancelAlter();
	}
}
