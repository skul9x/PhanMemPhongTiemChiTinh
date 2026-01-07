using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000181 RID: 385
	[Guid("00024435-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartFillFormat
	{
		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06001999 RID: 6553
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x0600199A RID: 6554
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x0600199B RID: 6555
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600199C RID: 6556
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x0600199D RID: 6557
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x0600199E RID: 6558
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x0600199F RID: 6559
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x060019A0 RID: 6560
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x060019A1 RID: 6561
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PicturePlacement);

		// Token: 0x060019A2 RID: 6562
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x060019A3 RID: 6563
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060019A4 RID: 6564
		[DispId(1638)]
		ChartColorFormat BackColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060019A5 RID: 6565
		[DispId(1639)]
		ChartColorFormat ForeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060019A6 RID: 6566
		[DispId(1640)]
		MsoGradientColorType GradientColorType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060019A7 RID: 6567
		[DispId(1641)]
		float GradientDegree { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060019A8 RID: 6568
		[DispId(1642)]
		MsoGradientStyle GradientStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060019A9 RID: 6569
		[DispId(1643)]
		int GradientVariant { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060019AA RID: 6570
		[DispId(95)]
		MsoPatternType Pattern { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060019AB RID: 6571
		[DispId(1637)]
		MsoPresetGradientType PresetGradientType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060019AC RID: 6572
		[DispId(1626)]
		MsoPresetTexture PresetTexture { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060019AD RID: 6573
		[DispId(1644)]
		string TextureName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060019AE RID: 6574
		[DispId(1645)]
		MsoTextureType TextureType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060019AF RID: 6575
		[DispId(108)]
		MsoFillType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060019B0 RID: 6576
		// (set) Token: 0x060019B1 RID: 6577
		[DispId(558)]
		MsoTriState Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
