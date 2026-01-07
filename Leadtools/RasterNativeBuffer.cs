using System;

namespace Leadtools
{
	/// <summary>Holds a native (unmanaged) pointer and its length. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020002A1 RID: 673
	public struct RasterNativeBuffer
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x000144E8 File Offset: 0x000138E8
		internal RasterNativeBuffer(IntPtr data, long length)
		{
			this._data = data;
			this._length = length;
		}

		/// <summary>Gets an empty <see cref="T:Leadtools.RasterNativeBuffer" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterNativeBuffer" /> object that has all the members reset to their default values.</value>
		/// <remarks>
		///       The <see cref="T:Leadtools.RasterNativeBuffer" /> object returned from this property will have the <see cref="P:Leadtools.RasterNativeBuffer.Data" /> property set to IntPtr.Zero and
		///       the <see cref="P:Leadtools.RasterNativeBuffer.Length" /> property set to 0.
		///       </remarks>
		/// <noexample />
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x00014504 File Offset: 0x00013904
		public static RasterNativeBuffer Empty
		{
			get
			{
				IntPtr zero = IntPtr.Zero;
				RasterNativeBuffer result;
				result._data = zero;
				result._length = 0L;
				return result;
			}
		}

		/// <summary>Gets or sets the native (unmanaged) data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.IntPtr" /> that represents the native (unmanaged) data.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00014494 File Offset: 0x00013894
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x000144AC File Offset: 0x000138AC
		public IntPtr Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		/// <summary>Gets or sets the native (unmanage) data length (size in bytes). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.Int64" /> value that represents the native (unmanaged) data length (size in bytes).</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000144C0 File Offset: 0x000138C0
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x000144D4 File Offset: 0x000138D4
		public long Length
		{
			get
			{
				return this._length;
			}
			set
			{
				this._length = value;
			}
		}

		/// <summary>Copies data from this <see cref="T:Leadtools.RasterNativeBuffer" /> object to a byte array. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="offset">Offset into this <see cref="T:Leadtools.RasterNativeBuffer" /> data at which copying begins.</param>
		/// <param name="buffer">The buffer that receives the data.</param>
		/// <param name="bufferOffset">Offset into <paramref name="buffer" /> at which storing begins.</param>
		/// <param name="bytes">Number of bytes to copy.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000979 RID: 2425 RVA: 0x0001452C File Offset: 0x0001392C
		public unsafe void GetData(long offset, byte[] buffer, int bufferOffset, int bytes)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = (byte*)((byte*)this._data.ToPointer() + offset);
			<Module>.L_MemoryCopy((void*)(ref byte& + (byte*)((long)bufferOffset)), (void*)ptr, (ulong)((long)bytes));
		}

		/// <summary>Copies data from a byte array into this <see cref="T:Leadtools.RasterNativeBuffer" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="offset">Offset into this <see cref="T:Leadtools.RasterNativeBuffer" /> data at which storing begins.</param>
		/// <param name="buffer">The buffer that contains the data to copy.</param>
		/// <param name="bufferOffset">Offset into <paramref name="buffer" /> at which copying begins.</param>
		/// <param name="bytes">Number of bytes to store.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600097A RID: 2426 RVA: 0x00014564 File Offset: 0x00013964
		public unsafe void SetData(long offset, byte[] buffer, int bufferOffset, int bytes)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			byte* ptr = ref byte& / sizeof(byte) + bufferOffset;
			<Module>.L_MemoryCopy((void*)((byte*)this._data.ToPointer() + offset), (void*)ptr, (ulong)((long)bytes));
		}

		// Token: 0x04000AB6 RID: 2742
		internal IntPtr _data;

		// Token: 0x04000AB7 RID: 2743
		internal long _length;
	}
}
