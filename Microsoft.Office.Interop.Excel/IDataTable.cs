using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A3 RID: 419
	[TypeLibType(4112)]
	[Guid("00020843-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDataTable
	{
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06001CEA RID: 7402
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06001CEB RID: 7403
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06001CEC RID: 7404
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06001CED RID: 7405
		// (set) Token: 0x06001CEE RID: 7406
		[DispId(171)]
		bool ShowLegendKey { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06001CEF RID: 7407
		// (set) Token: 0x06001CF0 RID: 7408
		[DispId(1671)]
		bool HasBorderHorizontal { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001CF1 RID: 7409
		// (set) Token: 0x06001CF2 RID: 7410
		[DispId(1672)]
		bool HasBorderVertical { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001CF3 RID: 7411
		// (set) Token: 0x06001CF4 RID: 7412
		[DispId(1673)]
		bool HasBorderOutline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001CF5 RID: 7413
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06001CF6 RID: 7414
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CF7 RID: 7415
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06001CF8 RID: 7416
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06001CF9 RID: 7417
		// (set) Token: 0x06001CFA RID: 7418
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06001CFB RID: 7419
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
