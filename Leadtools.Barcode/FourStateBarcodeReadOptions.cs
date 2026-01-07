using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000212 RID: 530
	[Serializable]
	public class FourStateBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00007204 File Offset: 0x00006604
		public override string FriendlyName
		{
			get
			{
				return "4-State";
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00007218 File Offset: 0x00006618
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.AustralianPost4State,
				BarcodeSymbology.RoyalMail4State,
				BarcodeSymbology.USPS4State
			};
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001072C File Offset: 0x0000FB2C
		public override object Clone()
		{
			FourStateBarcodeReadOptions fourStateBarcodeReadOptions = new FourStateBarcodeReadOptions();
			this.CopyTo(fourStateBarcodeReadOptions);
			return fourStateBarcodeReadOptions;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00010748 File Offset: 0x0000FB48
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			FourStateBarcodeReadOptions fourStateBarcodeReadOptions = options as FourStateBarcodeReadOptions;
			if (fourStateBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			fourStateBarcodeReadOptions._searchDirection = this._searchDirection;
			fourStateBarcodeReadOptions._granularity = this._granularity;
			fourStateBarcodeReadOptions._returnCheckDigit = this._returnCheckDigit;
			fourStateBarcodeReadOptions._australianPostCIFEncoding = this._australianPostCIFEncoding;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000107B0 File Offset: 0x0000FBB0
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			int granularity = this._granularity;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Granularity", StringHelper.FromInt32(granularity)));
			BarcodeReturnCheckDigit returnCheckDigit = this._returnCheckDigit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReturnCheckDigit", StringHelper.FromEnum(returnCheckDigit)));
			AustralianPost4StateBarcodeCIFEncoding australianPostCIFEncoding = this._australianPostCIFEncoding;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "AustralianPostCIFEncoding", StringHelper.FromEnum(australianPostCIFEncoding)));
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00010864 File Offset: 0x0000FC64
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SearchDirection")
				{
					BarcodeSearchDirection searchDirection = StringHelper.ToEnum<BarcodeSearchDirection>(keyValuePair.Value);
					this._searchDirection = searchDirection;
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
				else if (keyValuePair.Key == "AustralianPostCIFEncoding")
				{
					AustralianPost4StateBarcodeCIFEncoding australianPostCIFEncoding = StringHelper.ToEnum<AustralianPost4StateBarcodeCIFEncoding>(keyValuePair.Value);
					this._australianPostCIFEncoding = australianPostCIFEncoding;
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000723C File Offset: 0x0000663C
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00007250 File Offset: 0x00006650
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Search direction")]
		[Description("Direction to search for barcodes")]
		[Category("\t\t\t\t\tDirection")]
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00007264 File Offset: 0x00006664
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00007278 File Offset: 0x00006678
		[Description("Number of scanned lines per column to skip when reading a barcode. A value of 9 means that each tenth line will be scanned when looking for a barcode. Scanning every line will slow the search process while skipping too many lines may skip over the barcode. Must be a value greater than or equal to 1")]
		[DefaultValue(9)]
		[DisplayName("Granularity")]
		[Category("\t\t\tOptions")]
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000072A8 File Offset: 0x000066A8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x000072BC File Offset: 0x000066BC
		[DisplayName("Return Check Digit")]
		[DefaultValue(BarcodeReturnCheckDigit.Default)]
		[Category("\t\tError Checking and Correction")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Description("Controls if the error check digit is returned as part of the data string when reading a barcode.")]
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x000072D0 File Offset: 0x000066D0
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x000072E4 File Offset: 0x000066E4
		[DisplayName("Australian Post CIF Encoding")]
		[Category("\tAustralian Post 4-State Options")]
		[DefaultValue(AustralianPost4StateBarcodeCIFEncoding.CTable)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Description("Australian Post Customer Information Field (CIF) Encoding/Decoding table")]
		public AustralianPost4StateBarcodeCIFEncoding AustralianPostCIFEncoding
		{
			get
			{
				return this._australianPostCIFEncoding;
			}
			set
			{
				this._australianPostCIFEncoding = value;
			}
		}

		// Token: 0x04000631 RID: 1585
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x04000632 RID: 1586
		private int _granularity = 9;

		// Token: 0x04000633 RID: 1587
		private BarcodeReturnCheckDigit _returnCheckDigit = BarcodeReturnCheckDigit.Default;

		// Token: 0x04000634 RID: 1588
		private AustralianPost4StateBarcodeCIFEncoding _australianPostCIFEncoding = AustralianPost4StateBarcodeCIFEncoding.CTable;
	}
}
