using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E5 RID: 741
	[TypeLibType(4288)]
	[Guid("7E64D2BE-2818-48CB-8F8A-CC7B61D9E860")]
	[ComImport]
	public interface Floor
	{
		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x060021AF RID: 8623
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060021B0 RID: 8624
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060021B1 RID: 8625
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x060021B2 RID: 8626
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021B3 RID: 8627
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060021B4 RID: 8628
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060021B5 RID: 8629
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060021B6 RID: 8630
		// (set) Token: 0x060021B7 RID: 8631
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060021B8 RID: 8632
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060021B9 RID: 8633
		// (set) Token: 0x060021BA RID: 8634
		[DispId(2419)]
		int Thickness { [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060021BB RID: 8635
		[DispId(1610743820)]
		ChartFormat Format { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060021BC RID: 8636
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x060021BD RID: 8637
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
