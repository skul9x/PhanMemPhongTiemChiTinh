using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021F RID: 543
	[Serializable]
	public class PostNetPlanetBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0000867C File Offset: 0x00007A7C
		public override string FriendlyName
		{
			get
			{
				return "POSTNET and Planet";
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00008690 File Offset: 0x00007A90
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PostNet,
				BarcodeSymbology.Planet
			};
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00013808 File Offset: 0x00012C08
		public override object Clone()
		{
			PostNetPlanetBarcodeWriteOptions postNetPlanetBarcodeWriteOptions = new PostNetPlanetBarcodeWriteOptions();
			this.CopyTo(postNetPlanetBarcodeWriteOptions);
			return postNetPlanetBarcodeWriteOptions;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00013824 File Offset: 0x00012C24
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PostNetPlanetBarcodeWriteOptions postNetPlanetBarcodeWriteOptions = options as PostNetPlanetBarcodeWriteOptions;
			if (postNetPlanetBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			postNetPlanetBarcodeWriteOptions._useXModule = this._useXModule;
			postNetPlanetBarcodeWriteOptions._xModule = this._xModule;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00013874 File Offset: 0x00012C74
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			bool useXModule = this._useXModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseXModule", StringHelper.FromBoolean(useXModule)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000138CC File Offset: 0x00012CCC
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000086B0 File Offset: 0x00007AB0
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x000086C4 File Offset: 0x00007AC4
		[DisplayName("Use XModule")]
		[Category("\t\t\tSize")]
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x000086D8 File Offset: 0x00007AD8
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000086EC File Offset: 0x00007AEC
		[Description("Size of the smallest bar when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[Category("\t\t\tSize")]
		[DefaultValue(30)]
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

		// Token: 0x0400068E RID: 1678
		private bool _useXModule = false;

		// Token: 0x0400068F RID: 1679
		private int _xModule = 30;
	}
}
