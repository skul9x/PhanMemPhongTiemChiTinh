using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000213 RID: 531
	[Guid("000244A9-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISortField
	{
		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x0600233F RID: 9023
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06002340 RID: 9024
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06002341 RID: 9025
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06002342 RID: 9026
		// (set) Token: 0x06002343 RID: 9027
		[DispId(2741)]
		XlSortOn SortOn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06002344 RID: 9028
		[DispId(2742)]
		object SortOnValue { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06002345 RID: 9029
		[DispId(155)]
		Range Key { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06002346 RID: 9030
		// (set) Token: 0x06002347 RID: 9031
		[DispId(192)]
		XlSortOrder Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06002348 RID: 9032
		// (set) Token: 0x06002349 RID: 9033
		[DispId(2743)]
		object CustomOrder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x0600234A RID: 9034
		// (set) Token: 0x0600234B RID: 9035
		[DispId(2744)]
		XlSortDataOption DataOption { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x0600234C RID: 9036
		// (set) Token: 0x0600234D RID: 9037
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600234E RID: 9038
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600234F RID: 9039
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyKey([MarshalAs(UnmanagedType.Interface)] [In] Range Key);

		// Token: 0x06002350 RID: 9040
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIcon([MarshalAs(UnmanagedType.Interface)] [In] Icon Icon);
	}
}
