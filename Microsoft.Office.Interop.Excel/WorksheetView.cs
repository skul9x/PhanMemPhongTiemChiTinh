using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000308 RID: 776
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024487-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WorksheetView
	{
		// Token: 0x17002011 RID: 8209
		// (get) Token: 0x06003F2C RID: 16172
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002012 RID: 8210
		// (get) Token: 0x06003F2D RID: 16173
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002013 RID: 8211
		// (get) Token: 0x06003F2E RID: 16174
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002014 RID: 8212
		// (get) Token: 0x06003F2F RID: 16175
		[DispId(751)]
		object Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002015 RID: 8213
		// (get) Token: 0x06003F30 RID: 16176
		// (set) Token: 0x06003F31 RID: 16177
		[DispId(645)]
		bool DisplayGridlines { [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002016 RID: 8214
		// (get) Token: 0x06003F32 RID: 16178
		// (set) Token: 0x06003F33 RID: 16179
		[DispId(644)]
		bool DisplayFormulas { [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002017 RID: 8215
		// (get) Token: 0x06003F34 RID: 16180
		// (set) Token: 0x06003F35 RID: 16181
		[DispId(646)]
		bool DisplayHeadings { [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002018 RID: 8216
		// (get) Token: 0x06003F36 RID: 16182
		// (set) Token: 0x06003F37 RID: 16183
		[DispId(647)]
		bool DisplayOutline { [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002019 RID: 8217
		// (get) Token: 0x06003F38 RID: 16184
		// (set) Token: 0x06003F39 RID: 16185
		[DispId(649)]
		bool DisplayZeros { [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
