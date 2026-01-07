using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
	// Token: 0x0200024A RID: 586
	public class CodecsGifLoadOptions
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x0001F2B8 File Offset: 0x0001E6B8
		internal CodecsGifLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsGifLoadOptions()
		{
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0001F248 File Offset: 0x0001E648
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Load.AnimationLoop", *(int*)(this._owner.LoadFileOption + 24L / (long)sizeof(_LOADFILEOPTION)));
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0001F274 File Offset: 0x0001E674
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(int*)(this._owner.LoadFileOption + 24L / (long)sizeof(_LOADFILEOPTION));
			int num = CodecsOptionsSerializer.ReadOption(dic, "Gif.Load.AnimationLoop", defaultValue);
			*(int*)(this._owner.LoadFileOption + 24L / (long)sizeof(_LOADFILEOPTION)) = num;
		}

		/// <summary>Gets or sets the animation loop value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation loop value.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00017874 File Offset: 0x00016C74
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x00017894 File Offset: 0x00016C94
		public unsafe int AnimationLoop
		{
			get
			{
				return *(int*)(this._owner.LoadFileOption + 24L / (long)sizeof(_LOADFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.LoadFileOption + 24L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		// Token: 0x0400084F RID: 2127
		private CodecsOptions _owner;
	}
}
