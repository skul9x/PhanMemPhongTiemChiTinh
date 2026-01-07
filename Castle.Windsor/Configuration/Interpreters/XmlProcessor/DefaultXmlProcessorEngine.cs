using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Xml;
using Castle.Core.Resource;
using Castle.MicroKernel.SubSystems.Resource;
using Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200001D RID: 29
	public class DefaultXmlProcessorEngine : IXmlProcessorEngine
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00003979 File Offset: 0x00002979
		public DefaultXmlProcessorEngine(string environmentName) : this(environmentName, new DefaultResourceSubSystem())
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003988 File Offset: 0x00002988
		public DefaultXmlProcessorEngine(string environmentName, IResourceSubSystem resourceSubSystem)
		{
			this.AddEnvNameAsFlag(environmentName);
			this.resourceSubSystem = resourceSubSystem;
			this.defaultElementProcessor = new DefaultElementProcessor();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000039F0 File Offset: 0x000029F0
		public void AddNodeProcessor(Type type)
		{
			if (typeof(IXmlNodeProcessor).IsAssignableFrom(type))
			{
				IXmlNodeProcessor xmlNodeProcessor = Activator.CreateInstance(type) as IXmlNodeProcessor;
				foreach (XmlNodeType type2 in xmlNodeProcessor.AcceptNodeTypes)
				{
					this.RegisterProcessor(type2, xmlNodeProcessor);
				}
				return;
			}
			throw new XmlProcessorException("{0} does not implement IElementProcessor interface", new object[]
			{
				type.FullName
			});
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003A5B File Offset: 0x00002A5B
		public void DispatchProcessAll(IXmlProcessorNodeList nodeList)
		{
			while (nodeList.MoveNext())
			{
				this.DispatchProcessCurrent(nodeList);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003A70 File Offset: 0x00002A70
		public void DispatchProcessCurrent(IXmlProcessorNodeList nodeList)
		{
			IXmlNodeProcessor processor = this.GetProcessor(nodeList.Current);
			if (processor != null)
			{
				processor.Process(nodeList, this);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003A98 File Offset: 0x00002A98
		private IXmlNodeProcessor GetProcessor(XmlNode node)
		{
			IXmlNodeProcessor xmlNodeProcessor = null;
			IDictionary dictionary = this.nodeProcessors[node.NodeType] as IDictionary;
			if (dictionary != null)
			{
				xmlNodeProcessor = (dictionary[node.Name] as IXmlNodeProcessor);
				if ((xmlNodeProcessor == null || !xmlNodeProcessor.Accept(node)) && node.NodeType == XmlNodeType.Element)
				{
					xmlNodeProcessor = this.defaultElementProcessor;
				}
			}
			return xmlNodeProcessor;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003AF8 File Offset: 0x00002AF8
		private void RegisterProcessor(XmlNodeType type, IXmlNodeProcessor processor)
		{
			if (!this.nodeProcessors.Contains(type))
			{
				this.nodeProcessors[type] = new Hashtable();
			}
			IDictionary dictionary = this.nodeProcessors[type] as IDictionary;
			if (dictionary.Contains(processor.Name))
			{
				throw new XmlProcessorException("There is already a processor register for {0} with name {1} ", new object[]
				{
					type,
					processor.Name
				});
			}
			dictionary.Add(processor.Name, processor);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003B85 File Offset: 0x00002B85
		public bool HasFlag(string flag)
		{
			return this.flags.Contains(this.GetCanonicalFlagName(flag));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003B99 File Offset: 0x00002B99
		public void AddFlag(string flag)
		{
			this.flags[this.GetCanonicalFlagName(flag)] = true;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003BB3 File Offset: 0x00002BB3
		public void RemoveFlag(string flag)
		{
			this.flags.Remove(this.GetCanonicalFlagName(flag));
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003BC7 File Offset: 0x00002BC7
		public void PushResource(IResource resource)
		{
			this.resourceStack.Push(resource);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003BD5 File Offset: 0x00002BD5
		public void PopResource()
		{
			this.resourceStack.Pop();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003BE3 File Offset: 0x00002BE3
		public bool HasSpecialProcessor(XmlNode node)
		{
			return this.GetProcessor(node) != this.defaultElementProcessor;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003BF8 File Offset: 0x00002BF8
		public IResource GetResource(string uri)
		{
			IResource resource = (this.resourceStack.Count > 0) ? (this.resourceStack.Peek() as IResource) : null;
			if (uri.IndexOf(Uri.SchemeDelimiter) != -1)
			{
				if (resource != null)
				{
					return this.resourceSubSystem.CreateResource(uri, resource.FileBasePath);
				}
				return this.resourceSubSystem.CreateResource(uri);
			}
			else
			{
				if (this.resourceStack.Count > 0)
				{
					return resource.CreateRelative(uri);
				}
				throw new XmlProcessorException("Cannot get relative resource '" + uri + "', resource stack is empty", new object[0]);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003C89 File Offset: 0x00002C89
		public void AddProperty(XmlElement content)
		{
			this.properties[content.Name] = content;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003C9D File Offset: 0x00002C9D
		public bool HasProperty(string name)
		{
			return this.properties.Contains(name);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003CAC File Offset: 0x00002CAC
		public XmlElement GetProperty(string key)
		{
			XmlElement xmlElement = this.properties[key] as XmlElement;
			if (xmlElement != null)
			{
				return xmlElement.CloneNode(true) as XmlElement;
			}
			return null;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003CDC File Offset: 0x00002CDC
		private void AddEnvNameAsFlag(string environmentName)
		{
			if (environmentName != null)
			{
				this.AddFlag(environmentName);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003CE8 File Offset: 0x00002CE8
		private string GetCanonicalFlagName(string flag)
		{
			flag = flag.Trim().ToLower();
			if (!this.flagPattern.IsMatch(flag))
			{
				throw new XmlProcessorException("Invalid flag name '{0}'", new object[]
				{
					flag
				});
			}
			return flag;
		}

		// Token: 0x04000023 RID: 35
		private readonly Regex flagPattern = new Regex("^(\\w|_)+$");

		// Token: 0x04000024 RID: 36
		private readonly IDictionary properties = new HybridDictionary();

		// Token: 0x04000025 RID: 37
		private readonly IDictionary flags = new HybridDictionary();

		// Token: 0x04000026 RID: 38
		private readonly Stack resourceStack = new Stack();

		// Token: 0x04000027 RID: 39
		private readonly Hashtable nodeProcessors = new Hashtable();

		// Token: 0x04000028 RID: 40
		private readonly IXmlNodeProcessor defaultElementProcessor;

		// Token: 0x04000029 RID: 41
		private IResourceSubSystem resourceSubSystem;
	}
}
