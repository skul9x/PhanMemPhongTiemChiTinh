using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Leadtools
{
	/// <summary>Contains the overlay attributes of a DICOM image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>This class is used to get or set the various attributes of an overlay image using
	///       <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
	///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see></para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
	/// </remarks>
	/// <example>
	///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
	///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
	///       </example>
	// Token: 0x0200025D RID: 605
	public class RasterOverlayAttributes
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x00016D64 File Offset: 0x00016164
		internal RasterOverlayAttributes(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00016CA8 File Offset: 0x000160A8
		private RasterOverlayAttributes()
		{
			LeadPoint leadPoint = new LeadPoint(0, 0);
			LeadPoint leadPoint2 = leadPoint;
			this.a = leadPoint2;
			this.a = 0U;
			this.a = 0U;
			this.a = 0;
			this.b = 0;
			this.c = 0;
			this.a = string.Empty;
			this.d = 0;
			this.b = string.Empty;
			this.c = string.Empty;
			this.d = string.Empty;
			this.a = 0;
			this.a = 0.0;
			this.b = 0.0;
			this.b = 0;
			this.e = 0;
			this.e = string.Empty;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00016D80 File Offset: 0x00016180
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_OVERLAYATTRIBUTES* ptr = (_OVERLAYATTRIBUTES*)value.ToPointer();
			LeadPoint leadPoint = new LeadPoint(*(int*)(ptr + 4L / (long)sizeof(_OVERLAYATTRIBUTES)), *(int*)(ptr + 8L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.a = leadPoint;
			this.a = (uint)(*(int*)(ptr + 12L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.a = (uint)(*(int*)(ptr + 16L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.a = *(ushort*)(ptr + 20L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.b = *(ushort*)(ptr + 22L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.c = *(ushort*)(ptr + 24L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.d = *(ushort*)(ptr + 60L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.a = *(int*)(ptr + 452L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.a = *(double*)(ptr + 456L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.b = *(double*)(ptr + 464L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.b = *(int*)(ptr + 472L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.e = *(ushort*)(ptr + 476L / (long)sizeof(_OVERLAYATTRIBUTES));
			this.a = new string((char*)(ptr + 26L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.b = new string((char*)(ptr + 62L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.c = new string((char*)(ptr + 192L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.d = new string((char*)(ptr + 322L / (long)sizeof(_OVERLAYATTRIBUTES)));
			this.e = new string((char*)(ptr + 478L / (long)sizeof(_OVERLAYATTRIBUTES)));
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00016EC0 File Offset: 0x000162C0
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_OVERLAYATTRIBUTES* ptr = (_OVERLAYATTRIBUTES*)value.ToPointer();
			*(int*)ptr = 512;
			*(int*)(ptr + 4L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.a.X;
			*(int*)(ptr + 8L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.a.Y;
			*(int*)(ptr + 12L / (long)sizeof(_OVERLAYATTRIBUTES)) = (int)this.a;
			*(int*)(ptr + 16L / (long)sizeof(_OVERLAYATTRIBUTES)) = (int)this.a;
			*(short*)(ptr + 20L / (long)sizeof(_OVERLAYATTRIBUTES)) = (short)this.a;
			*(short*)(ptr + 22L / (long)sizeof(_OVERLAYATTRIBUTES)) = (short)this.b;
			*(short*)(ptr + 24L / (long)sizeof(_OVERLAYATTRIBUTES)) = (short)this.c;
			*(short*)(ptr + 60L / (long)sizeof(_OVERLAYATTRIBUTES)) = (short)this.d;
			*(int*)(ptr + 452L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.a;
			*(double*)(ptr + 456L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.a;
			*(double*)(ptr + 464L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.b;
			*(int*)(ptr + 472L / (long)sizeof(_OVERLAYATTRIBUTES)) = this.b;
			*(short*)(ptr + 476L / (long)sizeof(_OVERLAYATTRIBUTES)) = (short)this.e;
			_OVERLAYATTRIBUTES* ptr2 = ptr + 26L / (long)sizeof(_OVERLAYATTRIBUTES);
			<Module>.L_MemorySet((void*)ptr2, 0, 18UL);
			ref byte ptr3 = this.a;
			if (ref ptr3 != null)
			{
				ptr3 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr3;
			}
			ref char char_u0020modopt(IsConst)& = ref ptr3;
			try
			{
				char* ptr4 = ref char_u0020modopt(IsConst)&;
				if (ptr4 != null)
				{
					<Module>.wcsncpy_s((char*)ptr2, 17UL, (char*)ptr4, (ulong)((long)Math.Min(this.a.Length, 16)));
				}
			}
			catch
			{
				throw;
			}
			_OVERLAYATTRIBUTES* ptr5 = ptr + 62L / (long)sizeof(_OVERLAYATTRIBUTES);
			<Module>.L_MemorySet((void*)ptr5, 0, 66UL);
			ref byte ptr6 = this.b;
			if (ref ptr6 != null)
			{
				ptr6 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr6;
			}
			ref char char_u0020modopt(IsConst)&2 = ref ptr6;
			try
			{
				char* ptr7 = ref char_u0020modopt(IsConst)&2;
				if (ptr7 != null)
				{
					<Module>.wcsncpy_s((char*)ptr5, 65UL, (char*)ptr7, (ulong)((long)Math.Min(this.b.Length, 64)));
				}
			}
			catch
			{
				throw;
			}
			_OVERLAYATTRIBUTES* ptr8 = ptr + 192L / (long)sizeof(_OVERLAYATTRIBUTES);
			<Module>.L_MemorySet((void*)ptr8, 0, 66UL);
			ref byte ptr9 = this.c;
			if (ref ptr9 != null)
			{
				ptr9 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr9;
			}
			ref char char_u0020modopt(IsConst)&3 = ref ptr9;
			try
			{
				char* ptr10 = ref char_u0020modopt(IsConst)&3;
				if (ptr10 != null)
				{
					<Module>.wcsncpy_s((char*)ptr8, 65UL, (char*)ptr10, (ulong)((long)Math.Min(this.c.Length, 64)));
				}
			}
			catch
			{
				throw;
			}
			_OVERLAYATTRIBUTES* ptr11 = ptr + 322L / (long)sizeof(_OVERLAYATTRIBUTES);
			<Module>.L_MemorySet((void*)ptr11, 0, 66UL);
			ref byte ptr12 = this.d;
			if (ref ptr12 != null)
			{
				ptr12 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr12;
			}
			ref char char_u0020modopt(IsConst)&4 = ref ptr12;
			try
			{
				char* ptr13 = ref char_u0020modopt(IsConst)&4;
				if (ptr13 != null)
				{
					<Module>.wcsncpy_s((char*)ptr11, 65UL, (char*)ptr13, (ulong)((long)Math.Min(this.d.Length, 64)));
				}
			}
			catch
			{
				throw;
			}
			_OVERLAYATTRIBUTES* ptr14 = ptr + 478L / (long)sizeof(_OVERLAYATTRIBUTES);
			<Module>.L_MemorySet((void*)ptr14, 0, 18UL);
			ref byte ptr15 = this.e;
			if (ref ptr15 != null)
			{
				ptr15 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr15;
			}
			ref char char_u0020modopt(IsConst)&5 = ref ptr15;
			try
			{
				char* ptr16 = ref char_u0020modopt(IsConst)&5;
				if (ptr16 != null)
				{
					<Module>.wcsncpy_s((char*)ptr14, 17UL, (char*)ptr16, (ulong)((long)Math.Min(this.e.Length, 16)));
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Origin (top left point), in pixels, of the overlay image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.LeadPoint" /> that specifies the origin (top left point), in pixels, of the overlay image.</value>
		/// <remarks>
		///   <para>This origin is relative to the top left point of the displayed main image. This is independent of the main
		///       image view perspective.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00005E5C File Offset: 0x0000525C
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00005E74 File Offset: 0x00005274
		public LeadPoint Origin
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

		/// <summary>The color used to display those pixels in the overlay image with a value of 1. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterColor" /> used to display those pixels in the overlay image with a value of 1.</value>
		/// <remarks>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00005E88 File Offset: 0x00005288
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x00005EA0 File Offset: 0x000052A0
		public RasterColor Color
		{
			get
			{
				return RasterColor.FromColorRef(this.a);
			}
			set
			{
				this.a = value.ColorRef;
			}
		}

		/// <summary>Gets or sets a value which determines whether to paint the overlay automatically when the image is painted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to paint the overlay automatically when the image is painted; otherwise, false.</value>
		/// <remarks>
		///   <para>Set the value of this property to true to to paint the overlay automatically when the image is painted (with
		///       <see cref="M:Leadtools.Drawing.RasterImagePainter.Paint(Leadtools.RasterImage,System.IntPtr,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.LeadRect,Leadtools.Drawing.RasterPaintProperties)">RasterImagePainter.Paint</see>).</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00005EBC File Offset: 0x000052BC
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x00005ED8 File Offset: 0x000052D8
		public bool AutoPaint
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this.a & 1U) == 1U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				if (value)
				{
					this.a |= 1U;
				}
				else
				{
					this.a &= 4294967294U;
				}
			}
		}

		/// <summary>Gets or sets a value which determines whether to automatically adjust the overlay image and position when
		///       the main image changes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to automatically adjust the overlay image and position when the image is changed; otherwise, false.</value>
		/// <remarks>
		///   <para>When the value of this property is true, the overlay image and position will automatically adjust when
		///       the main image is resized (zoomed in), scrolled, rotated, flipped, reversed, sheared, trimmed.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00005F08 File Offset: 0x00005308
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x00005F24 File Offset: 0x00005324
		public bool AutoProcess
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this.a & 2U) == 2U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				if (value)
				{
					this.a |= 2U;
				}
				else
				{
					this.a &= 4294967293U;
				}
			}
		}

		/// <summary>Gets or sets a value which determines whether the overlay has a corresponding bitplane in the main image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the overlay has a corresponding bitplane in the main image; otherwise, false.</value>
		/// <remarks>
		///   <para>If the value of this property is true, then <see cref="P:Leadtools.RasterOverlayAttributes.BitPosition" /> should hold the index to the index bitplane.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00005F54 File Offset: 0x00005354
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00005F70 File Offset: 0x00005370
		public bool UseBitPlane
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this.a & 4U) == 4U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				if (value)
				{
					this.a |= 4U;
				}
				else
				{
					this.a &= 4294967291U;
				}
			}
		}

		/// <summary>Gets or sets the corresponding bit plane associated with an overlay <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The corresponding bit plane associated with an overlay.</value>
		/// <remarks>
		///       This property is valid only if <see cref="P:Leadtools.RasterOverlayAttributes.UseBitPlane" /> is set to true. For more information about the
		///       bit position, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00005FA0 File Offset: 0x000053A0
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x00005FB4 File Offset: 0x000053B4
		public int BitPosition
		{
			get
			{
				return (int)this.a;
			}
			set
			{
				this.a = (ushort)value;
			}
		}

		/// <summary>Gets or sets the number of rows in the overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of rows in the overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00005FC8 File Offset: 0x000053C8
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x00005FDC File Offset: 0x000053DC
		public int Rows
		{
			get
			{
				return (int)this.b;
			}
			set
			{
				this.b = (ushort)value;
			}
		}

		/// <summary>Gets or sets the number of columns in the overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of columns in the overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00005FF0 File Offset: 0x000053F0
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x00006004 File Offset: 0x00005404
		public int Columns
		{
			get
			{
				return (int)this.c;
			}
			set
			{
				this.c = (ushort)value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether this overlay represents a region
		///       of interest or other graphics. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that indicates whether this overlay represents a region
		///       of interest or other graphics.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00006018 File Offset: 0x00005418
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x0000602C File Offset: 0x0000542C
		public string Type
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

		/// <summary>Gets or sets the number of bits allocated in the overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of bits allocated in the overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00006040 File Offset: 0x00005440
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x00006054 File Offset: 0x00005454
		public int BitsAllocated
		{
			get
			{
				return (int)this.d;
			}
			set
			{
				this.d = (ushort)value;
			}
		}

		/// <summary>Gets or sets a value that contains user-defined comments about the overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that contains user-defined comments about the overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00006068 File Offset: 0x00005468
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x0000607C File Offset: 0x0000547C
		public string Description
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

		/// <summary>Gets or sets a value that contains a defined term that identifies the intended purpose of
		///       the overlay type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that contains a defined term that identifies the intended purpose of
		///       the overlay type.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00006090 File Offset: 0x00005490
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x000060A4 File Offset: 0x000054A4
		public string Subtype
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

		/// <summary>Gets or sets a value that contains user defined text, which may be used to label or name this overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that contains user defined text, which may be used to label or name this overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x000060B8 File Offset: 0x000054B8
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x000060CC File Offset: 0x000054CC
		public string Label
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

		/// <summary>Gets or sets the number of pixels in the Region Of Interest area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of pixels in the Region Of Interest area.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x000060E0 File Offset: 0x000054E0
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x000060F4 File Offset: 0x000054F4
		public int RoiArea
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

		/// <summary>Gets or sets the average value of the pixels in the Region Of Interest. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The average value of the pixels in the Region Of Interest.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00006108 File Offset: 0x00005508
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0000611C File Offset: 0x0000551C
		public double RoiMean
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

		/// <summary>Gets or sets the standard deviation of the pixel values in the Region Of Interest. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The standard deviation of the pixel values in the Region Of Interest.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00006130 File Offset: 0x00005530
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00006144 File Offset: 0x00005544
		public double RoiStandardDeviation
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

		/// <summary>Gets or sets the number of Frames in the overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of Frames in the overlay.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00006158 File Offset: 0x00005558
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0000616C File Offset: 0x0000556C
		public int FramesInOverlay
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

		/// <summary>Gets or sets the number of the frame of a multi-frame image to which this overlay applies. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of the frame of a multi-frame image to which this overlay applies.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00006180 File Offset: 0x00005580
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00006194 File Offset: 0x00005594
		public int ImageFrameOrigin
		{
			get
			{
				return (int)this.e;
			}
			set
			{
				this.e = (ushort)value;
			}
		}

		/// <summary>Gets or sets a value that identifies the layer in which the overlay shall be displayed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that identifies the layer in which the overlay shall be displayed.</value>
		/// <remarks>
		///       For more information, refer to "Overlay Plane Module Attributes" in the DICOM standard and
		///       <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see> and
		///       <see cref="M:Leadtools.RasterImage.UpdateOverlayAttributes(System.Int32,Leadtools.RasterOverlayAttributes,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see>.
		///       </example>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x000061A8 File Offset: 0x000055A8
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x000061BC File Offset: 0x000055BC
		public string ActivationLayer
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

		// Token: 0x04000811 RID: 2065
		private LeadPoint a;

		// Token: 0x04000812 RID: 2066
		private uint a;

		// Token: 0x04000813 RID: 2067
		private uint a;

		// Token: 0x04000814 RID: 2068
		private ushort a;

		// Token: 0x04000815 RID: 2069
		private ushort b;

		// Token: 0x04000816 RID: 2070
		private ushort c;

		// Token: 0x04000817 RID: 2071
		private string a;

		// Token: 0x04000818 RID: 2072
		private ushort d;

		// Token: 0x04000819 RID: 2073
		private string b;

		// Token: 0x0400081A RID: 2074
		private string c;

		// Token: 0x0400081B RID: 2075
		private string d;

		// Token: 0x0400081C RID: 2076
		private int a;

		// Token: 0x0400081D RID: 2077
		private double a;

		// Token: 0x0400081E RID: 2078
		private double b;

		// Token: 0x0400081F RID: 2079
		private int b;

		// Token: 0x04000820 RID: 2080
		private ushort e;

		// Token: 0x04000821 RID: 2081
		private string e;
	}
}
