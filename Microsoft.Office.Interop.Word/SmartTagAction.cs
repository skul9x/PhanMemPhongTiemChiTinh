using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025C RID: 604
	[DefaultMember("Name")]
	[Guid("DFB6AA6C-1068-420F-969D-01280FCC1630")]
	[TypeLibType(4304)]
	[ComImport]
	public interface SmartTagAction
	{
		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06001D92 RID: 7570
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06001D93 RID: 7571
		[DispId(1000)]
		Application Application { [TypeLibFunc(64)] [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06001D94 RID: 7572
		[DispId(1001)]
		int Creator { [TypeLibFunc(64)] [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06001D95 RID: 7573
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001D96 RID: 7574
		[DispId(1003)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06001D97 RID: 7575
		[DispId(1004)]
		WdSmartTagControlType Type { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06001D98 RID: 7576
		[DispId(1005)]
		bool PresentInPane { [TypeLibFunc(64)] [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06001D99 RID: 7577
		// (set) Token: 0x06001D9A RID: 7578
		[DispId(1006)]
		bool ExpandHelp { [DispId(1006)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06001D9B RID: 7579
		// (set) Token: 0x06001D9C RID: 7580
		[DispId(1007)]
		bool CheckboxState { [DispId(1007)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06001D9D RID: 7581
		// (set) Token: 0x06001D9E RID: 7582
		[DispId(1008)]
		string TextboxText { [DispId(1008)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1008)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06001D9F RID: 7583
		// (set) Token: 0x06001DA0 RID: 7584
		[DispId(1009)]
		int ListSelection { [TypeLibFunc(64)] [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06001DA1 RID: 7585
		// (set) Token: 0x06001DA2 RID: 7586
		[DispId(1010)]
		int RadioGroupSelection { [DispId(1010)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06001DA3 RID: 7587
		// (set) Token: 0x06001DA4 RID: 7588
		[DispId(1011)]
		bool ExpandDocumentFragment { [DispId(1011)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06001DA5 RID: 7589
		[DispId(1012)]
		object ActiveXControl { [DispId(1012)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
