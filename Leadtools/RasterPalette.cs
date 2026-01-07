using System;

namespace Leadtools
{
	/// <summary>Encapsulates and provides support for managing image palettes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The palette is an array that contains the colors for displaying the image.</para>
	///   <para>For more details, refer to <see cref="T:Leadtools.Topics.IntroductionPaletteHandling">Introduction: Palette Handling</see>.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.StartDithering(Leadtools.RasterColor[],System.Int32)" /> and <see cref="M:Leadtools.RasterPalette.Netscape" />.</example>
	// Token: 0x020002A2 RID: 674
	public static class RasterPalette
	{
		/// <summary>Creates an array of <see cref="T:Leadtools.RasterColor" /> objects that represent the LEAD Fixed palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="count">The number of colors to add to the fixed palette.</param>
		/// <returns>The LEAD Fixed palette.</returns>
		/// <remarks>
		///       The number of colors specified in <paramref name="count" /> controls the type and size of the returned palette:
		///       <list type="table"><listheader><term>count</term><description>LEAD Fixed palette</description></listheader><item><term>2</term><description>1-bit palette, with 2 colors, black and white.</description></item><item><term>4</term><description>2-bit palette, with 4 colors.</description></item><item><term>8</term><description>3-bit palette, with 8 colors.</description></item><item><term>16</term><description>4-bit palette, with 16 colors.</description></item><item><term>32</term><description>5-bit palette, with 32 colors.</description></item><item><term>64</term><description>6-bit palette, with 64 colors.</description></item><item><term>128</term><description>7-bit palette, with 128 colors.</description></item><item><term>256</term><description>8-bit palette, with 256 colors.</description></item></list></remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.StartDithering(Leadtools.RasterColor[],System.Int32)" /></example>
		// Token: 0x0600097B RID: 2427 RVA: 0x0001459C File Offset: 0x0001399C
		public unsafe static RasterColor[] Fixed(int count)
		{
			int num;
			switch (count)
			{
			case 2:
				num = 1;
				break;
			case 3:
			case 5:
			case 6:
			case 7:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 96:
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
			case 103:
			case 104:
			case 105:
			case 106:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 125:
			case 126:
			case 127:
			case 129:
			case 130:
			case 131:
			case 132:
			case 133:
			case 134:
			case 135:
			case 136:
			case 137:
			case 138:
			case 139:
			case 140:
			case 141:
			case 142:
			case 143:
			case 144:
			case 145:
			case 146:
			case 147:
			case 148:
			case 149:
			case 150:
			case 151:
			case 152:
			case 153:
			case 154:
			case 155:
			case 156:
			case 157:
			case 158:
			case 159:
			case 160:
			case 161:
			case 162:
			case 163:
			case 164:
			case 165:
			case 166:
			case 167:
			case 168:
			case 169:
			case 170:
			case 171:
			case 172:
			case 173:
			case 174:
			case 175:
			case 176:
			case 177:
			case 178:
			case 179:
			case 180:
			case 181:
			case 182:
			case 183:
			case 184:
			case 185:
			case 186:
			case 187:
			case 188:
			case 189:
			case 190:
			case 191:
			case 192:
			case 193:
			case 194:
			case 195:
			case 196:
			case 197:
			case 198:
			case 199:
			case 200:
			case 201:
			case 202:
			case 203:
			case 204:
			case 205:
			case 206:
			case 207:
			case 208:
			case 209:
			case 210:
			case 211:
			case 212:
			case 213:
			case 214:
			case 215:
			case 216:
			case 217:
			case 218:
			case 219:
			case 220:
			case 221:
			case 222:
			case 223:
			case 224:
			case 225:
			case 226:
			case 227:
			case 228:
			case 229:
			case 230:
			case 231:
			case 232:
			case 233:
			case 234:
			case 235:
			case 236:
			case 237:
			case 238:
			case 239:
			case 240:
			case 241:
			case 242:
			case 243:
			case 244:
			case 245:
			case 246:
			case 247:
			case 248:
			case 249:
			case 250:
			case 251:
			case 252:
			case 253:
			case 254:
			case 255:
				goto IL_449;
			case 4:
				num = 2;
				break;
			case 8:
				num = 3;
				break;
			case 16:
				num = 4;
				break;
			case 32:
				num = 5;
				break;
			case 64:
				num = 6;
				break;
			case 128:
				num = 7;
				break;
			case 256:
				num = 8;
				break;
			default:
				goto IL_449;
			}
			tagRGBQUAD* ptr = <Module>.L_IntGetFixedPalette(num);
			if (ptr != null)
			{
				IntPtr src = new IntPtr((void*)ptr);
				return RasterColor.Convert(src, count);
			}
			throw new ArgumentException("Invalid number of colors");
			IL_449:
			throw new ArgumentException("Invalid number of colors");
		}

		/// <summary>Creates an array of <see cref="T:Leadtools.RasterColor" /> objects that represent the Netscape Fixed palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The Netscape Fixed palette.</value>
		/// <noremarks />
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub NetscapePaletteExample()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Netscape.bmp")
		///
		///    ' Load the source image as 8 bits/pixel
		///    Dim srcImage As RasterImage = codecs.Load(srcFileName, 8, CodecsLoadByteOrder.Rgb, 1, 1)
		///
		///    ' Get the netscape palette
		///    Dim netscapePalette As RasterColor() = RasterPalette.Netscape()
		///
		///    ' Create the new palletized image.
		///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 8, srcImage.Order, srcImage.ViewPerspective, netscapePalette, IntPtr.Zero, 0)
		///
		///    ' Set the dithering method.
		///    srcImage.DitheringMethod = RasterDitheringMethod.StevensonArce
		///
		///    srcImage.Access()
		///    destImage.Access()
		///
		///    ' Initialize the dithering process.
		///    srcImage.StartDithering(netscapePalette, 256)
		///
		///    ' Allocate the output buffer for 8-bit data.
		///    Dim inBuffer As Byte() = New Byte(srcImage.Width * 3 - 1) {} ' Buffer to hold the input row.
		///    Dim outBuffer As Byte() = New Byte(srcImage.Width - 1) {} ' Buffer to hold the output row.
		///
		///    ' Use DitherLine method to process each row in the image.
		///    Dim i As Integer = 0
		///    Do While i &lt; srcImage.Height
		///       srcImage.GetRow(i, inBuffer, 0, srcImage.BytesPerLine)
		///       srcImage.DitherLine(inBuffer, 0, outBuffer, 0)
		///       destImage.SetRow(i, outBuffer, 0, destImage.BytesPerLine)
		///       i += 1
		///    Loop
		///
		///    ' End the dithering process.
		///    srcImage.StopDithering()
		///
		///    destImage.Release()
		///    srcImage.Release()
		///
		///    ' Save the destination image
		///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 8)
		///
		///    ' Cleanup
		///    srcImage.Dispose()
		///    destImage.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void NetscapePaletteExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Netscape.bmp");
		///
		///    // Load the source image as 8 bits/pixel
		///    RasterImage srcImage = codecs.Load(srcFileName, 8, CodecsLoadByteOrder.Rgb, 1, 1);
		///
		///    // Get the netscape palette
		///    RasterColor[] netscapePalette = RasterPalette.Netscape();
		///
		///    // Create the new palletized image.
		///    RasterImage destImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       srcImage.Width,
		///       srcImage.Height,
		///       8,
		///       srcImage.Order,
		///       srcImage.ViewPerspective,
		///       netscapePalette,
		///       IntPtr.Zero,
		///       0);
		///
		///    // Set the dithering method.
		///    srcImage.DitheringMethod = RasterDitheringMethod.StevensonArce;
		///
		///    srcImage.Access();
		///    destImage.Access();
		///
		///    // Initialize the dithering process.
		///    srcImage.StartDithering(netscapePalette, 256);
		///
		///    // Allocate the output buffer for 8-bit data.
		///    byte[] inBuffer  = new byte [srcImage.Width * 3];  // Buffer to hold the input row.
		///    byte[] outBuffer = new byte [srcImage.Width];      // Buffer to hold the output row.
		///
		///    // Use DitherLine method to process each row in the image.
		///    for(int i = 0; i &lt; srcImage.Height; i++)
		///    {
		///       srcImage.GetRow(i, inBuffer, 0, srcImage.BytesPerLine);
		///       srcImage.DitherLine(inBuffer, 0, outBuffer, 0);
		///       destImage.SetRow(i, outBuffer, 0, destImage.BytesPerLine);
		///    }
		///
		///    // End the dithering process.
		///    srcImage.StopDithering();
		///
		///    destImage.Release();
		///    srcImage.Release();
		///
		///    // Save the destination image
		///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 8);
		///
		///    // Cleanup
		///    srcImage.Dispose();
		///    destImage.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      public void NetscapePaletteExample(RasterImage srcImage, Stream destStream)
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///    // Get the netscape palette
		///    RasterColor[] netscapePalette = RasterPalette.Netscape();
		///
		///    // Create the new palletized image.
		///    RasterImage destImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       srcImage.Width,
		///       srcImage.Height,
		///       8,
		///       srcImage.Order,
		///       srcImage.ViewPerspective,
		///       netscapePalette,
		///       null,
		///       0);
		///
		///    // Set the dithering method.
		///    srcImage.DitheringMethod = RasterDitheringMethod.StevensonArce;
		///
		///    srcImage.Access();
		///    destImage.Access();
		///
		///    // Initialize the dithering process.
		///    srcImage.StartDithering(netscapePalette, 256);
		///
		///    // Allocate the output buffer for 8-bit data.
		///    byte[] inBuffer  = new byte [srcImage.Width * 3];  // Buffer to hold the input row.
		///    byte[] outBuffer = new byte [srcImage.Width];      // Buffer to hold the output row.
		///
		///    // Use DitherLine method to process each row in the image.
		///    for(int i = 0; i &lt; srcImage.Height; i++)
		///    {
		///       srcImage.GetRow(i, inBuffer, 0, srcImage.BytesPerLine);
		///       srcImage.DitherLine(inBuffer, 0, outBuffer, 0);
		///       destImage.SetRow(i, outBuffer, 0, destImage.BytesPerLine);
		///    }
		///
		///    // End the dithering process.
		///    srcImage.StopDithering();
		///
		///    destImage.Release();
		///    srcImage.Release();
		///
		///    // Save the destination image
		///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 8);
		///
		///    // Cleanup
		///    srcImage.Dispose();
		///    destImage.Dispose();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub NetscapePaletteExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///    ' Get the netscape palette
		///    Dim netscapePalette As RasterColor() = RasterPalette.Netscape()
		///
		///    ' Create the new palletized image.
		///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 8, srcImage.Order, srcImage.ViewPerspective, netscapePalette, Nothing, 0)
		///
		///    ' Set the dithering method.
		///    srcImage.DitheringMethod = RasterDitheringMethod.StevensonArce
		///
		///    srcImage.Access()
		///    destImage.Access()
		///
		///    ' Initialize the dithering process.
		///    srcImage.StartDithering(netscapePalette, 256)
		///
		///    ' Allocate the output buffer for 8-bit data.
		///    Dim inBuffer As Byte() = New Byte (srcImage.Width * 3 - 1){} ' Buffer to hold the input row.
		///    Dim outBuffer As Byte() = New Byte (srcImage.Width - 1){} ' Buffer to hold the output row.
		///
		///    ' Use DitherLine method to process each row in the image.
		///    Dim i As Integer = 0
		///    Do While i &lt; srcImage.Height
		///       srcImage.GetRow(i, inBuffer, 0, srcImage.BytesPerLine)
		///       srcImage.DitherLine(inBuffer, 0, outBuffer, 0)
		///       destImage.SetRow(i, outBuffer, 0, destImage.BytesPerLine)
		///       i += 1
		///    Loop
		///
		///    ' End the dithering process.
		///    srcImage.StopDithering()
		///
		///    destImage.Release()
		///    srcImage.Release()
		///
		///    ' Save the destination image
		///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 8)
		///
		///    ' Cleanup
		///    srcImage.Dispose()
		///    destImage.Dispose()
		/// End Sub</code>
		/// </example>
		// Token: 0x0600097C RID: 2428 RVA: 0x00014A00 File Offset: 0x00013E00
		public static RasterColor[] Netscape()
		{
			IntPtr src = new IntPtr(<Module>.L_IntGetNetscapePalette());
			return RasterColor.Convert(src, 256);
		}

		/// <summary>Fills the user-allocated 8-bit LUT with values ranging between the <paramref name="startColor" /> and <paramref name="endColor" />
		///       colors according to the selected LUT type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="lookupTable">
		///       Pointer to an array to be updated with the 8-bit RGB quad (i.e. lookup table). 
		///       </param>
		/// <param name="startColor">Starting color value for the gradient.</param>
		/// <param name="endColor">Ending color value for the gradient.</param>
		/// <param name="low">The low value of the window width, in pixels.</param>
		/// <param name="high">The high value for the window width, in pixels.</param>
		/// <param name="lowBit">
		///   <para>Value indicating the low bit used for leveling.</para>
		///       This is normally 0 and should be less than the <paramref name="highBit" />.
		///       </param>
		/// <param name="highBit">
		///   <para>Value indicating the high bit used for leveling.</para>
		///       This should be greater than or equal to <paramref name="lowBit" /> and less than 11 for 12-bit grayscale or 15 for 16-bit grayscale.
		///       </param>
		/// <param name="minValue">The image minimum value. This value can be obtained using <see cref="T:Leadtools.ImageProcessing.Core.MinMaxValuesCommand" />.</param>
		/// <param name="maxValue">The image maximum value. This value can be obtained using <see cref="T:Leadtools.ImageProcessing.Core.MinMaxValuesCommand" />.</param>
		/// <param name="factor">
		///   <para>Value that indicates the factor to be applied in the method operation specified in the <paramref name="flags" /> parameter.</para>
		///   <para>This parameter is used only if <paramref name="flags" /> is <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Exponential</see>, 
		///       <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Logarithmic</see> or <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Sigmoid</see>.</para>
		///   <para>If <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Exponential</see> or <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Sigmoid</see> is specified,
		///       its value can be any integer (+/-). If <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Logarithmic</see> is specified, its value should 
		///       be <c>&gt;&gt;= 0</c>. If <paramref name="factor" /> = 0, the lookup table will be filled linearly.</para>
		/// </param>
		/// <param name="flags">Flags that indicate how the range is used to fill and the type of the lookup table and whether it contains
		///       signed or unsigned data.</param>
		/// <remarks>
		///   <para>This method is available in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Medical Toolkits</see>.</para>
		///   <para>Use this method to fill in the lookup table, used in <see cref="M:Leadtools.RasterImage.WindowLevel(System.Int32,System.Int32,Leadtools.RasterColor[],Leadtools.RasterWindowLevelMode)">RasterImage.WindowLevel</see>,
		///       according to the lookup table type flag.</para>
		///   <para>The lookup table will be filled as follows:</para>
		///   <para>
		///     <table>
		///       <tr>
		///         <th>Inside/Outside</th>
		///         <th>MinValue-Low</th>
		///         <th>Low-High</th>
		///         <th>High-MaxValue</th>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Inside</see>
		///         </td>
		///         <td>solid black (0,0,0)</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>solid white (255,255,255)</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Outside</see>
		///         </td>
		///         <td>solid color (<paramref name="startColor" />)</td>
		///         <td>grayscale values from solid black (0,0,0) to solid white (255, 255, 255)</td>
		///         <td>solid color (<paramref name="endColor" />)</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Inside</see> | <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.DicomStyle</see></td>
		///         <td>None</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>None</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Outside</see> | <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.DicomStyle</see></td>
		///         <td>solid color (<paramref name="startColor" />)</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>solid color (<paramref name="endColor" />)</td>
		///       </tr>
		///     </table>
		///   </para>
		///   <para>To fill a 16-bit lookup table use <see cref="M:Leadtools.RasterPalette.WindowLevelFillLookupTableExt(Leadtools.RasterColor16[],Leadtools.RasterColor16,Leadtools.RasterColor16,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterPaletteWindowLevelFlags)" />.</para>
		///   <para>Only TIFF and DICOM file formats are capable of saving images that have been window-leveled.</para>
		///   <para>Images can be window-leveled by calling <see cref="M:Leadtools.RasterImage.WindowLevel(System.Int32,System.Int32,Leadtools.RasterColor[],Leadtools.RasterWindowLevelMode)">RasterImage.WindowLevel</see> and specifying
		///       <see cref="T:Leadtools.RasterWindowLevelMode">RasterWindowLevelMode.PaintAndProcessing</see> for the <paramref name="flags" /> parameter,
		///       by using the <see cref="T:Leadtools.ImageProcessing.Core.WindowLevelCommand" /> or by loading an image from a file format that supports Window Leveling.</para>
		///   <para>If a window-leveled image is saved as any other file format, the image data will be converted before being saved. For more 
		///       information, refer to <see cref="T:Leadtools.Topics.SavingWindowLeveledBitmaps">Saving Window-Leveled Images</see>.</para>
		///   <para>LEADTOOLS supports two types of LUTs for 10-16-bit grayscale images (8-bit LUT and 16-bit LUT). 
		///       Typical grayscale image display and processing is done using an 8-bit LUT.  But, you can also use a 16-bit LUT, which offers more precision. 
		///       Some special video cards and monitors also support display of grayscale images using a 16-bit LUT.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.GrayScaleImages">Grayscale Images</see>.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub WindowLevelFillLookupTableExample()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WindowLevel.tif")
		///
		///    ' Load an image as 8 bits/pixel
		///    Dim image As RasterImage = codecs.Load(srcFileName, 8, CodecsLoadByteOrder.Rgb, 1, 1)
		///
		///    ' change the image to be 16-bit grayscale
		///    Dim grayscaleCmd As GrayscaleCommand = New GrayscaleCommand(16)
		///    grayscaleCmd.Run(image)
		///
		///    ' get the lookup table size
		///    Dim lookupTableSize As Integer = 1 &lt;&lt; (image.HighBit - image.LowBit + 1)
		///
		///    ' get low/hight bits and minimum/maximum value of this grayscale image
		///    Dim minMaxBitsCmd As MinMaxBitsCommand = New MinMaxBitsCommand()
		///    minMaxBitsCmd.Run(image)
		///
		///    Dim lowBit As Integer = minMaxBitsCmd.MinimumBit
		///    Dim highBit As Integer = minMaxBitsCmd.MaximumBit
		///
		///    Dim minMaxValuesCmd As MinMaxValuesCommand = New MinMaxValuesCommand()
		///    minMaxValuesCmd.Run(image)
		///    Dim minVal As Integer = minMaxValuesCmd.MinimumValue
		///    Dim maxVal As Integer = minMaxValuesCmd.MaximumValue
		///
		///    ' create the lookup table
		///    Dim lookupTable As RasterColor() = New RasterColor(lookupTableSize - 1) {}
		///
		///    Dim flags As RasterPaletteWindowLevelFlags = RasterPaletteWindowLevelFlags.Inside Or RasterPaletteWindowLevelFlags.Linear
		///
		///    If image.Signed Then
		///       flags = flags Or RasterPaletteWindowLevelFlags.Signed
		///    End If
		///
		///    ' initialize the fill lookup table parameters
		///    Dim startColor As RasterColor = RasterColor.FromKnownColor(RasterKnownColor.Red)
		///    Dim endColor As RasterColor = RasterColor.FromKnownColor(RasterKnownColor.Blue)
		///
		///    Dim low As Integer = 23000
		///    Dim high As Integer = 45000
		///    Dim factor As Integer = 10
		///
		///    ' fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTable(lookupTable, startColor, endColor, low, high, lowBit, highBit, minVal, maxVal, factor, flags)
		///
		///    ' now do window level on the image
		///    image.WindowLevel(lowBit, highBit, lookupTable, RasterWindowLevelMode.PaintAndProcessing)
		///
		///    ' save it back on disk
		///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 16)
		///
		///    ' Clean up
		///    image.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void WindowLevelFillLookupTableExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WindowLevel.tif");
		///
		///    // Load an image as 8 bits/pixel
		///    RasterImage image = codecs.Load(srcFileName, 8, CodecsLoadByteOrder.Rgb, 1, 1);
		///
		///    // change the image to be 16-bit grayscale
		///    GrayscaleCommand grayscaleCmd = new GrayscaleCommand(16);
		///    grayscaleCmd.Run(image);
		///
		///    // get the lookup table size
		///    int lookupTableSize = 1 &lt;&lt; (image.HighBit - image.LowBit + 1);
		///
		///    // get low/hight bits and minimum/maximum value of this grayscale image
		///    MinMaxBitsCommand minMaxBitsCmd = new MinMaxBitsCommand();
		///    minMaxBitsCmd.Run(image);
		///
		///    int lowBit = minMaxBitsCmd.MinimumBit;
		///    int highBit= minMaxBitsCmd.MaximumBit;
		///
		///    MinMaxValuesCommand minMaxValuesCmd = new MinMaxValuesCommand();
		///    minMaxValuesCmd.Run(image);
		///    int minVal = minMaxValuesCmd.MinimumValue;
		///    int maxVal = minMaxValuesCmd.MaximumValue;
		///
		///    // create the lookup table
		///    RasterColor[] lookupTable = new RasterColor[lookupTableSize];
		///
		///    RasterPaletteWindowLevelFlags flags =
		///       RasterPaletteWindowLevelFlags.Inside |
		///       RasterPaletteWindowLevelFlags.Linear;
		///
		///    if(image.Signed)
		///       flags |= RasterPaletteWindowLevelFlags.Signed;
		///
		///    // initialize the fill lookup table parameters
		///    RasterColor startColor= RasterColor.FromKnownColor(RasterKnownColor.Red);
		///    RasterColor endColor = RasterColor.FromKnownColor(RasterKnownColor.Blue);
		///
		///    int low = 23000;
		///    int high = 45000;
		///    int factor = 10;
		///
		///    // fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTable(
		///       lookupTable,
		///       startColor,
		///       endColor,
		///       low,
		///       high,
		///       lowBit,
		///       highBit,
		///       minVal,
		///       maxVal,
		///       factor,
		///       flags);
		///
		///    // now do window level on the image
		///    image.WindowLevel(
		///       lowBit,
		///       highBit,
		///       lookupTable,
		///       RasterWindowLevelMode.PaintAndProcessing);
		///
		///    // save it back on disk
		///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 16);
		///
		///    // Clean up
		///    image.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      public void WindowLevelFillLookupTableExample(RasterImage image, Stream destStream)
		/// {
		///    // image should be 8 bits/pixel
		///    RasterCodecs codecs = new RasterCodecs();
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///    // change the image to be 16-bit grayscale
		///    GrayscaleCommand grayscaleCmd = new GrayscaleCommand(16);
		///    grayscaleCmd.Run(image);
		///
		///    // get the lookup table size
		///    int lookupTableSize = 1 &lt;&lt; (image.HighBit - image.LowBit + 1);
		///
		///    // get low/hight bits and minimum/maximum value of this grayscale image
		///    MinMaxBitsCommand minMaxBitsCmd = new MinMaxBitsCommand();
		///    minMaxBitsCmd.Run(image);
		///
		///    int lowBit = minMaxBitsCmd.MinimumBit;
		///    int highBit= minMaxBitsCmd.MaximumBit;
		///
		///    MinMaxValuesCommand minMaxValuesCmd = new MinMaxValuesCommand();
		///    minMaxValuesCmd.Run(image);
		///    int minVal = minMaxValuesCmd.MinimumValue;
		///    int maxVal = minMaxValuesCmd.MaximumValue;
		///
		///    // create the lookup table
		///    RasterColor[] lookupTable = new RasterColor[lookupTableSize];
		///
		///    RasterPaletteWindowLevelFlags flags =
		///       RasterPaletteWindowLevelFlags.Inside |
		///       RasterPaletteWindowLevelFlags.Linear;
		///
		///    if(image.Signed)
		///       flags |= RasterPaletteWindowLevelFlags.Signed;
		///
		///    // initialize the fill lookup table parameters
		///    RasterColor startColor = RasterColorConverter.FromColor(Colors.Red);
		///    RasterColor endColor = RasterColorConverter.FromColor(Colors.Blue);
		///
		///    int low = 23000;
		///    int high = 45000;
		///    int factor = 10;
		///
		///    // fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTable(
		///       lookupTable,
		///       startColor,
		///       endColor,
		///       low,
		///       high,
		///       lowBit,
		///       highBit,
		///       minVal,
		///       maxVal,
		///       factor,
		///       flags);
		///
		///    // now do window level on the image
		///    image.WindowLevel(
		///       lowBit,
		///       highBit,
		///       lookupTable,
		///       RasterWindowLevelMode.PaintAndProcessing);
		///
		///    // save it back on disk
		///    codecs.Save(image, destStream, RasterImageFormat.Tif, 16);
		///
		///    // Clean up
		///    image.Dispose();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub WindowLevelFillLookupTableExample(ByVal image As RasterImage, ByVal destStream As Stream)
		///    ' image should be 8 bits/pixel
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///    ' change the image to be 16-bit grayscale
		///    Dim grayscaleCmd As GrayscaleCommand = New GrayscaleCommand(16)
		///    grayscaleCmd.Run(image)
		///
		///    ' get the lookup table size
		///    Dim lookupTableSize As Integer = 1 &lt;&lt; (image.HighBit - image.LowBit + 1)
		///
		///    ' get low/hight bits and minimum/maximum value of this grayscale image
		///    Dim minMaxBitsCmd As MinMaxBitsCommand = New MinMaxBitsCommand()
		///    minMaxBitsCmd.Run(image)
		///
		///    Dim lowBit As Integer = minMaxBitsCmd.MinimumBit
		///    Dim highBit As Integer= minMaxBitsCmd.MaximumBit
		///
		///    Dim minMaxValuesCmd As MinMaxValuesCommand = New MinMaxValuesCommand()
		///    minMaxValuesCmd.Run(image)
		///    Dim minVal As Integer = minMaxValuesCmd.MinimumValue
		///    Dim maxVal As Integer = minMaxValuesCmd.MaximumValue
		///
		///    ' create the lookup table
		///    Dim lookupTable As RasterColor() = New RasterColor(lookupTableSize - 1){}
		///
		///    Dim flags As RasterPaletteWindowLevelFlags = RasterPaletteWindowLevelFlags.Inside Or RasterPaletteWindowLevelFlags.Linear
		///
		///    If image.Signed Then
		///       flags = flags Or RasterPaletteWindowLevelFlags.Signed
		///    End If
		///
		///    ' initialize the fill lookup table parameters
		///    Dim startColor As RasterColor = RasterColorConverter.FromColor(Colors.Red)
		///    Dim endColor As RasterColor = RasterColorConverter.FromColor(Colors.Blue)
		///
		///    Dim low As Integer = 23000
		///    Dim high As Integer = 45000
		///    Dim factor As Integer = 10
		///
		///    ' fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTable(lookupTable, startColor, endColor, low, high, lowBit, highBit, minVal, maxVal, factor, flags)
		///
		///    ' now do window level on the image
		///    image.WindowLevel(lowBit, highBit, lookupTable, RasterWindowLevelMode.PaintAndProcessing)
		///
		///    ' save it back on disk
		///    codecs.Save(image, destStream, RasterImageFormat.Tif, 16)
		///
		///    ' Clean up
		///    image.Dispose()
		/// End Sub</code>
		/// </example>
		// Token: 0x0600097D RID: 2429 RVA: 0x00014A24 File Offset: 0x00013E24
		public unsafe static void WindowLevelFillLookupTable(RasterColor[] lookupTable, RasterColor startColor, RasterColor endColor, int low, int high, int lowBit, int highBit, int minValue, int maxValue, int factor, RasterPaletteWindowLevelFlags flags)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(lookupTable).ToPointer();
			try
			{
				int num;
				if (lookupTable != null)
				{
					num = lookupTable.Length;
				}
				else
				{
					num = 0;
				}
				RasterException.CheckErrorCode(<Module>.L_WindowLevelFillLUT(ptr, (uint)num, startColor.ColorRef, endColor.ColorRef, low, high, (uint)lowBit, (uint)highBit, minValue, maxValue, factor, (uint)flags));
				if (lookupTable != null)
				{
					IntPtr src = new IntPtr((void*)ptr);
					RasterColor.Convert(src, lookupTable, lookupTable.Length);
				}
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 62, (char*)(&<Module>.??_C@_1DG@EHBPHLLH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAP?$AAa?$AAl?$AAe?$AAt?$AAt?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete[]((void*)ptr);
				}
			}
		}

		/// <summary>Fills the user-allocated 16-bit LUT with values ranging between the <paramref name="startColor" /> and <paramref name="endColor" />
		///       colors according to the selected LUT type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <param name="lookupTable">
		///       Pointer to an array to be updated with the 16-bit RGB quad (i.e. lookup table).
		///       </param>
		/// <param name="startColor">Starting color value for the gradient.</param>
		/// <param name="endColor">Ending color value for the gradient.</param>
		/// <param name="low">The low value of the window width, in pixels.</param>
		/// <param name="high">The high value for the window width, in pixels.</param>
		/// <param name="lowBit">
		///   <para>Value indicating the low bit used for leveling.</para>
		///       This is normally 0 and should be less than the <paramref name="highBit" />.
		///       </param>
		/// <param name="highBit">
		///   <para>Value indicating the high bit used for leveling.</para>
		///       This should be greater than or equal to <paramref name="lowBit" /> and less than 11 for 12-bit grayscale or 15 for 16-bit grayscale.
		///       </param>
		/// <param name="minValue">The image minimum value. This value can be obtained using <see cref="T:Leadtools.ImageProcessing.Core.MinMaxValuesCommand" />.</param>
		/// <param name="maxValue">The image maximum value. This value can be obtained using <see cref="T:Leadtools.ImageProcessing.Core.MinMaxValuesCommand" />.</param>
		/// <param name="factor">
		///   <para>Value that indicates the factor to be applied in the method operation specified in the <paramref name="flags" /> parameter.</para>
		///   <para>This parameter is used only if <paramref name="flags" /> is <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Exponential</see>, 
		///       <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Logarithmic</see> or <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Sigmoid</see>.</para>
		///   <para>If <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Exponential</see> or <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Sigmoid</see> is specified,
		///       its value can be any integer (+/-). If <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Logarithmic</see> is specified, its value should 
		///       be <c>&gt;&gt;= 0</c>. If <paramref name="factor" /> = 0, the lookup table will be filled linearly.</para>
		/// </param>
		/// <param name="flags">Flags that indicate how the range is used to fill and the type of the lookup table and whether it contains
		///       signed or unsigned data.</param>
		/// <remarks>
		///   <para>This method is available in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Medical Toolkits</see>.</para>
		///   <para>Use this method to fill in the lookup table, used in <see cref="M:Leadtools.RasterImage.WindowLevelExt(System.Int32,System.Int32,Leadtools.RasterColor16[],Leadtools.RasterWindowLevelMode)">RasterImage.WindowLevelExtCommand</see>,
		///       according to the lookup table type flag.</para>
		///   <para>The lookup table will be filled as follows:</para>
		///   <para>
		///     <table>
		///       <tr>
		///         <th>Inside/Outside</th>
		///         <th>MinValue-Low</th>
		///         <th>Low-High</th>
		///         <th>High-MaxValue</th>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Inside</see>
		///         </td>
		///         <td>solid black (0,0,0)</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>solid white (255,255,255)</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Outside</see>
		///         </td>
		///         <td>solid color (<paramref name="startColor" />)</td>
		///         <td>grayscale values from solid black (0,0,0) to solid white (255, 255, 255)</td>
		///         <td>solid color (<paramref name="endColor" />)</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Inside</see> | <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.DicomStyle</see></td>
		///         <td>None</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>None</td>
		///       </tr>
		///       <tr>
		///         <td>
		///           <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.Outside</see> | <see cref="T:Leadtools.RasterPaletteWindowLevelFlags">RasterPaletteWindowLevelFlags.DicomStyle</see></td>
		///         <td>solid color (<paramref name="startColor" />)</td>
		///         <td>color gradient ranging from <paramref name="startColor" /> to <paramref name="endColor" /></td>
		///         <td>solid color (<paramref name="endColor" />)</td>
		///       </tr>
		///     </table>
		///   </para>
		///   <para>To fill an 8-bit lookup table use <see cref="M:Leadtools.RasterPalette.WindowLevelFillLookupTable(Leadtools.RasterColor[],Leadtools.RasterColor,Leadtools.RasterColor,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterPaletteWindowLevelFlags)" />.</para>
		///   <para>Only TIFF and DICOM file formats are capable of saving images that have been window-leveled.</para>
		///   <para>Images can be window-leveled by calling <see cref="M:Leadtools.RasterImage.WindowLevel(System.Int32,System.Int32,Leadtools.RasterColor[],Leadtools.RasterWindowLevelMode)">RasterImage.WindowLevel</see> and specifying
		///       <see cref="T:Leadtools.RasterWindowLevelMode">RasterWindowLevelMode.PaintAndProcessing</see> for the <paramref name="flags" /> parameter,
		///       by using the <see cref="M:Leadtools.RasterImage.WindowLevelExt(System.Int32,System.Int32,Leadtools.RasterColor16[],Leadtools.RasterWindowLevelMode)" /> or by loading an image from a file format that supports Window Leveling.</para>
		///   <para>If a window-leveled image is saved as any other file format, the image data will be converted before being saved. For more 
		///       information, refer to <see cref="T:Leadtools.Topics.SavingWindowLeveledBitmaps">Saving Window-Leveled Images</see>.</para>
		///   <para>LEADTOOLS supports two types of LUTs for 10-16-bit grayscale images (8-bit LUT and 16-bit LUT). 
		///       Typical grayscale image display and processing is done using an 8-bit LUT.  But, you can also use a 16-bit LUT, which offers more precision. 
		///       Some special video cards and monitors also support display of grayscale images using a 16-bit LUT.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.GrayScaleImages">Grayscale Images</see>.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub WindowLevelFillLookupTableExampleExt()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WindowLevel.tif")
		///
		///    ' Load an image as 16-bit grayscale
		///    Dim image As RasterImage = codecs.Load(srcFileName, 16, CodecsLoadByteOrder.Gray, 1, 1)
		///
		///    ' get the lookup table size
		///    Dim lookupTableSize As Integer = 1 &lt;&lt; (image.HighBit - image.LowBit + 1)
		///
		///    ' get low/hight bits and minimum/maximum value of this grayscale image
		///    Dim minMaxBitsCmd As MinMaxBitsCommand = New MinMaxBitsCommand()
		///    minMaxBitsCmd.Run(image)
		///
		///    Dim lowBit As Integer = minMaxBitsCmd.MinimumBit
		///    Dim highBit As Integer = minMaxBitsCmd.MaximumBit
		///
		///    Dim minMaxValuesCmd As MinMaxValuesCommand = New MinMaxValuesCommand()
		///    minMaxValuesCmd.Run(image)
		///    Dim minVal As Integer = minMaxValuesCmd.MinimumValue
		///    Dim maxVal As Integer = minMaxValuesCmd.MaximumValue
		///
		///    ' create the lookup table
		///    Dim lookupTable As RasterColor16() = New RasterColor16(lookupTableSize - 1) {}
		///
		///    Dim flags As RasterPaletteWindowLevelFlags = RasterPaletteWindowLevelFlags.Inside Or RasterPaletteWindowLevelFlags.Linear
		///
		///    If image.Signed Then
		///       flags = flags Or RasterPaletteWindowLevelFlags.Signed
		///    End If
		///
		///    ' initialize the fill lookup table parameters
		///    Dim startColor As RasterColor16 = New RasterColor16(RasterColor16.MaximumComponent, 0, 0) ' Red
		///    Dim endColor As RasterColor16 = New RasterColor16(0, 0, RasterColor16.MaximumComponent) ' Blue
		///
		///    Dim low As Integer = 23000
		///    Dim high As Integer = 45000
		///    Dim factor As Integer = 10
		///
		///    ' fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTableExt(lookupTable, startColor, endColor, low, high, lowBit, highBit, minVal, maxVal, factor, flags)
		///
		///    ' now do window level on the image
		///    image.WindowLevelExt(lowBit, highBit, lookupTable, RasterWindowLevelMode.PaintAndProcessing)
		///
		///    ' save it back on disk
		///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 16)
		///
		///    ' Clean up
		///    image.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void WindowLevelFillLookupTableExtExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir,"Image1_WindowLevel.tif");
		///
		///    // Load an image as 16 bit grayscale
		///    RasterImage image = codecs.Load(srcFileName, 16, CodecsLoadByteOrder.Gray, 1, 1);
		///
		///    // get the lookup table size
		///    int lookupTableSize = 1 &lt;&lt; (image.HighBit - image.LowBit + 1);
		///
		///    // get low/hight bits and minimum/maximum value of this grayscale image
		///    MinMaxBitsCommand minMaxBitsCmd = new MinMaxBitsCommand();
		///    minMaxBitsCmd.Run(image);
		///
		///    int lowBit = minMaxBitsCmd.MinimumBit;
		///    int highBit= minMaxBitsCmd.MaximumBit;
		///
		///    MinMaxValuesCommand minMaxValuesCmd = new MinMaxValuesCommand();
		///    minMaxValuesCmd.Run(image);
		///    int minVal = minMaxValuesCmd.MinimumValue;
		///    int maxVal = minMaxValuesCmd.MaximumValue;
		///
		///    // create the lookup table
		///    RasterColor16[] lookupTable = new RasterColor16[lookupTableSize];
		///
		///    RasterPaletteWindowLevelFlags flags =
		///       RasterPaletteWindowLevelFlags.Inside |
		///       RasterPaletteWindowLevelFlags.Linear;
		///
		///    if(image.Signed)
		///       flags |= RasterPaletteWindowLevelFlags.Signed;
		///
		///    // initialize the fill lookup table parameters
		///    RasterColor16 startColor = new RasterColor16(RasterColor16.MaximumComponent, 0, 0); // red
		///    RasterColor16 endColor = new RasterColor16(0, 0, RasterColor16.MaximumComponent); // blue
		///
		///    int low = 23000;
		///    int high = 45000;
		///    int factor = 10;
		///
		///    // fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTableExt(
		///       lookupTable,
		///       startColor,
		///       endColor,
		///       low,
		///       high,
		///       lowBit,
		///       highBit,
		///       minVal,
		///       maxVal,
		///       factor,
		///       flags);
		///
		///    // now do window level on the image
		///    image.WindowLevelExt(
		///       lowBit,
		///       highBit,
		///       lookupTable,
		///       RasterWindowLevelMode.PaintAndProcessing);
		///
		///    // save it back on disk
		///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 16);
		///
		///    // Clean up
		///    image.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      public void WindowLevelFillLookupTableExtExample(RasterImage image, Stream destStream)
		/// {
		///    // image should be 16 bit grayscale
		///    RasterCodecs codecs = new RasterCodecs();
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///    // get the lookup table size
		///    int lookupTableSize = 1 &lt;&lt; (image.HighBit - image.LowBit + 1);
		///
		///    // get low/hight bits and minimum/maximum value of this grayscale image
		///    MinMaxBitsCommand minMaxBitsCmd = new MinMaxBitsCommand();
		///    minMaxBitsCmd.Run(image);
		///
		///    int lowBit = minMaxBitsCmd.MinimumBit;
		///    int highBit= minMaxBitsCmd.MaximumBit;
		///
		///    MinMaxValuesCommand minMaxValuesCmd = new MinMaxValuesCommand();
		///    minMaxValuesCmd.Run(image);
		///    int minVal = minMaxValuesCmd.MinimumValue;
		///    int maxVal = minMaxValuesCmd.MaximumValue;
		///
		///    // create the lookup table
		///    RasterColor16[] lookupTable = new RasterColor16[lookupTableSize];
		///
		///    RasterPaletteWindowLevelFlags flags =
		///       RasterPaletteWindowLevelFlags.Inside |
		///       RasterPaletteWindowLevelFlags.Linear;
		///
		///    if(image.Signed)
		///       flags |= RasterPaletteWindowLevelFlags.Signed;
		///
		///    // initialize the fill lookup table parameters
		///    RasterColor16 startColor = new RasterColor16(RasterColor16.MaximumComponent, 0, 0); // red
		///    RasterColor16 endColor = new RasterColor16(0, 0, RasterColor16.MaximumComponent); // blue
		///
		///    int low = 23000;
		///    int high = 45000;
		///    int factor = 10;
		///
		///    // fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTableExt(
		///       lookupTable,
		///       startColor,
		///       endColor,
		///       low,
		///       high,
		///       lowBit,
		///       highBit,
		///       minVal,
		///       maxVal,
		///       factor,
		///       flags);
		///
		///    // now do window level on the image
		///    image.WindowLevelExt(
		///       lowBit,
		///       highBit,
		///       lookupTable,
		///       RasterWindowLevelMode.PaintAndProcessing);
		///
		///    // save it back on disk
		///    codecs.Save(image, destStream, RasterImageFormat.Tif, 16);
		///
		///    // Clean up
		///    image.Dispose();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub WindowLevelFillLookupTableExtExample(ByVal image As RasterImage, ByVal destStream As Stream)
		///    ' image should be 16 bit grayscale
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///    ' get the lookup table size
		///    Dim lookupTableSize As Integer = 1 &lt;&lt; (image.HighBit - image.LowBit + 1)
		///
		///    ' get low/hight bits and minimum/maximum value of this grayscale image
		///    Dim minMaxBitsCmd As MinMaxBitsCommand = New MinMaxBitsCommand()
		///    minMaxBitsCmd.Run(image)
		///
		///    Dim lowBit As Integer = minMaxBitsCmd.MinimumBit
		///    Dim highBit As Integer= minMaxBitsCmd.MaximumBit
		///
		///    Dim minMaxValuesCmd As MinMaxValuesCommand = New MinMaxValuesCommand()
		///    minMaxValuesCmd.Run(image)
		///    Dim minVal As Integer = minMaxValuesCmd.MinimumValue
		///    Dim maxVal As Integer = minMaxValuesCmd.MaximumValue
		///
		///    ' create the lookup table
		///    Dim lookupTable As RasterColor16() = New RasterColor16(lookupTableSize - 1){}
		///
		///    Dim flags As RasterPaletteWindowLevelFlags = RasterPaletteWindowLevelFlags.Inside Or RasterPaletteWindowLevelFlags.Linear
		///
		///    If image.Signed Then
		///       flags = flags Or RasterPaletteWindowLevelFlags.Signed
		///    End If
		///
		///    ' initialize the fill lookup table parameters
		///    Dim startColor As RasterColor16 = New RasterColor16(RasterColor16.MaximumComponent, 0, 0) ' red
		///    Dim endColor As RasterColor16 = New RasterColor16(0, 0, RasterColor16.MaximumComponent) ' blue
		///
		///    Dim low As Integer = 23000
		///    Dim high As Integer = 45000
		///    Dim factor As Integer = 10
		///
		///    ' fill the lookup table
		///    RasterPalette.WindowLevelFillLookupTableExt(lookupTable, startColor, endColor, low, high, lowBit, highBit, minVal, maxVal, factor, flags)
		///
		///    ' now do window level on the image
		///    image.WindowLevelExt(lowBit, highBit, lookupTable, RasterWindowLevelMode.PaintAndProcessing)
		///
		///    ' save it back on disk
		///    codecs.Save(image, destStream, RasterImageFormat.Tif, 16)
		///
		///    ' Clean up
		///    image.Dispose()
		/// End Sub</code>
		/// </example>
		// Token: 0x0600097E RID: 2430 RVA: 0x00014AC0 File Offset: 0x00013EC0
		public unsafe static void WindowLevelFillLookupTableExt(RasterColor16[] lookupTable, RasterColor16 startColor, RasterColor16 endColor, int low, int high, int lowBit, int highBit, int minValue, int maxValue, int factor, RasterPaletteWindowLevelFlags flags)
		{
			tagL_RGBQUAD16* ptr = (tagL_RGBQUAD16*)RasterColor16.Convert(lookupTable).ToPointer();
			try
			{
				int num;
				if (lookupTable != null)
				{
					num = lookupTable.Length;
				}
				else
				{
					num = 0;
				}
				tagL_RGBQUAD16 tagL_RGBQUAD;
				tagL_RGBQUAD16 tagL_RGBQUAD2;
				RasterException.CheckErrorCode(<Module>.L_WindowLevelFillLUTExt(ptr, (uint)num, *startColor.ToRgbQuad16(&tagL_RGBQUAD), *endColor.ToRgbQuad16(&tagL_RGBQUAD2), low, high, (uint)lowBit, (uint)highBit, minValue, maxValue, factor, (uint)flags));
				if (lookupTable != null)
				{
					IntPtr src = new IntPtr((void*)ptr);
					RasterColor16.Convert(src, lookupTable, lookupTable.Length);
				}
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 93, (char*)(&<Module>.??_C@_1DG@EHBPHLLH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAP?$AAa?$AAl?$AAe?$AAt?$AAt?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete[]((void*)ptr);
				}
			}
		}
	}
}
