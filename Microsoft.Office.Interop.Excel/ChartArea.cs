using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002BC RID: 700
	[Guid("000208CC-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ChartArea
	{
		// Token: 0x17001D33 RID: 7475
		// (get) Token: 0x06003ACB RID: 15051
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D34 RID: 7476
		// (get) Token: 0x06003ACC RID: 15052
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D35 RID: 7477
		// (get) Token: 0x06003ACD RID: 15053
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D36 RID: 7478
		// (get) Token: 0x06003ACE RID: 15054
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003ACF RID: 15055
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001D37 RID: 7479
		// (get) Token: 0x06003AD0 RID: 15056
		[DispId(128)]
		Border Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003AD1 RID: 15057
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x06003AD2 RID: 15058
		[DispId(113)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x06003AD3 RID: 15059
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17001D38 RID: 7480
		// (get) Token: 0x06003AD4 RID: 15060
		[DispId(146)]
		Font Font { [DispId(146)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D39 RID: 7481
		// (get) Token: 0x06003AD5 RID: 15061
		// (set) Token: 0x06003AD6 RID: 15062
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003AD7 RID: 15063
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001D3A RID: 7482
		// (get) Token: 0x06003AD8 RID: 15064
		// (set) Token: 0x06003AD9 RID: 15065
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D3B RID: 7483
		// (get) Token: 0x06003ADA RID: 15066
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D3C RID: 7484
		// (get) Token: 0x06003ADB RID: 15067
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D3D RID: 7485
		// (get) Token: 0x06003ADC RID: 15068
		// (set) Token: 0x06003ADD RID: 15069
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D3E RID: 7486
		// (get) Token: 0x06003ADE RID: 15070
		// (set) Token: 0x06003ADF RID: 15071
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D3F RID: 7487
		// (get) Token: 0x06003AE0 RID: 15072
		// (set) Token: 0x06003AE1 RID: 15073
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D40 RID: 7488
		// (get) Token: 0x06003AE2 RID: 15074
		// (set) Token: 0x06003AE3 RID: 15075
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D41 RID: 7489
		// (get) Token: 0x06003AE4 RID: 15076
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
