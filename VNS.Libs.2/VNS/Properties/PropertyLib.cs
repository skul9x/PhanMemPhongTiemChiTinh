using System;
using System.IO;
using System.Xml.Serialization;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x0200002C RID: 44
	public class PropertyLib
	{
		// Token: 0x06000380 RID: 896 RVA: 0x00007644 File Offset: 0x00005844
		public static KSKProperties GetKSKProperties()
		{
			KSKProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				KSKProperties kskproperties = new KSKProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, kskproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = kskproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(kskproperties.GetType());
					kskproperties = (KSKProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = kskproperties;
				}
			}
			catch (Exception ex)
			{
				result = new KSKProperties();
			}
			return result;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000076F0 File Offset: 0x000058F0
		public static TrathuocthuaProperties GetTrathuocthuaProperties()
		{
			TrathuocthuaProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				TrathuocthuaProperties trathuocthuaProperties = new TrathuocthuaProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, trathuocthuaProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = trathuocthuaProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(trathuocthuaProperties.GetType());
					trathuocthuaProperties = (TrathuocthuaProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = trathuocthuaProperties;
				}
			}
			catch (Exception ex)
			{
				result = new TrathuocthuaProperties();
			}
			return result;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000779C File Offset: 0x0000599C
		public static ConfigProperties GetConfigProperties()
		{
			ConfigProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ConfigProperties configProperties = new ConfigProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, configProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = configProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(configProperties.GetType());
					configProperties = (ConfigProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = configProperties;
				}
			}
			catch (Exception ex)
			{
				result = new ConfigProperties();
			}
			return result;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00007848 File Offset: 0x00005A48
		public static DynamicInputProperties GetDynamicInputProperties()
		{
			DynamicInputProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				DynamicInputProperties dynamicInputProperties = new DynamicInputProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, dynamicInputProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = dynamicInputProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(dynamicInputProperties.GetType());
					dynamicInputProperties = (DynamicInputProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = dynamicInputProperties;
				}
			}
			catch (Exception ex)
			{
				result = new DynamicInputProperties();
			}
			return result;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000078F4 File Offset: 0x00005AF4
		public static QuaythuocProperties GetQuaythuocProperties()
		{
			QuaythuocProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				QuaythuocProperties quaythuocProperties = new QuaythuocProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, quaythuocProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = quaythuocProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(quaythuocProperties.GetType());
					quaythuocProperties = (QuaythuocProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = quaythuocProperties;
				}
			}
			catch (Exception ex)
			{
				result = new QuaythuocProperties();
			}
			return result;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000079A0 File Offset: 0x00005BA0
		public static BenhAnProperties GetBenhAnProperties()
		{
			BenhAnProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				BenhAnProperties benhAnProperties = new BenhAnProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, benhAnProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = benhAnProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(benhAnProperties.GetType());
					benhAnProperties = (BenhAnProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = benhAnProperties;
				}
			}
			catch (Exception ex)
			{
				result = new BenhAnProperties();
			}
			return result;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00007A4C File Offset: 0x00005C4C
		public static FTPProperties GetFTPProperties()
		{
			FTPProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				FTPProperties ftpproperties = new FTPProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, ftpproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = ftpproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(ftpproperties.GetType());
					ftpproperties = (FTPProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = ftpproperties;
				}
			}
			catch (Exception ex)
			{
				result = new FTPProperties();
			}
			return result;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00007AF8 File Offset: 0x00005CF8
		public static NoitruProperties GetNoitruProperties()
		{
			NoitruProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				NoitruProperties noitruProperties = new NoitruProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, noitruProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = noitruProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(noitruProperties.GetType());
					noitruProperties = (NoitruProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = noitruProperties;
				}
			}
			catch (Exception ex)
			{
				result = new NoitruProperties();
			}
			return result;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00007BA4 File Offset: 0x00005DA4
		public static NhapkhoProperties GetNhapkhoProperties()
		{
			NhapkhoProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				NhapkhoProperties nhapkhoProperties = new NhapkhoProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, nhapkhoProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = nhapkhoProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(nhapkhoProperties.GetType());
					nhapkhoProperties = (NhapkhoProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = nhapkhoProperties;
				}
			}
			catch (Exception ex)
			{
				result = new NhapkhoProperties();
			}
			return result;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00007C50 File Offset: 0x00005E50
		public static ChuyenkhoProperties GetChuyenkhoProperties()
		{
			ChuyenkhoProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ChuyenkhoProperties chuyenkhoProperties = new ChuyenkhoProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, chuyenkhoProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = chuyenkhoProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(chuyenkhoProperties.GetType());
					chuyenkhoProperties = (ChuyenkhoProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = chuyenkhoProperties;
				}
			}
			catch (Exception ex)
			{
				result = new ChuyenkhoProperties();
			}
			return result;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00007CFC File Offset: 0x00005EFC
		public static KCBProperties GetKCBProperties()
		{
			KCBProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				KCBProperties kcbproperties = new KCBProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, kcbproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = kcbproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(kcbproperties.GetType());
					kcbproperties = (KCBProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = kcbproperties;
				}
			}
			catch (Exception ex)
			{
				result = new KCBProperties();
			}
			return result;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00007DA8 File Offset: 0x00005FA8
		public static AppProperties GetAppPropertiess()
		{
			AppProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				AppProperties appProperties = new AppProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, appProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = appProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(appProperties.GetType());
					appProperties = (AppProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = appProperties;
				}
			}
			catch (Exception ex)
			{
				result = new AppProperties();
			}
			return result;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00007E54 File Offset: 0x00006054
		public static HISCLSProperties GetHISCLSProperties()
		{
			HISCLSProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				HISCLSProperties hisclsproperties = new HISCLSProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, hisclsproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = hisclsproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(hisclsproperties.GetType());
					hisclsproperties = (HISCLSProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = hisclsproperties;
				}
			}
			catch (Exception ex)
			{
				result = new HISCLSProperties();
			}
			return result;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00007F00 File Offset: 0x00006100
		public static MayInProperties GetMayInProperties()
		{
			MayInProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				MayInProperties mayInProperties = new MayInProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, mayInProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = mayInProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(mayInProperties.GetType());
					mayInProperties = (MayInProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = mayInProperties;
				}
			}
			catch (Exception ex)
			{
				result = new MayInProperties();
			}
			return result;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00007FAC File Offset: 0x000061AC
		public static ThamKhamProperties GetThamKhamProperties()
		{
			ThamKhamProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ThamKhamProperties thamKhamProperties = new ThamKhamProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, thamKhamProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = thamKhamProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(thamKhamProperties.GetType());
					thamKhamProperties = (ThamKhamProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = thamKhamProperties;
				}
			}
			catch (Exception ex)
			{
				result = new ThamKhamProperties();
			}
			return result;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00008058 File Offset: 0x00006258
		public static ThanhtoanProperties GetThanhtoanProperties()
		{
			ThanhtoanProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ThanhtoanProperties thanhtoanProperties = new ThanhtoanProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, thanhtoanProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = thanhtoanProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(thanhtoanProperties.GetType());
					thanhtoanProperties = (ThanhtoanProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = thanhtoanProperties;
				}
			}
			catch (Exception ex)
			{
				result = new ThanhtoanProperties();
			}
			return result;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00008104 File Offset: 0x00006304
		public static QMSPrintProperties GetQMSPrintProperties()
		{
			QMSPrintProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				QMSPrintProperties qmsprintProperties = new QMSPrintProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, qmsprintProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = qmsprintProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(qmsprintProperties.GetType());
					qmsprintProperties = (QMSPrintProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = qmsprintProperties;
				}
			}
			catch (Exception ex)
			{
				result = new QMSPrintProperties();
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000081B0 File Offset: 0x000063B0
		public static void SaveProperty(object _Property)
		{
			if (Utility.DoTrim(globalVariables.m_strPropertiesFolder) != "")
			{
				Utility.CreateFolder(globalVariables.m_strPropertiesFolder);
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

		// Token: 0x06000392 RID: 914 RVA: 0x0000827C File Offset: 0x0000647C
		public static DuocNoitruProperties GetDuocNoitruProperties()
		{
			DuocNoitruProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				DuocNoitruProperties duocNoitruProperties = new DuocNoitruProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, duocNoitruProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = duocNoitruProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(duocNoitruProperties.GetType());
					duocNoitruProperties = (DuocNoitruProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = duocNoitruProperties;
				}
			}
			catch (Exception ex)
			{
				result = new DuocNoitruProperties();
			}
			return result;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00008328 File Offset: 0x00006528
		public static HisDuocProperties GetHisDuocProperties()
		{
			HisDuocProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				HisDuocProperties hisDuocProperties = new HisDuocProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, hisDuocProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = hisDuocProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(hisDuocProperties.GetType());
					hisDuocProperties = (HisDuocProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = hisDuocProperties;
				}
			}
			catch (Exception ex)
			{
				result = new HisDuocProperties();
			}
			return result;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000083D4 File Offset: 0x000065D4
		public static HISQMSProperties GetHISQMSProperties()
		{
			HISQMSProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				HISQMSProperties hisqmsproperties = new HISQMSProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, hisqmsproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = hisqmsproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(hisqmsproperties.GetType());
					hisqmsproperties = (HISQMSProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = hisqmsproperties;
				}
			}
			catch (Exception ex)
			{
				result = new HISQMSProperties();
			}
			return result;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00008480 File Offset: 0x00006680
		public static QheGiaThuocProperties GetQheGiaThuocProperties()
		{
			QheGiaThuocProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				QheGiaThuocProperties qheGiaThuocProperties = new QheGiaThuocProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, qheGiaThuocProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = qheGiaThuocProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(qheGiaThuocProperties.GetType());
					qheGiaThuocProperties = (QheGiaThuocProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = qheGiaThuocProperties;
				}
			}
			catch (Exception ex)
			{
				result = new QheGiaThuocProperties();
			}
			return result;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000852C File Offset: 0x0000672C
		public static QheGiaCLSProperties GetQheGiaCLSProperties()
		{
			QheGiaCLSProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				QheGiaCLSProperties qheGiaCLSProperties = new QheGiaCLSProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, qheGiaCLSProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = qheGiaCLSProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(qheGiaCLSProperties.GetType());
					qheGiaCLSProperties = (QheGiaCLSProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = qheGiaCLSProperties;
				}
			}
			catch (Exception ex)
			{
				result = new QheGiaCLSProperties();
			}
			return result;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000085D8 File Offset: 0x000067D8
		public static ThuocProperties GetThuocProperties()
		{
			ThuocProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				ThuocProperties thuocProperties = new ThuocProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, thuocProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = thuocProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(thuocProperties.GetType());
					thuocProperties = (ThuocProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = thuocProperties;
				}
			}
			catch (Exception ex)
			{
				result = new ThuocProperties();
			}
			return result;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00008684 File Offset: 0x00006884
		public static XMLProperties GetXMLProperties()
		{
			XMLProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				XMLProperties xmlproperties = new XMLProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, xmlproperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = xmlproperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(xmlproperties.GetType());
					xmlproperties = (XMLProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = xmlproperties;
				}
			}
			catch (Exception ex)
			{
				result = new XMLProperties();
			}
			return result;
		}

		// Token: 0x040001C2 RID: 450
		public static TrathuocthuaProperties _TrathuocthuaProperties = new TrathuocthuaProperties();

		// Token: 0x040001C3 RID: 451
		public static ConfigProperties _ConfigProperties = new ConfigProperties();

		// Token: 0x040001C4 RID: 452
		public static KSKProperties _KskProperties = new KSKProperties();

		// Token: 0x040001C5 RID: 453
		public static DynamicInputProperties _DynamicInputProperties = new DynamicInputProperties();

		// Token: 0x040001C6 RID: 454
		public static QuaythuocProperties _QuaythuocProperties = new QuaythuocProperties();

		// Token: 0x040001C7 RID: 455
		public static BenhAnProperties _BenhAnProperties = new BenhAnProperties();

		// Token: 0x040001C8 RID: 456
		public static FTPProperties _FTPProperties = new FTPProperties();

		// Token: 0x040001C9 RID: 457
		public static NoitruProperties _NoitruProperties = new NoitruProperties();

		// Token: 0x040001CA RID: 458
		public static NhapkhoProperties _NhapkhoProperties = new NhapkhoProperties();

		// Token: 0x040001CB RID: 459
		public static ChuyenkhoProperties _ChuyenkhoProperties = new ChuyenkhoProperties();

		// Token: 0x040001CC RID: 460
		public static KCBProperties _KCBProperties = new KCBProperties();

		// Token: 0x040001CD RID: 461
		public static AppProperties _AppProperties = null;

		// Token: 0x040001CE RID: 462
		public static HISCLSProperties _HISCLSProperties = new HISCLSProperties();

		// Token: 0x040001CF RID: 463
		public static MayInProperties _MayInProperties = new MayInProperties();

		// Token: 0x040001D0 RID: 464
		public static ThamKhamProperties _ThamKhamProperties = new ThamKhamProperties();

		// Token: 0x040001D1 RID: 465
		public static ThanhtoanProperties _ThanhtoanProperties = new ThanhtoanProperties();

		// Token: 0x040001D2 RID: 466
		public static QMSPrintProperties _QMSPrintProperties = new QMSPrintProperties();

		// Token: 0x040001D3 RID: 467
		public static DuocNoitruProperties _DuocNoitruProperties = null;

		// Token: 0x040001D4 RID: 468
		public static HisDuocProperties _HisDuocProperties = null;

		// Token: 0x040001D5 RID: 469
		public static HISQMSProperties _HISQMSProperties = null;

		// Token: 0x040001D6 RID: 470
		public static QheGiaThuocProperties _QheGiaThuocProperties = null;

		// Token: 0x040001D7 RID: 471
		public static QheGiaCLSProperties _QheGiaCLSProperties = null;

		// Token: 0x040001D8 RID: 472
		public static ThuocProperties _ThuocProperties = null;

		// Token: 0x040001D9 RID: 473
		public static XMLProperties _xmlproperties = null;
	}
}
