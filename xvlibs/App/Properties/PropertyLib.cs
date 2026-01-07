using System;
using System.IO;
using System.Xml.Serialization;
using CmLibs;

namespace App.Properties
{
	// Token: 0x0200005C RID: 92
	public class PropertyLib
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x0000ED88 File Offset: 0x0000CF88
		public static ScaleProperty GetScaleProperty()
		{
			ScaleProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ScaleProperty scaleProperty = new ScaleProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, scaleProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = scaleProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(scaleProperty.GetType());
					scaleProperty = (ScaleProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = scaleProperty;
				}
			}
			catch (Exception ex)
			{
				result = new ScaleProperty();
			}
			return result;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000EE34 File Offset: 0x0000D034
		public static WLProperty GetWLProperty()
		{
			WLProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				WLProperty wlproperty = new WLProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, wlproperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = wlproperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(wlproperty.GetType());
					wlproperty = (WLProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = wlproperty;
				}
			}
			catch (Exception ex)
			{
				result = new WLProperty();
			}
			return result;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		public static ConvertProperty GetConvertProperty()
		{
			ConvertProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ConvertProperty convertProperty = new ConvertProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, convertProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = convertProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(convertProperty.GetType());
					convertProperty = (ConvertProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = convertProperty;
				}
			}
			catch (Exception ex)
			{
				result = new ConvertProperty();
			}
			return result;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000EF8C File Offset: 0x0000D18C
		public static ThumbProperty GetThumbProperty()
		{
			ThumbProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ThumbProperty thumbProperty = new ThumbProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, thumbProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = thumbProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(thumbProperty.GetType());
					thumbProperty = (ThumbProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = thumbProperty;
				}
			}
			catch (Exception ex)
			{
				result = new ThumbProperty();
			}
			return result;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000F038 File Offset: 0x0000D238
		public static AlphaProperty GetAlphaProperty()
		{
			AlphaProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				AlphaProperty alphaProperty = new AlphaProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, alphaProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = alphaProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(alphaProperty.GetType());
					alphaProperty = (AlphaProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = alphaProperty;
				}
			}
			catch (Exception ex)
			{
				result = new AlphaProperty();
			}
			return result;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		public static PrintProperty GetPrintProperty()
		{
			PrintProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				PrintProperty printProperty = new PrintProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, printProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = printProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(printProperty.GetType());
					printProperty = (PrintProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = printProperty;
				}
			}
			catch (Exception ex)
			{
				result = new PrintProperty();
			}
			return result;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000F190 File Offset: 0x0000D390
		public static void SaveProperty(object _Property)
		{
			if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
			{
				Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
			}
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, _Property.GetType().Name)))
				{
					streamWriter.AutoFlush = true;
					XmlSerializer xmlSerializer = new XmlSerializer(_Property.GetType());
					xmlSerializer.Serialize(streamWriter, _Property);
					streamWriter.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu cấu hình:\n" + ex.Message);
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000F250 File Offset: 0x0000D450
		public static MarkerProperty GetMarkerProperty()
		{
			MarkerProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				MarkerProperty markerProperty = new MarkerProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, markerProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = markerProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(markerProperty.GetType());
					markerProperty = (MarkerProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = markerProperty;
				}
			}
			catch (Exception ex)
			{
				result = new MarkerProperty();
			}
			return result;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000F2FC File Offset: 0x0000D4FC
		public static CropProperty GetCropProperty()
		{
			CropProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				CropProperty cropProperty = new CropProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, cropProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = cropProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(cropProperty.GetType());
					cropProperty = (CropProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = cropProperty;
				}
			}
			catch (Exception ex)
			{
				result = new CropProperty();
			}
			return result;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000F3A8 File Offset: 0x0000D5A8
		public static CellProperty GetCellProperty()
		{
			CellProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				CellProperty cellProperty = new CellProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, cellProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = cellProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(cellProperty.GetType());
					cellProperty = (CellProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = cellProperty;
				}
			}
			catch (Exception ex)
			{
				result = new CellProperty();
			}
			return result;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000F454 File Offset: 0x0000D654
		public static AppProperty GetAppProperty()
		{
			AppProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				AppProperty appProperty = new AppProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, appProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = appProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(appProperty.GetType());
					appProperty = (AppProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = appProperty;
				}
			}
			catch (Exception ex)
			{
				result = new AppProperty();
			}
			return result;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000F500 File Offset: 0x0000D700
		public static MagnifyProperty GetMagnifyProperty()
		{
			MagnifyProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				MagnifyProperty magnifyProperty = new MagnifyProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, magnifyProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = magnifyProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(magnifyProperty.GetType());
					magnifyProperty = (MagnifyProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = magnifyProperty;
				}
			}
			catch (Exception ex)
			{
				result = new MagnifyProperty();
			}
			return result;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000F5AC File Offset: 0x0000D7AC
		public static AnnotationProperty GetAnnotationProperty()
		{
			AnnotationProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				AnnotationProperty annotationProperty = new AnnotationProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, annotationProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = annotationProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(annotationProperty.GetType());
					annotationProperty = (AnnotationProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = annotationProperty;
				}
			}
			catch (Exception ex)
			{
				result = new AnnotationProperty();
			}
			return result;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000F658 File Offset: 0x0000D858
		public static TestProperty GetTestProperty()
		{
			TestProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				TestProperty testProperty = new TestProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, testProperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = testProperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(testProperty.GetType());
					testProperty = (TestProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = testProperty;
				}
			}
			catch (Exception ex)
			{
				result = new TestProperty();
			}
			return result;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000F704 File Offset: 0x0000D904
		public static GCOMProperty GetGCOMProperty()
		{
			GCOMProperty result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				GCOMProperty gcomproperty = new GCOMProperty();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, gcomproperty.GetType().Name);
				if (!File.Exists(path))
				{
					result = gcomproperty;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(gcomproperty.GetType());
					gcomproperty = (GCOMProperty)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = gcomproperty;
				}
			}
			catch (Exception ex)
			{
				result = new GCOMProperty();
			}
			return result;
		}

		// Token: 0x04000291 RID: 657
		public static ScaleProperty _ScaleProperty = null;

		// Token: 0x04000292 RID: 658
		public static WLProperty _WLProperty = null;

		// Token: 0x04000293 RID: 659
		public static ConvertProperty _ConvertProperty = null;

		// Token: 0x04000294 RID: 660
		public static ThumbProperty _ThumbProperty = null;

		// Token: 0x04000295 RID: 661
		public static AlphaProperty _AlphaProperty = null;

		// Token: 0x04000296 RID: 662
		public static PrintProperty _PrintProperty = null;

		// Token: 0x04000297 RID: 663
		public static MarkerProperty _MarkerProperty = null;

		// Token: 0x04000298 RID: 664
		public static CropProperty _CropProperty = null;

		// Token: 0x04000299 RID: 665
		public static CellProperty _CellProperty = null;

		// Token: 0x0400029A RID: 666
		public static AppProperty _AppProperty = null;

		// Token: 0x0400029B RID: 667
		public static MagnifyProperty _MagnifyProperty = null;

		// Token: 0x0400029C RID: 668
		public static AnnotationProperty _AnnotationProperty = null;

		// Token: 0x0400029D RID: 669
		public static TestProperty _TestProperty = null;

		// Token: 0x0400029E RID: 670
		public static GCOMProperty _GCOMProperty = null;
	}
}
