using System;
using System.IO;
using System.Xml.Serialization;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200004C RID: 76
	public class PropertyLib
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x00017D64 File Offset: 0x00015F64
		public static KSKProperties GetKSKProperties()
		{
			KSKProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				KSKProperties kskproperties = new KSKProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, kskproperties.GetType().Name);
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

		// Token: 0x060002A9 RID: 681 RVA: 0x00017E10 File Offset: 0x00016010
		public static TrathuocthuaProperties GetTrathuocthuaProperties()
		{
			TrathuocthuaProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				TrathuocthuaProperties trathuocthuaProperties = new TrathuocthuaProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, trathuocthuaProperties.GetType().Name);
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

		// Token: 0x060002AA RID: 682 RVA: 0x00017EBC File Offset: 0x000160BC
		public static ConfigProperties GetConfigProperties()
		{
			ConfigProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				ConfigProperties configProperties = new ConfigProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, configProperties.GetType().Name);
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

		// Token: 0x060002AB RID: 683 RVA: 0x00017F68 File Offset: 0x00016168
		public static DynamicInputProperties GetDynamicInputProperties()
		{
			DynamicInputProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				DynamicInputProperties dynamicInputProperties = new DynamicInputProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, dynamicInputProperties.GetType().Name);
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

		// Token: 0x060002AC RID: 684 RVA: 0x00018014 File Offset: 0x00016214
		public static QuaythuocProperties GetQuaythuocProperties()
		{
			QuaythuocProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				QuaythuocProperties quaythuocProperties = new QuaythuocProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, quaythuocProperties.GetType().Name);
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

		// Token: 0x060002AD RID: 685 RVA: 0x000180C0 File Offset: 0x000162C0
		public static BenhAnProperties GetBenhAnProperties()
		{
			BenhAnProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				BenhAnProperties benhAnProperties = new BenhAnProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, benhAnProperties.GetType().Name);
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

		// Token: 0x060002AE RID: 686 RVA: 0x0001816C File Offset: 0x0001636C
		public static FTPProperties GetFTPProperties()
		{
			FTPProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				FTPProperties ftpproperties = new FTPProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, ftpproperties.GetType().Name);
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

		// Token: 0x060002AF RID: 687 RVA: 0x00018218 File Offset: 0x00016418
		public static NoitruProperties GetNoitruProperties()
		{
			NoitruProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				NoitruProperties noitruProperties = new NoitruProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, noitruProperties.GetType().Name);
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

		// Token: 0x060002B0 RID: 688 RVA: 0x000182C4 File Offset: 0x000164C4
		public static NhapkhoProperties GetNhapkhoProperties()
		{
			NhapkhoProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				NhapkhoProperties nhapkhoProperties = new NhapkhoProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, nhapkhoProperties.GetType().Name);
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

		// Token: 0x060002B1 RID: 689 RVA: 0x00018370 File Offset: 0x00016570
		public static ChuyenkhoProperties GetChuyenkhoProperties()
		{
			ChuyenkhoProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				ChuyenkhoProperties chuyenkhoProperties = new ChuyenkhoProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, chuyenkhoProperties.GetType().Name);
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

		// Token: 0x060002B2 RID: 690 RVA: 0x0001841C File Offset: 0x0001661C
		public static KCBProperties GetKCBProperties()
		{
			KCBProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				KCBProperties kcbproperties = new KCBProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, kcbproperties.GetType().Name);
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

		// Token: 0x060002B3 RID: 691 RVA: 0x000184C8 File Offset: 0x000166C8
		public static AppProperties GetAppPropertiess()
		{
			AppProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				AppProperties appProperties = new AppProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, appProperties.GetType().Name);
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

		// Token: 0x060002B4 RID: 692 RVA: 0x00018574 File Offset: 0x00016774
		public static HISCLSProperties GetHISCLSProperties()
		{
			HISCLSProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				HISCLSProperties hisclsproperties = new HISCLSProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, hisclsproperties.GetType().Name);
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

		// Token: 0x060002B5 RID: 693 RVA: 0x00018620 File Offset: 0x00016820
		public static MayInProperties GetMayInProperties()
		{
			MayInProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				MayInProperties mayInProperties = new MayInProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, mayInProperties.GetType().Name);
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

		// Token: 0x060002B6 RID: 694 RVA: 0x000186CC File Offset: 0x000168CC
		public static ThamKhamProperties GetThamKhamProperties()
		{
			ThamKhamProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				ThamKhamProperties thamKhamProperties = new ThamKhamProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, thamKhamProperties.GetType().Name);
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

		// Token: 0x060002B7 RID: 695 RVA: 0x00018778 File Offset: 0x00016978
		public static ThanhtoanProperties GetThanhtoanProperties()
		{
			ThanhtoanProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				ThanhtoanProperties thanhtoanProperties = new ThanhtoanProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, thanhtoanProperties.GetType().Name);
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

		// Token: 0x060002B8 RID: 696 RVA: 0x00018824 File Offset: 0x00016A24
		public static QMSPrintProperties GetQMSPrintProperties()
		{
			QMSPrintProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				QMSPrintProperties qmsprintProperties = new QMSPrintProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, qmsprintProperties.GetType().Name);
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

		// Token: 0x060002B9 RID: 697 RVA: 0x000188D0 File Offset: 0x00016AD0
		public static void SaveProperty(object _Property)
		{
			if (Utility.DoTrim(GlobalVariables.MStrPropertiesFolder) != "")
			{
				Utility.CreateFolder(GlobalVariables.MStrPropertiesFolder);
			}
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, _Property.GetType().Name)))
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

		// Token: 0x060002BA RID: 698 RVA: 0x0001899C File Offset: 0x00016B9C
		public static DuocNoitruProperties GetDuocNoitruProperties()
		{
			DuocNoitruProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				DuocNoitruProperties duocNoitruProperties = new DuocNoitruProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, duocNoitruProperties.GetType().Name);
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

		// Token: 0x060002BB RID: 699 RVA: 0x00018A48 File Offset: 0x00016C48
		public static HisDuocProperties GetHisDuocProperties()
		{
			HisDuocProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				HisDuocProperties hisDuocProperties = new HisDuocProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, hisDuocProperties.GetType().Name);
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

		// Token: 0x060002BC RID: 700 RVA: 0x00018AF4 File Offset: 0x00016CF4
		public static HISQMSProperties GetHISQMSProperties()
		{
			HISQMSProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				HISQMSProperties hisqmsproperties = new HISQMSProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, hisqmsproperties.GetType().Name);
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

		// Token: 0x060002BD RID: 701 RVA: 0x00018BA0 File Offset: 0x00016DA0
		public static QheGiaThuocProperties GetQheGiaThuocProperties()
		{
			QheGiaThuocProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				QheGiaThuocProperties qheGiaThuocProperties = new QheGiaThuocProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, qheGiaThuocProperties.GetType().Name);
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

		// Token: 0x060002BE RID: 702 RVA: 0x00018C4C File Offset: 0x00016E4C
		public static QheGiaCLSProperties GetQheGiaCLSProperties()
		{
			QheGiaCLSProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				QheGiaCLSProperties qheGiaCLSProperties = new QheGiaCLSProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, qheGiaCLSProperties.GetType().Name);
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

		// Token: 0x060002BF RID: 703 RVA: 0x00018CF8 File Offset: 0x00016EF8
		public static ThuocProperties GetThuocProperties()
		{
			ThuocProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				ThuocProperties thuocProperties = new ThuocProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, thuocProperties.GetType().Name);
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

		// Token: 0x060002C0 RID: 704 RVA: 0x00018DA4 File Offset: 0x00016FA4
		public static XMLProperties GetXMLProperties()
		{
			XMLProperties result;
			try
			{
				if (!Directory.Exists(GlobalVariables.MStrPropertiesFolder))
				{
					Directory.CreateDirectory(GlobalVariables.MStrPropertiesFolder);
				}
				XMLProperties xmlproperties = new XMLProperties();
				string path = string.Format("{0}\\{1}.xml", GlobalVariables.MStrPropertiesFolder, xmlproperties.GetType().Name);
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

		// Token: 0x0400012C RID: 300
		public static TrathuocthuaProperties _TrathuocthuaProperties = new TrathuocthuaProperties();

		// Token: 0x0400012D RID: 301
		public static ConfigProperties _ConfigProperties = new ConfigProperties();

		// Token: 0x0400012E RID: 302
		public static KSKProperties _KskProperties = new KSKProperties();

		// Token: 0x0400012F RID: 303
		public static DynamicInputProperties _DynamicInputProperties = new DynamicInputProperties();

		// Token: 0x04000130 RID: 304
		public static QuaythuocProperties _QuaythuocProperties = new QuaythuocProperties();

		// Token: 0x04000131 RID: 305
		public static BenhAnProperties _BenhAnProperties = new BenhAnProperties();

		// Token: 0x04000132 RID: 306
		public static FTPProperties _FTPProperties = new FTPProperties();

		// Token: 0x04000133 RID: 307
		public static NoitruProperties _NoitruProperties = new NoitruProperties();

		// Token: 0x04000134 RID: 308
		public static NhapkhoProperties _NhapkhoProperties = new NhapkhoProperties();

		// Token: 0x04000135 RID: 309
		public static ChuyenkhoProperties _ChuyenkhoProperties = new ChuyenkhoProperties();

		// Token: 0x04000136 RID: 310
		public static KCBProperties _KCBProperties = new KCBProperties();

		// Token: 0x04000137 RID: 311
		public static AppProperties _AppProperties = null;

		// Token: 0x04000138 RID: 312
		public static HISCLSProperties _HISCLSProperties = new HISCLSProperties();

		// Token: 0x04000139 RID: 313
		public static MayInProperties _MayInProperties = new MayInProperties();

		// Token: 0x0400013A RID: 314
		public static ThamKhamProperties _ThamKhamProperties = new ThamKhamProperties();

		// Token: 0x0400013B RID: 315
		public static ThanhtoanProperties _ThanhtoanProperties = new ThanhtoanProperties();

		// Token: 0x0400013C RID: 316
		public static QMSPrintProperties _QMSPrintProperties = new QMSPrintProperties();

		// Token: 0x0400013D RID: 317
		public static DuocNoitruProperties _DuocNoitruProperties = null;

		// Token: 0x0400013E RID: 318
		public static HisDuocProperties _HisDuocProperties = null;

		// Token: 0x0400013F RID: 319
		public static HISQMSProperties _HISQMSProperties = null;

		// Token: 0x04000140 RID: 320
		public static QheGiaThuocProperties _QheGiaThuocProperties = null;

		// Token: 0x04000141 RID: 321
		public static QheGiaCLSProperties _QheGiaCLSProperties = null;

		// Token: 0x04000142 RID: 322
		public static ThuocProperties _ThuocProperties = null;

		// Token: 0x04000143 RID: 323
		public static XMLProperties _xmlproperties = null;
	}
}
