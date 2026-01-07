using System;

namespace Leadtools
{
	/// <summary>Indicates the optional LEADTOOLS feature to check. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       For more information, refer to <see cref="T:Leadtools.Topics.UnlockingSpecialLEADFeatures">Unlocking Special LEAD Features</see> and <see cref="T:Leadtools.Topics.ASpecialNoteaboutLoading12and16BitGrayscaleImages">A Special Note about Loading 12 and 16 Bit Grayscale Images</see>.
	///       </remarks>
	/// <noexample />
	// Token: 0x020002AA RID: 682
	public enum RasterSupportType
	{
		// Token: 0x04000AC9 RID: 2761
		MultimediaStreaming = 35,
		// Token: 0x04000ACA RID: 2762
		Hl7 = 34,
		// Token: 0x04000ACB RID: 2763
		Basic = 33,
		// Token: 0x04000ACC RID: 2764
		AppStore = 32,
		/// <summary>
		///       Support for LEADTOOLS Cloud SDK.
		///       </summary>
		// Token: 0x04000ACD RID: 2765
		Cloud = 31,
		/// <summary>
		///       Support for the Vector Features and Vector file formats. available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000ACE RID: 2766
		Vector = 30,
		/// <summary>
		///       Support for CCOW features.
		///       </summary>
		// Token: 0x04000ACF RID: 2767
		Ccow = 29,
		/// <summary>
		///       Support for everything unlocked by L_SUPPORT_MEDICAL, plus support for DICOM Network Communication.
		///       </summary>
		// Token: 0x04000AD0 RID: 2768
		DicomCommunication = 28,
		/// <summary>
		///       Support for Medical 3D features.
		///       </summary>
		// Token: 0x04000AD1 RID: 2769
		Medical3d = 27,
		/// <summary>
		///       Support for the DICOM file format, document, and all medical features excluding DICOM Communication. Also includes support for 12 bit grayscale, 16-bit grayscale, 48-bit color and 64-bit images.
		///       </summary>
		// Token: 0x04000AD2 RID: 2770
		Medical = 26,
		/// <summary>
		///       Support for Data DVD Writing.  Available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000AD3 RID: 2771
		MediaWriter = 25,
		/// <summary>
		///       Support for Forms Recognition and Processing functionality. Available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000AD4 RID: 2772
		Forms = 24,
		/// <summary>
		///       Support for LEADTOOLS Virtual Network Printer Driver functionality.
		///       </summary>
		// Token: 0x04000AD5 RID: 2773
		PrintDriverNetwork = 23,
		/// <summary>
		///       Support for LEADTOOLS Virtual Printer Driver functionality on Windows Server.
		///       </summary>
		// Token: 0x04000AD6 RID: 2774
		PrintDriverServer = 22,
		/// <summary>
		///       Support for LEADTOOLS Virtual Printer Driver functionality.
		///       </summary>
		// Token: 0x04000AD7 RID: 2775
		PrintDriver = 21,
		/// <summary>
		///       Support for PDF output when using the LEADTOOLS Document Writer functionality.
		///       </summary>
		// Token: 0x04000AD8 RID: 2776
		DocumentWritersPdf = 20,
		/// <summary>
		///       Support for LEADTOOLS Document Writer functionality.
		///       </summary>
		// Token: 0x04000AD9 RID: 2777
		DocumentWriters = 19,
		/// <summary>
		///       Support for the ICR Module within the OCR Professional engine. This supports the recognition of handwritten text. Available in selected LEADTOOLS products
		///       </summary>
		// Token: 0x04000ADA RID: 2778
		IcrProfessional = 18,
		/// <summary>
		///       Support for the ICR Module within the OCR Plus engine. This supports the recognition of handwritten text. Available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000ADB RID: 2779
		IcrPlus = 17,
		/// <summary>
		///       Support for the LEADTOOLS OMR Module. This supports the recognition of check boxes. Available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000ADC RID: 2780
		Omr = 16,
		/// <summary>
		///       Support for saving OCR results from the OCR Arabic engine as a PDF file. This license is in addition to the cost of the OCR Plugin or Document Imaging.
		///       </summary>
		// Token: 0x04000ADD RID: 2781
		OcrArabicPdfOutput = 15,
		/// <summary>
		///       Support for saving OCR results from the OCR Professional and Professional Asian engines as a PDF file. This license is in addition to the cost of the OCR Plugin or Document Imaging.
		///       </summary>
		// Token: 0x04000ADE RID: 2782
		OcrProfessionalPdfOutput = 14,
		/// <summary>
		///       Support for saving OCR results from the OCR Plus engine as a PDF file. This license is in addition to the cost of the OCR Plugin or Document Imaging.
		///       </summary>
		// Token: 0x04000ADF RID: 2783
		OcrPlusPdfOutput = 13,
		/// <summary>
		///       Support for saving OCR results from the OCR Advantage engine as a PDF file. This license is in addition to the cost of the OCR Plugin or Document Imaging.
		///       </summary>
		// Token: 0x04000AE0 RID: 2784
		OcrAdvantagePdfOutput = 12,
		/// <summary>
		///       Support for Arabic OCR.
		///       </summary>
		// Token: 0x04000AE1 RID: 2785
		OcrArabic = 11,
		/// <summary>
		///       Support for the OCR Professional engine to recognize Asian text. Available in selected LEADTOOLS products.
		///       </summary>
		// Token: 0x04000AE2 RID: 2786
		OcrProfessionalAsian = 10,
		/// <summary>
		///       Support for the OCR features provided by the OCR Professional engine. OCR add-on to Document and Medical Imaging toolkits.
		///       </summary>
		// Token: 0x04000AE3 RID: 2787
		OcrProfessional = 9,
		/// <summary>
		///       Support for the OCR features provided by the OCR Plus engine. OCR add-on to Document and Medical Imaging toolkits.
		///       </summary>
		// Token: 0x04000AE4 RID: 2788
		OcrPlus = 8,
		/// <summary>
		///       Support for the OCR features provided by the OCR Advantage engine. OCR add-on to Document and Medical Imaging toolkits.
		///       </summary>
		// Token: 0x04000AE5 RID: 2789
		OcrAdvantage = 7,
		/// <summary>
		///       Support for the JBIG2 file format.
		///       </summary>
		// Token: 0x04000AE6 RID: 2790
		Jbig2 = 6,
		/// <summary>
		///       Support for advanced PDF  features.
		///       </summary>
		// Token: 0x04000AE7 RID: 2791
		PdfAdvanced = 5,
		/// <summary>
		///       Support for saving raster images as a PDF file. Available in selected LEADTOOLS products.  Includes support for MRC PDF compression and JBIG2 support.
		///       </summary>
		// Token: 0x04000AE8 RID: 2792
		RasterPdfSave = 4,
		/// <summary>
		///       Support for loading PDF, PS and EPS file formats as raster images. Available in the LEADTOOLS PDF Plug in. If this support is locked, the PDF, PS and EPS files will not be loaded.
		///       </summary>
		// Token: 0x04000AE9 RID: 2793
		RasterPdfRead = 3,
		/// <summary>
		///       Support for reading and writing 2D bar codes. This is available in the LEADTOOLS Barcode 2D Module.
		///       </summary>
		// Token: 0x04000AEA RID: 2794
		Barcodes2D = 2,
		/// <summary>
		///       Support for reading and writing Linear bar codes. This is available in the LEADTOOLS Barcode 1D Module.
		///       </summary>
		// Token: 0x04000AEB RID: 2795
		Barcodes1D = 1,
		/// <summary>
		///       Support for LEADTOOLS Document features (ABC, ABIC, JPEG 2000, JBIG2, NITF, CMW, Document Cleanup, Annotations, Windows Phone, Silverlight, JPIP and more). A LEADTOOLS Document license is required.
		///       </summary>
		// Token: 0x04000AEC RID: 2796
		Document = 0
	}
}
