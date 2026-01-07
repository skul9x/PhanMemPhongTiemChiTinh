using System;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading PNG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
	// Token: 0x0200025E RID: 606
	public class CodecsPngLoadOptions
	{
		// Token: 0x0600095B RID: 2395 RVA: 0x0002390C File Offset: 0x00022D0C
		internal CodecsPngLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPngLoadOptions()
		{
		}

		/// <summary>Gets the alpha transform chunk of the PNG file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of bytes that represents the alpha transform chunk of the PNG file.</returns>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x0600095D RID: 2397 RVA: 0x0001AC34 File Offset: 0x0001A034
		public unsafe byte[] GetTrnsChunk()
		{
			byte* src = (byte*)(this._owner.ThreadData + 3196L / (long)sizeof(_THREADDATA));
			byte[] array = new byte[256];
			ref byte dest = (array == null) ? 0L : ref array[0];
			LtSystemExports.L_MemoryCopy(ref dest, (void*)src, 256UL);
			return array;
		}

		/// <summary>Sets the alpha transform chunk of the PNG file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="chunk">An array of bytes that represents the alpha transform chunk of the PNG file.</param>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x0600095E RID: 2398 RVA: 0x0001AC80 File Offset: 0x0001A080
		public unsafe void SetTrnsChunk(byte[] chunk)
		{
			ArrayCopier<unsigned\u0020char,unsigned\u0020char>.ToUnmanaged(chunk, "TrnsChunk", (byte*)(this._owner.ThreadData + 3196L / (long)sizeof(_THREADDATA)), 256U);
		}

		// Token: 0x04000870 RID: 2160
		private CodecsOptions _owner;
	}
}
