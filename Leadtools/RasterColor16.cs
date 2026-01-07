using System;
using System.Globalization;

namespace Leadtools
{
	/// <summary>Describes a color consisting of relative intensities of alpha, red, green, and blue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <isnew>2/28/2009</isnew>
	/// <remarks>
	///   <para>This structure is similar to <see cref="T:Leadtools.RasterColor" />, except that it uses 16-bit components.</para>
	///   <para>This structure is used to represent a 16-bit lookup table (LUT) used with grayscale images.
	///       See <see cref="M:Leadtools.RasterImage.GetLookupTable16" /> and
	///       <see cref="M:Leadtools.RasterImage.SetLookupTable16(Leadtools.RasterColor16[])" /> for more information on 16-but LUTs.</para>
	/// </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.Drawing.RasterPaintCallbacks">RasterPaintCallbacks</see>.
	///       </example>
	// Token: 0x02000218 RID: 536
	[Serializable]
	public struct RasterColor16
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x0000F9E4 File Offset: 0x0000EDE4
		internal unsafe static RasterColor16 FromRgbQuad16(IntPtr value)
		{
			RasterColor16 result = default(RasterColor16);
			IntPtr intPtr = value;
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)intPtr.ToPointer();
			result.c = *(ushort*)(ptr + 4L / (long)sizeof(tagL_RGBQUAD16));
			result.b = *(ushort*)(ptr + 2L / (long)sizeof(tagL_RGBQUAD16));
			result.a = *(ushort*)ptr;
			result.d = *(ushort*)(ptr + 6L / (long)sizeof(tagL_RGBQUAD16));
			return result;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0000FA40 File Offset: 0x0000EE40
		internal unsafe tagL_RGBQUAD16* ToRgbQuad16(tagL_RGBQUAD16* A_1)
		{
			*(short*)(A_1 + 4L / (long)sizeof(tagL_RGBQUAD16)) = (short)this.c;
			*(short*)(A_1 + 2L / (long)sizeof(tagL_RGBQUAD16)) = (short)this.b;
			*(short*)A_1 = (short)this.a;
			return A_1;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000FA6C File Offset: 0x0000EE6C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)value.ToPointer();
			this.c = *(ushort*)(ptr + 4L / (long)sizeof(tagL_RGBQUAD16));
			this.b = *(ushort*)(ptr + 2L / (long)sizeof(tagL_RGBQUAD16));
			this.a = *(ushort*)ptr;
			this.d = *(ushort*)(ptr + 6L / (long)sizeof(tagL_RGBQUAD16));
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0000FAB8 File Offset: 0x0000EEB8
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)value.ToPointer();
			*(short*)(ptr + 4L / (long)sizeof(tagL_RGBQUAD16)) = (short)this.c;
			*(short*)(ptr + 2L / (long)sizeof(tagL_RGBQUAD16)) = (short)this.b;
			*(short*)ptr = (short)this.a;
			*(short*)(ptr + 6L / (long)sizeof(tagL_RGBQUAD16)) = (short)this.d;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0000FBEC File Offset: 0x0000EFEC
		internal unsafe static IntPtr Convert(RasterColor16[] src)
		{
			if (src != null)
			{
				int num = src.Length;
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					tagL_RGBQUAD16* ptr = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 385, (char*)(&<Module>.??_C@_1DC@NDPJFCB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAo?$AAl?$AAo?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						IntPtr dest = new IntPtr((void*)ptr);
						RasterColor16.Convert(src, dest, src.Length);
						IntPtr result = new IntPtr((void*)ptr);
						return result;
					}
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000FBC8 File Offset: 0x0000EFC8
		internal static RasterColor16[] Convert(IntPtr src, int count)
		{
			if (count > 0)
			{
				RasterColor16[] array = new RasterColor16[count];
				RasterColor16.Convert(src, array, count);
				return array;
			}
			return null;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000FB80 File Offset: 0x0000EF80
		internal unsafe static void Convert(IntPtr src, RasterColor16[] dest, int count)
		{
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)src.ToPointer();
			int num = 0;
			if (0 < count)
			{
				tagL_RGBQUAD16* ptr2 = ptr;
				do
				{
					IntPtr value = new IntPtr((void*)ptr2);
					RasterColor16 rasterColor = RasterColor16.FromRgbQuad16(value);
					dest[num] = rasterColor;
					num++;
					ptr2 += 8L / (long)sizeof(tagL_RGBQUAD16);
				}
				while (num < count);
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0000FB04 File Offset: 0x0000EF04
		internal unsafe static void Convert(RasterColor16[] src, IntPtr dest, int count)
		{
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)dest.ToPointer();
			int num = 0;
			if (0 < count)
			{
				tagL_RGBQUAD16* ptr2 = ptr + 2L / (long)sizeof(tagL_RGBQUAD16);
				do
				{
					*(short*)(ptr2 + 2L / (long)sizeof(tagL_RGBQUAD16)) = (short)src[num].c;
					*(short*)ptr2 = (short)src[num].b;
					*(short*)(ptr2 - 2L / (long)sizeof(tagL_RGBQUAD16)) = (short)src[num].a;
					*(short*)(ptr2 + 4L / (long)sizeof(tagL_RGBQUAD16)) = (short)src[num].d;
					num++;
					ptr2 += 8L / (long)sizeof(tagL_RGBQUAD16);
				}
				while (num < count);
			}
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.RasterColor16" /> structure with specific values for red, green and blue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <param name="red">The red component value for the new structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor16.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor16.MaximumComponent" />.</param>
		/// <param name="green">The green component value for the new structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor16.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor16.MaximumComponent" />.</param>
		/// <param name="blue">The blue component value for the new structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor16.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor16.MaximumComponent" />.</param>
		/// <remarks>
		///       This structure has no alpha component.
		///       </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub RasterColor16Example()
		///    ' create a white color
		///    Dim white16 As RasterColor16 = New RasterColor16(RasterColor16.MaximumComponent, RasterColor16.MaximumComponent, RasterColor16.MaximumComponent)
		///
		///    ' create a black color
		///    Dim black16 As RasterColor16 = New RasterColor16(RasterColor16.MinimumComponent, RasterColor16.MinimumComponent, RasterColor16.MinimumComponent)
		/// End Sub</code>
		///   <code lang="CS">      public void RasterColor16Example()
		/// {
		///    // create a white color
		///    RasterColor16 white16 = new RasterColor16(RasterColor16.MaximumComponent, RasterColor16.MaximumComponent, RasterColor16.MaximumComponent);
		///
		///    // create a black color
		///    RasterColor16 black16 = new RasterColor16(RasterColor16.MinimumComponent, RasterColor16.MinimumComponent, RasterColor16.MinimumComponent);
		/// }</code>
		///   <code lang="SilverlightCSharp">      [TestMethod]
		/// public void RasterColor16Example()
		/// {
		///    // create a white color
		///    RasterColor16 white16 = new RasterColor16(RasterColor16.MaximumComponent, RasterColor16.MaximumComponent, RasterColor16.MaximumComponent);
		///    // create a black color
		///    RasterColor16 black16 = new RasterColor16(RasterColor16.MinimumComponent, RasterColor16.MinimumComponent, RasterColor16.MinimumComponent);
		/// }</code>
		///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
		/// Public Sub RasterColor16Example()
		///    ' create a white color
		///    Dim white16 As RasterColor16 = New RasterColor16(RasterColor16.MaximumComponent, RasterColor16.MaximumComponent, RasterColor16.MaximumComponent)
		///    ' create a black color
		///    Dim black16 As RasterColor16 = New RasterColor16(RasterColor16.MinimumComponent, RasterColor16.MinimumComponent, RasterColor16.MinimumComponent)
		/// End Sub</code>
		/// </example>
		// Token: 0x0600059C RID: 1436 RVA: 0x0000FC6C File Offset: 0x0000F06C
		public RasterColor16(int red, int green, int blue)
		{
			this.c = (ushort)red;
			this.b = (ushort)green;
			this.a = (ushort)blue;
			this.d = 0;
		}

		/// <summary>Gets or sets the red component of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <value>The red component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="P:Leadtools.RasterColor16.B" /></example>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000015FC File Offset: 0x000009FC
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00001610 File Offset: 0x00000A10
		[CLSCompliant(false)]
		public ushort R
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

		/// <summary>Gets or sets the green component of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <value>The green component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="P:Leadtools.RasterColor16.B" /></example>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00001624 File Offset: 0x00000A24
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00001638 File Offset: 0x00000A38
		[CLSCompliant(false)]
		public ushort G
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

		/// <summary>Gets or sets the blue component of this <see cref="T:Leadtools.RasterColor16" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <value>The blue component of this <see cref="T:Leadtools.RasterColor16" /> structure.</value>
		/// <noremarks />
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub RasterColor16ComponentsExample()
		///    ' This C# example shows how to create a normal grayscale LUT.
		///    Dim lut As RasterColor16() = New RasterColor16(1023) {}
		///    Dim color As RasterColor16 = New RasterColor16(0, 0, 0)
		///    For i As UShort = 0 To 1023
		///       Dim gray As Integer = CInt(i * 65535 / 1023)
		///       color.R = CUShort(gray)
		///       color.G = CUShort(gray)
		///       color.B = CUShort(gray)
		///       lut(i) = color
		///    Next i
		/// End Sub</code>
		///   <code lang="CS">      public void RasterColor16ComponentsExample()
		/// {
		///    // This C# example shows how to create a normal grayscale LUT.
		///    RasterColor16[] lut = new RasterColor16[1024];
		///    RasterColor16 color = new RasterColor16(0, 0, 0);
		///    for(ushort i = 0; i &lt; 1024; i++)
		///    {
		///        int gray = i * 65535 / 1023;
		///        color.R = (ushort)gray;
		///        color.G = (ushort)gray;
		///        color.B = (ushort)gray;
		///        lut[i] = color;
		///    }
		/// }</code>
		///   <code lang="SilverlightCSharp">      [TestMethod]
		/// public void RasterColor16ComponentsExample()
		/// {
		///    // This C# example shows how to create a normal grayscale LUT.
		///    RasterColor16[] lut = new RasterColor16[1024];
		///    RasterColor16 color = new RasterColor16(0, 0, 0);
		///    for(ushort i = 0; i &lt; 1024; i++)
		///    {
		///        int gray = i * 65535 / 1023;
		///        color.R = (ushort)gray;
		///        color.G = (ushort)gray;
		///        color.B = (ushort)gray;
		///        lut[i] = color;
		///    }
		/// }</code>
		///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
		/// Public Sub RasterColor16ComponentsExample()
		///    ' This C# example shows how to create a normal grayscale LUT.
		///    Dim lut As RasterColor16() = New RasterColor16(1023){}
		///    Dim color As RasterColor16 = New RasterColor16(0, 0, 0)
		///    For i As UShort = 0 To 1023
		///        Dim gray As Integer = i * 65535 / 1023
		///        color.R = CUShort(gray)
		///        color.G = CUShort(gray)
		///        color.B = CUShort(gray)
		///        lut(i) = color
		///    Next i
		/// End Sub</code>
		/// </example>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000164C File Offset: 0x00000A4C
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00001660 File Offset: 0x00000A60
		[CLSCompliant(false)]
		public ushort B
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

		/// <exclude />
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00001674 File Offset: 0x00000A74
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00001688 File Offset: 0x00000A88
		[CLSCompliant(false)]
		public ushort Reserved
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

		/// <summary>Overridden. Converts this <see cref="T:Leadtools.RasterColor16" /> structure to a human-readable string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <returns>A string that is the name of the color of this <see cref="T:Leadtools.RasterColor16" /> structure.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060005A5 RID: 1445 RVA: 0x0000FC98 File Offset: 0x0000F098
		public sealed override string ToString()
		{
			object[] args = new object[]
			{
				this.c,
				this.b,
				this.a
			};
			return string.Format(CultureInfo.CurrentCulture, "Color [R={0}, G={1}, B={2}]", args);
		}

		// Token: 0x04000539 RID: 1337
		private ushort a;

		// Token: 0x0400053A RID: 1338
		private ushort b;

		// Token: 0x0400053B RID: 1339
		private ushort c;

		// Token: 0x0400053C RID: 1340
		private ushort d;

		/// <summary>Maximum value for the alpha, red, green, blue component. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <remarks>
		///       This represents the intensity for white
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterColor16.#ctor(System.Int32,System.Int32,System.Int32)" />.
		///       </example>
		// Token: 0x0400053D RID: 1341
		[CLSCompliant(false)]
		public static readonly ushort MaximumComponent = ushort.MaxValue;

		/// <summary>Minimum value for the alpha, red, green, blue component. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <remarks>
		///       This represents the intensity for black
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterColor16.#ctor(System.Int32,System.Int32,System.Int32)" />.
		///       </example>
		// Token: 0x0400053E RID: 1342
		[CLSCompliant(false)]
		public static readonly ushort MinimumComponent = 0;
	}
}
