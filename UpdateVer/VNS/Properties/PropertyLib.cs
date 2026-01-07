using System;
using System.IO;
using System.Xml.Serialization;

namespace VNS.Properties
{
	// Token: 0x02000004 RID: 4
	public class PropertyLib
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00003524 File Offset: 0x00001724
		public static ConfigProperties GetConfigProperties(string _path)
		{
			ConfigProperties result;
			try
			{
				if (!Directory.Exists(_path))
				{
					Directory.CreateDirectory(_path);
				}
				ConfigProperties myProperty = new ConfigProperties();
				string filePath = string.Format("{0}\\{1}.xml", _path, myProperty.GetType().Name);
				if (!File.Exists(filePath))
				{
					result = myProperty;
				}
				else
				{
					FileStream myFileStream = new FileStream(filePath, FileMode.Open);
					XmlSerializer mySerializer = new XmlSerializer(myProperty.GetType());
					myProperty = (ConfigProperties)mySerializer.Deserialize(myFileStream);
					myFileStream.Close();
					result = myProperty;
				}
			}
			catch (Exception ex)
			{
				result = new ConfigProperties();
			}
			return result;
		}

		// Token: 0x0400000A RID: 10
		public static ConfigProperties _ConfigProperties = new ConfigProperties();
	}
}
