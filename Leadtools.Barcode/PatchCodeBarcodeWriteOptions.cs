using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	public class PatchCodeBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00007F8C File Offset: 0x0000738C
		public override string FriendlyName
		{
			get
			{
				return "Patch Code";
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00007FA0 File Offset: 0x000073A0
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PatchCode
			};
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001276C File Offset: 0x00011B6C
		public override object Clone()
		{
			PatchCodeBarcodeWriteOptions patchCodeBarcodeWriteOptions = new PatchCodeBarcodeWriteOptions();
			this.CopyTo(patchCodeBarcodeWriteOptions);
			return patchCodeBarcodeWriteOptions;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00012788 File Offset: 0x00011B88
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PatchCodeBarcodeWriteOptions patchCodeBarcodeWriteOptions = options as PatchCodeBarcodeWriteOptions;
			if (patchCodeBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			patchCodeBarcodeWriteOptions._useXModule = this._useXModule;
			patchCodeBarcodeWriteOptions._xModule = this._xModule;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000127D8 File Offset: 0x00011BD8
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			bool useXModule = this._useXModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseXModule", StringHelper.FromBoolean(useXModule)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00012830 File Offset: 0x00011C30
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "UseXModule")
				{
					bool useXModule = StringHelper.ToBoolean(keyValuePair.Value);
					this._useXModule = useXModule;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00007FBC File Offset: 0x000073BC
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00007FD0 File Offset: 0x000073D0
		[Category("\t\t\tSize")]
		[DisplayName("Use XModule")]
		[DefaultValue(false)]
		[Description("If true, use XModule. Otherwise, the size of the barcode will be calculated to fit the bounds.")]
		public bool UseXModule
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._useXModule;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._useXModule = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00007FE4 File Offset: 0x000073E4
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00007FF8 File Offset: 0x000073F8
		[DefaultValue(30)]
		[Description("Size of the smallest bar when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[Category("\t\t\tSize")]
		[DisplayName("XModule")]
		public int XModule
		{
			get
			{
				return this._xModule;
			}
			set
			{
				if (value <= 100)
				{
					this._xModule = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 100");
			}
		}

		// Token: 0x0400066E RID: 1646
		private bool _useXModule = false;

		// Token: 0x0400066F RID: 1647
		private int _xModule = 30;
	}
}
