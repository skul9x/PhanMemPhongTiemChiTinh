using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
	// Token: 0x0200024B RID: 587
	public class CodecsGifSaveOptions
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x0001F5CC File Offset: 0x0001E9CC
		internal CodecsGifSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsGifSaveOptions()
		{
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001F2D4 File Offset: 0x0001E6D4
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.Interlaced", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 32) == 32) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.UseAnimationLoop", (byte)num2 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.AnimationLoop", *(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.AnimationWidth", *(int*)(this._owner.SaveFileOption + 24L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.AnimationHeight", *(int*)(this._owner.SaveFileOption + 28L / (long)sizeof(_SAVEFILEOPTION)));
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4) == 4) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.UseAnimationBackground", (byte)num3 != 0);
			RasterColor value = RasterColor.FromColorRef((uint)(*(int*)(this._owner.SaveFileOption + 36L / (long)sizeof(_SAVEFILEOPTION))));
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Save.AnimationBackground", value);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001F3D8 File Offset: 0x0001E7D8
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.Interlaced", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag)
			{
				num2 |= 16U;
			}
			else
			{
				num2 &= 4294967279U;
			}
			*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num2;
			int defaultValue = *(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION));
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.AnimationLoop", defaultValue);
			*(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION)) = num3;
			int defaultValue2 = *(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION));
			int num4 = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.AnimationLoop", defaultValue2);
			*(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION)) = num4;
			int defaultValue3 = *(int*)(this._owner.SaveFileOption + 24L / (long)sizeof(_SAVEFILEOPTION));
			int num5 = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.AnimationWidth", defaultValue3);
			*(int*)(this._owner.SaveFileOption + 24L / (long)sizeof(_SAVEFILEOPTION)) = num5;
			int defaultValue4 = *(int*)(this._owner.SaveFileOption + 28L / (long)sizeof(_SAVEFILEOPTION));
			int num6 = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.AnimationHeight", defaultValue4);
			*(int*)(this._owner.SaveFileOption + 28L / (long)sizeof(_SAVEFILEOPTION)) = num6;
			int num7 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4) == 4) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.UseAnimationBackground", (byte)num7 != 0);
			CodecsOptions owner2 = this._owner;
			uint num8 = (uint)(*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag2)
			{
				num8 |= 4U;
			}
			else
			{
				num8 &= 4294967291U;
			}
			*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num8;
			RasterColor defaultValue5 = RasterColor.FromColorRef((uint)(*(int*)(this._owner.SaveFileOption + 36L / (long)sizeof(_SAVEFILEOPTION))));
			RasterColor rasterColor = CodecsOptionsSerializer.ReadOption(dic, "Gif.Save.AnimationBackground", defaultValue5);
			*(int*)(this._owner.SaveFileOption + 36L / (long)sizeof(_SAVEFILEOPTION)) = (int)rasterColor.ColorRef;
		}

		/// <summary>Gets or sets a value indicating if the image uses an animation palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image should use an animation palette, otherwise; false.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000178B8 File Offset: 0x00016CB8
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x000178E0 File Offset: 0x00016CE0
		public unsafe bool UseAnimationPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 8) == 8) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets the animation palette to use when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An array of <see cref="T:Leadtools.RasterColor" /> object that represents the current animation palette to use when saving
		///       GIF files.</value>
		/// <remarks>
		///   <para>The palette stored in <see cref="M:Leadtools.Codecs.CodecsGifSaveOptions.GetAnimationPalette" /> is only used when the value of <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.UseAnimationPalette" /> is
		///       set to true.</para>
		///   <para>Use <see cref="M:Leadtools.Codecs.CodecsGifSaveOptions.SetAnimationPalette(Leadtools.RasterColor[])" /> to change the animation palette to use when saving GIF files.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x0600080A RID: 2058 RVA: 0x00017920 File Offset: 0x00016D20
		public unsafe RasterColor[] GetAnimationPalette()
		{
			IntPtr src = new IntPtr((void*)(this._owner.SaveFileOption + 40L / (long)sizeof(_SAVEFILEOPTION)));
			return RasterColor.Convert(src, 256);
		}

		/// <summary>Sets the animation palette used when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="palette">An array of <see cref="T:Leadtools.RasterColor" /> object that represents the current animation palette to
		///       use when saving GIF files.</param>
		/// <remarks>
		///   <para>The palette set with <see cref="M:Leadtools.Codecs.CodecsGifSaveOptions.SetAnimationPalette(Leadtools.RasterColor[])" /> is only used when the value of
		///       <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.UseAnimationPalette" /> is set to true.</para>
		///   <para>Use <see cref="M:Leadtools.Codecs.CodecsGifSaveOptions.GetAnimationPalette" /> to get the animation palette to use when saving GIF files.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x0600080B RID: 2059 RVA: 0x00017950 File Offset: 0x00016D50
		public unsafe void SetAnimationPalette(RasterColor[] palette)
		{
			if (palette == null)
			{
				LtSystemExports.L_MemorySet((void*)(this._owner.SaveFileOption + 40L / (long)sizeof(_SAVEFILEOPTION)), 0, 1024UL);
			}
			else
			{
				IntPtr dest = new IntPtr((void*)(this._owner.SaveFileOption + 40L / (long)sizeof(_SAVEFILEOPTION)));
				RasterColor.Convert(palette, dest, Math.Min(256, palette.Length));
			}
		}

		/// <summary>Gets or sets a value indicating whether to save interlaced GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the image interlaced, otherwise; false.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x000179A8 File Offset: 0x00016DA8
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x000179D0 File Offset: 0x00016DD0
		public unsafe bool Interlaced
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the animation loop when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.AnimationLoop" /> when saving GIF files, otherwise; fasle.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00017A14 File Offset: 0x00016E14
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x00017A3C File Offset: 0x00016E3C
		public unsafe bool UseAnimationLoop
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 32) == 32) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 32U;
				}
				else
				{
					num &= 4294967263U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets the animation loop value to use when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation loop value to use when saving GIF files.</value>
		/// <remarks>
		///   <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.AnimationLoop" /> is only used when the value of <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.UseAnimationLoop" /> is set to true.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00017A80 File Offset: 0x00016E80
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00017AA0 File Offset: 0x00016EA0
		public unsafe int AnimationLoop
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 32L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets the animation width used when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation width used when saving GIF files.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00017AC4 File Offset: 0x00016EC4
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x00017AE4 File Offset: 0x00016EE4
		public unsafe int AnimationWidth
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 24L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 24L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets the animation height used when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation height used when saving GIF files.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00017B08 File Offset: 0x00016F08
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x00017B28 File Offset: 0x00016F28
		public unsafe int AnimationHeight
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 28L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 28L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the animation background when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.AnimationBackground" /> value when saving GIF files, otherwise; false.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00017B4C File Offset: 0x00016F4C
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x00017B74 File Offset: 0x00016F74
		public unsafe bool UseAnimationBackground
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

		/// <summary>Gets or sets the animation background color used when saving GIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation background color used when saving GIF files.</value>
		/// <remarks>
		///   <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.AnimationBackground" /> is only used when the value of <see cref="P:Leadtools.Codecs.CodecsGifSaveOptions.UseAnimationBackground" /> is set to true.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00017BB4 File Offset: 0x00016FB4
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x00017BDC File Offset: 0x00016FDC
		public unsafe RasterColor AnimationBackground
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(int*)(this._owner.SaveFileOption + 36L / (long)sizeof(_SAVEFILEOPTION))));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 36L / (long)sizeof(_SAVEFILEOPTION)) = (int)value.ColorRef;
			}
		}

		// Token: 0x04000850 RID: 2128
		private CodecsOptions _owner;
	}
}
