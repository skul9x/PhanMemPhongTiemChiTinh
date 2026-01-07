using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000126 RID: 294
	[TypeLibType(4160)]
	[DefaultMember("Type")]
	[Guid("000209B8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Dialog
	{
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000A81 RID: 2689
		[DispId(32003)]
		Application Application { [DispId(32003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000A82 RID: 2690
		[DispId(32004)]
		int Creator { [DispId(32004)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000A83 RID: 2691
		[DispId(32005)]
		object Parent { [DispId(32005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000A84 RID: 2692
		// (set) Token: 0x06000A85 RID: 2693
		[DispId(32002)]
		WdWordDialogTab DefaultTab { [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000A86 RID: 2694
		[DispId(0)]
		[IndexerName("Type")]
		WdWordDialog Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A87 RID: 2695
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000A88 RID: 2696
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Display([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000A89 RID: 2697
		[DispId(32001)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000A8A RID: 2698
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(32006)]
		string CommandName { [DispId(32006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
