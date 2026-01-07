using System;
using System.Xml;
using Castle.Core.Resource;
using Castle.MicroKernel.SubSystems.Resource;
using Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x02000020 RID: 32
	public class XmlProcessor
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00003E61 File Offset: 0x00002E61
		public XmlProcessor() : this(null)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003E6A File Offset: 0x00002E6A
		public XmlProcessor(string environmentName, IResourceSubSystem resourceSubSystem)
		{
			this.engine = new DefaultXmlProcessorEngine(environmentName, resourceSubSystem);
			this.RegisterProcessors();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003E85 File Offset: 0x00002E85
		public XmlProcessor(string environmentName)
		{
			this.engine = new DefaultXmlProcessorEngine(environmentName);
			this.RegisterProcessors();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003EA0 File Offset: 0x00002EA0
		protected virtual void RegisterProcessors()
		{
			this.AddElementProcessor(typeof(IfElementProcessor));
			this.AddElementProcessor(typeof(DefineElementProcessor));
			this.AddElementProcessor(typeof(UndefElementProcessor));
			this.AddElementProcessor(typeof(ChooseElementProcessor));
			this.AddElementProcessor(typeof(PropertiesElementProcessor));
			this.AddElementProcessor(typeof(AttributesElementProcessor));
			this.AddElementProcessor(typeof(IncludeElementProcessor));
			this.AddElementProcessor(typeof(IfProcessingInstructionProcessor));
			this.AddElementProcessor(typeof(DefinedProcessingInstructionProcessor));
			this.AddElementProcessor(typeof(UndefProcessingInstructionProcessor));
			this.AddElementProcessor(typeof(DefaultTextNodeProcessor));
			this.AddElementProcessor(typeof(EvalProcessingInstructionProcessor));
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003F6D File Offset: 0x00002F6D
		protected void AddElementProcessor(Type t)
		{
			this.engine.AddNodeProcessor(t);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003F7C File Offset: 0x00002F7C
		public XmlNode Process(XmlNode node)
		{
			XmlNode result;
			try
			{
				if (node.NodeType == XmlNodeType.Document)
				{
					node = (node as XmlDocument).DocumentElement;
				}
				this.engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(node));
				result = node;
			}
			catch (ConfigurationProcessingException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				string message = string.Format("Error processing node {0}, inner content {1}", node.Name, node.InnerXml);
				throw new ConfigurationProcessingException(message, innerException);
			}
			return result;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003FF8 File Offset: 0x00002FF8
		public XmlNode Process(IResource resource)
		{
			XmlNode result;
			try
			{
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(resource.GetStreamReader());
					this.engine.PushResource(resource);
					XmlNode xmlNode = this.Process(xmlDocument.DocumentElement);
					this.engine.PopResource();
					result = xmlNode;
				}
				finally
				{
					if (resource != null)
					{
						resource.Dispose();
					}
				}
			}
			catch (ConfigurationProcessingException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				string message = string.Format("Error processing node resource {0}", resource);
				throw new ConfigurationProcessingException(message, innerException);
			}
			return result;
		}

		// Token: 0x0400002C RID: 44
		private IXmlProcessorEngine engine;
	}
}
