using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.Win32;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000066 RID: 102
	[RunInstaller(true)]
	public class CustomInstaller : Installer
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001F174 File Offset: 0x0001E174
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			CustomInstaller.AddProviderToMachineConfig();
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001F184 File Offset: 0x0001E184
		private static void AddProviderToMachineConfig()
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\.NETFramework\\", "InstallRoot", null);
			if (value == null)
			{
				throw new Exception("Unable to retrieve install root for .NET framework");
			}
			CustomInstaller.AddProviderToMachineConfigInDir(value.ToString());
			string text = value.ToString();
			text = text.Substring(0, text.Length - 1);
			text = string.Format("{0}64{1}", text, Path.DirectorySeparatorChar);
			if (Directory.Exists(text))
			{
				CustomInstaller.AddProviderToMachineConfigInDir(text);
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001F1F8 File Offset: 0x0001E1F8
		private static void AddProviderToMachineConfigInDir(string path)
		{
			string text = string.Format("{0}v2.0.50727\\CONFIG\\machine.config", path);
			StreamReader streamReader = new StreamReader(text);
			string xml = streamReader.ReadToEnd();
			streamReader.Close();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlElement xmlElement = (XmlElement)xmlDocument.CreateNode(XmlNodeType.Element, "add", "");
			xmlElement.SetAttribute("name", "MySQL Data Provider");
			xmlElement.SetAttribute("invariant", "MySql.Data.MySqlClient");
			xmlElement.SetAttribute("description", ".Net Framework Data Provider for MySQL");
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string value = string.Format("MySql.Data.MySqlClient.MySqlClientFactory, {0}", executingAssembly.FullName);
			xmlElement.SetAttribute("type", value);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("DbProviderFactories");
			foreach (object obj in elementsByTagName[0].ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes != null)
				{
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						if (xmlAttribute.Name == "invariant" && xmlAttribute.Value == "MySql.Data.MySqlClient")
						{
							elementsByTagName[0].RemoveChild(xmlNode);
							break;
						}
					}
				}
			}
			elementsByTagName[0].AppendChild(xmlElement);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(text, null);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlDocument.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001F3D0 File Offset: 0x0001E3D0
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			CustomInstaller.RemoveProviderFromMachineConfig();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001F3E0 File Offset: 0x0001E3E0
		private static void RemoveProviderFromMachineConfig()
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\.NETFramework\\", "InstallRoot", null);
			if (value == null)
			{
				throw new Exception("Unable to retrieve install root for .NET framework");
			}
			CustomInstaller.RemoveProviderFromMachineConfigInDir(value.ToString());
			string text = value.ToString();
			text = text.Substring(0, text.Length - 1);
			text = string.Format("{0}64{1}", text, Path.DirectorySeparatorChar);
			if (Directory.Exists(text))
			{
				CustomInstaller.RemoveProviderFromMachineConfigInDir(text);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001F454 File Offset: 0x0001E454
		private static void RemoveProviderFromMachineConfigInDir(string path)
		{
			string text = string.Format("{0}v2.0.50727\\CONFIG\\machine.config", path);
			StreamReader streamReader = new StreamReader(text);
			string xml = streamReader.ReadToEnd();
			streamReader.Close();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("DbProviderFactories");
			foreach (object obj in elementsByTagName[0].ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes != null)
				{
					string value = xmlNode.Attributes["name"].Value;
					if (value == "MySQL Data Provider")
					{
						elementsByTagName[0].RemoveChild(xmlNode);
						break;
					}
				}
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(text, null);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlDocument.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
		}
	}
}
