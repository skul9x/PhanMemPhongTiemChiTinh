using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Xml;

namespace Castle.Core.Resource
{
	// Token: 0x02000057 RID: 87
	public class ConfigResource : AbstractResource
	{
		// Token: 0x06000239 RID: 569 RVA: 0x00004707 File Offset: 0x00003707
		public ConfigResource() : this("castle")
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00004714 File Offset: 0x00003714
		public ConfigResource(CustomUri uri) : this(uri.Host)
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00004724 File Offset: 0x00003724
		public ConfigResource(string sectionName)
		{
			this.sectionName = sectionName;
			XmlNode xmlNode = (XmlNode)ConfigurationManager.GetSection(sectionName);
			if (xmlNode == null)
			{
				string message = string.Format("Could not find section '{0}' in the configuration file associated with this domain.", sectionName);
				throw new ConfigurationErrorsException(message);
			}
			this.configSectionNode = xmlNode;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00004767 File Offset: 0x00003767
		public override TextReader GetStreamReader()
		{
			return new StringReader(this.configSectionNode.OuterXml);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00004779 File Offset: 0x00003779
		public override TextReader GetStreamReader(Encoding encoding)
		{
			throw new NotSupportedException("Encoding is not supported");
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00004785 File Offset: 0x00003785
		public override IResource CreateRelative(string relativePath)
		{
			return new ConfigResource(relativePath);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000478D File Offset: 0x0000378D
		public override void Dispose()
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000478F File Offset: 0x0000378F
		public override string ToString()
		{
			return string.Format("ConfigResource: [{0}]", this.sectionName);
		}

		// Token: 0x04000078 RID: 120
		private readonly XmlNode configSectionNode;

		// Token: 0x04000079 RID: 121
		private string sectionName;
	}
}
