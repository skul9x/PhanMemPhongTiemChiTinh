using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving JBIG2 images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
	// Token: 0x02000250 RID: 592
	public class CodecsJbig2SaveOptions
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00020264 File Offset: 0x0001F664
		internal CodecsJbig2SaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJbig2SaveOptions()
		{
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001F6F0 File Offset: 0x0001EAF0
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageTypicalPredictionOn", (byte)num != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageTemplateType", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1446L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageQualityFactor", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1455L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatX1", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1447L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatY1", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1448L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatX2", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1449L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatY2", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1450L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatX3", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1451L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatY3", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1452L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatX4", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1453L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.ImageGbatY4", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1454L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextTemplateType", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1463L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatX1", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1464L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatY1", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1465L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatX2", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1466L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatY2", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1467L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatX3", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1468L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatY3", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1469L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatX4", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1470L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextGbatY4", (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1471L)));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMinimumSymbolArea", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1472L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMinimumSymbolWidth", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1476L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMinimumSymbolHeight", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1480L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMaximumSymbolArea", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1484L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMaximumSymbolWidth", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1488L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.TextMaximumSymbolHeight", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1492L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.XResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1504L));
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.YResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1508L));
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 1) == 1) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.RemoveMarker", (byte)num2 != 0);
			int num3 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 2) == 2) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.RemoveHeaderSegment", (byte)num3 != 0);
			int num4 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 4) == 4) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.RemoveEopSegment", (byte)num4 != 0);
			int num5 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 8) == 8) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.RemoveEofSegment", (byte)num5 != 0);
			int num6 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 256) == 256) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Save.EnableDictionary", (byte)num6 != 0);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0001FC50 File Offset: 0x0001F050
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L) & 16) == 16) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageTypicalPredictionOn", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L));
			if (flag)
			{
				num2 |= 16U;
			}
			else
			{
				num2 &= 4294967279U;
			}
			*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L) = (int)num2;
			int defaultValue = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1446L));
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageTemplateType", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1446L) = (byte)num3;
			int defaultValue2 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1455L);
			int num4 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageQualityFactor", defaultValue2);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1455L) = num4;
			int defaultValue3 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1447L));
			int num5 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatX1", defaultValue3);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1447L) = (byte)num5;
			int defaultValue4 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1448L));
			int num6 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatY1", defaultValue4);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1448L) = (byte)num6;
			int defaultValue5 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1449L));
			int num7 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatX2", defaultValue5);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1449L) = (byte)num7;
			int defaultValue6 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1450L));
			int num8 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatY2", defaultValue6);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1450L) = (byte)num8;
			int defaultValue7 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1451L));
			int num9 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatX3", defaultValue7);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1451L) = (byte)num9;
			int defaultValue8 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1452L));
			int num10 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatY3", defaultValue8);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1452L) = (byte)num10;
			int defaultValue9 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1453L));
			int num11 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatX4", defaultValue9);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1453L) = (byte)num11;
			int defaultValue10 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1454L));
			int num12 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.ImageGbatY4", defaultValue10);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1454L) = (byte)num12;
			int defaultValue11 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1463L));
			int num13 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextTemplateType", defaultValue11);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1463L) = (byte)num13;
			int defaultValue12 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1464L));
			int num14 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatX1", defaultValue12);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1464L) = (byte)num14;
			int defaultValue13 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1465L));
			int num15 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatY1", defaultValue13);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1465L) = (byte)num15;
			int defaultValue14 = (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1466L));
			this.TextGbatX2 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatX2", defaultValue14);
			this.TextGbatY2 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatY2", this.TextGbatY2);
			this.TextGbatX3 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatX3", this.TextGbatX3);
			this.TextGbatY3 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatY3", this.TextGbatY3);
			this.TextGbatX4 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatX4", this.TextGbatX4);
			this.TextGbatY4 = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextGbatY4", this.TextGbatY4);
			this.TextMinimumSymbolArea = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMinimumSymbolArea", this.TextMinimumSymbolArea);
			this.TextMinimumSymbolWidth = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMinimumSymbolWidth", this.TextMinimumSymbolWidth);
			this.TextMinimumSymbolHeight = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMinimumSymbolHeight", this.TextMinimumSymbolHeight);
			this.TextMaximumSymbolArea = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMaximumSymbolArea", this.TextMaximumSymbolArea);
			this.TextMaximumSymbolWidth = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMaximumSymbolWidth", this.TextMaximumSymbolWidth);
			this.TextMaximumSymbolHeight = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.TextMaximumSymbolHeight", this.TextMaximumSymbolHeight);
			this.XResolution = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.XResolution", this.XResolution);
			this.YResolution = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.YResolution", this.YResolution);
			this.RemoveMarker = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.RemoveMarker", this.RemoveMarker);
			this.RemoveHeaderSegment = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.RemoveHeaderSegment", this.RemoveHeaderSegment);
			this.RemoveEopSegment = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.RemoveEopSegment", this.RemoveEopSegment);
			this.RemoveEofSegment = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.RemoveEofSegment", this.RemoveEofSegment);
			this.EnableDictionary = CodecsOptionsSerializer.ReadOption(dic, "Jbig2.Save.EnableDictionary", this.EnableDictionary);
		}

		/// <summary>Gets or sets a value that indicates whether to use typical prediction (TP) while encoding non-text area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to use typical prediction (TP) while encoding non-text area; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00017CF0 File Offset: 0x000170F0
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00017D24 File Offset: 0x00017124
		public unsafe bool ImageTypicalPredictionOn
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1442L) = (int)num;
			}
		}

		/// <summary>{NR} Gets or sets a value that specifies which template-based arithmetic encoder to use when encoding a non-text area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that specifies which template-based arithmetic encoder to use when encoding a non-text area.
		///       Currently, LEADTOOLS supports the following templates:
		///       <list type="table"><listheader><term>Value</term><description>Meaning</description></listheader><item><term>0</term><description><para>Three lines with a 16-pixel template.</para><para><img src="JBIG2Template0.gif" /></para></description></item><item><term>1</term><description><para>Three lines with a 13-pixel template.</para><para><img src="JBIG2Template1.gif" /></para></description></item><item><term>2</term><description><para>Three lines with a 10-pixel template.</para><para><img src="JBIG2Template2.gif" /></para></description></item><item><term>3</term><description><para>Two lines with a 10-pixel template.</para><para><img src="Jbig2Template3.gif" /></para></description></item></list></value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00017D7C File Offset: 0x0001717C
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00017DA4 File Offset: 0x000171A4
		public unsafe int ImageTemplateType
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1446L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1446L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the degree of loss in the compression process for non-text areas. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that determines the degree of loss in the compression process for non-text areas.
		///       The value of 0 means lossless while any other value means lossy. The default value is 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00017DD0 File Offset: 0x000171D0
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00017DFC File Offset: 0x000171FC
		public unsafe int ImageQualityFactor
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1455L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1455L) = value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A1 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A1 for non-text area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.ImageGbatY1" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00017E28 File Offset: 0x00017228
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00017E50 File Offset: 0x00017250
		public unsafe int ImageGbatX1
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1447L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1447L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A1 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A1 for non-text area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00017E7C File Offset: 0x0001727C
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x00017EA4 File Offset: 0x000172A4
		public unsafe int ImageGbatY1
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1448L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1448L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A2 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A2 for non-text area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.ImageGbatY2" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00017ED0 File Offset: 0x000172D0
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00017EF8 File Offset: 0x000172F8
		public unsafe int ImageGbatX2
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1449L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1449L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A2 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A2 for non-text area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00017F24 File Offset: 0x00017324
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00017F4C File Offset: 0x0001734C
		public unsafe int ImageGbatY2
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1450L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1450L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A3 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A3 for non-text area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.ImageGbatY3" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00017F78 File Offset: 0x00017378
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00017FA0 File Offset: 0x000173A0
		public unsafe int ImageGbatX3
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1451L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1451L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A3 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A3 for non-text area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00017FCC File Offset: 0x000173CC
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00017FF4 File Offset: 0x000173F4
		public unsafe int ImageGbatY3
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1452L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1452L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A4 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A4 for non-text area encoding..
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.ImageGbatY4" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00018020 File Offset: 0x00017420
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00018048 File Offset: 0x00017448
		public unsafe int ImageGbatX4
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1453L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1453L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A4 for non-text area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A4 for non-text area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00018074 File Offset: 0x00017474
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0001809C File Offset: 0x0001749C
		public unsafe int ImageGbatY4
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1454L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1454L) = (byte)value;
			}
		}

		/// <summary>Gets or sets a value that specifies which template-based arithmetic encoder to use when encoding a text area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that specifies which template-based arithmetic encoder to use when encoding a text area.
		///       Currently, LEADTOOLS supports the following templates:
		///       <list type="table"><listheader><term>Value</term><description>Meaning</description></listheader><item><term>0</term><description><para>Three lines with a 16-pixel template.</para><para><img src="Jbig2Template0.gif" /></para></description></item><item><term>1</term><description><para>Three lines with a 13-pixel template.</para><para><img src="Jbig2Template1.gif" /></para></description></item><item><term>2</term><description><para>Three lines with a 10-pixel template.</para><para><img src="Jbig2Template2.gif" /></para></description></item><item><term>3</term><description><para>Two lines with a 10-pixel template.</para><para><img src="Jbig2Template3.gif" /></para></description></item></list></value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x000180C8 File Offset: 0x000174C8
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x000180F0 File Offset: 0x000174F0
		public unsafe int TextTemplateType
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1463L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1463L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A1 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A1 for text-area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.TextGbatY1" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001811C File Offset: 0x0001751C
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00018144 File Offset: 0x00017544
		public unsafe int TextGbatX1
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1464L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1464L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A1 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A1 for text-area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00018170 File Offset: 0x00017570
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00018198 File Offset: 0x00017598
		public unsafe int TextGbatY1
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1465L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1465L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A2 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A2 for text-area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.TextGbatY2" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x000181C4 File Offset: 0x000175C4
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x000181EC File Offset: 0x000175EC
		public unsafe int TextGbatX2
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1466L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1466L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A2 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A2 for text-area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00018218 File Offset: 0x00017618
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00018240 File Offset: 0x00017640
		public unsafe int TextGbatY2
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1467L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1467L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A3 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A3 for text-area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.TextGbatY3" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0001826C File Offset: 0x0001766C
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00018294 File Offset: 0x00017694
		public unsafe int TextGbatX3
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1468L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1468L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A3 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A3 for text-area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x000182C0 File Offset: 0x000176C0
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x000182E8 File Offset: 0x000176E8
		public unsafe int TextGbatY3
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1469L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1469L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the X location of the adaptive template pixel A4 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the X location of the adaptive template pixel A4 for text-area encoding.
		///       Possible values range from -128 to 127 except when <see cref="P:Leadtools.Codecs.CodecsJbig2SaveOptions.TextGbatY4" /> is zero, in which case they range from –128 to -1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00018314 File Offset: 0x00017714
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0001833C File Offset: 0x0001773C
		public unsafe int TextGbatX4
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1470L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1470L) = (byte)value;
			}
		}

		/// <summary>Gets or sets the Y location of the adaptive template pixel A4 for text-area encoding. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer that represents the Y location of the adaptive template pixel A4 for text-area encoding.
		///       Possible values range from -128 to 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00018368 File Offset: 0x00017768
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00018390 File Offset: 0x00017790
		public unsafe int TextGbatY4
		{
			get
			{
				return (int)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1471L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1471L) = (byte)value;
			}
		}

		/// <summary>Gets or sets a value indicating the minimum text symbol area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the minimum text symbol area, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x000183BC File Offset: 0x000177BC
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x000183E8 File Offset: 0x000177E8
		public unsafe int TextMinimumSymbolArea
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1472L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1472L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the minimum text symbol width. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the minimum text symbol width, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00018414 File Offset: 0x00017814
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00018440 File Offset: 0x00017840
		public unsafe int TextMinimumSymbolWidth
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1476L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1476L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the minimum text symbol height. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the minimum text symbol height, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001846C File Offset: 0x0001786C
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00018498 File Offset: 0x00017898
		public unsafe int TextMinimumSymbolHeight
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1480L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1480L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum text symbol area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the maximum text symbol area, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000184C4 File Offset: 0x000178C4
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x000184F0 File Offset: 0x000178F0
		public unsafe int TextMaximumSymbolArea
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1484L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1484L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum text symbol width. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the maximum text symbol width, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0001851C File Offset: 0x0001791C
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00018548 File Offset: 0x00017948
		public unsafe int TextMaximumSymbolWidth
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1488L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1488L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum text symbol height. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the maximum text symbol height, in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00018574 File Offset: 0x00017974
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x000185A0 File Offset: 0x000179A0
		public unsafe int TextMaximumSymbolHeight
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1492L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1492L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum difference allowed to map a text symbol to a dictionary symbol. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that indicates the maximum allowable difference to map a text symbol to a dictionary symbol, in percent.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x000185CC File Offset: 0x000179CC
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000185F8 File Offset: 0x000179F8
		public unsafe int TextDifferentialThreshold
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1496L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1496L) = value;
			}
		}

		/// <summary>Gets or sets the degree of loss in the compression process for a text area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that determines the degree of the loss in the compression process for a text area.
		///       The value of 0 means lossless while any other value means lossy. The default value is 0.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00018624 File Offset: 0x00017A24
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00018650 File Offset: 0x00017A50
		public unsafe int TextQualityFactor
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1500L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1500L) = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to remove unrepeated symbols from the dictionary. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to remove unrepeated symbols from the dictionary; otherwise, false.
		///       </value>
		/// <remarks>
		///       Set this value to true to have those symbols in the dictionary which do not have any match in the image removed from the text dictionary to be encoded as non-text, resulting in a smaller file size.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001867C File Offset: 0x00017A7C
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000186B8 File Offset: 0x00017AB8
		public unsafe bool TextRemoveUnrepeatedSymbol
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L) & 4096) == 4096) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L));
				if (value)
				{
					num |= 4096U;
				}
				else
				{
					num &= 4294963199U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to keep all dictionary symbols. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to keep all dictionary symbols; otherwise, false.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00018718 File Offset: 0x00017B18
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00018754 File Offset: 0x00017B54
		public unsafe bool TextKeepAllSymbols
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L) & 8192) == 8192) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L));
				if (value)
				{
					num |= 8192U;
				}
				else
				{
					num &= 4294959103U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1459L) = (int)num;
			}
		}

		/// <summary>Gets or sets the reference image X resolution which JBIG2 options were set according to it. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that represents the image X resolution to be used when setting JBIG2 options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000187B4 File Offset: 0x00017BB4
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000187E0 File Offset: 0x00017BE0
		public unsafe int XResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1504L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1504L) = value;
			}
		}

		/// <summary>Gets or sets the reference image Y resolution which JBIG2 options were set according to it. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An integer value that represents the image Y resolution to be used when setting JBIG2 options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001880C File Offset: 0x00017C0C
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00018838 File Offset: 0x00017C38
		public unsafe int YResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1508L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1508L) = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to remove the two bytes marker from generic region segment data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to remove the two bytes marker from generic region segment data; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00018864 File Offset: 0x00017C64
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00018898 File Offset: 0x00017C98
		public unsafe bool RemoveMarker
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to remove the JBIG2 header segment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to remove the JBIG2 header segment; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x000188F0 File Offset: 0x00017CF0
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00018924 File Offset: 0x00017D24
		public unsafe bool RemoveHeaderSegment
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 2) == 2) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L));
				if (value)
				{
					num |= 2U;
				}
				else
				{
					num &= 4294967293U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to remove the End of Page segment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to remove the End of Page segment; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0001897C File Offset: 0x00017D7C
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x000189B0 File Offset: 0x00017DB0
		public unsafe bool RemoveEopSegment
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 4) == 4) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L));
				if (value)
				{
					num |= 4U;
				}
				else
				{
					num &= 4294967291U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to remove the End of File segment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to remove the End of File segment; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00018A08 File Offset: 0x00017E08
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00018A3C File Offset: 0x00017E3C
		public unsafe bool RemoveEofSegment
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 8) == 8) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L));
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to enable the encoder to use the text symbol dictionary. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to to enable the encoder to use the text symbol dictionary; otherwise, false.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" />.</example>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00018A94 File Offset: 0x00017E94
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00018AD0 File Offset: 0x00017ED0
		public unsafe bool EnableDictionary
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1512L) = (int)num;
			}
		}

		// Token: 0x04000858 RID: 2136
		private CodecsOptions _owner;
	}
}
