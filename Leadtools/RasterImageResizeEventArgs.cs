using System;
using System.Runtime.InteropServices;

namespace Leadtools
{
	/// <summary>Provides data for the <see cref="E:Leadtools.RasterImageResize.Resize" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
	// Token: 0x0200029B RID: 667
	public class RasterImageResizeEventArgs : EventArgs
	{
		// Token: 0x0600095C RID: 2396 RVA: 0x000143E8 File Offset: 0x000137E8
		internal RasterImageResizeEventArgs(RasterImage image, int row, int column, IntPtr buffer, long bytes)
		{
			this.a = image;
			this.a = row;
			this.b = column;
			this.a = buffer;
			this.a = bytes;
			this.a = false;
			this.a = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterImageResizeEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x0600095D RID: 2397 RVA: 0x00003E30 File Offset: 0x00003230
		public RasterImageResizeEventArgs()
		{
		}

		/// <summary>Gets a reference to the image being resized. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterImage" /> being resized.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x00013DF4 File Offset: 0x000131F4
		public RasterImage Image
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the number of the resized row. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of the resized row. The first row is 0, and the last row is 1 less than the image <see cref="P:Leadtools.RasterImage.Height" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00013E08 File Offset: 0x00013208
		public int Row
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the column offset within the row being resized. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The column offset within the row being resized. The first column offset is 0, and the last column offset is 1 less than the image <see cref="P:Leadtools.RasterImage.Width" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x00013E1C File Offset: 0x0001321C
		public int Column
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>Gets the unmanaged buffer that holds the resized row. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The unmanaged buffer that holds the resized row.</value>
		/// <remarks>
		///   <para>Use <see cref="P:Leadtools.RasterImageResizeEventArgs.BufferArray" /> to get the buffer as a managed array.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00013E30 File Offset: 0x00013230
		public IntPtr Buffer
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the number of bytes in the resized row buffer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of bytes in the resized row buffer.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x00013E48 File Offset: 0x00013248
		public long Bytes
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the managed buffer that holds the resized row. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The managed buffer that holds the resized row.</value>
		/// <remarks>
		///   <para>Use <see cref="P:Leadtools.RasterImageResizeEventArgs.Buffer" /> to get the buffer as an managed pointer.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00014430 File Offset: 0x00013830
		public byte[] BufferArray
		{
			get
			{
				if (this.a == null && this.a != IntPtr.Zero)
				{
					long num = this.a;
					if (num > 0L)
					{
						int num2 = (int)num;
						byte[] destination = new byte[num2];
						this.a = destination;
						Marshal.Copy(this.a, destination, 0, num2);
					}
				}
				return this.a;
			}
		}

		/// <summary>Gets or sets a value indicating whether to abort the resize operation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the resize operation, false to continue.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00013E5C File Offset: 0x0001325C
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x00013E70 File Offset: 0x00013270
		public bool Cancel
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000AA7 RID: 2727
		private RasterImage a;

		// Token: 0x04000AA8 RID: 2728
		private int a;

		// Token: 0x04000AA9 RID: 2729
		private int b;

		// Token: 0x04000AAA RID: 2730
		private IntPtr a;

		// Token: 0x04000AAB RID: 2731
		private long a;

		// Token: 0x04000AAC RID: 2732
		private byte[] a;

		// Token: 0x04000AAD RID: 2733
		private bool a;
	}
}
