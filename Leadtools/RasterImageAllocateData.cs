using System;

namespace Leadtools
{
	/// <summary>Provides data for the <see cref="T:Leadtools.RasterImageAllocateCallback" /> callback. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For information on when to use <see cref="T:Leadtools.RasterImageAllocateData" /> and <see cref="T:Leadtools.RasterImageAllocateCallback" />, refer to
	///       <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</para>
	///   <para>All members of this class is read-only except for <see cref="P:Leadtools.RasterImageAllocateData.MemoryFlags" />. In other words, you cannot change the
	///       width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
	///       and change the memory model (conventional, disk, tiled, etc.).</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
	// Token: 0x0200021B RID: 539
	public class RasterImageAllocateData
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00003800 File Offset: 0x00002C00
		internal unsafe RasterImageAllocateData(_ALLOCATEBITMAPCALLBACKDATA* callbackData)
		{
			this.a = (uint)(*(int*)(callbackData + 8L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA)));
			this.a = *(int*)(callbackData + 12L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA));
			this.b = *(int*)(callbackData + 16L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA));
			this.c = *(int*)(callbackData + 20L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA));
			this.d = *(int*)(callbackData + 28L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA));
			this.a = (ulong)(*(long*)(callbackData + 36L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA)));
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000DD080 File Offset: 0x000DC480
		private RasterImageAllocateData()
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000386C File Offset: 0x00002C6C
		internal unsafe void CopyTo(_ALLOCATEBITMAPCALLBACKDATA* callbackData)
		{
			*(int*)callbackData = 52;
			*(int*)(callbackData + 8L / (long)sizeof(_ALLOCATEBITMAPCALLBACKDATA)) = (int)this.a;
		}

		/// <summary>Gets or sets the memory model flags being used to create the <see cref="T:Leadtools.RasterImage" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>One or more <see cref="T:Leadtools.RasterMemoryFlags" /> enumeration members that represent the memory model to use when creating the
		///       <see cref="T:Leadtools.RasterImage" /> object.</value>
		/// <remarks>
		///   <para>You can inspect and change the memory model (conventional, disk, tiled, etc.) used when creating the <see cref="T:Leadtools.RasterImage" />
		///       object by using this property. Refer to the example of the
		///       <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000017C0 File Offset: 0x00000BC0
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x000017D4 File Offset: 0x00000BD4
		public RasterMemoryFlags MemoryFlags
		{
			get
			{
				return (RasterMemoryFlags)this.a;
			}
			set
			{
				this.a = (uint)value;
			}
		}

		/// <summary>Gets the width of the <see cref="T:Leadtools.RasterImage" /> object being created in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The width of the <see cref="T:Leadtools.RasterImage" /> object being created in pixels.</value>
		/// <remarks>
		///   <para>You cannot change the width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
		///       and change the memory model (conventional, disk, tiled, etc.).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x000017E8 File Offset: 0x00000BE8
		public int Width
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the height of the <see cref="T:Leadtools.RasterImage" /> object being created in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The height of the <see cref="T:Leadtools.RasterImage" /> object being created in pixels.</value>
		/// <remarks>
		///   <para>You cannot change the width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
		///       and change the memory model (conventional, disk, tiled, etc.).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000017FC File Offset: 0x00000BFC
		public int Height
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>Gets the bits per pixel of the <see cref="T:Leadtools.RasterImage" /> object being created. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The bits per pixel of the <see cref="T:Leadtools.RasterImage" /> object being created. Valid values are 1, 2, 3, 4, 5, 6, 7, 8, 12, 16, 24, 32, 48 or 64.</value>
		/// <remarks>
		///   <para>You cannot change the width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
		///       and change the memory model (conventional, disk, tiled, etc.).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00001810 File Offset: 0x00000C10
		public int BitsPerPixel
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>Gets the byte order of the <see cref="T:Leadtools.RasterImage" /> object being created. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:Leadtools.RasterByteOrder" /> enumeration member that specifies the byte order of the <see cref="T:Leadtools.RasterImage" /> object being created.</value>
		/// <remarks>
		///   <para>You cannot change the width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
		///       and change the memory model (conventional, disk, tiled, etc.).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00001824 File Offset: 0x00000C24
		public RasterByteOrder Order
		{
			get
			{
				return (RasterByteOrder)this.d;
			}
		}

		/// <summary>Gets the size of the data required by the <see cref="T:Leadtools.RasterImage" /> object being created in bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The size of the data required by the <see cref="T:Leadtools.RasterImage" /> object being created in bytes.</value>
		/// <remarks>
		///   <para>You cannot change the width, height, bits/pixel, order or size of the <see cref="T:Leadtools.RasterImage" /> object being created. You can however inspect
		///       and change the memory model (conventional, disk, tiled, etc.).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)">RasterDefaults.SetRasterImageAllocateCallback</see>.</example>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00001838 File Offset: 0x00000C38
		public long Size
		{
			get
			{
				return (long)this.a;
			}
		}

		// Token: 0x04000544 RID: 1348
		private uint a;

		// Token: 0x04000545 RID: 1349
		private int a;

		// Token: 0x04000546 RID: 1350
		private int b;

		// Token: 0x04000547 RID: 1351
		private int c;

		// Token: 0x04000548 RID: 1352
		private int d;

		// Token: 0x04000549 RID: 1353
		private ulong a;
	}
}
