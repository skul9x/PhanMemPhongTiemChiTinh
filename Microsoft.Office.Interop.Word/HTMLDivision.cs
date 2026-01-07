using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022C RID: 556
	[TypeLibType(4288)]
	[Guid("000209E7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLDivision
	{
		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06001C64 RID: 7268
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06001C65 RID: 7269
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06001C66 RID: 7270
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06001C67 RID: 7271
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06001C68 RID: 7272
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06001C69 RID: 7273
		// (set) Token: 0x06001C6A RID: 7274
		[DispId(3)]
		float LeftIndent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06001C6B RID: 7275
		// (set) Token: 0x06001C6C RID: 7276
		[DispId(4)]
		float RightIndent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06001C6D RID: 7277
		// (set) Token: 0x06001C6E RID: 7278
		[DispId(5)]
		float SpaceBefore { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06001C6F RID: 7279
		// (set) Token: 0x06001C70 RID: 7280
		[DispId(6)]
		float SpaceAfter { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06001C71 RID: 7281
		[DispId(7)]
		HTMLDivisions HTMLDivisions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C72 RID: 7282
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLDivision HTMLDivisionParent([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LevelsUp);

		// Token: 0x06001C73 RID: 7283
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
