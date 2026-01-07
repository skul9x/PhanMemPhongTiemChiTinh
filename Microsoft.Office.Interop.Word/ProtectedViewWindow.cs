using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000342 RID: 834
	[DefaultMember("Caption")]
	[Guid("F743EDD0-9B97-4B09-89CC-77BE19B51481")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ProtectedViewWindow
	{
		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x060025C2 RID: 9666
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x060025C3 RID: 9667
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x060025C4 RID: 9668
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x060025C5 RID: 9669
		// (set) Token: 0x060025C6 RID: 9670
		[DispId(0)]
		[IndexerName("Caption")]
		string Caption { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x060025C7 RID: 9671
		[DispId(1)]
		Document Document { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x060025C8 RID: 9672
		// (set) Token: 0x060025C9 RID: 9673
		[DispId(2)]
		int Left { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x060025CA RID: 9674
		// (set) Token: 0x060025CB RID: 9675
		[DispId(3)]
		int Top { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x060025CC RID: 9676
		// (set) Token: 0x060025CD RID: 9677
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x060025CE RID: 9678
		// (set) Token: 0x060025CF RID: 9679
		[DispId(5)]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x060025D0 RID: 9680
		// (set) Token: 0x060025D1 RID: 9681
		[DispId(6)]
		WdWindowState WindowState { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x060025D2 RID: 9682
		[DispId(7)]
		bool Active { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x060025D3 RID: 9683
		[DispId(8)]
		int Index { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x060025D4 RID: 9684
		// (set) Token: 0x060025D5 RID: 9685
		[DispId(9)]
		bool Visible { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x060025D6 RID: 9686
		[DispId(10)]
		string SourceName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x060025D7 RID: 9687
		[DispId(11)]
		string SourcePath { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060025D8 RID: 9688
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060025D9 RID: 9689
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Edit([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x060025DA RID: 9690
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();

		// Token: 0x060025DB RID: 9691
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleRibbon();
	}
}
