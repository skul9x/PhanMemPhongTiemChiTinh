using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;

namespace Leadtools
{
	/// <summary>Describes a color consisting of relative intensities of alpha, red, green, and blue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The LEADTOOLS <see cref="T:Leadtools.RasterColor" /> class provides a platform independent representation of an ARGB color that can be used in any platform
	///       supported by LEADTOOLS such as GDI, GDI+, WPF and Silverlight.</para>
	///   <para>To convert a LEADTOOLS <see cref="T:Leadtools.RasterColor" /> object to/from a device dependent color, you can either use the various properties of methods
	///       of this class (such as the <see cref="P:Leadtools.RasterColor.A" />, <see cref="P:Leadtools.RasterColor.R" />, <see cref="P:Leadtools.RasterColor.G" />, <see cref="P:Leadtools.RasterColor.B" /> properties and
	///       the <see cref="M:Leadtools.RasterColor.#ctor(System.Int32,System.Int32,System.Int32,System.Int32)">RasterColor(int alpha, int red, int green, int blue)</see> constructor) directly, or
	///       use the following helper classes:</para>
	///   <list type="bullet">
	///     <item>
	///       <description>
	///         <see cref="T:Leadtools.Drawing.RasterColorConverter">Leadtools.Drawing.RasterColorConverter</see> to convert to/from a System.Drawing (GDI+) <see cref="T:System.Drawing.Color">System.Drawing.Color</see> object.</description>
	///     </item>
	///     <item>
	///       <description>
	///         <see cref="T:Leadtools.Windows.Media.RasterColorConverter">Leadtools.Windows.Media.RasterColorConverter</see> to convert to/from a System.Windows.Media.Color (WPF and Silverlight) <see cref="T:System.Windows.Media.Color">System.Windows.Media.Color</see> object.</description>
	///     </item>
	///   </list>
	/// </remarks>
	/// <example>
	///   <para>Converts a .NET color to a RasterColor and back.</para>
	///   <code lang="VB">      Public Sub Example()
	///    ' Create a RasterColor
	///    Dim clr As New RasterColor(128, 24, 87, 134)
	///
	///    ' Make sure the color is correct
	///    Debug.Assert(clr.A = 128)
	///    Debug.Assert(clr.R = 24)
	///    Debug.Assert(clr.G = 87)
	///    Debug.Assert(clr.B = 134)
	///
	///    ' Show its value
	///    Console.WriteLine(clr)
	///
	///    ' Show the A, R, G and B values
	///    Console.WriteLine("Alpha value: " + clr.A.ToString())
	///    Console.WriteLine("Red value: " + clr.R.ToString())
	///    Console.WriteLine("Green value: " + clr.G.ToString())
	///    Console.WriteLine("Blue value: " + clr.B.ToString())
	/// End Sub</code>
	///   <code lang="CS">      public void Example()
	/// {
	///    // Create a RasterColor
	///    RasterColor clr = new RasterColor(128, 24, 87, 134);
	///
	///    // Make sure the color is correct
	///    Debug.Assert(clr.A == 128);
	///    Debug.Assert(clr.R == 24);
	///    Debug.Assert(clr.G == 87);
	///    Debug.Assert(clr.B == 134);
	///
	///    // Show its value
	///    Console.WriteLine(clr);
	///
	///    // Show the A, R, G and B values
	///    Console.WriteLine("Alpha value: " + clr.A);
	///    Console.WriteLine("Red value: " + clr.R);
	///    Console.WriteLine("Green value: " + clr.G);
	///    Console.WriteLine("Blue value: " + clr.B);
	/// }</code>
	///   <code lang="SilverlightCSharp">      [TestMethod]
	/// public void Example()
	/// {
	///    Random rand = new Random();
	///    // Create a random .NET color
	///    Color clr1 = Color.FromArgb((byte)rand.Next(256), (byte)rand.Next(256), (byte)rand.Next(256), (byte)rand.Next(256));
	///
	///    // Convert this color to a LEADTOOLS color
	///    RasterColor clr2 = RasterColorConverter.FromColor(clr1);
	///
	///    // Make sure both colors are equal
	///    Debug.Assert(clr1.A == clr2.A);
	///    Debug.Assert(clr1.R == clr2.R);
	///    Debug.Assert(clr1.G == clr2.G);
	///    Debug.Assert(clr1.B == clr2.B);
	///
	///    // Convert the LEADTOOLS color back to .NET
	///    clr1 = RasterColorConverter.ToColor(clr2);
	///
	///    // Make sure both colors are equal
	///    Debug.Assert(clr1.A == clr2.A);
	///    Debug.Assert(clr1.R == clr2.R);
	///    Debug.Assert(clr1.G == clr2.G);
	///    Debug.Assert(clr1.B == clr2.B);
	/// }</code>
	///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
	/// Public Sub Example()
	///    Dim rand As Random = New Random()
	///    ' Create a random .NET color
	///    Dim clr1 As Color = Color.FromArgb(CByte(rand.Next(256)), CByte(rand.Next(256)), CByte(rand.Next(256)), CByte(rand.Next(256)))
	///
	///    ' Convert this color to a LEADTOOLS color
	///    Dim clr2 As RasterColor = RasterColorConverter.FromColor(clr1)
	///
	///    ' Make sure both colors are equal
	///    Debug.Assert(clr1.A = clr2.A)
	///    Debug.Assert(clr1.R = clr2.R)
	///    Debug.Assert(clr1.G = clr2.G)
	///    Debug.Assert(clr1.B = clr2.B)
	///
	///    ' Convert the LEADTOOLS color back to .NET
	///    clr1 = RasterColorConverter.ToColor(clr2)
	///
	///    ' Make sure both colors are equal
	///    Debug.Assert(clr1.A = clr2.A)
	///    Debug.Assert(clr1.R = clr2.R)
	///    Debug.Assert(clr1.G = clr2.G)
	///    Debug.Assert(clr1.B = clr2.B)
	/// End Sub</code>
	/// </example>
	// Token: 0x02000217 RID: 535
	[Serializable]
	public struct RasterColor
	{
		/// <summary>Gets a <see cref="T:Leadtools.RasterColor" /> that represents black. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <see cref="T:Leadtools.RasterColor" /> that represents black.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00001280 File Offset: 0x00000680
		public static RasterColor Black
		{
			get
			{
				RasterColor result;
				result.c = 0;
				result.b = 0;
				result.a = 0;
				result.d = 0;
				result.f = 0;
				result.g = 0;
				result.h = 0;
				result.e = byte.MaxValue;
				return result;
			}
		}

		/// <summary>Gets a <see cref="T:Leadtools.RasterColor" /> that represents white. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <see cref="T:Leadtools.RasterColor" /> that represents white.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x000012D4 File Offset: 0x000006D4
		public static RasterColor White
		{
			get
			{
				RasterColor result;
				result.c = byte.MaxValue;
				result.b = byte.MaxValue;
				result.a = byte.MaxValue;
				result.d = 0;
				result.f = 0;
				result.g = 0;
				result.h = 0;
				result.e = byte.MaxValue;
				return result;
			}
		}

		/// <summary>Creates a new <see cref="T:Leadtools.RasterColor" /> with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="alpha">Alpha component</param>
		/// <param name="red">Red component</param>
		/// <param name="green">Green component</param>
		/// <param name="blue">Blue component</param>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> object this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000568 RID: 1384 RVA: 0x00001334 File Offset: 0x00000734
		public static RasterColor Create(int alpha, int red, int green, int blue)
		{
			RasterColor result = new RasterColor(alpha, red, green, blue);
			return result;
		}

		/// <summary>Creates an exact copy of this <see cref="T:Leadtools.RasterColor" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>Exact copy of this <see cref="T:Leadtools.RasterColor" />.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000569 RID: 1385 RVA: 0x00001350 File Offset: 0x00000750
		public RasterColor Clone()
		{
			RasterColor rasterColor = new RasterColor((int)this.e, (int)this.c, (int)this.b, (int)this.a);
			RasterColor result = rasterColor;
			result.d = this.d;
			return result;
		}

		/// <summary>Specifies whether two <see cref="T:Leadtools.RasterColor" /> objects contain the same values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="color1">
		///       The first <see cref="T:Leadtools.RasterColor" /> object to use in the comparison.
		///       </param>
		/// <param name="color2">
		///       The second <see cref="T:Leadtools.RasterColor" /> object to use in the comparison.
		///       </param>
		/// <returns>
		///   <strong>true</strong> if the two <see cref="T:Leadtools.RasterColor" /> objects have the same values; otherwise, it is <strong>false</strong>.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600056A RID: 1386 RVA: 0x0000138C File Offset: 0x0000078C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool Equals(RasterColor color1, RasterColor color2)
		{
			int num;
			if (color1.c == color2.c && color1.b == color2.b && color1.a == color2.a && color1.e == color2.e)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000F20C File Offset: 0x0000E60C
		internal static RasterColor FromRgbQuad(IntPtr value)
		{
			RasterColor result = default(RasterColor);
			result.FromUnmanaged(value);
			return result;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000F22C File Offset: 0x0000E62C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)value.ToPointer();
			this.c = *(byte*)(ptr + 2L / (long)sizeof(tagRGBQUAD));
			this.b = *(byte*)(ptr + 1L / (long)sizeof(tagRGBQUAD));
			this.a = *(byte*)ptr;
			this.d = *(byte*)(ptr + 3L / (long)sizeof(tagRGBQUAD));
			this.f = 0;
			this.g = 0;
			this.h = 0;
			this.e = byte.MaxValue;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000F28C File Offset: 0x0000E68C
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)value.ToPointer();
			*(byte*)(ptr + 2L / (long)sizeof(tagRGBQUAD)) = this.c;
			*(byte*)(ptr + 1L / (long)sizeof(tagRGBQUAD)) = this.b;
			*(byte*)ptr = this.a;
			*(byte*)(ptr + 3L / (long)sizeof(tagRGBQUAD)) = this.d;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x000013E4 File Offset: 0x000007E4
		[CLSCompliant(false)]
		public uint ColorRef
		{
			get
			{
				return (uint)(((int)this.d << 16 | (int)this.b) << 8 | (int)this.a << 16 | (int)this.c);
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00001414 File Offset: 0x00000814
		[CLSCompliant(false)]
		public static RasterColor FromColorRef(uint value)
		{
			RasterColor rasterColor;
			rasterColor.c = (byte)value;
			rasterColor.b = (byte)((uint)((ushort)value) >> 8);
			rasterColor.a = (byte)(value >> 16);
			rasterColor.d = 0;
			rasterColor.f = 0;
			rasterColor.g = 0;
			rasterColor.h = 0;
			rasterColor.e = byte.MaxValue;
			RasterColor result = rasterColor;
			if ((value & 16777216U) == 16777216U)
			{
				result.d = 1;
			}
			if ((value & 67108864U) == 67108864U)
			{
				result.d |= 4;
			}
			return result;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000F3B8 File Offset: 0x0000E7B8
		internal unsafe static IntPtr Convert(RasterColor[] src)
		{
			if (src != null)
			{
				int num = src.Length;
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					tagRGBQUAD* ptr = <Module>.new[]((num2 > 4611686018427387903UL) ? ulong.MaxValue : (num2 * 4UL), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 92, (char*)(&<Module>.??_C@_1DC@NDPJFCB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAo?$AAl?$AAo?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						IntPtr dest = new IntPtr((void*)ptr);
						RasterColor.Convert(src, dest, src.Length);
						IntPtr result = new IntPtr((void*)ptr);
						return result;
					}
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000F394 File Offset: 0x0000E794
		internal static RasterColor[] Convert(IntPtr src, int count)
		{
			if (count > 0)
			{
				RasterColor[] array = new RasterColor[count];
				RasterColor.Convert(src, array, count);
				return array;
			}
			return null;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000F33C File Offset: 0x0000E73C
		internal unsafe static void Convert(IntPtr src, RasterColor[] dest, int count)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)src.ToPointer();
			int num = 0;
			if (0 < count)
			{
				tagRGBQUAD* ptr2 = ptr;
				do
				{
					IntPtr value = new IntPtr((void*)ptr2);
					RasterColor rasterColor = default(RasterColor);
					rasterColor.FromUnmanaged(value);
					RasterColor rasterColor2 = rasterColor;
					dest[num] = rasterColor2;
					num++;
					ptr2 += 4L / (long)sizeof(tagRGBQUAD);
				}
				while (num < count);
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0000F2CC File Offset: 0x0000E6CC
		internal unsafe static void Convert(RasterColor[] src, IntPtr dest, int count)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)dest.ToPointer();
			int num = 0;
			if (0 < count)
			{
				tagRGBQUAD* ptr2 = ptr + 1L / (long)sizeof(tagRGBQUAD);
				do
				{
					*(byte*)(ptr2 + 1L / (long)sizeof(tagRGBQUAD)) = src[num].c;
					*(byte*)ptr2 = src[num].b;
					*(byte*)(ptr2 - 1L / (long)sizeof(tagRGBQUAD)) = src[num].a;
					*(byte*)(ptr2 + 2L / (long)sizeof(tagRGBQUAD)) = src[num].d;
					num++;
					ptr2 += 4L / (long)sizeof(tagRGBQUAD);
				}
				while (num < count);
			}
		}

		/// <summary>Creates a <see cref="T:Leadtools.RasterColor" /> from an a rgb value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="argb">The a rgb value.</param>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> structure that this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000574 RID: 1396 RVA: 0x0000F434 File Offset: 0x0000E834
		public static RasterColor FromArgb(int argb)
		{
			RasterColor rasterColor = new RasterColor((int)((byte)(argb >> 24)), (int)((byte)argb), (int)((byte)((uint)((ushort)argb) >> 8)), (int)((byte)(argb >> 16)));
			RasterColor result = rasterColor;
			if ((argb & 67108864) == 67108864)
			{
				result.d |= 4;
			}
			return result;
		}

		/// <summary>Creates a <see cref="T:Leadtools.RasterColor" /> from an rgb value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rgb">The rgb value.</param>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> structure that this method creates.</returns>
		/// <noremarks />
		/// <example>
		///   <para>This example will create an array of <see cref="T:Leadtools.RasterColor" /> containing 256 shades of gray.</para>
		///   <code lang="VB">        Public Sub FromRgbExample()
		///    Dim colors As RasterColor() = New RasterColor(RasterColor.MaximumComponent - RasterColor.MinimumComponent) {}
		///    Dim i As Integer = RasterColor.MinimumComponent
		///    Do While i &lt; RasterColor.MaximumComponent
		///       colors(i) = RasterColor.FromRgb(i)
		///       i += 1
		///    Loop
		///
		///    i = RasterColor.MinimumComponent
		///    Do While i &lt; RasterColor.MaximumComponent
		///       Debug.Assert(colors(i).ToRgb() = i)
		///       i += 1
		///    Loop
		/// End Sub</code>
		///   <code lang="CS">      public void FromRgbExample()
		/// {
		///    RasterColor[] colors = new RasterColor[RasterColor.MaximumComponent - RasterColor.MinimumComponent + 1];
		///    for(int i = RasterColor.MinimumComponent; i &lt; RasterColor.MaximumComponent; i++)
		///    {
		///       colors[i] = RasterColor.FromRgb(i);
		///    }
		///
		///    for(int i = RasterColor.MinimumComponent; i &lt; RasterColor.MaximumComponent; i++)
		///    {
		///       Debug.Assert(colors[i].ToRgb() == i);
		///    }
		/// }</code>
		///   <code lang="SilverlightCSharp">      [TestMethod]
		/// public void FromRgbExample()
		/// {
		///    RasterColor[] colors = new RasterColor[RasterColor.MaximumComponent - RasterColor.MinimumComponent + 1];
		///    for(int i = RasterColor.MinimumComponent; i &lt; RasterColor.MaximumComponent; i++)
		///    {
		///       colors[i] = RasterColor.FromRgb(i);
		///    }
		///    for(int i = RasterColor.MinimumComponent; i &lt; RasterColor.MaximumComponent; i++)
		///    {
		///       Debug.Assert(colors[i].ToRgb() == i);
		///    }
		/// }</code>
		///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
		/// Public Sub FromRgbExample()
		///    Dim colors As RasterColor() = New RasterColor(RasterColor.MaximumComponent - RasterColor.MinimumComponent){}
		///    Dim i As Integer = RasterColor.MinimumComponent
		///    Do While i &lt; RasterColor.MaximumComponent
		///       colors(i) = RasterColor.FromRgb(i)
		///       i += 1
		///    Loop
		///    i = RasterColor.MinimumComponent
		///    Do While i &lt; RasterColor.MaximumComponent
		///       Debug.Assert(colors(i).ToRgb() = i)
		///       i += 1
		///    Loop
		/// End Sub</code>
		/// </example>
		// Token: 0x06000575 RID: 1397 RVA: 0x0000F47C File Offset: 0x0000E87C
		public static RasterColor FromRgb(int rgb)
		{
			RasterColor result;
			result.c = (byte)rgb;
			result.b = (byte)((uint)((ushort)rgb) >> 8);
			result.a = (byte)(rgb >> 16);
			result.d = 0;
			result.f = 0;
			result.g = 0;
			result.h = 0;
			result.e = byte.MaxValue;
			return result;
		}

		/// <summary>Creates a <see cref="T:Leadtools.RasterColor" /> from a rgba value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rgba">The rgba value.</param>
		/// <returns>The <see cref="T:Leadtools.RasterColor" /> structure that this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000576 RID: 1398 RVA: 0x0000F4D4 File Offset: 0x0000E8D4
		public static RasterColor FromRgba(int rgba)
		{
			RasterColor result = new RasterColor((int)((byte)(rgba >> 24)), (int)((byte)rgba), (int)((byte)((uint)((ushort)rgba) >> 8)), (int)((byte)(rgba >> 16)));
			return result;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.RasterColor" /> structure with specific values for red, green and blue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="alpha">The alpha component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <param name="red">The red component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <param name="green">The green component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <param name="blue">The blue component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColor" /></example>
		// Token: 0x06000577 RID: 1399 RVA: 0x0000F548 File Offset: 0x0000E948
		public RasterColor(int alpha, int red, int green, int blue)
		{
			this.c = (byte)red;
			this.b = (byte)green;
			this.a = (byte)blue;
			this.d = 0;
			this.f = 0;
			this.g = 0;
			this.h = 0;
			this.e = (byte)alpha;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.RasterColor" /> structure with specific values for red, green and blue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="red">The red component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <param name="green">The green component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <param name="blue">The blue component value for the new Color structure.
		///       Valid values are <see cref="F:Leadtools.RasterColor.MinimumComponent" /> through <see cref="F:Leadtools.RasterColor.MaximumComponent" />.</param>
		/// <remarks>
		///       The alpha value will be set to <see cref="F:Leadtools.RasterColor.MaximumComponent" />.
		///       </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub RasterColorExample()
		///    Dim rand As Random = New Random()
		///
		///    Dim a As Byte = CByte(rand.Next(256))
		///    Dim r As Byte = CByte(rand.Next(256))
		///    Dim g As Byte = CByte(rand.Next(256))
		///    Dim b As Byte = CByte(rand.Next(256))
		///
		///    Dim clr As RasterColor = New RasterColor(a, r, g, b)
		///
		///    ' Check
		///    Debug.Assert(clr.A = a)
		///    Debug.Assert(clr.R = r)
		///    Debug.Assert(clr.G = g)
		///    Debug.Assert(clr.B = b)
		/// End Sub</code>
		///   <code lang="CS">      public void RasterColorExample()
		/// {
		///    Random rand = new Random();
		///
		///    byte a = (byte)rand.Next(256);
		///    byte r = (byte)rand.Next(256);
		///    byte g = (byte)rand.Next(256);
		///    byte b = (byte)rand.Next(256);
		///
		///    RasterColor clr = new RasterColor(a, r, g, b);
		///
		///    // Check
		///    Debug.Assert(clr.A == a);
		///    Debug.Assert(clr.R == r);
		///    Debug.Assert(clr.G == g);
		///    Debug.Assert(clr.B == b);
		/// }</code>
		///   <code lang="SilverlightCSharp">      [TestMethod]
		/// public void RasterColorExample()
		/// {
		///    Random rand = new Random();
		///    byte a = (byte)rand.Next(256);
		///    byte r = (byte)rand.Next(256);
		///    byte g = (byte)rand.Next(256);
		///    byte b = (byte)rand.Next(256);
		///
		///    RasterColor clr = new RasterColor(a, r, g, b);
		///
		///    // Check
		///    Debug.Assert(clr.A == a);
		///    Debug.Assert(clr.R == r);
		///    Debug.Assert(clr.G == g);
		///    Debug.Assert(clr.B == b);
		/// }</code>
		///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
		/// Public Sub RasterColorExample()
		///    Dim rand As Random = New Random()
		///    Dim a As Byte = CByte(rand.Next(256))
		///    Dim r As Byte = CByte(rand.Next(256))
		///    Dim g As Byte = CByte(rand.Next(256))
		///    Dim b As Byte = CByte(rand.Next(256))
		///
		///    Dim clr As RasterColor = New RasterColor(a, r, g, b)
		///
		///    ' Check
		///    Debug.Assert(clr.A = a)
		///    Debug.Assert(clr.R = r)
		///    Debug.Assert(clr.G = g)
		///    Debug.Assert(clr.B = b)
		/// End Sub</code>
		/// </example>
		// Token: 0x06000578 RID: 1400 RVA: 0x0000F4FC File Offset: 0x0000E8FC
		public RasterColor(int red, int green, int blue)
		{
			this.c = (byte)red;
			this.b = (byte)green;
			this.a = (byte)blue;
			this.d = 0;
			this.f = 0;
			this.g = 0;
			this.h = 0;
			this.e = byte.MaxValue;
		}

		/// <summary>Gets or sets the alpha component of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The alpha component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColor" /></example>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x000014A4 File Offset: 0x000008A4
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x000014B8 File Offset: 0x000008B8
		[Description("Alpha component of the color (0 to 255). 0 = transparent and 255 = fully opaque")]
		public byte A
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		/// <summary>Gets or sets the red component of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The red component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColor" /></example>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x000014CC File Offset: 0x000008CC
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x000014E0 File Offset: 0x000008E0
		[Description("Red component of the color (0 to 255)")]
		public byte R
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
		/// <value>The green component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColor" /></example>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x000014F4 File Offset: 0x000008F4
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00001508 File Offset: 0x00000908
		[Description("Green component of the color (0 to 255)")]
		public byte G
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

		/// <summary>Gets or sets the blue component of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The blue component of this <see cref="T:Leadtools.RasterColor" /> structure.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColor" /></example>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0000151C File Offset: 0x0000091C
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00001530 File Offset: 0x00000930
		[Description("Blue component of the color (0 to 255)")]
		public byte B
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
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00001544 File Offset: 0x00000944
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00001558 File Offset: 0x00000958
		[Browsable(false)]
		[XmlIgnore]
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

		/// <summary>Overridden. Converts this <see cref="T:Leadtools.RasterColor" /> structure to a human-readable string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of the color of this <see cref="T:Leadtools.RasterColor" /> structure.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000583 RID: 1411 RVA: 0x0000F590 File Offset: 0x0000E990
		public sealed override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("#{0:X2}", this.e);
			stringBuilder.AppendFormat("{0:X2}", this.c);
			stringBuilder.AppendFormat("{0:X2}", this.b);
			stringBuilder.AppendFormat("{0:X2}", this.a);
			return stringBuilder.ToString();
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0000F608 File Offset: 0x0000EA08
		public string ToHtml()
		{
			if (this.e == 255)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("#{0:X2}", this.c);
				stringBuilder.AppendFormat("{0:X2}", this.b);
				stringBuilder.AppendFormat("{0:X2}", this.a);
				return stringBuilder.ToString();
			}
			object[] args = new object[]
			{
				this.c,
				this.b,
				this.a,
				(double)((int)(this.e * 100.0 / 255.0)) / 100.0
			};
			return string.Format(CultureInfo.InvariantCulture, "rgba({0},{1},{2},{3})", args);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000F6E8 File Offset: 0x0000EAE8
		public static RasterColor FromHtml(string value)
		{
			return RasterColorTypeConverter.ConvertFromString(value);
		}

		/// <exclude />
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0000F6FC File Offset: 0x0000EAFC
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0000F720 File Offset: 0x0000EB20
		[Browsable(false)]
		[XmlIgnore]
		public bool IsReservedColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				byte b = this.d;
				byte b2 = b;
				byte b3 = b;
				return (((RasterColor.ReservedColor & b2) == b3) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				if (value)
				{
					byte b = this.d;
					byte b2 = RasterColor.ReservedColor | b;
					this.d = b2;
				}
				else
				{
					byte b3 = this.d;
					byte b4 = ~RasterColor.ReservedColor & b3;
					this.d = b4;
				}
			}
		}

		/// <exclude />
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000F760 File Offset: 0x0000EB60
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0000F784 File Offset: 0x0000EB84
		[XmlIgnore]
		[Browsable(false)]
		public bool IsEmptyColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				byte b = this.d;
				byte b2 = b;
				byte b3 = b;
				return (((RasterColor.EmptyColor & b2) == b3) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				if (value)
				{
					byte b = this.d;
					byte b2 = RasterColor.EmptyColor | b;
					this.d = b2;
				}
				else
				{
					byte b3 = this.d;
					byte b4 = ~RasterColor.EmptyColor & b3;
					this.d = b4;
				}
			}
		}

		/// <summary>Gets a 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure.</returns>
		/// <remarks>
		///       The byte ordering this method returns is 00RRBBGG.
		///       </remarks>
		/// <noexample />
		// Token: 0x0600058A RID: 1418 RVA: 0x0000F7C4 File Offset: 0x0000EBC4
		public int ToRgb()
		{
			return (int)this.b << 8 | (int)this.a << 16 | (int)this.c;
		}

		/// <summary>Gets a 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure.</returns>
		/// <remarks>
		///       The byte ordering this method returns is AARRGGBB.
		///       </remarks>
		/// <noexample />
		// Token: 0x0600058B RID: 1419 RVA: 0x0000F7EC File Offset: 0x0000EBEC
		public int ToArgb()
		{
			byte b = this.e;
			int num;
			if (b != 4 && b != 16 && b != 128)
			{
				num = (int)b;
			}
			else
			{
				num = 0;
			}
			uint num2 = ((int)this.a << 8 | (int)this.b) << 16 | (int)this.c << 8 | (int)((byte)num);
			if ((this.d & 4) == 4)
			{
				num2 |= 67108864;
			}
			return num2;
		}

		/// <summary>Gets a 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A 32-bit value representation of this <see cref="T:Leadtools.RasterColor" /> structure.</returns>
		/// <remarks>
		///       The byte ordering this method returns is RRGGBBAA.
		///       </remarks>
		/// <noexample />
		// Token: 0x0600058C RID: 1420 RVA: 0x0000F84C File Offset: 0x0000EC4C
		public int ToRgba()
		{
			byte b = this.e;
			int num;
			if (b != 4 && b != 16 && b != 128)
			{
				num = (int)b;
			}
			else
			{
				num = 0;
			}
			return ((int)this.a | (int)((byte)num) << 8) << 16 | (int)this.b << 8 | (int)this.c;
		}

		/// <summary>Gets a value that determines whether this <see cref="T:Leadtools.RasterColor" /> is a palette index value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if this <see cref="T:Leadtools.RasterColor" /> is a palette index, <strong>false</strong> otherwise.</value>
		/// <remarks>
		///   <para>A <see cref="T:Leadtools.RasterColor" /> object can be a true RGB color or an index value into the palette of an image.</para>
		///   <para>If the value of <see cref="P:Leadtools.RasterColor.IsPaletteIndex" /> is <strong>true</strong>, then this color does not contain a true RGB value, instead, the value stored is an index
		///       into the palette of an image. To get the index value, use <see cref="M:Leadtools.RasterColor.ToRgb" />.</para>
		///   <para>If the value of <see cref="P:Leadtools.RasterColor.IsPaletteIndex" /> is <strong>false</strong>, then this color contains a true RGB value.</para>
		///   <para>To create a color that is a palette index, use the <see cref="M:Leadtools.RasterColor.FromPaletteIndex(System.Int32)" /> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.AnimationGlobalLoop">RasterImage.AnimationGlobalLoop</see></example>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0000156C File Offset: 0x0000096C
		[Browsable(false)]
		public bool IsPaletteIndex
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((this.d == 1) ? 1 : 0) != 0;
			}
		}

		/// <summary>Creates a new <see cref="T:Leadtools.RasterColor" /> object that is an index into a palette <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="index">The index value</param>
		/// <returns>A new <see cref="T:Leadtools.RasterColor" /> object that is an index into a palette.</returns>
		/// <remarks>
		///   <para>A <see cref="T:Leadtools.RasterColor" /> object can be a true RGB color or an index value into the palette of an image.</para>
		///   <para>If the value of <see cref="P:Leadtools.RasterColor.IsPaletteIndex" /> is <strong>true</strong>, then this color does not contain a true RGB value, instead, the value stored is an index
		///       into the palette of an image. To get the index value, use <see cref="M:Leadtools.RasterColor.ToRgb" />.</para>
		///   <para>If the value of <see cref="P:Leadtools.RasterColor.IsPaletteIndex" /> is <strong>false</strong>, then this color contains a true RGB value.</para>
		///   <para>Use this method to create a color that is a palette index.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.AnimationGlobalLoop">RasterImage.AnimationGlobalLoop</see></example>
		// Token: 0x0600058E RID: 1422 RVA: 0x00001584 File Offset: 0x00000984
		public static RasterColor FromPaletteIndex(int index)
		{
			if (index <= 255)
			{
				return RasterColor.FromColorRef((uint)(index | 16777216));
			}
			object[] args = new object[0];
			throw new ArgumentOutOfRangeException("index", index, string.Format(CultureInfo.CurrentCulture, "Index must be between 0 and 255", args));
		}

		/// <summary>Creates a new <see cref="T:Leadtools.RasterColor" /> structure from a known color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="knownColor">One of the <see cref="T:Leadtools.RasterKnownColor" /> enumeration members.</param>
		/// <returns>The new <see cref="T:Leadtools.RasterColor" /> object.</returns>
		/// <remarks>
		///   <para>You can use the <see cref="T:Leadtools.RasterKnownColor" /> enumeration to construct <see cref="T:Leadtools.RasterColor" /> objects from colors known by name.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Public Sub FromKnownColorExample()
		///    ' Create a yellow color (R = 255, G = 255, B = 0)
		///    Dim clr1 As New RasterColor(255, 255, 0)
		///
		///    ' Now create the same color using the "Yellow" known color
		///    Dim clr2 As RasterColor = RasterColor.FromKnownColor(RasterKnownColor.Yellow)
		///
		///    ' Make sure both colors have the same value
		///    Debug.Assert(clr1.A = clr2.A)
		///    Debug.Assert(clr1.R = clr2.R)
		///    Debug.Assert(clr1.G = clr2.G)
		///    Debug.Assert(clr1.B = clr2.B)
		/// End Sub</code>
		///   <code lang="CS">      public void FromKnownColorExample()
		/// {
		///    // Create a yellow color (R = 255, G = 255, B = 0)
		///    RasterColor clr1 = new RasterColor(255, 255, 0);
		///
		///    // Now create the same color using the "Yellow" known color
		///    RasterColor clr2 = RasterColor.FromKnownColor(RasterKnownColor.Yellow);
		///
		///    // Make sure both colors have the same value
		///    Debug.Assert(clr1.A == clr2.A);
		///    Debug.Assert(clr1.R == clr2.R);
		///    Debug.Assert(clr1.G == clr2.G);
		///    Debug.Assert(clr1.B == clr2.B);
		/// }</code>
		/// </example>
		// Token: 0x0600058F RID: 1423 RVA: 0x0000F898 File Offset: 0x0000EC98
		[CLSCompliant(false)]
		public static RasterColor FromKnownColor(RasterKnownColor knownColor)
		{
			RasterColor result = new RasterColor((int)((byte)(knownColor >> 24)), (int)((byte)(knownColor >> 16)), (int)((byte)(knownColor >> 8)), (int)((byte)knownColor));
			return result;
		}

		/// <summary>Gets a value indicating whether this <see cref="T:Leadtools.RasterColor" /> structure is a predefined color. Predefined colors are represented by the elements of the <see cref="T:Leadtools.RasterKnownColor" /> enumeration. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if this <see cref="T:Leadtools.RasterColor" /> contains an ARGB value that has a matching <see cref="T:Leadtools.RasterKnownColor" /> enumeration member; otherwise, <strong>false</strong>.</value>
		/// <remarks>
		///   <para>This property does a comparison of the ARGB values. Therefore, the <see cref="P:Leadtools.RasterColor.IsKnownColor" /> property might return <strong>true</strong> even if this
		///       <see cref="T:Leadtools.RasterColor" /> was no creating using the <see cref="M:Leadtools.RasterColor.FromKnownColor(Leadtools.RasterKnownColor)" /> method.</para>
		///   <para>To get the matching <see cref="T:Leadtools.RasterKnownColor" /> enumeration for a <see cref="T:Leadtools.RasterColor" />, use <see cref="M:Leadtools.RasterColor.GetKnownColor" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0000F8C0 File Offset: 0x0000ECC0
		[Browsable(false)]
		public bool IsKnownColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				byte b = this.e;
				int num;
				if (b != 4 && b != 16 && b != 128)
				{
					num = (int)b;
				}
				else
				{
					num = 0;
				}
				uint num2 = (uint)(((int)this.c | (int)((byte)num) << 8) << 16 | (int)this.b << 8 | (int)this.a);
				return Enum.IsDefined(typeof(RasterKnownColor), num2);
			}
		}

		/// <summary>Gets the known color enumeration member that matches this color ARGB value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>An <see cref="T:Leadtools.RasterKnownColor" /> enumeration member that matches this color ARGB value. If the color ARGB value does not match any known color,
		///       <see cref="T:Leadtools.RasterKnownColor">RasterKnownColor.Black</see> is returned.</returns>
		/// <remarks>
		///   <para>This method does a comparison of the ARGB values. Therefore, the <see cref="M:Leadtools.RasterColor.GetKnownColor" /> method might return a valid <see cref="T:Leadtools.RasterKnownColor" /> enumeration member
		///       even if this <see cref="T:Leadtools.RasterColor" /> was no creating using the <see cref="M:Leadtools.RasterColor.FromKnownColor(Leadtools.RasterKnownColor)" /> method.</para>
		///   <para>To check whether this <see cref="T:Leadtools.RasterColor" /> has a matching <see cref="T:Leadtools.RasterKnownColor" />, use <see cref="P:Leadtools.RasterColor.IsKnownColor" />.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000591 RID: 1425 RVA: 0x0000F920 File Offset: 0x0000ED20
		[CLSCompliant(false)]
		public RasterKnownColor GetKnownColor()
		{
			byte b = this.e;
			int num;
			if (b != 4 && b != 16 && b != 128)
			{
				num = (int)b;
			}
			else
			{
				num = 0;
			}
			uint num2 = (uint)(((int)this.c | (int)((byte)num) << 8) << 16 | (int)this.b << 8 | (int)this.a);
			return (RasterKnownColor)(Enum.IsDefined(typeof(RasterKnownColor), num2) ? num2 : 4278190080U);
		}

		/// <summary>Gets the human readable representation of a known color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="knownColor">The known color.</param>
		/// <returns>A <see cref="T:System.String" /> that contains a human readable representation of a known color. For example, "Black" for <see cref="T:Leadtools.RasterKnownColor">RasterKnownColor.Black</see>,
		///       "Red" for <see cref="T:Leadtools.RasterKnownColor">RasterKnownColor.Red</see>, and so on.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000592 RID: 1426 RVA: 0x0000F98C File Offset: 0x0000ED8C
		[CLSCompliant(false)]
		public static string GetKnownColorName(RasterKnownColor knownColor)
		{
			if (knownColor == (RasterKnownColor)4278190080U)
			{
				return "Black";
			}
			if (knownColor == (RasterKnownColor)4285098345U)
			{
				return "DimGray";
			}
			if (knownColor == (RasterKnownColor)4293980400U)
			{
				return "Window";
			}
			if (knownColor != (RasterKnownColor)4294967295U)
			{
				return ((RasterKnownColor)knownColor).ToString();
			}
			return "White";
		}

		// Token: 0x0400052D RID: 1325
		private byte a;

		// Token: 0x0400052E RID: 1326
		private byte b;

		// Token: 0x0400052F RID: 1327
		private byte c;

		// Token: 0x04000530 RID: 1328
		private byte d;

		// Token: 0x04000531 RID: 1329
		private byte e;

		// Token: 0x04000532 RID: 1330
		private byte f;

		// Token: 0x04000533 RID: 1331
		private byte g;

		// Token: 0x04000534 RID: 1332
		private byte h;

		/// <summary>Maximum value for the alpha, red, green, blue component. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterColor.FromRgb(System.Int32)" /></example>
		// Token: 0x04000535 RID: 1333
		public static readonly byte MaximumComponent = byte.MaxValue;

		/// <summary>Minimum value for the alpha, red, green, blue component. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterColor.FromRgb(System.Int32)" /></example>
		// Token: 0x04000536 RID: 1334
		public static readonly byte MinimumComponent = 0;

		/// <exclude />
		// Token: 0x04000537 RID: 1335
		public static readonly byte ReservedColor = 1;

		/// <exclude />
		// Token: 0x04000538 RID: 1336
		public static readonly byte EmptyColor = 2;
	}
}
