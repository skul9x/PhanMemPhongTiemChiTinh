using System;

namespace Leadtools
{
	/// <summary>Encapsulates an unsinged rational value, for use with classes derived from <see cref="T:Leadtools.RasterMetadata" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
	// Token: 0x02000252 RID: 594
	[Serializable]
	public struct RasterMetadataURational
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMetadataURational" /> class with zero values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of the <see cref="T:Leadtools.RasterMetadataURational" /> class with zero values.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00015B20 File Offset: 0x00014F20
		public static RasterMetadataURational Empty
		{
			get
			{
				RasterMetadataURational result;
				result.a = 0U;
				result.b = 0U;
				return result;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMetadataURational" /> class with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="numerator">The value for the numerator.</param>
		/// <param name="denominator">The value for the denominator.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x0600067A RID: 1658 RVA: 0x00015B40 File Offset: 0x00014F40
		[CLSCompliant(false)]
		public RasterMetadataURational(uint numerator, uint denominator)
		{
			this.a = numerator;
			this.b = denominator;
		}

		/// <summary>Gets and sets the numerator value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The numerator value.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000043A8 File Offset: 0x000037A8
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000043BC File Offset: 0x000037BC
		[CLSCompliant(false)]
		public uint Numerator
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets and sets the denominator value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The denominator value.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000043D0 File Offset: 0x000037D0
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000043E4 File Offset: 0x000037E4
		[CLSCompliant(false)]
		public uint Denominator
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x040007E5 RID: 2021
		private uint a;

		// Token: 0x040007E6 RID: 2022
		private uint b;
	}
}
