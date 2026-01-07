using System;
using System.Runtime.CompilerServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides information about a specified channel in the PSD file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information on PSD channels, refer to the FILE FORMATS SPECIFICATION from Adobe.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdChannel(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdChannelInfo)">RasterCodecs.LoadPsdChannel</see>.
	///       </example>
	// Token: 0x02000209 RID: 521
	public class CodecsPsdChannelInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsPsdChannelInfo" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdChannel(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdChannelInfo)">RasterCodecs.LoadPsdChannel</see>.
		///       </example>
		// Token: 0x0600051B RID: 1307 RVA: 0x00005EC8 File Offset: 0x000052C8
		public CodecsPsdChannelInfo()
		{
			this._name = string.Empty;
			this._channelType = CodecsPsdChannelType.Bitmap;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00005EF0 File Offset: 0x000052F0
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_CHANNELINFO* ptr = (_CHANNELINFO*)value.ToPointer();
			*(int*)ptr = 136;
			_CHANNELINFO* ptr2 = ptr + 4L / (long)sizeof(_CHANNELINFO);
			LtSystemExports.L_MemorySet((void*)ptr2, 0, 128UL);
			if (this._name != null && this._name.Length > 0)
			{
				ref byte ptr3 = this._name;
				if (ref ptr3 != null)
				{
					ptr3 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr3;
				}
				ref char char_u0020modopt(IsConst)& = ref ptr3;
				try
				{
					char* ptr4 = ref char_u0020modopt(IsConst)&;
					<Module>.wcsncpy_s((char*)ptr2, 64UL, (char*)ptr4, (ulong)((long)Math.Min(63, this._name.Length)));
				}
				catch
				{
					throw;
				}
			}
			*(int*)(ptr + 132L / (long)sizeof(_CHANNELINFO)) = (int)this._channelType;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00005FAC File Offset: 0x000053AC
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_CHANNELINFO* ptr = (_CHANNELINFO*)value.ToPointer();
			this._name = new string((char*)(ptr + 4L / (long)sizeof(_CHANNELINFO)));
			this._channelType = (CodecsPsdChannelType)(*(int*)(ptr + 132L / (long)sizeof(_CHANNELINFO)));
		}

		/// <summary>Gets the name for the channel. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> which contains the name for the channel.</value>
		/// <remarks>
		///   <para>The channel name will be stored in the file.</para>
		///   <para>For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdChannel(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdChannelInfo)">RasterCodecs.LoadPsdChannel</see>.
		///       </example>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00005EA0 File Offset: 0x000052A0
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>The type of the channel in the PSD file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsPsdChannelType" /> object that specifies the type of the channel in the PSD file.</value>
		/// <remarks>
		///   <para>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdChannel(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdChannelInfo)">RasterCodecs.LoadPsdChannel</see>.
		///       </example>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00005EB4 File Offset: 0x000052B4
		public CodecsPsdChannelType ChannelType
		{
			get
			{
				return this._channelType;
			}
		}

		// Token: 0x040006FE RID: 1790
		private string _name;

		// Token: 0x040006FF RID: 1791
		private CodecsPsdChannelType _channelType;
	}
}
