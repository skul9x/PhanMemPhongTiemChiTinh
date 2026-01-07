using System;

namespace Leadtools
{
	/// <summary>Stores information about the memory allocated for the <see cref="T:Leadtools.RasterImage" />'s data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
	// Token: 0x0200024C RID: 588
	public struct RasterImageMemoryInformation
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x0000DAA8 File Offset: 0x0000CEA8
		private RasterImageMemoryInformation(int A_1)
		{
			this.a = RasterMemoryFlags.Conventional;
			this.a = 0L;
			this.a = 0;
			this.b = 0;
			this.c = 0;
			this.d = 0;
			this.a = RasterImageInformationFlags.None;
		}

		/// <summary>Creates a new instance of the <see cref="T:Leadtools.RasterImageMemoryInformation" /> structure with all members set to 0. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterImageMemoryInformation" /> object this property creates.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0000DAE8 File Offset: 0x0000CEE8
		public static RasterImageMemoryInformation Empty
		{
			get
			{
				RasterImageMemoryInformation result;
				result.a = RasterMemoryFlags.Conventional;
				result.a = 0L;
				result.a = 0;
				result.b = 0;
				result.c = 0;
				result.d = 0;
				result.a = RasterImageInformationFlags.None;
				return result;
			}
		}

		/// <summary>Gets or sets type of memory allocated for the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A combination of the <see cref="T:Leadtools.RasterMemoryFlags" /> enumeration members that specify the type of memory allocated
		///       for the image data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00004060 File Offset: 0x00003460
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00004074 File Offset: 0x00003474
		public RasterMemoryFlags MemoryFlags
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

		/// <summary>Gets or sets the size for the tile. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the size for the tile.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00004088 File Offset: 0x00003488
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0000409C File Offset: 0x0000349C
		public int TileSize
		{
			get
			{
				return (int)this.a;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be greater than zero");
				}
				this.a = (long)value;
			}
		}

		/// <summary>Gets or sets the number of tiles. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifes the number of tiles.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x000040CC File Offset: 0x000034CC
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x000040E0 File Offset: 0x000034E0
		public int TotalTiles
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be greater than zero");
				}
				this.a = value;
			}
		}

		/// <summary>Gets or sets the number of conventional tiles. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the number of conventional tiles.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00004110 File Offset: 0x00003510
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00004124 File Offset: 0x00003524
		public int ConventionalTiles
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be greater than zero");
				}
				this.b = value;
			}
		}

		/// <summary>Gets or sets maximum number of swap buffers for the disk tiles. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifes maximum number of swap buffers for the disk tiles.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00004154 File Offset: 0x00003554
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00004168 File Offset: 0x00003568
		public int MaximumTileViews
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be greater than zero");
				}
				this.c = value;
			}
		}

		/// <summary>Gets or sets the number of swap buffers for the disk tiles. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifes the number of swap buffers for the disk tiles.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00004198 File Offset: 0x00003598
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x000041AC File Offset: 0x000035AC
		public int TileViews
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be greater than zero");
				}
				this.d = value;
			}
		}

		/// <summary>Gets or sets a value that specify which members of the structure are valid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A combination of the <see cref="T:Leadtools.RasterImageInformationFlags" /> enumeration members that specify which members
		///       of the structure are valid.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.MemoryInformation" />.</example>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x000041DC File Offset: 0x000035DC
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x000041F0 File Offset: 0x000035F0
		public RasterImageInformationFlags Flags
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

		// Token: 0x040007D4 RID: 2004
		private RasterMemoryFlags a;

		// Token: 0x040007D5 RID: 2005
		private long a;

		// Token: 0x040007D6 RID: 2006
		private int a;

		// Token: 0x040007D7 RID: 2007
		private int b;

		// Token: 0x040007D8 RID: 2008
		private int c;

		// Token: 0x040007D9 RID: 2009
		private int d;

		// Token: 0x040007DA RID: 2010
		private RasterImageInformationFlags a;
	}
}
