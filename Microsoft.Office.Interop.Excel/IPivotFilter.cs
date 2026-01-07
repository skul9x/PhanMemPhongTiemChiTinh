using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001EE RID: 494
	[TypeLibType(4112)]
	[Guid("00024483-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotFilter
	{
		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x0600216A RID: 8554
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x0600216B RID: 8555
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x0600216C RID: 8556
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x0600216D RID: 8557
		// (set) Token: 0x0600216E RID: 8558
		[DispId(192)]
		int Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x0600216F RID: 8559
		[DispId(2686)]
		XlPivotFilterType FilterType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06002170 RID: 8560
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06002171 RID: 8561
		[DispId(218)]
		string Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002172 RID: 8562
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06002173 RID: 8563
		[DispId(2312)]
		bool Active { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06002174 RID: 8564
		[DispId(731)]
		PivotField PivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06002175 RID: 8565
		[DispId(2091)]
		PivotField DataField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06002176 RID: 8566
		[DispId(2687)]
		CubeField DataCubeField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06002177 RID: 8567
		[DispId(2688)]
		object Value1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06002178 RID: 8568
		[DispId(1388)]
		object Value2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06002179 RID: 8569
		[DispId(2689)]
		PivotField MemberPropertyField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x0600217A RID: 8570
		[DispId(2690)]
		bool IsMemberPropertyFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
