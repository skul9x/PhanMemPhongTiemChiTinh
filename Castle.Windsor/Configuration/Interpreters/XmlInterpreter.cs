using System;
using System.Configuration;
using System.Text;
using System.Xml;
using Castle.Core.Configuration;
using Castle.Core.Resource;
using Castle.MicroKernel;
using Castle.MicroKernel.SubSystems.Resource;
using Castle.Windsor.Configuration.Interpreters.XmlProcessor;

namespace Castle.Windsor.Configuration.Interpreters
{
	// Token: 0x02000024 RID: 36
	public class XmlInterpreter : AbstractInterpreter
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00004297 File Offset: 0x00003297
		public XmlInterpreter()
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000429F File Offset: 0x0000329F
		public XmlInterpreter(string filename) : base(filename)
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000042A8 File Offset: 0x000032A8
		public XmlInterpreter(IResource source) : base(source)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000042B1 File Offset: 0x000032B1
		// (set) Token: 0x060000EB RID: 235 RVA: 0x000042B9 File Offset: 0x000032B9
		public IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
			set
			{
				this.kernel = value;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000042C4 File Offset: 0x000032C4
		public override void ProcessResource(IResource source, IConfigurationStore store)
		{
			XmlProcessor xmlProcessor = (this.kernel == null) ? new XmlProcessor(base.EnvironmentName) : new XmlProcessor(base.EnvironmentName, this.kernel.GetSubSystem(SubSystemConstants.ResourceKey) as IResourceSubSystem);
			try
			{
				XmlNode section = xmlProcessor.Process(source);
				this.Deserialize(section, store);
			}
			catch (XmlProcessorException)
			{
				string message = "Unable to process xml resource ";
				throw new ConfigurationErrorsException(message);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004338 File Offset: 0x00003338
		protected void Deserialize(XmlNode section, IConfigurationStore store)
		{
			foreach (object obj in section)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (this.IsTextNode(xmlNode))
				{
					string message = string.Format("{0} cannot contain text nodes", xmlNode.Name);
					throw new ConfigurationErrorsException(message);
				}
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.DeserializeElement(xmlNode, store);
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000043B8 File Offset: 0x000033B8
		private void DeserializeElement(XmlNode node, IConfigurationStore store)
		{
			if (AbstractInterpreter.ContainersNodeName.Equals(node.Name))
			{
				this.DeserializeContainers(node.ChildNodes, store);
				return;
			}
			if (AbstractInterpreter.FacilitiesNodeName.Equals(node.Name))
			{
				this.DeserializeFacilities(node.ChildNodes, store);
				return;
			}
			if (AbstractInterpreter.ComponentsNodeName.Equals(node.Name))
			{
				this.DeserializeComponents(node.ChildNodes, store);
				return;
			}
			if (AbstractInterpreter.BootstrapNodeName.Equals(node.Name))
			{
				this.DeserializeBootstrapComponents(node.ChildNodes, store);
				return;
			}
			string message = string.Format("DeserializeElement cannot process element {0}", node.Name);
			throw new ConfigurationErrorsException(message);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000445C File Offset: 0x0000345C
		private void DeserializeContainers(XmlNodeList nodes, IConfigurationStore store)
		{
			foreach (object obj in nodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.AssertNodeName(xmlNode, AbstractInterpreter.ContainerNodeName);
					this.DeserializeContainer(xmlNode, store);
				}
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000044C8 File Offset: 0x000034C8
		private void DeserializeContainer(XmlNode node, IConfigurationStore store)
		{
			string requiredAttributeValue = this.GetRequiredAttributeValue(node, "name");
			IConfiguration deserializedNode = this.GetDeserializedNode(node);
			IConfiguration configuration = new MutableConfiguration(deserializedNode.Name, node.InnerXml);
			string[] allKeys = deserializedNode.Attributes.AllKeys;
			foreach (string name in allKeys)
			{
				configuration.Attributes.Add(name, deserializedNode.Attributes[name]);
			}
			configuration.Children.AddRange(deserializedNode.Children);
			base.AddChildContainerConfig(requiredAttributeValue, configuration, store);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000455C File Offset: 0x0000355C
		private void DeserializeFacilities(XmlNodeList nodes, IConfigurationStore store)
		{
			foreach (object obj in nodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.AssertNodeName(xmlNode, AbstractInterpreter.FacilityNodeName);
					this.DeserializeFacility(xmlNode, store);
				}
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000045C8 File Offset: 0x000035C8
		private void DeserializeFacility(XmlNode node, IConfigurationStore store)
		{
			string requiredAttributeValue = this.GetRequiredAttributeValue(node, "id");
			IConfiguration deserializedNode = this.GetDeserializedNode(node);
			base.AddFacilityConfig(requiredAttributeValue, deserializedNode, store);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000045F4 File Offset: 0x000035F4
		private void DeserializeComponents(XmlNodeList nodes, IConfigurationStore store)
		{
			foreach (object obj in nodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.AssertNodeName(xmlNode, AbstractInterpreter.ComponentNodeName);
					this.DeserializeComponent(xmlNode, store);
				}
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004660 File Offset: 0x00003660
		private void DeserializeBootstrapComponents(XmlNodeList nodes, IConfigurationStore store)
		{
			foreach (object obj in nodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.AssertNodeName(xmlNode, AbstractInterpreter.ComponentNodeName);
					this.DeserializeBootstrapComponent(xmlNode, store);
				}
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000046CC File Offset: 0x000036CC
		private void DeserializeComponent(XmlNode node, IConfigurationStore store)
		{
			string requiredAttributeValue = this.GetRequiredAttributeValue(node, "id");
			IConfiguration deserializedNode = this.GetDeserializedNode(node);
			base.AddComponentConfig(requiredAttributeValue, deserializedNode, store);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000046F8 File Offset: 0x000036F8
		private void DeserializeBootstrapComponent(XmlNode node, IConfigurationStore store)
		{
			string requiredAttributeValue = this.GetRequiredAttributeValue(node, "id");
			IConfiguration deserializedNode = this.GetDeserializedNode(node);
			base.AddBootstrapComponentConfig(requiredAttributeValue, deserializedNode, store);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004724 File Offset: 0x00003724
		private IConfiguration GetDeserializedNode(XmlNode node)
		{
			ConfigurationCollection configurationCollection = new ConfigurationCollection();
			StringBuilder stringBuilder = new StringBuilder();
			if (node.HasChildNodes)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (this.IsTextNode(xmlNode))
					{
						stringBuilder.Append(xmlNode.Value);
					}
					else if (xmlNode.NodeType == XmlNodeType.Element)
					{
						configurationCollection.Add(this.GetDeserializedNode(xmlNode));
					}
				}
			}
			MutableConfiguration mutableConfiguration = new MutableConfiguration(node.Name, this.GetConfigValue(stringBuilder.ToString()));
			foreach (object obj2 in node.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj2;
				mutableConfiguration.Attributes.Add(xmlAttribute.Name, xmlAttribute.Value);
			}
			mutableConfiguration.Children.AddRange(configurationCollection);
			return mutableConfiguration;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004848 File Offset: 0x00003848
		private string GetConfigValue(string value)
		{
			value = value.Trim();
			if (!(value == string.Empty))
			{
				return value;
			}
			return null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004864 File Offset: 0x00003864
		private string GetRequiredAttributeValue(XmlNode node, string attName)
		{
			string attributeValue = this.GetAttributeValue(node, attName);
			if (attributeValue.Length == 0)
			{
				string message = string.Format("{0} elements expects required non blank attribute {1}", node.Name, attName);
				throw new ConfigurationErrorsException(message);
			}
			return attributeValue;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000489C File Offset: 0x0000389C
		private string GetAttributeValue(XmlNode node, string attName)
		{
			XmlAttribute xmlAttribute = node.Attributes[attName];
			if (xmlAttribute != null)
			{
				return xmlAttribute.Value.Trim();
			}
			return string.Empty;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000048CA File Offset: 0x000038CA
		private bool IsTextNode(XmlNode node)
		{
			return node.NodeType == XmlNodeType.Text || node.NodeType == XmlNodeType.CDATA;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000048E0 File Offset: 0x000038E0
		private void AssertNodeName(XmlNode node, string expectedName)
		{
			if (!expectedName.Equals(node.Name))
			{
				string message = string.Format("Unexpected node under '{0}': Expected '{1}' but found '{2}'", expectedName, expectedName, node.Name);
				throw new ConfigurationErrorsException(message);
			}
		}

		// Token: 0x04000039 RID: 57
		private IKernel kernel;
	}
}
