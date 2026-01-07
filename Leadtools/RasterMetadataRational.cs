using System;

namespace Leadtools
{
	/// <summary>Encapsulates a rational value, for use with classes derived from <see cref="T:Leadtools.RasterMetadata" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
	// Token: 0x02000251 RID: 593
	[Serializable]
	public struct RasterMetadataRational
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMetadataRational" /> class with zero values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of the <see cref="T:Leadtools.RasterMetadataRational" /> class with zero values.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00015AE4 File Offset: 0x00014EE4
		public static RasterMetadataRational Empty
		{
			get
			{
				RasterMetadataRational result;
				result.a = 0;
				result.b = 0;
				return result;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMetadataRational" /> class with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="numerator">The value for the numerator.</param>
		/// <param name="denominator">The value for the denominator.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x06000674 RID: 1652 RVA: 0x00015B04 File Offset: 0x00014F04
		public RasterMetadataRational(int numerator, int denominator)
		{
			this.a = numerator;
			this.b = denominator;
		}

		/// <summary>Gets and sets the numerator value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The numerator value.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00004358 File Offset: 0x00003758
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0000436C File Offset: 0x0000376C
		public int Numerator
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
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00004380 File Offset: 0x00003780
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00004394 File Offset: 0x00003794
		public int Denominator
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

		// Token: 0x040007E3 RID: 2019
		private int a;

		// Token: 0x040007E4 RID: 2020
		private int b;
	}
}
