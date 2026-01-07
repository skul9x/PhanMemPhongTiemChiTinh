using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002EE RID: 750
	[TypeLibType(4304)]
	[Guid("F152D349-7D20-4C01-A42B-2D6DE4F3891C")]
	[ComImport]
	public interface ChartFillFormat
	{
		// Token: 0x0600222E RID: 8750
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x0600222F RID: 8751
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x06002230 RID: 8752
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x06002231 RID: 8753
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x06002232 RID: 8754
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x06002233 RID: 8755
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PicturePlacement);

		// Token: 0x06002234 RID: 8756
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x06002235 RID: 8757
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06002236 RID: 8758
		[DispId(1610743816)]
		ChartColorFormat BackColor { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06002237 RID: 8759
		[DispId(1610743817)]
		ChartColorFormat ForeColor { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06002238 RID: 8760
		[DispId(1610743818)]
		MsoGradientColorType GradientColorType { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06002239 RID: 8761
		[DispId(1610743819)]
		float GradientDegree { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x0600223A RID: 8762
		[DispId(1610743820)]
		MsoGradientStyle GradientStyle { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x0600223B RID: 8763
		[DispId(1610743821)]
		int GradientVariant { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x0600223C RID: 8764
		[DispId(1610743822)]
		MsoPatternType Pattern { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x0600223D RID: 8765
		[DispId(1610743823)]
		MsoPresetGradientType PresetGradientType { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x0600223E RID: 8766
		[DispId(1610743824)]
		MsoPresetTexture PresetTexture { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x0600223F RID: 8767
		[DispId(1610743825)]
		string TextureName { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06002240 RID: 8768
		[DispId(1610743826)]
		MsoTextureType TextureType { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06002241 RID: 8769
		[DispId(1610743827)]
		MsoFillType Type { [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06002242 RID: 8770
		// (set) Token: 0x06002243 RID: 8771
		[DispId(1610743828)]
		MsoTriState Visible { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06002244 RID: 8772
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06002245 RID: 8773
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06002246 RID: 8774
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
