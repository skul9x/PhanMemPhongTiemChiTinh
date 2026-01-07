using System;
using System.IO;
using System.Xml.Serialization;

namespace VNS.Properties
{
	// Token: 0x02000003 RID: 3
	public class PropertyLib
	{
		// Token: 0x0600000A RID: 10 RVA: 0x0000257C File Offset: 0x0000077C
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

		// Token: 0x04000001 RID: 1
		public static ConfigProperties _ConfigProperties = new ConfigProperties();
	}
}
