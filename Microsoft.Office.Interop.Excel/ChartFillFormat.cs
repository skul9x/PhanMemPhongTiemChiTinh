using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029D RID: 669
	[TypeLibType(4112)]
	[Guid("00024435-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface ChartFillFormat
	{
		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x060037BC RID: 14268
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x060037BD RID: 14269
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x060037BE RID: 14270
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060037BF RID: 14271
		[DispId(1621)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void OneColorGradient([In] MsoGradientStyle Style, [In] int Variant, [In] float Degree);

		// Token: 0x060037C0 RID: 14272
		[DispId(1624)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void TwoColorGradient([In] MsoGradientStyle Style, [In] int Variant);

		// Token: 0x060037C1 RID: 14273
		[DispId(1625)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PresetTextured([In] MsoPresetTexture PresetTexture);

		// Token: 0x060037C2 RID: 14274
		[DispId(1627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Solid();

		// Token: 0x060037C3 RID: 14275
		[DispId(1628)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Patterned([In] MsoPatternType Pattern);

		// Token: 0x060037C4 RID: 14276
		[DispId(1629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UserPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PictureStackUnit, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PicturePlacement);

		// Token: 0x060037C5 RID: 14277
		[DispId(1634)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UserTextured([MarshalAs(UnmanagedType.BStr)] [In] string TextureFile);

		// Token: 0x060037C6 RID: 14278
		[DispId(1636)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PresetGradient([In] MsoGradientStyle Style, [In] int Variant, [In] MsoPresetGradientType PresetGradientType);

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x060037C7 RID: 14279
		[DispId(1638)]
		ChartColorFormat BackColor { [DispId(1638)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x060037C8 RID: 14280
		[DispId(1639)]
		ChartColorFormat ForeColor { [DispId(1639)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x060037C9 RID: 14281
		[DispId(1640)]
		MsoGradientColorType GradientColorType { [DispId(1640)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x060037CA RID: 14282
		[DispId(1641)]
		float GradientDegree { [DispId(1641)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x060037CB RID: 14283
		[DispId(1642)]
		MsoGradientStyle GradientStyle { [DispId(1642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x060037CC RID: 14284
		[DispId(1643)]
		int GradientVariant { [DispId(1643)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x060037CD RID: 14285
		[DispId(95)]
		MsoPatternType Pattern { [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x060037CE RID: 14286
		[DispId(1637)]
		MsoPresetGradientType PresetGradientType { [DispId(1637)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B71 RID: 7025
		// (get) Token: 0x060037CF RID: 14287
		[DispId(1626)]
		MsoPresetTexture PresetTexture { [DispId(1626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B72 RID: 7026
		// (get) Token: 0x060037D0 RID: 14288
		[DispId(1644)]
		string TextureName { [DispId(1644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B73 RID: 7027
		// (get) Token: 0x060037D1 RID: 14289
		[DispId(1645)]
		MsoTextureType TextureType { [DispId(1645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x060037D2 RID: 14290
		[DispId(108)]
		MsoFillType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x060037D3 RID: 14291
		// (set) Token: 0x060037D4 RID: 14292
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
