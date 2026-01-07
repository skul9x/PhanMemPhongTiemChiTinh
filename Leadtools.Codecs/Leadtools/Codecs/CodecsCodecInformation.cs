using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides information about a Leadtools file codec. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
	// Token: 0x020001E6 RID: 486
	public struct CodecsCodecInformation
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x00003E9C File Offset: 0x0000329C
		internal CodecsCodecInformation(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00003EB0 File Offset: 0x000032B0
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_FILTERINFO* ptr = (_FILTERINFO*)value.ToPointer();
			this._flags = (uint)(*(int*)(ptr + 36L / (long)sizeof(_FILTERINFO)));
			this._name = new string((char*)(ptr + 4L / (long)sizeof(_FILTERINFO)));
			ulong num = (ulong)(*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)));
			if (num != 0UL)
			{
				this._extensionList = new string(num);
			}
			else
			{
				this._extensionList = null;
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00003F08 File Offset: 0x00003308
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_FILTERINFO* ptr = (_FILTERINFO*)value.ToPointer();
			*(int*)ptr = 40;
			*(int*)(ptr + 36L / (long)sizeof(_FILTERINFO)) = (int)this._flags;
			_FILTERINFO* ptr2 = ptr + 4L / (long)sizeof(_FILTERINFO);
			LtSystemExports.L_MemorySet((void*)ptr2, 0, 16UL);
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
					ulong num = (ulong)((long)Math.Min(this._name.Length, 7));
					*(long*)(ptr + 20L / (long)sizeof(_FILTERINFO)) = (long)num;
					<Module>.wcsncpy_s((char*)ptr2, 8UL, (char*)ptr4, num);
				}
				catch
				{
					throw;
				}
			}
			*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)) = 0L;
			if (this._extensionList != null && this._extensionList.Length > 0)
			{
				ulong num2 = (ulong)((long)this._extensionList.Length);
				ulong num3 = num2 + 1UL;
				ulong num4 = num3;
				char* ptr5 = <Module>.new[]((num4 > 9223372036854775807UL) ? ulong.MaxValue : (num4 * 2UL), ref <Module>.std.nothrow);
				if (ptr5 != null)
				{
					LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr5, 44, (char*)(&<Module>.??_C@_1CO@NNCEJNGL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)) = ptr5;
				if (ptr5 == null)
				{
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
				LtSystemExports.L_MemorySet((void*)ptr5, 0, (num2 + 1UL) * 2UL);
				ref byte ptr6 = this._name;
				if (ref ptr6 != null)
				{
					ptr6 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr6;
				}
				ref char char_u0020modopt(IsConst)&2 = ref ptr6;
				try
				{
					char* ptr7 = ref char_u0020modopt(IsConst)&2;
					<Module>.wcsncpy_s(*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)), num3, (char*)ptr7, num2);
				}
				catch
				{
					throw;
				}
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000040C0 File Offset: 0x000034C0
		internal unsafe static void FreeExtensionList(IntPtr value)
		{
			_FILTERINFO* ptr = (_FILTERINFO*)value.ToPointer();
			ulong num = (ulong)(*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)));
			if (num != 0UL)
			{
				char* ptr2 = num;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 59, (char*)(&<Module>.??_C@_1CO@NNCEJNGL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete[]((void*)ptr2);
				*(long*)(ptr + 28L / (long)sizeof(_FILTERINFO)) = 0L;
			}
		}

		/// <summary>Gets the codec assembly file name. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A string containing the codec assembly file name.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00003DE0 File Offset: 0x000031E0
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Returns the value of the <see cref="P:Leadtools.Codecs.CodecsCodecInformation.Name" /> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>The value of the <see cref="P:Leadtools.Codecs.CodecsCodecInformation.Name" /> property.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x0600043C RID: 1084 RVA: 0x00003DE0 File Offset: 0x000031E0
		public sealed override string ToString()
		{
			return this._name;
		}

		/// <summary>Gets or sets the list of extensions that the Leadtools codec supports. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A string containing the list of extensions that the Leadtools codec supports. Each extension is separated by the
		///       ";" character.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00003DF4 File Offset: 0x000031F4
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00003E08 File Offset: 0x00003208
		public string ExtensionList
		{
			get
			{
				return this._extensionList;
			}
			set
			{
				this._extensionList = value;
			}
		}

		/// <summary>Determines whether or not the Leadtools codec is present on the system. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if the codec is present on the system, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00003E1C File Offset: 0x0000321C
		public bool IsPresent
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._flags & 4U) == 4U) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets and sets the load mode for the Leadtools codec. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The load mode for the Leadtools codec.</value>
		/// <remarks>
		///       Affects the behaviour of <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)">RasterCodecs.Load</see>, <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see>,
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> and <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>. This can be one of three values:
		///       Ignored (do not use this codec), Fixed (this codec is always loaded), Dynamic (this codec is load when needed, and unloaded
		///       when finished).
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00004104 File Offset: 0x00003504
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00004134 File Offset: 0x00003534
		public CodecsCodecLoadMode LoadMode
		{
			get
			{
				uint flags = this._flags;
				if ((((flags & 1U) == 1U) ? 1 : 0) != 0)
				{
					return CodecsCodecLoadMode.Ignored;
				}
				return ((((flags & 2U) == 2U) ? 1 : 0) != 0) ? CodecsCodecLoadMode.Fixed : CodecsCodecLoadMode.Dynamic;
			}
			set
			{
				uint num = this._flags & 4294967292U;
				this._flags = num;
				if (value != CodecsCodecLoadMode.Fixed)
				{
					if (value == CodecsCodecLoadMode.Ignored)
					{
						this._flags = (num | 1U);
					}
				}
				else
				{
					this._flags = (num | 2U);
				}
			}
		}

		/// <summary>Identifies if a particular file codec is used when processing a call to <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> or
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if the filter codec is used, false otherwise.</value>
		/// <remarks>
		///       A call to has three phases used in identifying a file format.  The first phase checks the first few bytes.  The second
		///       phase checks the file extension.  The third phase tries all available codec filters. When this value is 'false', the
		///       corresponding file codec is excluded from all phases.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00003E38 File Offset: 0x00003238
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00003E54 File Offset: 0x00003254
		public bool CheckedByInformation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._flags & 8U) == 8U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._flags;
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				this._flags = num;
			}
		}

		/// <summary>Identifies if a particular file codec has been marked as taking a relatively long time to load a file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if the codec takes a long time to load a file, false otherwise.</value>
		/// <remarks>
		///       Value that indicates if the codec takes a long time to load.  There are three phases used in identifying a file format.
		///       The first phase checks the first few bytes.  The second phase checks the file extension.  The third phase tries all
		///       available codec filters. When this value is 'true', it means that the file format can not be identified by looking at the
		///       first few bytes of the file.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.GetCodecInformation(System.String)">RasterCodecs.GetCodecInformation</see>.</example>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00003E80 File Offset: 0x00003280
		public bool IsSlowInformation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._flags & 16U) == 16U) ? 1 : 0) != 0;
			}
		}

		// Token: 0x0400066C RID: 1644
		private string _name;

		// Token: 0x0400066D RID: 1645
		private string _extensionList;

		// Token: 0x0400066E RID: 1646
		private uint _flags;
	}
}
