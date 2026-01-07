using System;

namespace Leadtools
{
	/// <summary>Holds the memory restrictions used when allocating new <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>Memory|Memory Threshold|Memory Allocation|Thresholds|Conventional Memory| Allocate|Conventional Buffers</keywords>
	/// <remarks>
	///       Use the <see cref="T:Leadtools.RasterDefaults" /> class to get or set the memory restrictions used
	///       when allocating new <see cref="T:Leadtools.RasterImage" /> objects.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
	///       </example>
	// Token: 0x0200021A RID: 538
	public struct RasterMemoryThreshold
	{
		// Token: 0x060005BA RID: 1466 RVA: 0x0000DB30 File Offset: 0x0000CF30
		private RasterMemoryThreshold(int A_1)
		{
			this.a = 0;
			this.a = 0L;
			this.b = 0L;
			this.b = 0;
			this.c = 0;
		}

		/// <summary>Returns a new empty <see cref="T:Leadtools.RasterMemoryThreshold" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterMemoryThreshold" /> object this property creates.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x000016BC File Offset: 0x00000ABC
		public static RasterMemoryThreshold Empty
		{
			get
			{
				RasterMemoryThreshold result;
				result.a = 0;
				result.a = 0L;
				result.b = 0L;
				result.b = 0;
				result.c = 0;
				return result;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000DB64 File Offset: 0x0000CF64
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0000DB78 File Offset: 0x0000CF78
		public long MaximumGlobalRasterImageMemory
		{
			get
			{
				return RasterDefaults._maximumGlobalRasterImageMemory;
			}
			set
			{
				RasterDefaults._maximumGlobalRasterImageMemory = value;
			}
		}

		/// <summary>Gets or sets a value that specifies the minimum amount of free memory required to allow the allocation of conventional
		///       images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       An integer value that specifies the minimum amount of free memory required to allow the allocation of conventional
		///       images.  Default value is 0.
		///       </value>
		/// <remarks>
		///   <para>If the amount of free memory falls below this threshold, all images will be allocated as tiled. The exception is
		///       when the image size is smaller than the tile size – in this case, the image will be allocated in conventional memory.
		///       </para>
		///   <para>
		///       Values less than –100 are not allowed.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" /> value is &lt; 0, it represents the required number of free bytes.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" /> value is 0, then there is no minimum requirement for free memory, all
		///       images are allocated as conventional if there is enough memory.
		///       </para>
		///   <para>
		///       Tiled images use a combination of memory tiles and disk tiles. When an image is allocated, LEADTOOLS decides
		///       how many conventional memory tiles and how many disk tiles should be allocated. The <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" /> value
		///       influences the number of conventional tiles allocated as follows: the toolkit will not allocate any more conventional
		///       tiles when the amount of memory falls below <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" />. When the amount of memory falls below 
		///       <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" />, disk tiles will be allocated and several swap buffers might back these disk tiles. For each
		///       image there will be at least one swap tile.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.TiledThreshold" /> value is &gt; 0, then it represents a percentage of free memory out of the total
		///       memory. For example, when you pass –20, tiled images will be used when the amount of free physical and swap memory will
		///       drop below 20 percent of the total memory.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x000016F4 File Offset: 0x00000AF4
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00001708 File Offset: 0x00000B08
		public int TiledThreshold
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

		/// <summary>Gets or sets a value that specifies the maximum size for a conventional image (default is 0x7FFFFFFF). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the maximum size for a conventional image (default is 0x7FFFFFFF).</value>
		/// <remarks>
		///   <para>
		///       Any images with a size bigger than this will be allocated as tiled.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.MaximumConventionalSize" /> value is &gt; 0, then it represents the maximum size in bytes.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.MaximumConventionalSize" /> value is &lt; 0, then it represents the maximum size in percentage of
		///       the total memory (physical and swap).
		///       </para>
		///   <para>
		///       Values less than –100 are not allowed.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000171C File Offset: 0x00000B1C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00001730 File Offset: 0x00000B30
		public long MaximumConventionalSize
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

		/// <summary>Gets or sets a value that specifies the size for a size of the tile for tiled images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the size for a size of the tile for tiled images. Default is 0</value>
		/// <remarks>
		///   <para>
		///       The value for <see cref="P:Leadtools.RasterMemoryThreshold.TileSize" /> must be less than the value of <see cref="P:Leadtools.RasterMemoryThreshold.MaximumConventionalSize" />.
		///       </para>
		///   <para>
		///       All images with a size smaller than <see cref="P:Leadtools.RasterMemoryThreshold.TileSize" /> will be allocated as conventional. (A tiled image of a size
		///       smaller than <see cref="P:Leadtools.RasterMemoryThreshold.TileSize" /> would consist of only small tile, which is the equivalent of the conventional image).
		///       </para>
		///   <para>
		///       If <see cref="P:Leadtools.RasterMemoryThreshold.TileSize" /> is 0, then LEADTOOLS will pick a default size for the tile. (Currently it is 16MB)
		///       </para>
		///   <para>
		///       The tiles will be smaller than this value and will be a complete number of rows. No rows will be split between tiles.
		///       </para>
		///   <para>
		///       Values less than 0 are not allowed.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00001744 File Offset: 0x00000B44
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00001758 File Offset: 0x00000B58
		public int TileSize
		{
			get
			{
				return (int)this.b;
			}
			set
			{
				this.b = (long)value;
			}
		}

		/// <summary>Gets or sets a value that specifies the maximum number of tiles that will reside in conventional memory at any time. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the maximum number of tiles that will reside in conventional memory at any time.
		///       Default is 0.
		///       </value>
		/// <remarks>
		///   <para>
		///     <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalTiles" /> is used when working with a tiled image. The tiles that do not reside in conventional
		///       memory will be on disk. (Default is –100 = all tiles are in memory)
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalTiles" /> value is &gt; 0, then this parameter represents the number of tiles.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalTiles" /> value is 0, then all the tiles in a tiled image will be disk tiles.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalTiles" /> value is &lt; 0, then this parameter represents the percentage of tiles that will
		///       reside in memory.
		///       </para>
		///   <para>
		///       Values less than -100 are not allowed.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00001770 File Offset: 0x00000B70
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00001784 File Offset: 0x00000B84
		public int ConventionalTiles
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

		/// <summary>Gets or sets a value that specifies the number of buffers in conventional memory that will cache the disk tiles. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that specifies the number of buffers in conventional memory that will cache the disk tiles.
		///       Default is 1 (one swap buffer will be used to cache the disk tiles).
		///       </value>
		/// <remarks>
		///   <para>
		///     <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> is used when working with tiled images which have disk tiles. The swap buffers will
		///       greatly improve the access to these disk tiles.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> value is &gt; 0, <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> indicates the number of swap
		///       buffers.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> value is &lt; 0, -<see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> indicates the percentage of
		///       the total of disk tiles. For example, -50 means the number of buffers is half of the disk tiles will be used.
		///       </para>
		///   <para>
		///       If the <see cref="P:Leadtools.RasterMemoryThreshold.ConventionalBuffers" /> value is 0, no swap buffers will be used. This uses the least amount of memory.
		///       </para>
		///   <para>
		///       It is useful to have more than one swap buffer when you have an algorithm that constantly reads data going up and down.
		///       Usually, the data is read in one direction (from top to bottom or bottom to top) – in this case, one swap buffer will be
		///       enough. Also, if you only view a certain portion of the image, you might benefit from having enough swap buffers to cache
		///       the visible portion of the image (or the image’s region).
		///       </para>
		///   <para>
		///       The buffers are dynamic: when data is being read/written to a disk tile, a cache buffer is created (if permitted and there
		///       is enough memory). If the maximum number of cache buffers for that image has been reached, the cache buffer for the last
		///       used tile will be deleted and used for the new tile.
		///       </para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00001798 File Offset: 0x00000B98
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x000017AC File Offset: 0x00000BAC
		public int ConventionalBuffers
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x0400053F RID: 1343
		private int a;

		// Token: 0x04000540 RID: 1344
		private long a;

		// Token: 0x04000541 RID: 1345
		private long b;

		// Token: 0x04000542 RID: 1346
		private int b;

		// Token: 0x04000543 RID: 1347
		private int c;
	}
}
