using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving PDF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <remarks>
	///   <para>To obtain extra information of a raster PDF file saved with <see cref="T:Leadtools.Codecs.RasterCodecs" />, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
	// Token: 0x0200025C RID: 604
	public class CodecsPdfSaveOptions
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x00023290 File Offset: 0x00022690
		internal CodecsPdfSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPdfSaveOptions()
		{
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000229FC File Offset: 0x00021DFC
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			string value = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 920L, 255UL);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.UserPassword", value);
			string value2 = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 1175L, 255UL);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.OwnerPassword", value2);
			bool value3 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1430L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.Use128BitEncryption", value3);
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 4) == 4) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.PrintDocument", (byte)num != 0);
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 2048) == 2048) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.PrintFaithful", (byte)num2 != 0);
			int num3 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 8) == 8) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.ModifyDocument", (byte)num3 != 0);
			int num4 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.ExtractText", (byte)num4 != 0);
			int num5 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 512) == 512) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.ExtractTextGraphics", (byte)num5 != 0);
			int num6 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 32) == 32) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.ModifyAnnotation", (byte)num6 != 0);
			int num7 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 256) == 256) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.FillForm", (byte)num7 != 0);
			int num8 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 1024) == 1024) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.AssembleDocument", (byte)num8 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.TextEncoding", (int)this.TextEncoding);
			int num9 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 536870912) == 536870912) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.LowMemoryUsage", (byte)num9 != 0);
			int num10 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16777216) == 16777216) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.UseImageResolution", (byte)num10 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Save.Version", (int)this.Version);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00022CDC File Offset: 0x000220DC
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			string defaultValue = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 920L, 255UL);
			Tools.CopyString(CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.UserPassword", defaultValue), *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 920L, 255UL);
			string defaultValue2 = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 1175L, 255UL);
			Tools.CopyString(CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.OwnerPassword", defaultValue2), *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 1175L, 255UL);
			bool defaultValue3 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1430L) != 0;
			int num = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.Use128BitEncryption", defaultValue3) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1430L) = num;
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 4) == 4) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.PrintDocument", (byte)num2 != 0);
			CodecsOptions owner = this._owner;
			uint num3 = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag)
			{
				num3 |= 4U;
			}
			else
			{
				num3 &= 4294967291U;
			}
			*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num3;
			int num4 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 2048) == 2048) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.PrintFaithful", (byte)num4 != 0);
			CodecsOptions owner2 = this._owner;
			uint num5 = (uint)(*(*(long*)(owner2.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag2)
			{
				num5 |= 2048U;
			}
			else
			{
				num5 &= 4294965247U;
			}
			*(*(long*)(owner2.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num5;
			int num6 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 8) == 8) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.ModifyDocument", (byte)num6 != 0);
			CodecsOptions owner3 = this._owner;
			uint num7 = (uint)(*(*(long*)(owner3.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag3)
			{
				num7 |= 8U;
			}
			else
			{
				num7 &= 4294967287U;
			}
			*(*(long*)(owner3.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num7;
			int num8 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 16) == 16) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.ExtractText", (byte)num8 != 0);
			CodecsOptions owner4 = this._owner;
			uint num9 = (uint)(*(*(long*)(owner4.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag4)
			{
				num9 |= 16U;
			}
			else
			{
				num9 &= 4294967279U;
			}
			*(*(long*)(owner4.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num9;
			int num10 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 512) == 512) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.ExtractTextGraphics", (byte)num10 != 0);
			CodecsOptions owner5 = this._owner;
			uint num11 = (uint)(*(*(long*)(owner5.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag5)
			{
				num11 |= 512U;
			}
			else
			{
				num11 &= 4294966783U;
			}
			*(*(long*)(owner5.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num11;
			int num12 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 32) == 32) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.ModifyAnnotation", (byte)num12 != 0);
			CodecsOptions owner6 = this._owner;
			uint num13 = (uint)(*(*(long*)(owner6.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
			if (flag6)
			{
				num13 |= 32U;
			}
			else
			{
				num13 &= 4294967263U;
			}
			*(*(long*)(owner6.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num13;
			int num14 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 256) == 256) ? 1 : 0;
			this.FillForm = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.FillForm", (byte)num14 != 0);
			int num15 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 1024) == 1024) ? 1 : 0;
			this.AssembleDocument = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.AssembleDocument", (byte)num15 != 0);
			this.TextEncoding = (CodecsPdfTextEncoding)CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.TextEncoding", (int)this.TextEncoding);
			int num16 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 536870912) == 536870912) ? 1 : 0;
			bool flag7 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.LowMemoryUsage", (byte)num16 != 0);
			CodecsOptions owner7 = this._owner;
			uint num17 = (uint)(*(int*)(owner7.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag7)
			{
				num17 |= 536870912U;
			}
			else
			{
				num17 &= 3758096383U;
			}
			*(int*)(owner7.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num17;
			int num18 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16777216) == 16777216) ? 1 : 0;
			this.UseImageResolution = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.UseImageResolution", (byte)num18 != 0);
			this.Version = (CodecsRasterPdfVersion)CodecsOptionsSerializer.ReadOption(dic, "Pdf.Save.Version", (int)this.Version);
		}

		/// <summary>Gets or sets the user password to use when saving encrypted files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The user password to use when saving encrypted files.</value>
		/// <remarks>
		///       This should be provided to protect the document from being opened/read.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001A1CC File Offset: 0x000195CC
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0001A200 File Offset: 0x00019600
		public unsafe string UserPassword
		{
			get
			{
				return Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 920L, 255UL);
			}
			set
			{
				Tools.CopyString(value, *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 920L, 255UL);
			}
		}

		/// <summary>Gets or sets the owner password to use when saving encrypted files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The owner password to use when saving encrypted files.</value>
		/// <remarks>
		///       This should be provided to prevent users from changing access/protection settings.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001A234 File Offset: 0x00019634
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0001A268 File Offset: 0x00019668
		public unsafe string OwnerPassword
		{
			get
			{
				return Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 1175L, 255UL);
			}
			set
			{
				Tools.CopyString(value, *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 1175L, 255UL);
			}
		}

		/// <summary>Gets or sets a value which control the type of encryption to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use an RC4 128-bit encryption key, false to use an RC4 40-bit encryption key.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001A29C File Offset: 0x0001969C
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0001A2D0 File Offset: 0x000196D0
		public unsafe bool Use128BitEncryption
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1430L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1430L) = num;
			}
		}

		/// <summary>Enables or disables printing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to print the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0001A308 File Offset: 0x00019708
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0001A33C File Offset: 0x0001973C
		public unsafe bool PrintDocument
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 4) == 4) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 4U;
				}
				else
				{
					num &= 4294967291U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables high-quality printing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to print the document in high quality.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0001A394 File Offset: 0x00019794
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0001A3D0 File Offset: 0x000197D0
		public unsafe bool PrintFaithful
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 2048) == 2048) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 2048U;
				}
				else
				{
					num &= 4294965247U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables editing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to edit the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0001A430 File Offset: 0x00019830
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0001A464 File Offset: 0x00019864
		public unsafe bool ModifyDocument
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 8) == 8) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables text copying. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to extract text from the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0001A4BC File Offset: 0x000198BC
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0001A4F0 File Offset: 0x000198F0
		public unsafe bool ExtractText
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables graphics copying. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to extract graphics from the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0001A548 File Offset: 0x00019948
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0001A584 File Offset: 0x00019984
		public unsafe bool ExtractTextGraphics
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 512) == 512) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 512U;
				}
				else
				{
					num &= 4294966783U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables annotation editing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to edit annotations in the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0001A5E4 File Offset: 0x000199E4
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0001A618 File Offset: 0x00019A18
		public unsafe bool ModifyAnnotation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 32) == 32) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 32U;
				}
				else
				{
					num &= 4294967263U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables form filling. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to fill in forms in the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0001A670 File Offset: 0x00019A70
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0001A6AC File Offset: 0x00019AAC
		public unsafe bool FillForm
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Enables or disables document assembly. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to give the user of the PDF document permission to add pages to or delete pages from the document.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0001A70C File Offset: 0x00019B0C
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x0001A748 File Offset: 0x00019B48
		public unsafe bool AssembleDocument
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) & 1024) == 1024) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L));
				if (value)
				{
					num |= 1024U;
				}
				else
				{
					num &= 4294966271U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1434L) = (int)num;
			}
		}

		/// <summary>Gets or sets the text encoding to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text encoding to use.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000232AC File Offset: 0x000226AC
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00023304 File Offset: 0x00022704
		public unsafe CodecsPdfTextEncoding TextEncoding
		{
			get
			{
				CodecsOptions owner = this._owner;
				if ((((*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 2097152) == 2097152) ? 1 : 0) != 0)
				{
					return CodecsPdfTextEncoding.Hex;
				}
				return ((((*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 1048576) == 1048576) ? 1 : 0) != 0) ? CodecsPdfTextEncoding.Base85 : CodecsPdfTextEncoding.None;
			}
			set
			{
				if (value == CodecsPdfTextEncoding.Hex)
				{
					CodecsOptions owner = this._owner;
					*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & -1048577);
					CodecsOptions owner2 = this._owner;
					*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) | 2097152);
				}
				else if (value == CodecsPdfTextEncoding.Base85)
				{
					CodecsOptions owner3 = this._owner;
					*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & -2097153);
					CodecsOptions owner2 = this._owner;
					*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) | 1048576);
				}
				else
				{
					CodecsOptions owner4 = this._owner;
					*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & -2097153);
					CodecsOptions owner2 = this._owner;
					*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & -1048577);
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether to use less memory when creating a PDF file with JPEG or Fax compression. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use less memory when creating a PDF file with JPEG or Fax compression; otherwise, false.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0001A7A8 File Offset: 0x00019BA8
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0001A7D8 File Offset: 0x00019BD8
		public unsafe bool LowMemoryUsage
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 536870912) == 536870912) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 536870912U;
				}
				else
				{
					num &= 3758096383U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the image resolution (DPI) in calculating page dimensions when saving a PDF file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use the image resolution (DPI) in calculating page dimensions when saving a PDF file; otherwise, false.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>Refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" /> for information on how to use
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetRasterPdfInfo(System.String,System.Int32)">RasterCodecs.GetRasterPdfInfo</see> to obtain the resolution of a PDF file saved with <see cref="T:Leadtools.Codecs.RasterCodecs" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0001A820 File Offset: 0x00019C20
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0001A850 File Offset: 0x00019C50
		public unsafe bool UseImageResolution
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16777216) == 16777216) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 16777216U;
				}
				else
				{
					num &= 4278190079U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00023418 File Offset: 0x00022818
		private unsafe void ResetPdfSaveFileOptionFlags()
		{
			CodecsOptions owner = this._owner;
			*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -257);
			CodecsOptions owner2 = this._owner;
			*(int*)(owner2.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner2.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -513);
			CodecsOptions owner3 = this._owner;
			*(int*)(owner3.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner3.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -1025);
			CodecsOptions owner4 = this._owner;
			*(int*)(owner4.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner4.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -8193);
			CodecsOptions owner5 = this._owner;
			*(int*)(owner5.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner5.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -16385);
			CodecsOptions owner6 = this._owner;
			*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & -32769);
		}

		/// <summary>Gets or sets a value indicating the version of the PDF file saved by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsRasterPdfVersion" /> enumeration member indicating the version of the PDF file saved by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00023548 File Offset: 0x00022948
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00023634 File Offset: 0x00022A34
		public unsafe CodecsRasterPdfVersion Version
		{
			get
			{
				CodecsOptions owner = this._owner;
				if ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 256) == 256) ? 1 : 0) != 0)
				{
					return CodecsRasterPdfVersion.PdfA;
				}
				if ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 512) == 512) ? 1 : 0) != 0)
				{
					return CodecsRasterPdfVersion.V14;
				}
				if ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 1024) == 1024) ? 1 : 0) != 0)
				{
					return CodecsRasterPdfVersion.V15;
				}
				if ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 8192) == 8192) ? 1 : 0) != 0)
				{
					return CodecsRasterPdfVersion.V16;
				}
				if ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 32768) == 32768) ? 1 : 0) != 0)
				{
					return CodecsRasterPdfVersion.V17;
				}
				return ((((*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 16384) == 16384) ? 1 : 0) != 0) ? CodecsRasterPdfVersion.V13 : CodecsRasterPdfVersion.V12;
			}
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				switch (value)
				{
				case CodecsRasterPdfVersion.V14:
				{
					CodecsOptions owner = this._owner;
					*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 512);
					break;
				}
				case CodecsRasterPdfVersion.PdfA:
				{
					CodecsOptions owner2 = this._owner;
					*(int*)(owner2.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner2.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 256);
					break;
				}
				case CodecsRasterPdfVersion.V15:
				{
					CodecsOptions owner3 = this._owner;
					*(int*)(owner3.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner3.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 1024);
					break;
				}
				case CodecsRasterPdfVersion.V16:
				{
					CodecsOptions owner4 = this._owner;
					*(int*)(owner4.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner4.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 8192);
					break;
				}
				case CodecsRasterPdfVersion.V13:
				{
					CodecsOptions owner5 = this._owner;
					*(int*)(owner5.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner5.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 16384);
					break;
				}
				case CodecsRasterPdfVersion.V17:
				{
					CodecsOptions owner6 = this._owner;
					*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) | 32768);
					break;
				}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the PDF file should be saved as
		///       PDF/A-1b. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFA|PDF A</keywords>
		/// <value>true to save the file as PDF/A; otherwise it will be saved as PDF.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0001A898 File Offset: 0x00019C98
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0001A8CC File Offset: 0x00019CCC
		public unsafe bool SavePdfA
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether the PDF file should be saved as PDF v1.4. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>true to save the file as PDF v1.4; otherwise it will be saved as PDF v1.2.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0001A920 File Offset: 0x00019D20
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0001A954 File Offset: 0x00019D54
		public unsafe bool SavePdfv14
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 512) == 512) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 512U;
				}
				else
				{
					num &= 4294966783U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether the PDF file should be saved as PDF v1.5. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>true to save the file as PDF v1.5; otherwise it will be saved as PDF v1.2.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0001A9A8 File Offset: 0x00019DA8
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0001A9DC File Offset: 0x00019DDC
		public unsafe bool SavePdfv15
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 1024) == 1024) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 1024U;
				}
				else
				{
					num &= 4294966271U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether the PDF file should be saved as PDF v1.6. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>true to save the file as PDF v1.6; otherwise it will be saved as PDF v1.2.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0001AA30 File Offset: 0x00019E30
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0001AA64 File Offset: 0x00019E64
		public unsafe bool SavePdfv16
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 8192) == 8192) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 8192U;
				}
				else
				{
					num &= 4294959103U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether the PDF file should be saved as PDF v1.3. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>PDFv14|PDFv15|PDFA|PDF/A | OCR Plus|Plus|OCR Professional|Professional | PDF v1.4|PDF v1.5|PDF v1.6</keywords>
		/// <value>true to save the file as PDF v1.3; otherwise it will be saved as PDF v1.2.</value>
		/// <remarks>
		///   <para>Note: It is recommended you use the <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> property instead of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfA" />,
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv13" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv14" />, <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv15" /> and <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.SavePdfv16" />. <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> provides a clearer view of what
		///       the final version of the raster PDF will be when saving with LEADTOOLS. Setting <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" /> will automatically toggles the various
		///       SavePdfXYZ properties accordingly and setting these properties might change the value of <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version" />.</para>
		///   <para>PDF/A is a subset of the PDF standard that contains only those features that are suited for long-term archival. Primarily this means that the
		///       document will be completely self-contained: it includes all content, font and color information.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0001AAB8 File Offset: 0x00019EB8
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x0001AAEC File Offset: 0x00019EEC
		public unsafe bool SavePdfv13
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 16384) == 16384) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 16384U;
				}
				else
				{
					num &= 4294950911U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0001AB40 File Offset: 0x00019F40
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x0001AB74 File Offset: 0x00019F74
		public unsafe bool SavePdfv17
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 32768) == 32768) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.ResetPdfSaveFileOptionFlags();
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 32768U;
				}
				else
				{
					num &= 4294934527U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x0400086A RID: 2154
		private CodecsOptions _owner;
	}
}
