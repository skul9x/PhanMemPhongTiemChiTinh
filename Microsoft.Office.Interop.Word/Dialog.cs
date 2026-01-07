using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000126 RID: 294
	[TypeLibType(4160)]
	[Guid("000209B8-0000-0000-C000-000000000046")]
	[DefaultMember("Type")]
	[ComImport]
	public interface Dialog
	{
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000C49 RID: 3145
		[DispId(32003)]
		Application Application { [DispId(32003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000C4A RID: 3146
		[DispId(32004)]
		int Creator { [DispId(32004)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000C4B RID: 3147
		[DispId(32005)]
		object Parent { [DispId(32005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000C4C RID: 3148
		// (set) Token: 0x06000C4D RID: 3149
		[DispId(32002)]
		WdWordDialogTab DefaultTab { [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000C4E RID: 3150
		[DispId(0)]
		[IndexerName("Type")]
		WdWordDialog Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C4F RID: 3151
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000C50 RID: 3152
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Display([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000C51 RID: 3153
		[DispId(32001)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000C52 RID: 3154
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000C53 RID: 3155
		[DispId(32006)]
		string CommandName { [DispId(32006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000C54 RID: 3156
		[DispId(32007)]
		int CommandBarId { [DispId(32007)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
