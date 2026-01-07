using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class GS1DatabarStackedBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000073C8 File Offset: 0x000067C8
		public override string FriendlyName
		{
			get
			{
				return "GS1 Databar Stacked";
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000073DC File Offset: 0x000067DC
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.GS1DatabarStacked,
				BarcodeSymbology.GS1DatabarExpandedStacked
			};
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00010B90 File Offset: 0x0000FF90
		public override object Clone()
		{
			GS1DatabarStackedBarcodeReadOptions gs1DatabarStackedBarcodeReadOptions = new GS1DatabarStackedBarcodeReadOptions();
			this.CopyTo(gs1DatabarStackedBarcodeReadOptions);
			return gs1DatabarStackedBarcodeReadOptions;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00010BAC File Offset: 0x0000FFAC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			GS1DatabarStackedBarcodeReadOptions gs1DatabarStackedBarcodeReadOptions = options as GS1DatabarStackedBarcodeReadOptions;
			if (gs1DatabarStackedBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			gs1DatabarStackedBarcodeReadOptions._searchDirection = this._searchDirection;
			gs1DatabarStackedBarcodeReadOptions._enableFastMode = this._enableFastMode;
			gs1DatabarStackedBarcodeReadOptions._granularity = this._granularity;
			gs1DatabarStackedBarcodeReadOptions._returnCheckDigit = this._returnCheckDigit;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00010C14 File Offset: 0x00010014
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			bool enableFastMode = this._enableFastMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableFastMode", StringHelper.FromBoolean(enableFastMode)));
			int granularity = this._granularity;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Granularity", StringHelper.FromInt32(granularity)));
			BarcodeReturnCheckDigit returnCheckDigit = this._returnCheckDigit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReturnCheckDigit", StringHelper.FromEnum(returnCheckDigit)));
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00010CC0 File Offset: 0x000100C0
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SearchDirection")
				{
					BarcodeSearchDirection searchDirection = StringHelper.ToEnum<BarcodeSearchDirection>(keyValuePair.Value);
					this._searchDirection = searchDirection;
				}
				else if (keyValuePair.Key == "EnableFastMode")
				{
					bool enableFastMode = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableFastMode = enableFastMode;
				}
				else if (keyValuePair.Key == "Granularity")
				{
					this.Granularity = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ReturnCheckDigit")
				{
					BarcodeReturnCheckDigit returnCheckDigit = StringHelper.ToEnum<BarcodeReturnCheckDigit>(keyValuePair.Value);
					this._returnCheckDigit = returnCheckDigit;
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000073FC File Offset: 0x000067FC
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00007410 File Offset: 0x00006810
		[DisplayName("Search direction")]
		[Category("\t\t\t\t\tDirection")]
		[Description("Direction to search for barcodes")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeSearchDirection.Horizontal)]
		public BarcodeSearchDirection SearchDirection
		{
			get
			{
				return this._searchDirection;
			}
			set
			{
				this._searchDirection = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00007424 File Offset: 0x00006824
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00007438 File Offset: 0x00006838
		[Category("\t\t\tOptions")]
		[Description("Fast barcode reading (recommended). It is suitable for most barcode qualities either good or poor")]
		[DefaultValue(true)]
		[DisplayName("Enable fast mode")]
		public bool EnableFastMode
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableFastMode;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableFastMode = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000744C File Offset: 0x0000684C
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00007460 File Offset: 0x00006860
		[Description("Number of scanned lines per column to skip when reading a barcode. A value of 9 means that each tenth line will be scanned when looking for a barcode. Scanning every line will slow the search process while skipping too many lines may skip over the barcode. Must be a value greater than or equal to 1")]
		[DefaultValue(9)]
		[Category("\t\t\tOptions")]
		[DisplayName("Granularity")]
		public int Granularity
		{
			get
			{
				return this._granularity;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._granularity = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00007490 File Offset: 0x00006890
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x000074A4 File Offset: 0x000068A4
		[Description("Controls if the error check digit is returned as part of the data string when reading a barcode.")]
		[Category("\t\tError Checking and Correction")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeReturnCheckDigit.Default)]
		[DisplayName("Return Check Digit")]
		public BarcodeReturnCheckDigit ReturnCheckDigit
		{
			get
			{
				return this._returnCheckDigit;
			}
			set
			{
				this._returnCheckDigit = value;
			}
		}

		// Token: 0x04000638 RID: 1592
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x04000639 RID: 1593
		private bool _enableFastMode = true;

		// Token: 0x0400063A RID: 1594
		private int _granularity = 9;

		// Token: 0x0400063B RID: 1595
		private BarcodeReturnCheckDigit _returnCheckDigit = BarcodeReturnCheckDigit.Default;
	}
}
