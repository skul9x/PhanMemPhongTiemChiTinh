using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000042 RID: 66
	public class Config
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00013630 File Offset: 0x00011830
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00013647 File Offset: 0x00011847
		public string ConfigFileName { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00013650 File Offset: 0x00011850
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00013667 File Offset: 0x00011867
		public string SectionName { get; set; }

		// Token: 0x06000218 RID: 536 RVA: 0x00013670 File Offset: 0x00011870
		public Config()
		{
			this.ConfigFileName = "App.Config";
			this.SectionName = "appSettings";
			this.ConstructorMethod(this.ConfigFileName, this.SectionName);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000136C8 File Offset: 0x000118C8
		public Config(string pConfigFileName, string pConfigSectionName)
		{
			this.ConfigFileName = pConfigFileName;
			this.SectionName = pConfigSectionName;
			this.ConstructorMethod(this.ConfigFileName, this.SectionName);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00013718 File Offset: 0x00011918
		private void ConstructorMethod(string pConfigFileName, string pConfigSectionName)
		{
			try
			{
				if (File.Exists(pConfigFileName))
				{
					this._xmlDoc.Load(pConfigFileName);
					XmlNodeList elementsByTagName = this._xmlDoc.GetElementsByTagName(pConfigSectionName);
					if (elementsByTagName.Count == 0)
					{
						this.CreateSection();
						this.LoadToSettings();
					}
					else if (elementsByTagName.Count == 1)
					{
						this._workingNode = elementsByTagName[0];
						this.LoadToSettings();
					}
					else
					{
						int i = 0;
						while (i < elementsByTagName.Count)
						{
							try
							{
								if (elementsByTagName[i].Attributes[0] != null)
								{
									if (elementsByTagName[i].Attributes["DefaultSetting"].Value == "True")
									{
										this._workingNode = elementsByTagName[i];
										this.LoadToSettings();
										break;
									}
								}
							}
							catch (Exception)
							{
							}
							IL_EB:
							i++;
							continue;
							goto IL_EB;
						}
					}
				}
				else
				{
					File.WriteAllText(pConfigFileName, "VMS");
					this._xmlDoc.Load(pConfigFileName);
					this.CreateSection();
					this.LoadToSettings();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001388C File Offset: 0x00011A8C
		private void CreateSection()
		{
			this._workingNode = this.CreateNewSectionNode(this.SectionName);
			this._xmlDoc.DocumentElement.AppendChild(this._workingNode);
			this._xmlDoc.Save(this.ConfigFileName);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000138CC File Offset: 0x00011ACC
		private void LoadToSettings()
		{
			this._settings.Items.Clear();
			foreach (object obj in this._workingNode.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				try
				{
					this._settings.Items.Add(new Item(xmlNode.Attributes["Name"].Value, xmlNode.Attributes["Value"].Value, xmlNode.Attributes["Desc"].Value));
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000139AC File Offset: 0x00011BAC
		private int CheckName(string name)
		{
			int num = -1;
			int result;
			if (string.IsNullOrEmpty(name.Trim()))
			{
				result = num;
			}
			else
			{
				try
				{
					for (int i = 0; i < this._settings.Items.Count; i++)
					{
						if (this._settings.Items[i].Name.Trim().ToUpper() == name.Trim().ToUpper())
						{
							num = i;
							break;
						}
					}
					result = num;
				}
				catch (Exception)
				{
					result = num;
				}
			}
			return result;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00013A4C File Offset: 0x00011C4C
		private XmlNode CreateNewNode(string name, string value, string desc)
		{
			XmlNode result;
			try
			{
				XmlNode xmlNode = this._xmlDoc.CreateNode(XmlNodeType.Element, "Item", null);
				XmlAttribute xmlAttribute = this._xmlDoc.CreateAttribute("Name");
				XmlAttribute xmlAttribute2 = this._xmlDoc.CreateAttribute("Value");
				XmlAttribute xmlAttribute3 = this._xmlDoc.CreateAttribute("Desc");
				xmlAttribute.Value = name;
				xmlAttribute2.Value = value;
				xmlAttribute3.Value = desc;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlNode.Attributes.Append(xmlAttribute2);
				xmlNode.Attributes.Append(xmlAttribute3);
				result = xmlNode;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00013B00 File Offset: 0x00011D00
		private XmlNode CreateNewSectionNode(string pSectionName)
		{
			XmlNode result;
			try
			{
				XmlNode xmlNode = this._xmlDoc.CreateElement(pSectionName);
				XmlAttribute xmlAttribute = this._xmlDoc.CreateAttribute("DefaultSetting");
				xmlAttribute.Value = "True";
				xmlNode.Attributes.Append(xmlAttribute);
				XmlNode newChild = this.CreateNewNode("Default Name", "Default Value", "Default Desc");
				xmlNode.AppendChild(newChild);
				result = xmlNode;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00013B80 File Offset: 0x00011D80
		[Obfuscation]
		public bool Set(string name, string value, string desc)
		{
			Item val = new Item(name, value, desc);
			XmlNode newChild = this.CreateNewNode(name, value, desc);
			bool result;
			try
			{
				int num = this.CheckName(name);
				bool flag;
				if (num > -1)
				{
					this._settings.Items.RemoveAt(num);
					this._settings.Items.Insert(num, val);
					this._workingNode.ReplaceChild(newChild, this._workingNode.ChildNodes[num]);
					flag = true;
				}
				else
				{
					this._settings.Items.Add(val);
					this._workingNode.AppendChild(newChild);
					this._xmlDoc.Save(this.ConfigFileName);
					flag = true;
				}
				result = flag;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00013C54 File Offset: 0x00011E54
		public bool Set(string name, string value)
		{
			return this.Set(name, value, "");
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00013C74 File Offset: 0x00011E74
		public object Get(string name)
		{
			int num = this.CheckName(name);
			if (num == -1)
			{
				this.Set(name, string.Empty);
			}
			return (num > -1) ? this._settings.Items[num].Value : string.Empty;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00013CC8 File Offset: 0x00011EC8
		public bool Clear()
		{
			bool result;
			try
			{
				this._workingNode.RemoveAll();
				this._settings.Items.Clear();
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00013D10 File Offset: 0x00011F10
		public bool SaveConfig()
		{
			bool result;
			try
			{
				this._xmlDoc.Save(this.ConfigFileName);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040000BB RID: 187
		private const string StrDefaultName = "Default Name";

		// Token: 0x040000BC RID: 188
		private const string StrDefaultValue = "Default Value";

		// Token: 0x040000BD RID: 189
		private const string StrDefaultDesc = "Default Desc";

		// Token: 0x040000BE RID: 190
		private const string StrDefaultSetting = "DefaultSetting";

		// Token: 0x040000BF RID: 191
		private const string StrItem = "Item";

		// Token: 0x040000C0 RID: 192
		private const string StrName = "Name";

		// Token: 0x040000C1 RID: 193
		private const string StrValue = "Value";

		// Token: 0x040000C2 RID: 194
		private const string StrDesc = "Desc";

		// Token: 0x040000C3 RID: 195
		private const string StrDefaultConfigFilename = "App.Config";

		// Token: 0x040000C4 RID: 196
		private const string StrDefaultSectionName = "appSettings";

		// Token: 0x040000C5 RID: 197
		private const string StrTrue = "True";

		// Token: 0x040000C6 RID: 198
		private readonly XmlDocument _xmlDoc = new XmlDocument();

		// Token: 0x040000C7 RID: 199
		private XmlNode _workingNode;

		// Token: 0x040000C8 RID: 200
		private readonly ItemSettings _settings = new ItemSettings();
	}
}
