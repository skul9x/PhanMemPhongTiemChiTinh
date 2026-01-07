using System;

namespace Leadtools
{
	/// <summary>Provides support for working with compressed image data buffers. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.SetRowColumnCompressed(System.Byte[],System.UInt16[],System.Int32,System.Int32,System.Int32,System.Int32)" />.</example>
	// Token: 0x020002A5 RID: 677
	public static class RasterRleCompressor
	{
		/// <summary>Performs buffer-to-buffer RLE compression of unmanaged 1-bit image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="runBuffer">The output buffer, which will be filled with 1-bit compressed image data.</param>
		/// <param name="buffer">The unmanaged input buffer, which contains the 1-bit image data to be compressed.</param>
		/// <param name="column">Column offset within the row to be processed. The method skips this many pixels before it begins processing.</param>
		/// <param name="width">The number of pixels to process.</param>
		/// <remarks>
		///   <para>Use this method to process all or part of a single line of image data. This method is available in the
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Toolkits</see>.</para>
		///   <para>This function is useful for working with 1-bit images that are loaded in their compressed formats for faster loading and display.
		///       For more information, refer to <see cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.SetRowColumnCompressed(System.Byte[],System.UInt16[],System.Int32,System.Int32,System.Int32,System.Int32)" />.</example>
		// Token: 0x0600097F RID: 2431 RVA: 0x00014C6C File Offset: 0x0001406C
		[CLSCompliant(false)]
		public unsafe static void CompressRow(ushort[] runBuffer, IntPtr buffer, int column, int width)
		{
			byte* ptr = (byte*)buffer.ToPointer();
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_CompressRow(ref uint16&, ptr, column, width);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00014C28 File Offset: 0x00014028
		[CLSCompliant(false)]
		public unsafe static void CompressRow(ushort[] runBuffer, byte[] buffer, long bufferOffset, int column, int width)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = ref byte& + bufferOffset;
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_CompressRow(ref uint16&, ptr, column, width);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00014B68 File Offset: 0x00013F68
		private unsafe static void d(ushort[] A_0, byte* A_1, int A_2, int A_3)
		{
			ref ushort uint16& = (A_0 == null) ? 0L : ref A_0[0];
			int num = <Module>.L_CompressRow(ref uint16&, A_1, A_2, A_3);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		/// <summary>Performs buffer-to-buffer RLE compression of unmanaged 1-bit image data <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="runBuffer">The output buffer, which will be filled with 1-bit compressed image data.</param>
		/// <param name="buffer">The unmanaged input buffer, which contains the 1-bit image data to be compressed.</param>
		/// <param name="width">The number of pixels to process.</param>
		/// <param name="rows">The number of rows to process.</param>
		/// <remarks>
		///       .<para>Use this method to process multiple lines of image data. This method is available in the
		///        <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Toolkits</see>.</para><para>This function is useful for working with 1-bit images that are loaded in their compressed formats for faster loading and display.
		///        For more information, refer to <see cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</see>.</para></remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.GetRowCompressed(System.Byte[],System.UInt16[],System.Int32,System.Int32,System.Int32)" />.</example>
		// Token: 0x06000982 RID: 2434 RVA: 0x00014CE8 File Offset: 0x000140E8
		[CLSCompliant(false)]
		public unsafe static void CompressRows(ushort[] runBuffer, IntPtr buffer, int width, int rows)
		{
			byte* ptr = (byte*)buffer.ToPointer();
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_CompressRows(ref uint16&, ptr, (uint)width, (uint)rows);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00014CA4 File Offset: 0x000140A4
		[CLSCompliant(false)]
		public unsafe static void CompressRows(ushort[] runBuffer, byte[] buffer, long bufferOffset, int width, int rows)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = ref byte& + bufferOffset;
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_CompressRows(ref uint16&, ptr, (uint)width, (uint)rows);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00014B98 File Offset: 0x00013F98
		private unsafe static void c(ushort[] A_0, byte* A_1, int A_2, int A_3)
		{
			ref ushort uint16& = (A_0 == null) ? 0L : ref A_0[0];
			int num = <Module>.L_CompressRows(ref uint16&, A_1, (uint)A_2, (uint)A_3);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		/// <summary>Performs buffer-to-buffer RLE decompression of unmanaged 1-bit image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="runBuffer">The input buffer containing 1-bit compressed image data.</param>
		/// <param name="buffer">The unmanaged output buffer, which is to be filled with 1-bit image data.</param>
		/// <param name="column">Column offset within the row to be processed. The method skips this many pixels before it begins processing.</param>
		/// <param name="width">The number of pixels to process.</param>
		/// <remarks>
		///   <para>Use this method to process all or part of a single line of image data. This method is available in the
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Toolkits</see>.</para>
		///   <para>This function is useful for working with 1-bit images that are loaded in their compressed formats for faster loading and display.
		///       For more information, refer to <see cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.SetRowColumnCompressed(System.Byte[],System.UInt16[],System.Int32,System.Int32,System.Int32,System.Int32)" />.</example>
		// Token: 0x06000985 RID: 2437 RVA: 0x00014D64 File Offset: 0x00014164
		[CLSCompliant(false)]
		public unsafe static void ExpandRow(ushort[] runBuffer, IntPtr buffer, int column, int width)
		{
			byte* ptr = (byte*)buffer.ToPointer();
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_ExpandRow(ref uint16&, ptr, (uint)column, width);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00014D20 File Offset: 0x00014120
		[CLSCompliant(false)]
		public unsafe static void ExpandRow(ushort[] runBuffer, byte[] buffer, long bufferOffset, int column, int width)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = ref byte& + bufferOffset;
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_ExpandRow(ref uint16&, ptr, (uint)column, width);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00014BC8 File Offset: 0x00013FC8
		private unsafe static void b(ushort[] A_0, byte* A_1, int A_2, int A_3)
		{
			ref ushort uint16& = (A_0 == null) ? 0L : ref A_0[0];
			int num = <Module>.L_ExpandRow(ref uint16&, A_1, (uint)A_2, A_3);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		/// <summary>Performs buffer-to-buffer RLE decompression of unmanaged 1-bit image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="runBuffer">The input buffer containing 1-bit compressed image data.</param>
		/// <param name="buffer">The unmanaged output buffer, which is to be filled with 1-bit image data.</param>
		/// <param name="width">The number of pixels in each row.</param>
		/// <param name="rows">The number of rows to process.</param>
		/// <remarks>
		///   <para>Use this method to process multiple lines of image data. This method is available in the
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Toolkits</see>.</para>
		///   <para>This function is useful for working with 1-bit images that are loaded in their compressed formats for faster loading and display.
		///       For more information, refer to <see cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.GetRowCompressed(System.Byte[],System.UInt16[],System.Int32,System.Int32,System.Int32)" />.</example>
		// Token: 0x06000988 RID: 2440 RVA: 0x00014DE0 File Offset: 0x000141E0
		[CLSCompliant(false)]
		public unsafe static void ExpandRows(ushort[] runBuffer, IntPtr buffer, int width, int rows)
		{
			byte* ptr = (byte*)buffer.ToPointer();
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_ExpandRows(ref uint16&, ptr, (uint)width, (uint)rows);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00014D9C File Offset: 0x0001419C
		[CLSCompliant(false)]
		public unsafe static void ExpandRows(ushort[] runBuffer, byte[] buffer, long bufferOffset, int width, int rows)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = ref byte& + bufferOffset;
			ref ushort uint16& = (runBuffer == null) ? 0L : ref runBuffer[0];
			int num = <Module>.L_ExpandRows(ref uint16&, ptr, (uint)width, (uint)rows);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00014BF8 File Offset: 0x00013FF8
		private unsafe static void a(ushort[] A_0, byte* A_1, int A_2, int A_3)
		{
			ref ushort uint16& = (A_0 == null) ? 0L : ref A_0[0];
			int num = <Module>.L_ExpandRows(ref uint16&, A_1, (uint)A_2, (uint)A_3);
			if (num < 1)
			{
				RasterException.CheckErrorCode(num);
			}
		}
	}
}
