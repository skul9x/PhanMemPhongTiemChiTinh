using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class GS1DatabarStackedBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x000074B8 File Offset: 0x000068B8
		public override string FriendlyName
		{
			get
			{
				return "GS1 Databar Stacked";
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000074CC File Offset: 0x000068CC
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.GS1DatabarStacked,
				BarcodeSymbology.GS1DatabarExpandedStacked
			};
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00010DF4 File Offset: 0x000101F4
		public override object Clone()
		{
			GS1DatabarStackedBarcodeWriteOptions gs1DatabarStackedBarcodeWriteOptions = new GS1DatabarStackedBarcodeWriteOptions();
			this.CopyTo(gs1DatabarStackedBarcodeWriteOptions);
			return gs1DatabarStackedBarcodeWriteOptions;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00010E10 File Offset: 0x00010210
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			GS1DatabarStackedBarcodeWriteOptions gs1DatabarStackedBarcodeWriteOptions = options as GS1DatabarStackedBarcodeWriteOptions;
			if (gs1DatabarStackedBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			gs1DatabarStackedBarcodeWriteOptions._useXModule = this._useXModule;
			gs1DatabarStackedBarcodeWriteOptions._xModule = this._xModule;
			gs1DatabarStackedBarcodeWriteOptions._setLinkageBit = this._setLinkageBit;
			gs1DatabarStackedBarcodeWriteOptions._useStackedOmniDirectionalFormat = this._useStackedOmniDirectionalFormat;
			gs1DatabarStackedBarcodeWriteOptions._expandedStackedRowsCount = this._expandedStackedRowsCount;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00010E84 File Offset: 0x00010284
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			bool useXModule = this._useXModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseXModule", StringHelper.FromBoolean(useXModule)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			bool setLinkageBit = this._setLinkageBit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SetLinkageBit", StringHelper.FromBoolean(setLinkageBit)));
			bool useStackedOmniDirectionalFormat = this._useStackedOmniDirectionalFormat;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseStackedOmniDirectionalFormat", StringHelper.FromBoolean(useStackedOmniDirectionalFormat)));
			int expandedStackedRowsCount = this._expandedStackedRowsCount;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ExpandedStackedRowsCount", StringHelper.FromInt32(expandedStackedRowsCount)));
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00010F48 File Offset: 0x00010348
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
				else if (keyValuePair.Key == "SetLinkageBit")
				{
					bool setLinkageBit = StringHelper.ToBoolean(keyValuePair.Value);
					this._setLinkageBit = setLinkageBit;
				}
				else if (keyValuePair.Key == "UseStackedOmniDirectionalFormat")
				{
					bool useStackedOmniDirectionalFormat = StringHelper.ToBoolean(keyValuePair.Value);
					this._useStackedOmniDirectionalFormat = useStackedOmniDirectionalFormat;
				}
				else if (keyValuePair.Key == "ExpandedStackedRowsCount")
				{
					this.ExpandedStackedRowsCount = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x000074EC File Offset: 0x000068EC
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00007500 File Offset: 0x00006900
		[Category("\t\t\tSize")]
		[Description("If true, use XModule. Otherwise, the size of the barcode will be calculated to fit the bounds.")]
		[DefaultValue(false)]
		[DisplayName("Use XModule")]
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00007514 File Offset: 0x00006914
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00007528 File Offset: 0x00006928
		[Category("\t\t\t\tSize")]
		[DisplayName("XModule")]
		[DefaultValue(30)]
		[Description("Size of the smallest bar when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000755C File Offset: 0x0000695C
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00007570 File Offset: 0x00006970
		[DisplayName("Set linkage bit")]
		[Description("Set the linkage bit when writing the barcode")]
		[Category("\t\t\tOptions")]
		[DefaultValue(false)]
		public bool SetLinkageBit
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._setLinkageBit;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._setLinkageBit = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00007584 File Offset: 0x00006984
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00007598 File Offset: 0x00006998
		[DisplayName("Stacked Omni-directional format")]
		[Description("If true, Write two-row in Stacked Omni-directional format when writing the barcode. Otherwise, Stacked format will be written")]
		[Category("\t\tStacked Options")]
		[DefaultValue(false)]
		public bool UseStackedOmniDirectionalFormat
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._useStackedOmniDirectionalFormat;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._useStackedOmniDirectionalFormat = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x000075AC File Offset: 0x000069AC
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x000075C0 File Offset: 0x000069C0
		[DisplayName("Expanded Stacked rows")]
		[DefaultValue(2)]
		[Description("Number of rows to write for GS1 Databar Expanded Stacked format. Must be a value greater than or equal to 1 and less than or equal to 6")]
		[Category("\t\tExpanded Stacked Options")]
		public int ExpandedStackedRowsCount
		{
			get
			{
				return this._expandedStackedRowsCount;
			}
			set
			{
				if (value - 1 <= 5)
				{
					this._expandedStackedRowsCount = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1 and less than or equal to 6");
			}
		}

		// Token: 0x0400063C RID: 1596
		private bool _useXModule = false;

		// Token: 0x0400063D RID: 1597
		private int _xModule = 30;

		// Token: 0x0400063E RID: 1598
		private bool _setLinkageBit = false;

		// Token: 0x0400063F RID: 1599
		private bool _useStackedOmniDirectionalFormat = false;

		// Token: 0x04000640 RID: 1600
		private int _expandedStackedRowsCount = 2;
	}
}
