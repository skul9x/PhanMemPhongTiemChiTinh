using System;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Exif extension information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
	// Token: 0x020001EC RID: 492
	public class CodecsExtensionList : IDisposable
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x00004330 File Offset: 0x00003730
		internal unsafe CodecsExtensionList(IntPtr value)
		{
			this._extensionList = (_EXTENSIONLIST*)value.ToPointer();
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00004350 File Offset: 0x00003750
		private unsafe void ~CodecsExtensionList()
		{
			_EXTENSIONLIST* extensionList = this._extensionList;
			if (extensionList != null)
			{
				<Module>.L_FreeExtensions(extensionList);
				this._extensionList = null;
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00004350 File Offset: 0x00003750
		private unsafe void !CodecsExtensionList()
		{
			_EXTENSIONLIST* extensionList = this._extensionList;
			if (extensionList != null)
			{
				<Module>.L_FreeExtensions(extensionList);
				this._extensionList = null;
			}
		}

		/// <summary>Flags that indicate the type of data contained in the extensions. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The extension list flags.</value>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00004200 File Offset: 0x00003600
		public unsafe CodecsExtensionListFlags Flags
		{
			get
			{
				return (CodecsExtensionListFlags)(*(int*)(this._extensionList + 4L / (long)sizeof(_EXTENSIONLIST)));
			}
		}

		/// <summary>Gets an array of objects containing the extension data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>The array of <see cref="T:Leadtools.Codecs.CodecsExtension" /> objects containing the extension data.</returns>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x0600044F RID: 1103 RVA: 0x00004378 File Offset: 0x00003778
		public unsafe CodecsExtension[] GetExtensions()
		{
			_EXTENSIONLIST* extensionList = this._extensionList;
			uint num = (uint)(*(int*)(extensionList + 8L / (long)sizeof(_EXTENSIONLIST)));
			if (num > 0U)
			{
				CodecsExtension[] array = new CodecsExtension[num];
				uint num2 = 0U;
				if (0U < num)
				{
					do
					{
						IntPtr value = new IntPtr((void*)(extensionList + (ulong)num2 * 33UL / (ulong)sizeof(_EXTENSIONLIST) + 12L / (long)sizeof(_EXTENSIONLIST)));
						array[(int)num2].FromUnmanaged(value);
						num2 += 1U;
						extensionList = this._extensionList;
					}
					while (num2 < (uint)(*(int*)(extensionList + 8L / (long)sizeof(_EXTENSIONLIST))));
				}
				return array;
			}
			return null;
		}

		/// <summary>Creates a stamp image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>The stamp image created by this method.</returns>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x06000450 RID: 1104 RVA: 0x000043E0 File Offset: 0x000037E0
		public unsafe RasterImage CreateStamp()
		{
			_BITMAPHANDLE bitmaphandle;
			LtSystemExports.L_MemorySet((void*)(&bitmaphandle), 0, 284UL);
			RasterException.CheckErrorCode(<Module>.L_LoadExtensionStamp(this._extensionList, &bitmaphandle, 284U));
			IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
			return RasterImage.CreateFromBitmapHandle(bitmapHandle);
		}

		/// <summary>Gets the embedded audio data from the specified extension list. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="stream">Index of the audio stream to retrieve. The extensions may have more than one audio stream. This index
		///       is 0-based. Therefore, the first stream is stream 0, the second stream is stream 1, etc. To retrieve all the audio streams,
		///       retrieve the streams one by one until an empty <see cref="T:Leadtools.RasterNativeBuffer" /> is returned (empty
		///       <see cref="T:Leadtools.RasterNativeBuffer" /> will have a <see cref="P:Leadtools.RasterNativeBuffer.Data">RasterNativeBuffer.Data</see> set to
		///       IntPtr.Zero and <see cref="P:Leadtools.RasterNativeBuffer.Length">RasterNativeBuffer.Length</see> set to 0.</param>
		/// <returns>A <see cref="T:Leadtools.RasterNativeBuffer" /> object containing the audio data.</returns>
		/// <remarks>
		///   <para>The audio data is stored inside extensions in the WAVE format.</para>
		///   <para>The audio data can be played directly from memory, or the data can be written to a disk file and played from the
		///       disk. When writing the audio data to a disk file, give the file a .WAV extension.</para>
		///   <para>The audio data pointer returned is freed automatically when this <see cref="T:Leadtools.Codecs.CodecsExtensionList" /> object is disposed.
		///       so do not try to free this memory.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x06000451 RID: 1105 RVA: 0x00004424 File Offset: 0x00003824
		public unsafe RasterNativeBuffer GetAudioData(int stream)
		{
			byte* value = null;
			ulong length = 0UL;
			int num = <Module>.L_GetExtensionAudio(this._extensionList, stream, &value, &length);
			if (num == -802)
			{
				return RasterNativeBuffer.Empty;
			}
			RasterException.CheckErrorCode(num);
			IntPtr data = new IntPtr((void*)value);
			RasterNativeBuffer result = new RasterNativeBuffer(data, (long)length);
			return result;
		}

		/// <summary>Releases all the resources used by this <see cref="T:Leadtools.Codecs.CodecsExtensionList" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x06000452 RID: 1106 RVA: 0x00004238 File Offset: 0x00003638
		protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				_EXTENSIONLIST* extensionList = this._extensionList;
				if (extensionList != null)
				{
					<Module>.L_FreeExtensions(extensionList);
					this._extensionList = null;
				}
			}
			else
			{
				try
				{
					this.!CodecsExtensionList();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		/// <summary>Releases all resources used by this <see cref="T:Leadtools.Codecs.CodecsExtensionList" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x06000453 RID: 1107 RVA: 0x0000421C File Offset: 0x0000361C
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This member overrides <see cref="M:System.Object.Finalize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x06000454 RID: 1108 RVA: 0x00004290 File Offset: 0x00003690
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000674 RID: 1652
		private unsafe _EXTENSIONLIST* _extensionList;
	}
}
