using System;
using System.IO;
using System.Xml.Serialization;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000065 RID: 101
	public class PropertyLib
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x000178D4 File Offset: 0x00015AD4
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

		// Token: 0x060002A7 RID: 679 RVA: 0x00017980 File Offset: 0x00015B80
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

		// Token: 0x060002A8 RID: 680 RVA: 0x00017A2C File Offset: 0x00015C2C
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

		// Token: 0x060002A9 RID: 681 RVA: 0x00017AD8 File Offset: 0x00015CD8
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

		// Token: 0x060002AA RID: 682 RVA: 0x00017B84 File Offset: 0x00015D84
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

		// Token: 0x060002AB RID: 683 RVA: 0x00017C30 File Offset: 0x00015E30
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

		// Token: 0x060002AC RID: 684 RVA: 0x00017CDC File Offset: 0x00015EDC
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

		// Token: 0x060002AD RID: 685 RVA: 0x00017D88 File Offset: 0x00015F88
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

		// Token: 0x060002AE RID: 686 RVA: 0x00017E34 File Offset: 0x00016034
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

		// Token: 0x060002AF RID: 687 RVA: 0x00017EE0 File Offset: 0x000160E0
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

		// Token: 0x060002B0 RID: 688 RVA: 0x00017F8C File Offset: 0x0001618C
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

		// Token: 0x060002B1 RID: 689 RVA: 0x00018038 File Offset: 0x00016238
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

		// Token: 0x060002B2 RID: 690 RVA: 0x000180E4 File Offset: 0x000162E4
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

		// Token: 0x060002B3 RID: 691 RVA: 0x000181B0 File Offset: 0x000163B0
		public static HisDuocCapphatnoitruProperties GetHisDuocCapphatnoitruProperties()
		{
			HisDuocCapphatnoitruProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				HisDuocCapphatnoitruProperties hisDuocCapphatnoitruProperties = new HisDuocCapphatnoitruProperties();
				string path = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, hisDuocCapphatnoitruProperties.GetType().Name);
				if (!File.Exists(path))
				{
					result = hisDuocCapphatnoitruProperties;
				}
				else
				{
					FileStream fileStream = new FileStream(path, FileMode.Open);
					XmlSerializer xmlSerializer = new XmlSerializer(hisDuocCapphatnoitruProperties.GetType());
					hisDuocCapphatnoitruProperties = (HisDuocCapphatnoitruProperties)xmlSerializer.Deserialize(fileStream);
					fileStream.Close();
					result = hisDuocCapphatnoitruProperties;
				}
			}
			catch (Exception ex)
			{
				result = new HisDuocCapphatnoitruProperties();
			}
			return result;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001825C File Offset: 0x0001645C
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

		// Token: 0x060002B5 RID: 693 RVA: 0x00018308 File Offset: 0x00016508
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

		// Token: 0x060002B6 RID: 694 RVA: 0x000183B4 File Offset: 0x000165B4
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

		// Token: 0x060002B7 RID: 695 RVA: 0x00018460 File Offset: 0x00016660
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

		// Token: 0x060002B8 RID: 696 RVA: 0x0001850C File Offset: 0x0001670C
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

		// Token: 0x0400014C RID: 332
		public static QuaythuocProperties _QuaythuocProperties = new QuaythuocProperties();

		// Token: 0x0400014D RID: 333
		public static FTPProperties _FTPProperties = new FTPProperties();

		// Token: 0x0400014E RID: 334
		public static NoitruProperties _NoitruProperties = new NoitruProperties();

		// Token: 0x0400014F RID: 335
		public static NhapkhoProperties _NhapkhoProperties = new NhapkhoProperties();

		// Token: 0x04000150 RID: 336
		public static ChuyenkhoProperties _ChuyenkhoProperties = new ChuyenkhoProperties();

		// Token: 0x04000151 RID: 337
		public static KCBProperties _KCBProperties = new KCBProperties();

		// Token: 0x04000152 RID: 338
		public static AppProperties _AppProperties = null;

		// Token: 0x04000153 RID: 339
		public static HISCLSProperties _HISCLSProperties = new HISCLSProperties();

		// Token: 0x04000154 RID: 340
		public static MayInProperties _MayInProperties = new MayInProperties();

		// Token: 0x04000155 RID: 341
		public static ThamKhamProperties _ThamKhamProperties = new ThamKhamProperties();

		// Token: 0x04000156 RID: 342
		public static ThanhtoanProperties _ThanhtoanProperties = new ThanhtoanProperties();

		// Token: 0x04000157 RID: 343
		public static QMSPrintProperties _QMSPrintProperties = new QMSPrintProperties();

		// Token: 0x04000158 RID: 344
		public static HisDuocCapphatnoitruProperties _HisDuocCapphatnoitruProperties = null;

		// Token: 0x04000159 RID: 345
		public static HisDuocProperties _HisDuocProperties = null;

		// Token: 0x0400015A RID: 346
		public static HISQMSProperties _HISQMSProperties = null;

		// Token: 0x0400015B RID: 347
		public static QheGiaThuocProperties _QheGiaThuocProperties = null;

		// Token: 0x0400015C RID: 348
		public static QheGiaCLSProperties _QheGiaCLSProperties = null;

		// Token: 0x0400015D RID: 349
		public static ThuocProperties _ThuocProperties = null;
	}
}
