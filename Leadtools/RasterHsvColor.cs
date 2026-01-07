using System;

namespace Leadtools
{
	/// <summary>Describes a color consisting of relative intensities of hue, saturation, value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>HSV|RGB</keywords>
	/// <remarks>
	///   <p>
	///       For more information on how to use this structure, refer to the <see cref="M:Leadtools.RasterImage.AddColorHsvRangeToRegion(Leadtools.RasterHsvColor,Leadtools.RasterHsvColor,Leadtools.RasterRegionCombineMode)" /> method.
	///       </p>
	///   <p>
	///       This structure does not support signed images.
	///       </p>
	/// </remarks>
	/// <example>
	///   <para>This example converts between HSV and RGB colors and back.</para>
	///   <code lang="VB">        Public Sub Example()
	///    Dim rgb1 As RasterColor = New RasterColor(50, 100, 200)
	///    Console.WriteLine("rgb1 = {0}, {1}, {2}", rgb1.R, rgb1.G, rgb1.B)
	///
	///    Dim hsv1 As RasterHsvColor = RasterHsvColor.FromRasterColor(rgb1)
	///    Console.WriteLine("hsv1 = {0}, {1}, {2}", hsv1.H, hsv1.S, hsv1.V)
	///
	///    Dim hsv2 As RasterHsvColor = New RasterHsvColor(hsv1.H, hsv1.S, hsv1.V)
	///    Console.WriteLine("hsv2 = {0}, {1}, {2}", hsv2.H, hsv2.S, hsv2.V)
	///
	///    Dim rgb2 As RasterColor = hsv2.ToRasterColor()
	///    Console.WriteLine("rgb2 = {0}, {1}, {2}", rgb2.R, rgb2.G, rgb2.B)
	/// End Sub</code>
	///   <code lang="CS">      public void Example()
	/// {
	///    RasterColor rgb1 = new RasterColor(50, 100, 200);
	///    Console.WriteLine("rgb1 = {0}, {1}, {2}", rgb1.R, rgb1.G, rgb1.B);
	///
	///    RasterHsvColor hsv1 = RasterHsvColor.FromRasterColor(rgb1);
	///    Console.WriteLine("hsv1 = {0}, {1}, {2}", hsv1.H, hsv1.S, hsv1.V);
	///
	///    RasterHsvColor hsv2 = new RasterHsvColor(hsv1.H, hsv1.S, hsv1.V);
	///    Console.WriteLine("hsv2 = {0}, {1}, {2}", hsv2.H, hsv2.S, hsv2.V);
	///
	///    RasterColor rgb2 = hsv2.ToRasterColor();
	///    Console.WriteLine("rgb2 = {0}, {1}, {2}", rgb2.R, rgb2.G, rgb2.B);
	/// }</code>
	///   <code lang="SilverlightCSharp">      [TestMethod]
	/// public void Example()
	/// {
	///    RasterColor rgb1 = new RasterColor(50, 100, 200);
	///    Console.WriteLine("rgb1 = {0}, {1}, {2}", rgb1.R, rgb1.G, rgb1.B);
	///    RasterHsvColor hsv1 = RasterHsvColor.FromRasterColor(rgb1);
	///    Console.WriteLine("hsv1 = {0}, {1}, {2}", hsv1.H, hsv1.S, hsv1.V);
	///
	///    RasterHsvColor hsv2 = new RasterHsvColor(hsv1.H, hsv1.S, hsv1.V);
	///    Console.WriteLine("hsv2 = {0}, {1}, {2}", hsv2.H, hsv2.S, hsv2.V);
	///
	///    RasterColor rgb2 = hsv2.ToRasterColor();
	///    Console.WriteLine("rgb2 = {0}, {1}, {2}", rgb2.R, rgb2.G, rgb2.B);
	/// }</code>
	///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
	/// Public Sub Example()
	///    Dim rgb1 As RasterColor = New RasterColor(50, 100, 200)
	///    Console.WriteLine("rgb1 = {0}, {1}, {2}", rgb1.R, rgb1.G, rgb1.B)
	///    Dim hsv1 As RasterHsvColor = RasterHsvColor.FromRasterColor(rgb1)
	///    Console.WriteLine("hsv1 = {0}, {1}, {2}", hsv1.H, hsv1.S, hsv1.V)
	///
	///    Dim hsv2 As RasterHsvColor = New RasterHsvColor(hsv1.H, hsv1.S, hsv1.V)
	///    Console.WriteLine("hsv2 = {0}, {1}, {2}", hsv2.H, hsv2.S, hsv2.V)
	///
	///    Dim rgb2 As RasterColor = hsv2.ToRasterColor()
	///    Console.WriteLine("rgb2 = {0}, {1}, {2}", rgb2.R, rgb2.G, rgb2.B)
	/// End Sub</code>
	/// </example>
	// Token: 0x02000245 RID: 581
	[Serializable]
	public struct RasterHsvColor
	{
		/// <summary>Constructs a new <see cref="T:Leadtools.RasterHsvColor" /> object from the specified h, s, and v values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="h">The hue value.</param>
		/// <param name="s">The saturation value.</param>
		/// <param name="v">The value value.</param>
		/// <keywords>HSV|RGB</keywords>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x060005F9 RID: 1529 RVA: 0x00010044 File Offset: 0x0000F444
		public RasterHsvColor(int h, int s, int v)
		{
			this.a = (byte)h;
			this.b = (byte)s;
			this.c = (byte)v;
			this.d = 0;
		}

		/// <summary>Constructs a new <see cref="T:Leadtools.RasterHsvColor" /> object from the specified <see cref="T:Leadtools.RasterColor" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="color">The source color</param>
		/// <keywords>HSV|RGB</keywords>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x060005FA RID: 1530 RVA: 0x0000FFB4 File Offset: 0x0000F3B4
		public unsafe RasterHsvColor(RasterColor color)
		{
			_HSVREF hsvref = <Module>.L_RGBtoHSV(color.ColorRef);
			this.a = hsvref;
			this.b = *(ref hsvref + 1);
			this.c = *(ref hsvref + 2);
			this.d = *(ref hsvref + 3);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0000FF88 File Offset: 0x0000F388
		private RasterHsvColor(int A_1)
		{
			this.a = 0;
			this.b = 0;
			this.c = 0;
			this.d = 0;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000FEC8 File Offset: 0x0000F2C8
		internal unsafe RasterHsvColor(IntPtr value)
		{
			IntPtr intPtr = value;
			_HSVREF* ptr = (_HSVREF*)intPtr.ToPointer();
			this.a = *(byte*)ptr;
			this.b = *(byte*)(ptr + 1L / (long)sizeof(_HSVREF));
			this.c = *(byte*)(ptr + 2L / (long)sizeof(_HSVREF));
			this.d = *(byte*)(ptr + 3L / (long)sizeof(_HSVREF));
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000FF08 File Offset: 0x0000F308
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_HSVREF* ptr = (_HSVREF*)value.ToPointer();
			this.a = *(byte*)ptr;
			this.b = *(byte*)(ptr + 1L / (long)sizeof(_HSVREF));
			this.c = *(byte*)(ptr + 2L / (long)sizeof(_HSVREF));
			this.d = *(byte*)(ptr + 3L / (long)sizeof(_HSVREF));
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000FF48 File Offset: 0x0000F348
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_HSVREF* ptr = (_HSVREF*)value.ToPointer();
			*(byte*)ptr = this.a;
			*(byte*)(ptr + 1L / (long)sizeof(_HSVREF)) = this.b;
			*(byte*)(ptr + 2L / (long)sizeof(_HSVREF)) = this.c;
			*(byte*)(ptr + 3L / (long)sizeof(_HSVREF)) = this.d;
		}

		/// <summary>Represents an <see cref="T:Leadtools.RasterHsvColor" /> that is a null reference (Nothing in Visual Basic). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An <see cref="T:Leadtools.RasterHsvColor" /> that is a null reference (Nothing in Visual Basic).
		///       </value>
		/// <keywords>HSV|RGB</keywords>
		/// <remarks>An empty <see cref="T:Leadtools.RasterHsvColor" /> object has all its values set to zero.</remarks>
		/// <noexample />
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00003BD0 File Offset: 0x00002FD0
		public static RasterHsvColor Empty
		{
			get
			{
				RasterHsvColor result;
				result.a = 0;
				result.b = 0;
				result.c = 0;
				result.d = 0;
				return result;
			}
		}

		/// <summary>Creates a new instance of the <see cref="T:Leadtools.RasterHsvColor" /> from a specific <see cref="T:Leadtools.RasterColor" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="color">The source <see cref="T:Leadtools.RasterColor" />.</param>
		/// <returns>The <see cref="T:Leadtools.RasterHsvColor" /> object this method creates.</returns>
		/// <keywords>HSV|RGB</keywords>
		/// <remarks>
		///   <para>
		///       This method does not support signed images.
		///       </para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000600 RID: 1536 RVA: 0x0000FFF8 File Offset: 0x0000F3F8
		public unsafe static RasterHsvColor FromRasterColor(RasterColor color)
		{
			RasterColor rasterColor = color;
			_HSVREF hsvref = <Module>.L_RGBtoHSV(rasterColor.ColorRef);
			RasterHsvColor result;
			result.a = hsvref;
			result.b = *(ref hsvref + 1);
			result.c = *(ref hsvref + 2);
			result.d = *(ref hsvref + 3);
			return result;
		}

		/// <summary>Gets or sets the hue value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The hue value.</value>
		/// <keywords>HSV|RGB</keywords>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00003C00 File Offset: 0x00003000
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x00003C14 File Offset: 0x00003014
		public byte H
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

		/// <summary>Gets or sets the saturation value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The saturation value.</value>
		/// <keywords>HSV|RGB</keywords>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00003C28 File Offset: 0x00003028
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x00003C3C File Offset: 0x0000303C
		public byte S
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

		/// <summary>Gets or sets the value value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The value value.</value>
		/// <keywords>HSV|RGB</keywords>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00003C50 File Offset: 0x00003050
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x00003C64 File Offset: 0x00003064
		public byte V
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

		/// <summary>For internal use by LEADTOOLS. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       For internal use by LEADTOOLS.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00003C78 File Offset: 0x00003078
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00003C8C File Offset: 0x0000308C
		public byte Reserved
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>Converts the <see cref="T:Leadtools.RasterHsvColor" /> object to a <see cref="T:Leadtools.RasterColor" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> object.</returns>
		/// <keywords>HSV|RGB</keywords>
		/// <remarks>
		///   <para>
		///       This method does not support signed images.
		///       </para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterHsvColor" /></example>
		// Token: 0x06000609 RID: 1545 RVA: 0x00010070 File Offset: 0x0000F470
		public unsafe RasterColor ToRasterColor()
		{
			_HSVREF hsvref;
			IntPtr intPtr = new IntPtr((void*)(&hsvref));
			IntPtr intPtr2 = intPtr;
			_HSVREF* ptr = (_HSVREF*)intPtr2.ToPointer();
			*(byte*)ptr = this.a;
			*(byte*)(ptr + 1L / (long)sizeof(_HSVREF)) = this.b;
			*(byte*)(ptr + 2L / (long)sizeof(_HSVREF)) = this.c;
			*(byte*)(ptr + 3L / (long)sizeof(_HSVREF)) = this.d;
			return RasterColor.FromRgb(<Module>.L_HSVtoRGB(hsvref));
		}

		// Token: 0x040007BC RID: 1980
		private byte a;

		// Token: 0x040007BD RID: 1981
		private byte b;

		// Token: 0x040007BE RID: 1982
		private byte c;

		// Token: 0x040007BF RID: 1983
		private byte d;
	}
}
