using System;
using System.IO;
using System.Windows.Forms;
using Leadtools;
using Leadtools.Barcode;
using Leadtools.Codecs;
using Leadtools.Forms;

namespace BarcodeLibs
{
	// Token: 0x02000002 RID: 2
	public class BarcodeCreator
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static byte[] CreateBarcode(BarcodeSymbology _BarcodeSymbology, string value, int resolution, int Width, int Height, bool Save2File, bool usingMemory, ref string ErrMsg)
		{
			ErrMsg = "";
			BarcodeEngine barcodeEngine = new BarcodeEngine();
			RasterImage rasterImage = RasterImage.Create((int)(8.5 * (double)resolution), (int)(11.0 * (double)resolution), 1, resolution, RasterColor.FromKnownColor((RasterKnownColor)4294967295U));
			BarcodeData barcodeData = new BarcodeData();
			barcodeData.Symbology = _BarcodeSymbology;
			barcodeData.Value = value;
			barcodeData.Bounds = new LogicalRectangle(10.0, 10.0, (double)Width, (double)Height, LogicalUnit.Pixel);
			OneDBarcodeWriteOptions oneDBarcodeWriteOptions = new OneDBarcodeWriteOptions();
			oneDBarcodeWriteOptions.EnableErrorCheck = true;
			oneDBarcodeWriteOptions.TextPosition = BarcodeOutputTextPosition.None;
			byte[] result;
			try
			{
				string text = AppDomain.CurrentDomain.BaseDirectory + "\\barcode.tif";
				barcodeEngine.Writer.WriteBarcode(rasterImage, barcodeData, oneDBarcodeWriteOptions);
				if (usingMemory)
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (RasterCodecs rasterCodecs = new RasterCodecs())
						{
							rasterCodecs.Save(rasterImage, memoryStream, RasterImageFormat.Tif, rasterImage.BitsPerPixel);
							result = memoryStream.ToArray();
							if (Save2File)
							{
								rasterCodecs.Save(rasterImage, text, RasterImageFormat.Tif, rasterImage.BitsPerPixel);
							}
						}
					}
				}
				else
				{
					using (RasterCodecs rasterCodecs = new RasterCodecs())
					{
						rasterCodecs.Save(rasterImage, text, RasterImageFormat.Tif, rasterImage.BitsPerPixel);
						result = File.ReadAllBytes(text);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				ErrMsg = ex.Message;
				return null;
			}
			return result;
		}
	}
}
