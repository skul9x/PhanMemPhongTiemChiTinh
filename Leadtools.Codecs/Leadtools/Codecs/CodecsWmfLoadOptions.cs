using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading WMF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsWmfOptions" />.</example>
	// Token: 0x0200026B RID: 619
	public class CodecsWmfLoadOptions
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x00025DF8 File Offset: 0x000251F8
		internal CodecsWmfLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsWmfLoadOptions()
		{
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00025CDC File Offset: 0x000250DC
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Wmf.Load.XResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L));
			CodecsOptionsSerializer.WriteOption(dic, "Wmf.Load.YResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L));
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00025D38 File Offset: 0x00025138
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L);
			int num = CodecsOptionsSerializer.ReadOption(dic, "Wmf.Load.XResolution", defaultValue);
			if (num < 0)
			{
				throw new ArgumentException("XResolution must be greater than 0", "XResolution");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L) = num;
			int defaultValue2 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L);
			int num2 = CodecsOptionsSerializer.ReadOption(dic, "Wmf.Load.YResolution", defaultValue2);
			if (num2 < 0)
			{
				throw new ArgumentException("YResolution must be greater than 0", "YResolution");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L) = num2;
		}

		/// <summary>Gets or sets the horizontal resolution (DPI) to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The horizontal resolution (DPI) to load.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsWmfOptions" />.</example>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0001B6C8 File Offset: 0x0001AAC8
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x00025E14 File Offset: 0x00025214
		public unsafe int XResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("XResolution must be greater than 0", "XResolution");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L) = value;
			}
		}

		/// <summary>Gets or sets the vertical (DPI) to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The vertical resolution (DPI) to load.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsWmfOptions" />.</example>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0001B6F0 File Offset: 0x0001AAF0
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00025E54 File Offset: 0x00025254
		public unsafe int YResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("YResolution must be greater than 0", "YResolution");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L) = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0001B718 File Offset: 0x0001AB18
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00025E94 File Offset: 0x00025294
		public unsafe int Resolution
		{
			get
			{
				CodecsOptions owner = this._owner;
				return (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L) <= *(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L)) ? (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L)) : (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L));
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Resolution must be greater than 0", "Resolution");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 20L) = value;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 24L) = value;
			}
		}

		// Token: 0x04000883 RID: 2179
		private CodecsOptions _owner;
	}
}
