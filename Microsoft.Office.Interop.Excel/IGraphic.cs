using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C4 RID: 452
	[TypeLibType(4112)]
	[Guid("00024459-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IGraphic
	{
		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06001FA1 RID: 8097
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06001FA2 RID: 8098
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06001FA3 RID: 8099
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06001FA4 RID: 8100
		// (set) Token: 0x06001FA5 RID: 8101
		[DispId(2194)]
		float Brightness { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06001FA6 RID: 8102
		// (set) Token: 0x06001FA7 RID: 8103
		[DispId(2195)]
		MsoPictureColorType ColorType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06001FA8 RID: 8104
		// (set) Token: 0x06001FA9 RID: 8105
		[DispId(2196)]
		float Contrast { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06001FAA RID: 8106
		// (set) Token: 0x06001FAB RID: 8107
		[DispId(2197)]
		float CropBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06001FAC RID: 8108
		// (set) Token: 0x06001FAD RID: 8109
		[DispId(2198)]
		float CropLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06001FAE RID: 8110
		// (set) Token: 0x06001FAF RID: 8111
		[DispId(2199)]
		float CropRight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06001FB0 RID: 8112
		// (set) Token: 0x06001FB1 RID: 8113
		[DispId(2200)]
		float CropTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06001FB2 RID: 8114
		// (set) Token: 0x06001FB3 RID: 8115
		[DispId(1415)]
		string Filename { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06001FB4 RID: 8116
		// (set) Token: 0x06001FB5 RID: 8117
		[DispId(123)]
		float Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06001FB6 RID: 8118
		// (set) Token: 0x06001FB7 RID: 8119
		[DispId(1700)]
		MsoTriState LockAspectRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06001FB8 RID: 8120
		// (set) Token: 0x06001FB9 RID: 8121
		[DispId(122)]
		float Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
