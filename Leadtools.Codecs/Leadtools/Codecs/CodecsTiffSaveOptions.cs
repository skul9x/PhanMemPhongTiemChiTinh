using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
	// Token: 0x02000269 RID: 617
	public class CodecsTiffSaveOptions
	{
		// Token: 0x0600099B RID: 2459 RVA: 0x000251FC File Offset: 0x000245FC
		internal CodecsTiffSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTiffSaveOptions()
		{
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00024B0C File Offset: 0x00023F0C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.NoSubFileType", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 32768) == 32768) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.NoPageNumber", (byte)num2 != 0);
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 64) == 64) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.NoPalette", (byte)num3 != 0);
			int num4 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 131072) == 131072) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.UseImageFileDirectoryOffset", (byte)num4 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.ImageFileDirectoryOffset", *(long*)(this._owner.SaveFileOption + 1076L / (long)sizeof(_SAVEFILEOPTION)));
			int num5 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 33554432) == 33554432) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.UsePhotometricInterpretation", (byte)num5 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.PhotometricInterpretation", *(int*)(this._owner.SaveFileOption + 1594L / (long)sizeof(_SAVEFILEOPTION)));
			int num6 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.UseTileSize", (byte)num6 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.TileWidth", *(int*)(this._owner.SaveFileOption + 1598L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.TileHeight", *(int*)(this._owner.SaveFileOption + 1602L / (long)sizeof(_SAVEFILEOPTION)));
			int num7 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 268435456) == 268435456) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.PreservePalette", (byte)num7 != 0);
			int num8 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & int.MinValue) == int.MinValue) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.UsePredictor", (byte)num8 != 0);
			int num9 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.SavePlanar", (byte)num9 != 0);
			int num10 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4) == 4) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Save.NoLzwAutoClear", (byte)num10 != 0);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00024D58 File Offset: 0x00024158
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.NoSubFileType", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag)
			{
				num2 |= 2U;
			}
			else
			{
				num2 &= 4294967293U;
			}
			*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num2;
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 32768) == 32768) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.NoPageNumber", (byte)num3 != 0);
			CodecsOptions owner2 = this._owner;
			uint num4 = (uint)(*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag2)
			{
				num4 |= 32768U;
			}
			else
			{
				num4 &= 4294934527U;
			}
			*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num4;
			int num5 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 64) == 64) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.NoPalette", (byte)num5 != 0);
			CodecsOptions owner3 = this._owner;
			uint num6 = (uint)(*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag3)
			{
				num6 |= 64U;
			}
			else
			{
				num6 &= 4294967231U;
			}
			*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num6;
			int num7 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 131072) == 131072) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.UseImageFileDirectoryOffset", (byte)num7 != 0);
			CodecsOptions owner4 = this._owner;
			uint num8 = (uint)(*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag4)
			{
				num8 |= 131072U;
			}
			else
			{
				num8 &= 4294836223U;
			}
			*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num8;
			long defaultValue = *(long*)(this._owner.SaveFileOption + 1076L / (long)sizeof(_SAVEFILEOPTION));
			long num9 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.ImageFileDirectoryOffset", defaultValue);
			*(long*)(this._owner.SaveFileOption + 1076L / (long)sizeof(_SAVEFILEOPTION)) = num9;
			int num10 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 33554432) == 33554432) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.UsePhotometricInterpretation", (byte)num10 != 0);
			CodecsOptions owner5 = this._owner;
			uint num11 = (uint)(*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag5)
			{
				num11 |= 33554432U;
			}
			else
			{
				num11 &= 4261412863U;
			}
			*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num11;
			CodecsTiffPhotometricInterpretation defaultValue2 = (CodecsTiffPhotometricInterpretation)(*(int*)(this._owner.SaveFileOption + 1594L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsTiffPhotometricInterpretation codecsTiffPhotometricInterpretation = (CodecsTiffPhotometricInterpretation)CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.PhotometricInterpretation", (int)defaultValue2);
			*(int*)(this._owner.SaveFileOption + 1594L / (long)sizeof(_SAVEFILEOPTION)) = (int)codecsTiffPhotometricInterpretation;
			int num12 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.UseTileSize", (byte)num12 != 0);
			CodecsOptions owner6 = this._owner;
			uint num13 = (uint)(*(int*)(owner6.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag6)
			{
				num13 |= 67108864U;
			}
			else
			{
				num13 &= 4227858431U;
			}
			*(int*)(owner6.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num13;
			int defaultValue3 = *(int*)(this._owner.SaveFileOption + 1598L / (long)sizeof(_SAVEFILEOPTION));
			int num14 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.TileWidth", defaultValue3);
			*(int*)(this._owner.SaveFileOption + 1598L / (long)sizeof(_SAVEFILEOPTION)) = num14;
			int defaultValue4 = *(int*)(this._owner.SaveFileOption + 1602L / (long)sizeof(_SAVEFILEOPTION));
			int num15 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.TileHeight", defaultValue4);
			*(int*)(this._owner.SaveFileOption + 1602L / (long)sizeof(_SAVEFILEOPTION)) = num15;
			int num16 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 268435456) == 268435456) ? 1 : 0;
			bool flag7 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.PreservePalette", (byte)num16 != 0);
			CodecsOptions owner7 = this._owner;
			uint num17 = (uint)(*(int*)(owner7.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag7)
			{
				num17 |= 268435456U;
			}
			else
			{
				num17 &= 4026531839U;
			}
			*(int*)(owner7.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num17;
			int num18 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & int.MinValue) == int.MinValue) ? 1 : 0;
			this.UsePredictor = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.UsePredictor", (byte)num18 != 0);
			int num19 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0;
			this.SavePlanar = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.SavePlanar", (byte)num19 != 0);
			int num20 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4) == 4) ? 1 : 0;
			this.NoLzwAutoClear = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Save.NoLzwAutoClear", (byte)num20 != 0);
		}

		/// <summary>Enables or disables writing a subfile type TIFF tag when writing any TIFF file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to prevent writing a subfile type TIFF tag when writing any TIFF file.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0001B5D0 File Offset: 0x0001A9D0
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x0001B5F8 File Offset: 0x0001A9F8
		public unsafe bool NoSubFileType
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 2U;
				}
				else
				{
					num &= 4294967293U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables updating the PageNumber tag associated with the pages of a multipage TIFF file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to disable updating the PageNumber tag associated with the pages of a multipage TIFF file.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0001B174 File Offset: 0x0001A574
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0001B1A4 File Offset: 0x0001A5A4
		public unsafe bool NoPageNumber
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 32768) == 32768) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 32768U;
				}
				else
				{
					num &= 4294934527U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables saving a TIFF file as grayscale, without a palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to save a TIFF file as grayscale, without a palette.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001B1EC File Offset: 0x0001A5EC
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0001B214 File Offset: 0x0001A614
		public unsafe bool NoPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 64) == 64) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 64U;
				}
				else
				{
					num &= 4294967231U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables using the IFD offset. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.ImageFileDirectoryOffset" /> value when saving TIFF images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0001B258 File Offset: 0x0001A658
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0001B288 File Offset: 0x0001A688
		public unsafe bool UseImageFileDirectoryOffset
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 131072) == 131072) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 131072U;
				}
				else
				{
					num &= 4294836223U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets the offset within a TIFF file where a page starts. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The offset within a TIFF file where the page starts.</value>
		/// <remarks>
		///   <para>This serves as a reference page for saving pages from a large TIFF file.</para>
		///   <para>The value of the <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.UseImageFileDirectoryOffset" /> must be set to true in order for the toolkit to use
		///       the <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.ImageFileDirectoryOffset" /> value when saving TIFF images.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0001B2D0 File Offset: 0x0001A6D0
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x0001B2F4 File Offset: 0x0001A6F4
		public unsafe long ImageFileDirectoryOffset
		{
			get
			{
				return *(long*)(this._owner.SaveFileOption + 1076L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(long*)(this._owner.SaveFileOption + 1076L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Enables or disables using Photometric Interpretation when saving TIFF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use Photometric Interpretation when saving TIFF files.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0001B318 File Offset: 0x0001A718
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x0001B348 File Offset: 0x0001A748
		public unsafe bool UsePhotometricInterpretation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 33554432) == 33554432) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 33554432U;
				}
				else
				{
					num &= 4261412863U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets the Photometric Interpretation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The Photometric Interpretation.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0001B390 File Offset: 0x0001A790
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0001B3B4 File Offset: 0x0001A7B4
		public unsafe CodecsTiffPhotometricInterpretation PhotometricInterpretation
		{
			get
			{
				return (CodecsTiffPhotometricInterpretation)(*(int*)(this._owner.SaveFileOption + 1594L / (long)sizeof(_SAVEFILEOPTION)));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1594L / (long)sizeof(_SAVEFILEOPTION)) = (int)value;
			}
		}

		/// <summary>Enables and disables using the tile size when saving TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> and <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> when saving TIFF images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0001B3D8 File Offset: 0x0001A7D8
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0001B408 File Offset: 0x0001A808
		public unsafe bool UseTileSize
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 67108864) == 67108864) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 67108864U;
				}
				else
				{
					num &= 4227858431U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets the width of the tile to use when saving TIFF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The width of the tile to use when saving TIFF files.</value>
		/// <remarks>
		///   <para>When saving TIFF files, the size of the tiles or strips saved in the file can be controlled. Some graphic packages
		///       cannot load TIFF files unless the files are saved with a certain tile or strip size. LEADTOOLS can load files of any strip
		///       and tile size, so modifying these settings is not necessary when saving files that will be loaded with LEADTOOLS.</para>
		///   <para>If the <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.UseTileSize" /> Property is not true, then <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> and <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> are
		///       ignored. In this case, the image will be saved like in the previous versions of LEADTOOLS.</para>
		///   <para>If <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> is less than or equal to the image width, the image will be saved as tiles. If
		///       <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> is greater than the image width, the image will be saved as strips.  If the image is saved as
		///       tiles, <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> controls the height of the tile. If the image is saved as strips, <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" />
		///       controls the height of the strip. The image can be saved as one strip by setting <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> to a value
		///       greater than the image height.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0001B450 File Offset: 0x0001A850
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x0001B474 File Offset: 0x0001A874
		public unsafe int TileWidth
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 1598L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1598L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets the height of the tile to use when saving TIFF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The height of the tile to use when saving TIFF files.</value>
		/// <remarks>
		///   <para>When saving TIFF files, the size of the tiles or strips saved in the file can be controlled. Some graphic packages
		///       cannot load TIFF files unless the files are saved with a certain tile or strip size. LEADTOOLS can load files of any strip
		///       and tile size, so modifying these settings is not necessary when saving files that will be loaded with LEADTOOLS.</para>
		///   <para>If the <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.UseTileSize" /> Property is not true, then <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> and <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> are
		///       ignored. In this case, the image will be saved like in the previous versions of LEADTOOLS.</para>
		///   <para>If <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> is less than or equal to the image width, the image will be saved as tiles. If
		///       <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileWidth" /> is greater than the image width, the image will be saved as strips.  If the image is saved as
		///       tiles, <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> controls the height of the tile. If the image is saved as strips, <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" />
		///       controls the height of the strip. The image can be saved as one strip by setting <see cref="P:Leadtools.Codecs.CodecsTiffSaveOptions.TileHeight" /> to a value
		///       greater than the image height.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0001B498 File Offset: 0x0001A898
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x0001B4BC File Offset: 0x0001A8BC
		public unsafe int TileHeight
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 1602L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1602L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Enables and disables preservation of the palette when saving TIFF CCITT files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to enable preservation of the palette when saving TIFF CCITT files.</value>
		/// <remarks>
		///       Note, this may decrease the compression ratio.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0001B4E0 File Offset: 0x0001A8E0
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x0001B510 File Offset: 0x0001A910
		public unsafe bool PreservePalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 268435456) == 268435456) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 268435456U;
				}
				else
				{
					num &= 4026531839U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets a value indicating whether to use a predictor when saving LZW data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use a predictor when saving LZW data; otherwise, false.</value>
		/// <remarks>
		///       This is for TIF LZW or Raw LZW data that is 8 bpp or more.  This property is ignored if the LZW data is less than 8 bpp.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0001B558 File Offset: 0x0001A958
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x0001B588 File Offset: 0x0001A988
		public unsafe bool UsePredictor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & int.MinValue) == int.MinValue) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 2147483648U;
				}
				else
				{
					num &= 2147483647U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets a value indicating whether to save CMYK TIFF data as planar. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save CMYK TIFF data as planar; otherwise, false.</value>
		/// <remarks>
		///       This is for CMYK TIFF images.  This property is ignored for other formats/colorspaces.
		///       </remarks>
		/// <seealso cref="T:Leadtools.Topics.HandlingCMYKFilesAsSeparateBitmaps">Handling CMYK Files as Separate Images</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0001B5D0 File Offset: 0x0001A9D0
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x0001B5F8 File Offset: 0x0001A9F8
		public unsafe bool SavePlanar
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2) == 2) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 2U;
				}
				else
				{
					num &= 4294967293U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets a value indicating whether to automatically insert CLEAR codes during LZW compression. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to disable insert of CLEAR codes; otherwise, false.</value>
		/// <remarks>
		///   <para>This option can be used when saving TIFF LZW files.  To save files compatible with some buggy LZW decoders that cannot
		///       handle early CLEAR codes. Some IBM decoders are known to have this problem.  They will not decode LEAD TIFF LZW files
		///       unless this property is set to true.</para>
		///   <para>This property is set to false by default, which allows LEADTOOLS to insert CLEAR LZW codes and reset the LZW 
		///       compression engine if the compression ratio is not adequate.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0001B638 File Offset: 0x0001AA38
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x0001B660 File Offset: 0x0001AA60
		public unsafe bool NoLzwAutoClear
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4) == 4) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 4U;
				}
				else
				{
					num &= 4294967291U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x0400087F RID: 2175
		private CodecsOptions _owner;
	}
}
